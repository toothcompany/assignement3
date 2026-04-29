using UnityEngine;

public class ExplodingEnemy : Enemy
{
    [SerializeField] private float explosionDamage = 50f;

    private bool hasExploded = false;

    public override void Attack()
    {
        if (hasExploded == true)
        {
            return;
        }

        hasExploded = true;

        rigidbodyModule.linearVelocity = Vector2.zero;

        Player playerComponent = FindAnyObjectByType<Player>();

        if (playerComponent != null)
        {
            playerComponent.TakeDamage(explosionDamage);
        }

        Destroy(gameObject);
    }
}