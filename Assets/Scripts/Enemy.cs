using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] protected float moveSpeed = 3f;
    [SerializeField] protected float health = 20f;
    [SerializeField] protected Rigidbody2D rigidbodyModule;
    [SerializeField] protected float distanceToAttack = 1.5f;

    protected Transform player;

    protected virtual void Start()
    {
        player = FindAnyObjectByType<Player>().transform;
    }

    protected virtual void FixedUpdate()
    {
        if (player == null) return;

        RotateTowardPlayer();

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= distanceToAttack)
        {
            Attack();
        }
        else
        {
            MoveTowardPlayer();
        }
    }

    protected void MoveTowardPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;

        rigidbodyModule.linearVelocity = direction * moveSpeed;
    }

    protected void RotateTowardPlayer()
    {
        Vector2 directionToPlayer = player.position - transform.position;

        float angle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
    }

    public virtual void Attack()
    {
        rigidbodyModule.linearVelocity = Vector2.zero;
    }

    public void TakeDamage(float damage)
    {
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Destroy(gameObject);
    }
}