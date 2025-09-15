using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Animator))]
public class BoitataEnemy : MonoBehaviour, IDamageable
{
    [Header("Contato Direto")]
    public int contactDamage = 10;

    [Header("Fireball Attack")]
    public GameObject fireballPrefab;
    public Transform firePoint;

    [Header("Movimento")]
    public Transform leftPoint;
    public Transform rightPoint;
    public float walkSpeed = 2f;
    private Transform walkTarget;

    [Header("Vida")]
    public int maxHealth = 50;
    private int currentHealth;
    private bool isDead;

    [Header("Essencia")]
    public GameObject essencia;

    [Header("Detecção")]
    public float detectionRange = 5f;
    public float detectionDelay = 5f;

    private Transform player;
    private bool isAttacking = false;

    private Animator anim;
    private bool facingRight = true;

    private Coroutine patrolCoroutine;

    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        walkTarget = rightPoint; // define primeiro

        // Debug.Log("LeftPoint: " + (leftPoint != null ? leftPoint.name : "NULO"));
        // Debug.Log("RightPoint: " + (rightPoint != null ? rightPoint.name : "NULO"));

        patrolCoroutine = StartCoroutine(PatrolCycle()); // só depois inicia
    }


    void Update()
    {
        if (isDead) return;

        if (player != null)
        {
            float dist = Vector2.Distance(transform.position, player.position);

            if (dist <= detectionRange && !isAttacking)
            {
                Debug.Log("Player detectado → iniciar AttackCycle");
                StartCoroutine(AttackCycle());
            }
        }
    }




    #region Patrulha
    private IEnumerator PatrolCycle()
    {
        while (!isDead)
        {
            anim.Play("Walk");

            while (Vector2.Distance(transform.position, walkTarget.position) > 0.1f)
            {
                SetFacing(walkTarget.position);
                transform.position = Vector2.MoveTowards(
                transform.position,
                walkTarget.position,
                walkSpeed * Time.deltaTime
            );

                yield return null;
            }

            anim.Play("Idle");
            yield return new WaitForSeconds(3f);

            walkTarget = (walkTarget == leftPoint) ? rightPoint : leftPoint;
            Debug.Log("Novo alvo da patrulha: " + walkTarget.name);

        }
    }
    #endregion

    #region Ataque
    private IEnumerator AttackCycle()
    {
        if (isAttacking) yield break;
        isAttacking = true;

        // Para só a patrulha, não todas as corrotinas
        if (patrolCoroutine != null)
        {
            StopCoroutine(patrolCoroutine);
            patrolCoroutine = null;
        }

        anim.Play("Idle");
        yield return new WaitForSeconds(0.3f);

        while (!isDead)
        {
            if (player == null) break;

            float dist = Vector2.Distance(transform.position, player.position);

            if (dist > detectionRange)
            {
                Debug.Log("Player saiu da área → volta patrulha");
                isAttacking = false;
                patrolCoroutine = StartCoroutine(PatrolCycle());
                yield break;
            }

            // Atacar 
            for (int i = 0; i < 1; i++)
            {
                if (player == null) break;

                SetFacing(player.position);
                Debug.Log("Boitatá atacando " + (i + 1));
                anim.Play("Attack"); // certifique que o nome da animação está correto
                yield return new WaitForSeconds(0.3f); // duração da animação
            }

            // Cooldown de 5s
            Debug.Log("Cooldown de 5s...");
            yield return new WaitForSeconds(3f);
        }

        isAttacking = false;
    }



    public void SpawnFireball()
    {
        if (fireballPrefab != null && firePoint != null && player != null)
        {
            GameObject fb = Instantiate(fireballPrefab, firePoint.position, Quaternion.identity);
            fb.GetComponent<Fireball>().SetTarget(player);
        }
    }
    #endregion

    #region Utility
    private void SetFacing(Vector2 targetPos)
    {
        if (targetPos.x > transform.position.x && !facingRight) Flip();
        else if (targetPos.x < transform.position.x && facingRight) Flip();
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 s = transform.localScale;
        s.x *= -1f;
        transform.localScale = s;
    }

    public void TakeDamage(int dmg)
    {
        if (isDead) return;

        currentHealth -= dmg;
        anim.Play("Hurt");

        if (currentHealth <= 0) Die();
    }

    private void Die()
    {
        isDead = true;
        StopAllCoroutines();
        anim.Play("Death");
        if (essencia != null)
            essencia.SetActive(true);
        Destroy(gameObject, 1.5f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            var playerController = collision.collider.GetComponent<PlayerControllerHybridReliable>();
            if (playerController != null)
                playerController.TakeDamage(contactDamage, transform);
        }
    }
    #endregion
}
