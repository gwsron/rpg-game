using System.Collections;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public float speed = 2f;
    public int contactDamage = 10;
    public float attackKnockback = 5f;
    public Animator animator;

    Rigidbody2D rb;
    Transform player;
    HealthSystem healthSystem;
    Collider2D col;
    bool isDead = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        healthSystem = GetComponent<HealthSystem>();
        if (healthSystem != null) healthSystem.OnDeath += HandleDeath;
        if (animator == null) animator = GetComponent<Animator>();
    }

    void Start()
    {
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    void FixedUpdate()
    {
        if (isDead || player == null) return;

        Vector2 dir = (player.position - transform.position).normalized;
        rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);
        if (animator != null) animator.SetFloat("Speed", rb.linearVelocity.magnitude);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;
        if (collision.gameObject.CompareTag("Player"))
        {
            var playerHealth = collision.gameObject.GetComponent<HealthSystem>();
            if (playerHealth != null) playerHealth.TakeDamage(contactDamage);

            var prb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (prb != null)
            {
                Vector2 dir = (collision.transform.position - transform.position).normalized;
                prb.AddForce(dir * attackKnockback, ForceMode2D.Impulse);
            }
        }
    }

    void HandleDeath()
    {
        if (isDead) return;
        isDead = true;
        if (animator != null) animator.SetTrigger("Die");
        if (col != null) col.enabled = false;
        if (rb != null) rb.linearVelocity = Vector2.zero;
        StartCoroutine(RemoveAfterAnimation());
    }

    IEnumerator RemoveAfterAnimation()
    {
        float delay = 1f;
        if (animator != null)
        {
            var state = animator.GetCurrentAnimatorStateInfo(0);
            delay = state.length > 0 ? state.length : 1f;
        }
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }
}
