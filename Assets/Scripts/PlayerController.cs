using UnityEngine.SceneManagement;
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerControllerHybridReliable : MonoBehaviour
{
    [Header("Movimento")]
    public float moveSpeed = 5f;

    [Header("Pulo")]
    public float jumpForce = 12f;

    [Header("Animator")]
    public Animator animator;
    public bool isAttacking;

    [Header("Limites (Collider da câmera)")]
    public PolygonCollider2D cameraBounds; // arraste aqui o collider usado no Cinemachine Confiner
    public float boundsMargin = 0.1f; // margem interna opcional

    [Header("Vida do Player")]
    public PlayerUI playerUI;
    public int maxHealth = 100;
    private int currentHealth;
    private bool isKnockedBack;

    [Header("Knockback")]
    public float knockbackForce = 5f;
    public float knockbackDuration = 0.2f;

    [Header("Arma")]
    // public Weapon weapon; // arraste a arma aqui no inspetor
    public float attackRate = 2f;
    private float nextAttackTime = 0f;

    [Header("Ataque")]
    public Transform attackPoint;    // ponto do ataque
    public float attackRange = 0.5f; // raio do ataque
    public int attackDamage = 20;
    public LayerMask enemyLayers;


    [Header("Cena de Morte")]
    public Animator transition; // Animator do fade
    public float transitionTime = 1f;
    public GameObject levelLoader;
    public Animator animatorFade;

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private float moveInput;
    private bool facingRight = true;
    private bool isGrounded;
    private bool doubleJumpUsed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        currentHealth = maxHealth;
        levelLoader.SetActive(false);

    }

    void Update()
    {
        if (isKnockedBack) return; // Bloqueia controle durante knockback

        moveInput = Input.GetAxisRaw("Horizontal");

        // Pulo híbrido
        if (Input.GetButtonDown("Jump"))
        {
            if (isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            }
            else if (!doubleJumpUsed)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                doubleJumpUsed = true;
            }
        }

        if (Time.time >= nextAttackTime &&
        Input.GetKeyDown(KeyCode.R))
        {
            Debug.Log("Ta indo");
            if (animator != null)
                animator.SetTrigger("Attack"); // animação de ataque


            nextAttackTime = Time.time + 1f / attackRate;
        }


        // Flip
        if (moveInput > 0 && !facingRight) Flip();
        else if (moveInput < 0 && facingRight) Flip();

        // Animator direto
        if (animator != null)
        {
            if (!isGrounded)
            {
                if (rb.linearVelocity.y > 0.1f)
                {
                    animator.SetBool("isJump", true); // subindo
                    animator.SetBool("isFalling", false); // caindo
                }
                else if (rb.linearVelocity.y < -0.2f)
                {
                    animator.SetBool("isFalling", true); // caindo
                    animator.SetBool("isJump", false);
                }
                else if (rb.linearVelocity.y == 0)
                {
                    animator.SetBool("isFalling", false); // caindo
                    animator.SetBool("isJump", false);
                }
            }
            else
            {
                if (Mathf.Abs(moveInput) > 0.1f)
                    animator.SetBool("isRunning", true); // andando
                else
                    animator.SetBool("isRunning", false); // parado
            }
        }
    }

    public void EnableAttack()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            IDamageable damageable = enemy.GetComponent<IDamageable>();
            if (damageable != null)
                damageable.TakeDamage(attackDamage);
        }
    }

    // void Attack()
    // {
    //     if (animator != null)
    //         animator.SetTrigger("Attack"); // animação de ataque

    //     Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

    //     foreach (Collider2D enemy in hitEnemies)
    //     {
    //         IDamageable damageable = enemy.GetComponent<IDamageable>();
    //         if (damageable != null)
    //             damageable.TakeDamage(attackDamage);
    //     }
    // }


    public void TakeDamage(int damage, Transform enemy)
    {
        currentHealth -= damage;

        // Atualiza a UI
        if (playerUI != null)
            playerUI.SetHealth(currentHealth, maxHealth);

        animator.SetTrigger("Hit"); // dano

        if (currentHealth <= 0)
        {
            animator.SetTrigger("Died");
            Die();
            return;
        }

        // Aplica knockback
        StartCoroutine(ApplyKnockback(enemy));
    }


    private System.Collections.IEnumerator ApplyKnockback(Transform enemy)
    {
        isKnockedBack = true;
        rb.linearVelocity = Vector2.zero;

        // Direção contrária ao inimigo
        Vector2 direction = (transform.position - enemy.position).normalized;
        rb.AddForce(new Vector2(direction.x * knockbackForce, knockbackForce), ForceMode2D.Impulse);

        yield return new WaitForSeconds(knockbackDuration);
        isKnockedBack = false;
    }

    void FixedUpdate()
    {
        if (!isKnockedBack)
            rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    // Detecta chão usando colisão real do BoxCollider
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = true;
            doubleJumpUsed = false;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    void LateUpdate()
    {
        if (cameraBounds != null)
        {
            Vector3 pos = transform.position;
            Bounds bounds = cameraBounds.bounds;

            pos.x = Mathf.Clamp(pos.x, bounds.min.x + boundsMargin, bounds.max.x - boundsMargin);
            pos.y = Mathf.Clamp(pos.y, bounds.min.y + boundsMargin, bounds.max.y - boundsMargin);

            transform.position = pos;
        }
    }

    public IEnumerator Loader()
    {
        levelLoader.SetActive(true);

        if (transition != null)
        {
            transition.SetTrigger("Start"); // FadeOut
            yield return new WaitForSeconds(transitionTime);
        }

        SceneManager.LoadScene("GameOver");
    }


    void Die()
    {
        Debug.Log("Player morreu!");
        StartCoroutine(Loader());
    }


}


