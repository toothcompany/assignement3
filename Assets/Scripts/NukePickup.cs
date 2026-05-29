using UnityEngine;

/// <summary>
/// 핵폭탄 파워업. 픽업 시 플레이어의 nuke 보유 카운트 +1.
/// 실제 발동(모든 적 제거)은 Player가 우클릭할 때 일어남 — Player.UseNuke() 참고.
/// </summary>
public class NukePickup : Pickup
{
    protected override void OnPickedUp(Player player)
    {
        player.AddNuke(1);
    }
}
