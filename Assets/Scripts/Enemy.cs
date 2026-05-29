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
        Player p = FindAnyObjectByType<Player>();
        if (p != null) player = p.transform;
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
        // === 과제1: 적이 죽을 때 픽업 스폰 시도 ===
        if (PickupSpawner.Instance != null)
        {
            PickupSpawner.Instance.TrySpawnAt(transform.position);
        }

        // === 과제2: 점수 증가 + VFX/SFX ===
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnEnemyKilled();
        }
        if (EffectsManager.Instance != null)
        {
            EffectsManager.Instance.SpawnEnemyDeathVFX(transform.position);
            EffectsManager.Instance.PlayEnemyDeathSFX();
        }

        Destroy(gameObject);
    }
}
