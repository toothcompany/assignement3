using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float projectileSpeed = 10f;
    [SerializeField] private Rigidbody2D rigidbodyModule;

    private float damage = 10f;

    private void Start()
    {
        rigidbodyModule.linearVelocity = transform.up * projectileSpeed;

        Destroy(gameObject, 3f);
    }

    public void SetDamage(float newDamage)
    {
        damage = newDamage;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.rigidbody != null)
        {
            if (collision.rigidbody.CompareTag("Enemy"))
            {
                Enemy enemy = collision.rigidbody.GetComponent<Enemy>();

                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                }
            }
            else if (collision.rigidbody.CompareTag("Player"))
            {
                Player player = collision.rigidbody.GetComponent<Player>();

                if (player != null)
                {
                    player.TakeDamage(damage);
                }
            }
        }

        Destroy(gameObject);
    }
}