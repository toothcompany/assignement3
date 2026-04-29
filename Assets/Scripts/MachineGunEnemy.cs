using UnityEngine;

public class MachineGunEnemy : Enemy
{
    [SerializeField] private Projectile bulletPrefab;
    [SerializeField] private Transform weaponTip;
    [SerializeField] private float fireInterval = 0.2f;
    [SerializeField] private float bulletDamage = 5f;
    [SerializeField] private float inaccuracyAngle = 10f;

    private float fireTimer = 0f;

    public override void Attack()
    {
        rigidbodyModule.linearVelocity = Vector2.zero;

        fireTimer -= Time.deltaTime;

        if (fireTimer <= 0f)
        {
            FireBullet();
            fireTimer = fireInterval;
        }
    }

    private void FireBullet()
    {
        if (bulletPrefab == null || weaponTip == null)
        {
            return;
        }

        float randomAngle = Random.Range(-inaccuracyAngle, inaccuracyAngle);

        Quaternion bulletRotation =
            weaponTip.rotation * Quaternion.Euler(0, 0, randomAngle);

        Vector3 spawnPosition = weaponTip.position + weaponTip.up * 0.4f;

        Projectile clonedBullet =
            Instantiate(bulletPrefab, spawnPosition, bulletRotation);

        clonedBullet.SetDamage(bulletDamage);
    }
}