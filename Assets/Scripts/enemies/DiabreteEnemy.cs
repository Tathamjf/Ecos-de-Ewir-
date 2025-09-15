using UnityEngine;

public class DiabreteEnemy : MonoBehaviour
{
    [Header("Configuração de Patrulha")]
    public Transform leftPoint;
    public Transform rightPoint;
    public float patrolSpeed = 2f;

    [Header("Configuração de Perseguição")]
    public Transform player;
    public float chaseSpeed = 4f;
    public float detectionRange = 3f;

    [Header("Ataque")]
    public int damage = 10;

    [Header("Vida")]
    public int maxHealth = 50;
    private int currentHealth;


    [Header("Sprite/Animator")]
    [SerializeField] private Transform spriteTransform; // filho com SpriteRenderer + Animator
    private Animator anim;

    private Rigidbody2D rb;
    private bool chasingPlayer = false;
    private Transform targetPoint;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = spriteTransform.GetComponent<Animator>();
        targetPoint = rightPoint; // começa indo para a direita
        currentHealth = maxHealth;
    }

    void Update()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        chasingPlayer = distanceToPlayer < detectionRange;

        if (chasingPlayer)
            ChasePlayer();
        else
            Patrol();
    }

    void Patrol()
    {
        anim.Play("Run");
        Vector2 direction = (targetPoint.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * patrolSpeed, rb.linearVelocity.y);

        Flip(rb.linearVelocity.x);

        if (Vector2.Distance(transform.position, targetPoint.position) < 0.2f)
            targetPoint = (targetPoint == rightPoint) ? leftPoint : rightPoint;
    }

    void ChasePlayer()
    {
        anim.Play("Run");
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * chaseSpeed, rb.linearVelocity.y);

        Flip(rb.linearVelocity.x);

        // Restringe a posição X
        float clampedX = Mathf.Clamp(transform.position.x, leftPoint.position.x, rightPoint.position.x);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }


    private void Flip(float moveX)
    {
        Vector3 scale = spriteTransform.localScale;
        if (moveX > 0.1f)
            scale.x = 1;
        else if (moveX < -0.1f)
            scale.x = -1;
        spriteTransform.localScale = scale;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject
                     .GetComponent<PlayerControllerHybridReliable>()
                     ?.TakeDamage(damage, transform);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log(name + " tomou " + damage + " de dano!");

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        Debug.Log(name + " morreu!");
        Destroy(gameObject);
    }

}
