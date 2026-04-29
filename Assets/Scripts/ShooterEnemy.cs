using UnityEngine;

public class ShooterEnemy : Enemy
{
    [SerializeField] private Projectile bulletPrefab;
    [SerializeField] private Transform weaponTip;

    [SerializeField] private float bulletDamage = 25f;
    [SerializeField] private float chargeTime = 3f;

    [SerializeField] private float minDistance = 4f;
    [SerializeField] private float maxDistance = 7f;

    [SerializeField] private LineRenderer aimLine;

    private float chargeTimer = 0f;

    protected override void Start()
    {
        base.Start();

        if (aimLine == null)
        {
            aimLine = GetComponent<LineRenderer>();
        }

        if (aimLine != null)
        {
            aimLine.positionCount = 2;
            aimLine.enabled = false;
        }
    }

    protected override void FixedUpdate()
    {
        if (player == null) return;

        RotateTowardPlayer();

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance < minDistance)
        {
            MoveAwayFromPlayer();
            CancelAim();
        }
        else if (distance > maxDistance)
        {
            MoveTowardPlayer();
            CancelAim();
        }
        else
        {
            rigidbodyModule.linearVelocity = Vector2.zero;
            Attack();
        }
    }

    public override void Attack()
    {
        if (aimLine == null) return;

        aimLine.enabled = true;

        Vector3 startPosition = weaponTip.position;
        Vector3 endPosition = player.position;

        aimLine.SetPosition(0, startPosition);
        aimLine.SetPosition(1, endPosition);

        chargeTimer += Time.deltaTime;

        if (chargeTimer >= chargeTime)
        {
            FireShot();
            CancelAim();
        }
    }

    private void FireShot()
    {
        if (bulletPrefab == null || weaponTip == null) return;

        Vector3 spawnPosition = weaponTip.position + weaponTip.up * 0.4f;

        Projectile clonedBullet =
            Instantiate(bulletPrefab, spawnPosition, weaponTip.rotation);

        clonedBullet.SetDamage(bulletDamage);
    }

    private void MoveAwayFromPlayer()
    {
        Vector2 directionAway = (transform.position - player.position).normalized;

        rigidbodyModule.linearVelocity = directionAway * moveSpeed;
    }

    private void CancelAim()
    {
        if (aimLine != null)
        {
            aimLine.enabled = false;
        }

        chargeTimer = 0f;
    }
}