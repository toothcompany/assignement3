using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Rigidbody2D rigidbodyModule;

    [SerializeField] private Projectile bulletPrefab;
    [SerializeField] private Transform weaponTip;

    [SerializeField] private float health = 100f;

    private Vector2 movementInput;
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        movementInput = new Vector2(horizontalInput, verticalInput);
        movementInput = movementInput.normalized;

        RotateTowardMouse();

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
    }

    private void FixedUpdate()
    {
        rigidbodyModule.linearVelocity = movementInput * moveSpeed;
    }

    private void RotateTowardMouse()
    {
        Vector3 mouseScreenPosition = Input.mousePosition;
        Vector3 mouseWorldPosition = mainCamera.ScreenToWorldPoint(mouseScreenPosition);

        Vector2 directionToMouse = mouseWorldPosition - transform.position;

        float angle = Mathf.Atan2(directionToMouse.y, directionToMouse.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angle - 90f);
    }

    private void Shoot()
    {
        Instantiate(bulletPrefab, weaponTip.position + weaponTip.up * 0.5f, weaponTip.rotation);
    }

    public void TakeDamage(float damage)
    {
        health -= damage;

        Debug.Log("Player Health: " + health);

        if (health <= 0)
        {
            Debug.Log("Player died!");
            Destroy(gameObject);
        }
    }
}