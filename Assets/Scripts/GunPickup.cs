using UnityEngine;

/// <summary>
/// 연사 모드 파워업. 픽업 시 일정 시간 동안 좌클릭 홀드로 빠르게 발사할 수 있게 함.
/// 남은 시간 UI 게이지는 UIManager 가 그려준다.
/// </summary>
public class GunPickup : Pickup
{
    [Tooltip("연사 모드 지속 시간(초)")]
    [SerializeField] private float duration = 5f;

    [Tooltip("연사 모드일 때 발사 간격(초). 작을수록 빠름")]
    [SerializeField] private float rapidFireInterval = 0.08f;

    protected override void OnPickedUp(Player player)
    {
        player.ActivateRapidFire(duration, rapidFireInterval);
    }
}
