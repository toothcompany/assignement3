using UnityEngine;

/// <summary>
/// 가중치 기반 픽업 스폰 시스템.
/// 적이 죽을 때 일정 확률(dropChance)로 픽업 중 하나를 스폰한다.
///
/// 사용 예 (Enemy.Die() 안에서):
///     PickupSpawner.Instance?.TrySpawnAt(transform.position);
/// </summary>
public class PickupSpawner : MonoBehaviour
{
    public static PickupSpawner Instance { get; private set; }

    [System.Serializable]
    public class PickupEntry
    {
        [Tooltip("스폰될 픽업 프리팹")]
        public Pickup prefab;
        [Tooltip("가중치(클수록 자주 나옴)")]
        [Range(0f, 10f)] public float weight = 1f;
    }

    [Header("드랍 확률 (0~1)")]
    [Range(0f, 1f)]
    [Tooltip("적이 죽을 때마다 픽업을 떨어뜨릴 확률")]
    [SerializeField] private float dropChance = 0.35f;

    [Header("픽업 목록")]
    [SerializeField] private PickupEntry[] entries;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// dropChance 확률로 가중치 기반 픽업을 스폰. 외부에서 호출.
    /// </summary>
    public void TrySpawnAt(Vector3 position)
    {
        if (entries == null || entries.Length == 0) return;
        if (Random.value > dropChance) return;

        Pickup chosen = WeightedPick();
        if (chosen != null)
        {
            Instantiate(chosen, position, Quaternion.identity);
        }
    }

    /// <summary>
    /// 확률 무시하고 무조건 스폰 (디버깅/테스트용)
    /// </summary>
    public void ForceSpawnAt(Vector3 position)
    {
        if (entries == null || entries.Length == 0) return;
        Pickup chosen = WeightedPick();
        if (chosen != null)
        {
            Instantiate(chosen, position, Quaternion.identity);
        }
    }

    private Pickup WeightedPick()
    {
        float total = 0f;
        foreach (var e in entries)
        {
            if (e != null && e.prefab != null) total += Mathf.Max(0f, e.weight);
        }
        if (total <= 0f) return null;

        float r = Random.value * total;
        float acc = 0f;
        foreach (var e in entries)
        {
            if (e == null || e.prefab == null) continue;
            acc += Mathf.Max(0f, e.weight);
            if (r <= acc) return e.prefab;
        }
        return null;
    }
}
