using UnityEngine;
using System.Collections;

public class Fireball : MonoBehaviour
{
    private Transform target;
    public Animator animator;

    [Header("Configuração")]
    public float speed = 5f;
    public float lifeTime = 5f;
    public int damage = 5;
    public float knockbackForce = 5f;

    private bool exploded = false;

    void Start()
    {
        // Destrói automaticamente após lifeTime
        Destroy(gameObject, lifeTime);
    }

    public void SetTarget(Transform player)
    {
        target = player;
        RotateToTarget();
    }

    void Update()
    {
        if (target != null && !exploded)
        {
            // Move em direção ao player
            transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);

            // Rotaciona continuamente para mirar o player
            Vector2 direction = (target.position - transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    private void RotateToTarget()
    {
        if (target == null) return;

        // Calcula direção
        Vector2 direction = (target.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Aplica rotação
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (exploded) return;

        if (other.CompareTag("Player"))
        {
            var playerController = other.GetComponent<PlayerControllerHybridReliable>();
            if (playerController != null)
            {
                playerController.TakeDamage(damage, transform);

                // Knockback no Player
                Rigidbody2D playerRb = other.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    Vector2 knockDir = (other.transform.position - transform.position).normalized;
                    playerRb.AddForce(knockDir * knockbackForce, ForceMode2D.Impulse);
                }
            }

            Explode();
        }
        if (other.CompareTag("Player") || other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Explode();
        }

    }

    public void Explode()
    {
        if (exploded) return;

        exploded = true;
        speed = 0f;

        if (animator != null)
        {
            animator.Play("Explosion", -1, 0f);
            // Se não usar Animation Event, destrói após tempo fixo
            StartCoroutine(DestroyAfterAnimation(0.5f)); // 0.5s = duração da animação
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator DestroyAfterAnimation(float duration)
    {
        yield return new WaitForSeconds(duration);
        Destroy(gameObject);
    }
}
