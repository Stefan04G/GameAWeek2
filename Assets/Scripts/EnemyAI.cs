using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float chaseRange = 5f;
    public float attackRange = 1.5f;
    public float moveSpeed = 2f;

    [Header("Combat")]
    public int damage = 10;
    public float attackCooldown = 1f;

    private Animator anim;
    private Health playerHealth;
    private float lastAttackTime;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        playerHealth = player.GetComponent<Health>();
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            TryAttackPlayer();
        }
        else if (distance <= chaseRange)
        {
            ChasePlayer();
        }
        else
        {
            Idle();
        }
    }

    void Idle()
    {
        anim.SetFloat("Speed", 0f);
    }

    void ChasePlayer()
    {
        anim.SetFloat("Speed", 1f);

        Vector3 direction = (player.position - transform.position).normalized;
        direction.y = 0f;

        transform.position += direction * moveSpeed * Time.deltaTime;
        transform.LookAt(player);
    }

    void TryAttackPlayer()
    {

        anim.SetFloat("Speed", 0f);

        if (Time.time - lastAttackTime >= attackCooldown)
        {
            lastAttackTime = Time.time;
            AttackPlayer();
        }
    }

    void AttackPlayer()
    {
        anim.SetTrigger("Attack");
    }

    public void DealDamage()
    {
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
        }
    }
}
