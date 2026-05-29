using UnityEngine;

/// <summary>
/// 모든 픽업(파워업)의 베이스 클래스.
/// 2D Trigger Collider 와 충돌한 게임오브젝트에서 Player 컴포넌트를 찾으면
/// OnPickedUp(Player) 를 호출하고 자기 자신을 파괴한다.
///
/// 자식 클래스(예: NukePickup, GunPickup)는 OnPickedUp 만 override 하면 된다.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public abstract class Pickup : MonoBehaviour
{
    [Tooltip("픽업 후 사라지기 전에 재생할 사운드/이펙트가 있다면 여기 (선택)")]
    [SerializeField] protected GameObject pickupVfxPrefab;

    [Tooltip("픽업이 일정 시간 후 자동 사라짐 (0 이면 무한)")]
    [SerializeField] protected float autoDestroyAfter = 15f;

    protected virtual void Start()
    {
        // Pickup은 Trigger 여야 함 — 컴포넌트 옵션 강제
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;

        if (autoDestroyAfter > 0f)
        {
            Destroy(gameObject, autoDestroyAfter);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Player 컴포넌트가 붙어있는 게임오브젝트와 충돌했는지 검사
        Player player = other.GetComponent<Player>();
        if (player == null)
        {
            // Rigidbody2D가 자식에 붙어있는 구조도 처리
            player = other.GetComponentInParent<Player>();
        }
        if (player == null) return;

        OnPickedUp(player);

        if (pickupVfxPrefab != null)
        {
            Instantiate(pickupVfxPrefab, transform.position, Quaternion.identity);
        }

        if (EffectsManager.Instance != null)
        {
            EffectsManager.Instance.PlayPickup();
            EffectsManager.Instance.SpawnPickupVFX(transform.position);
        }

        Destroy(gameObject);
    }

    /// <summary>자식 클래스에서 효과를 정의한다.</summary>
    protected abstract void OnPickedUp(Player player);
}
