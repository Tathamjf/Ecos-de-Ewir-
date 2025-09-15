using UnityEngine;
using System.Collections;

public class EnemyAttack : MonoBehaviour, IDamageable

{
    [Header("Detecção")]
    public float detectionRange = 5f;
    public LayerMask playerLayer;

    [Header("Ataque")]
    public int damage = 20;
    public float attackCooldown = 1f;
    public Animator animator;
    public float knockbackForce = 5f;


    [Header("Vida")]
    public int maxHealth = 50;
    private int currentHealth;

    [Header("Hitbox (ponto do golpe)")]
    [SerializeField] Transform hitPoint;     // arraste um filho posicionado onde a arma/golpe acerta
    [SerializeField] float hitRadius = 0.7f; // raio do acerto

    [Header("Debug")]
    [SerializeField] bool debugLogs = false;

    private Transform player;
    private float nextAttackTime = 0f;
    private bool facingRight;
    private bool isAttacking = false;

    void Start()
    {
        currentHealth = maxHealth;
    }
    void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>(); // mesmo GO do Animator!
        if (player == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }
        // direção inicial baseada na escala
        facingRight = transform.localScale.x > 0f;

        // se não setou hitPoint, usa o próprio transform (funciona, mas é menos preciso)
        if (hitPoint == null) hitPoint = transform;
    }

    void Update()
    {
        DetectPlayerAndMaybeAttack();

        if (player != null) FlipToPlayer();
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log(name + " tomou " + damage + " de dano!");

        if (currentHealth <= 0)
            Die();
    }

    private void DetectPlayerAndMaybeAttack()
    {
        // precisa que a Layer do Player esteja marcada em playerLayer!
        Collider2D hit = Physics2D.OverlapCircle(transform.position, detectionRange, playerLayer);

        if (hit != null)
        {
            player = hit.transform;

            if (Time.time >= nextAttackTime && !isAttacking)
            {
                if (animator != null)
                {
                    animator.SetTrigger("Attack");
                    isAttacking = true;

                    if (debugLogs) Debug.Log("[EnemyAttack] Trigger Attack");
                    // failsafe: se por algum motivo o Animation Event não vier, destrava depois do cooldown
                    CancelInvoke(nameof(UnlockAttack));
                    Invoke(nameof(UnlockAttack), attackCooldown + 0.2f);
                }
                else if (debugLogs)
                {
                    Debug.LogWarning("[EnemyAttack] Animator não atribuído!");
                }
            }
        }
        else
        {
            player = null;
        }
    }

    private void FlipToPlayer()
    {
        if (player.position.x > transform.position.x && facingRight) Flip();
        else if (player.position.x < transform.position.x && !facingRight) Flip();
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 s = transform.localScale;
        s.x *= -1f;
        transform.localScale = s;
    }

    // ==== CHAMADO PELO ANIMATION EVENT no frame do impacto ====
    // Certifique-se de adicionar um Animation Event com o nome EXACTO "AttackHit" na animação de ataque.
    public void AttackHit()
    {
        if (debugLogs) Debug.Log("[EnemyAttack] AttackHit event!");

        // checa por colliders do Player no raio do ponto do golpe
        var hits = Physics2D.OverlapCircleAll(hitPoint.position, hitRadius, playerLayer);
        if (hits != null && hits.Length > 0)
        {
            foreach (var h in hits)
            {
                var target = h.GetComponent<PlayerControllerHybridReliable>();
                if (target != null)
                {
                    target.TakeDamage(damage, transform);

                    // Knockback extra direto no RB do player (opcional se o TakeDamage já aplica)
                    var prb = h.attachedRigidbody;
                    if (prb != null)
                    {
                        // empurra para trás e um pouco para cima (mais “arcade”)
                        float xDir = Mathf.Sign(h.transform.position.x - transform.position.x);
                        Vector2 dir = new Vector2(xDir, 1f).normalized;
                        prb.AddForce(dir * knockbackForce, ForceMode2D.Impulse);
                    }

                    if (debugLogs) Debug.Log("[EnemyAttack] Dano aplicado + Knockback.");
                }
                else if (debugLogs)
                {
                    Debug.LogWarning("[EnemyAttack] Player encontrado, mas não tem PlayerControllerHybridReliable.");
                }
            }
        }
        else if (debugLogs)
        {
            Debug.Log("[EnemyAttack] AttackHit sem alvo no raio.");
        }

        nextAttackTime = Time.time + attackCooldown;
        isAttacking = false;
        CancelInvoke(nameof(UnlockAttack)); // já destravou via evento
    }

    // failsafe se o Animation Event não disparar
    private void UnlockAttack()
    {
        isAttacking = false;
        if (debugLogs) Debug.LogWarning("[EnemyAttack] Destravando ataque por failsafe (event não chegou).");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red; // detecção
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.yellow; // hitbox
        Transform hp = hitPoint != null ? hitPoint : transform;
        Gizmos.DrawWireSphere(hp.position, hitRadius);
    }
    void Die()
    {
        Debug.Log(name + " morreu!");
        Destroy(gameObject);
    }

}
