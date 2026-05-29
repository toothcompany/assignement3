using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Rigidbody2D rigidbodyModule;

    [SerializeField] private Projectile bulletPrefab;
    [SerializeField] private Transform weaponTip;

    [SerializeField] private float health = 100f;
    [SerializeField] private float maxHealth = 100f;

    [Tooltip("초당 자동 회복량 (HP/sec)")]
    [SerializeField] private float healthRegenPerSecond = 5f;

    [Tooltip("피격 후 자동 회복까지 대기 시간 (초)")]
    [SerializeField] private float regenDelayAfterHit = 2f;
    private float regenDelayTimer = 0f;

    // === 과제1: 발사 속도(쿨다운) ===
    [Header("Shooting")]
    [Tooltip("평소 발사 간격(초)")]
    [SerializeField] private float defaultFireInterval = 0.25f;
    private float currentFireInterval;
    private float nextFireTime = 0f;

    // === 과제1: Nuke 파워업 ===
    [Header("Nuke Power-up")]
    [Tooltip("(선택) 핵 발동 시 스폰될 폭발 이펙트 프리팹")]
    [SerializeField] private GameObject nukeEffectPrefab;
    private int nukeCount = 0;
    public int NukeCount => nukeCount;

    // === 과제1: Rapid Fire(연사) 파워업 ===
    [Header("Rapid Fire Power-up")]
    private float rapidFireTimeLeft = 0f;
    private float rapidFireTotalDuration = 0f;
    public bool IsRapidFire => rapidFireTimeLeft > 0f;
    public float RapidFireRatio => rapidFireTotalDuration <= 0f
        ? 0f
        : Mathf.Clamp01(rapidFireTimeLeft / rapidFireTotalDuration);

    private Vector2 movementInput;
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
        currentFireInterval = defaultFireInterval;

        // 초기 UI 동기화
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateHealth(health, maxHealth);
            UIManager.Instance.UpdateNukeCount(nukeCount);
            UIManager.Instance.UpdateRapidFireUI(false, 0f);
        }
    }

    private void Update()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");

        movementInput = new Vector2(horizontalInput, verticalInput);
        movementInput = movementInput.normalized;

        RotateTowardMouse();

        HandleShooting();
        HandleNukeInput();
        TickRapidFireTimer();
        TickHealthRegen();
    }

    private void TickHealthRegen()
    {
        if (isDead) return;

        // 피격 후 대기 시간 카운트다운
        if (regenDelayTimer > 0f)
        {
            regenDelayTimer -= Time.deltaTime;
            return;
        }

        // 최대치면 회복 불필요
        if (health >= maxHealth) return;

        health += healthRegenPerSecond * Time.deltaTime;
        if (health > maxHealth) health = maxHealth;

        if (UIManager.Instance != null) UIManager.Instance.UpdateHealth(health, maxHealth);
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

    // === 발사: 평소엔 클릭 단발, 연사 모드면 누르고 있어도 빠르게 발사 ===
    private void HandleShooting()
    {
        bool firePressed = IsRapidFire
            ? Input.GetMouseButton(0)
            : Input.GetMouseButtonDown(0);

        if (firePressed && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + currentFireInterval;
        }
    }

    private void Shoot()
    {
        Instantiate(bulletPrefab, weaponTip.position + weaponTip.up * 0.5f, weaponTip.rotation);
        if (EffectsManager.Instance != null) EffectsManager.Instance.PlayShoot();
    }

    // === Nuke: 우클릭으로 발동 ===
    private void HandleNukeInput()
    {
        if (Input.GetMouseButtonDown(1) && nukeCount > 0)
        {
            UseNuke();
        }
    }

    private void UseNuke()
    {
        nukeCount--;
        if (UIManager.Instance != null) UIManager.Instance.UpdateNukeCount(nukeCount);

        // 씬의 모든 적을 한 번에 처치
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy e in enemies)
        {
            if (e != null) e.TakeDamage(99999f); // 즉사
        }

        // (선택) 폭발 이펙트
        if (nukeEffectPrefab != null)
        {
            Instantiate(nukeEffectPrefab, transform.position, Quaternion.identity);
        }

        // 사운드 + VFX
        if (EffectsManager.Instance != null)
        {
            EffectsManager.Instance.PlayNuke();
            EffectsManager.Instance.SpawnNukeVFX(transform.position);
        }

        Debug.Log($"[Nuke] 발동! 적 {enemies.Length}마리 제거. 남은 Nuke: {nukeCount}");
    }

    // === Rapid Fire 타이머 ===
    private void TickRapidFireTimer()
    {
        if (rapidFireTimeLeft > 0f)
        {
            rapidFireTimeLeft -= Time.deltaTime;
            if (rapidFireTimeLeft <= 0f)
            {
                rapidFireTimeLeft = 0f;
                rapidFireTotalDuration = 0f;
                currentFireInterval = defaultFireInterval; // 평소 속도로 복귀
            }
        }

        // UI 매 프레임 갱신 (UIManager가 있을 때만)
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdateRapidFireUI(IsRapidFire, RapidFireRatio);
        }
    }

    // === 픽업이 호출하는 public API ===
    public void AddNuke(int amount = 1)
    {
        nukeCount += amount;
        if (UIManager.Instance != null) UIManager.Instance.UpdateNukeCount(nukeCount);
        Debug.Log($"[Pickup] Nuke 획득. 현재: {nukeCount}");
    }

    public void ActivateRapidFire(float duration, float newInterval)
    {
        rapidFireTimeLeft = duration;
        rapidFireTotalDuration = duration;
        currentFireInterval = newInterval;
        nextFireTime = 0f; // 즉시 발사 가능하도록 쿨다운 리셋
        Debug.Log($"[Pickup] Rapid Fire 활성화! {duration}초 동안, 간격 {newInterval}초");
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        health -= damage;
        if (health < 0f) health = 0f;

        // 피격 후 자동 회복 대기 타이머 리셋
        regenDelayTimer = regenDelayAfterHit;

        if (UIManager.Instance != null) UIManager.Instance.UpdateHealth(health, maxHealth);
        if (EffectsManager.Instance != null) EffectsManager.Instance.PlayPlayerHit();

        if (health <= 0)
        {
            Die();
        }
    }

    private bool isDead = false;

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("[Player] 사망 → Game Over");

        // 입력 막기 위해 비활성화 (Destroy 대신)
        // Rigidbody2D 정지
        if (rigidbodyModule != null) rigidbodyModule.linearVelocity = Vector2.zero;
        gameObject.SetActive(false);

        // Game Over 화면 표시
        if (UIManager.Instance != null) UIManager.Instance.ShowGameOver();
    }
}
