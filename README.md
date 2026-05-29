# Neon Shooter — Unit 2 Assignment

2D 탑다운 슈터 게임. Unit 2의 두 과제를 모두 포함한 프로젝트입니다.

## 🎮 Controls

| 입력 | 동작 |
|------|------|
| **WASD** | 이동 |
| **Mouse** | 조준 |
| **Left Click** | 발사 (단발 / 연사 모드 시 홀드 가능) |
| **Right Click** | Nuke 발동 (보유 시) |

## 🧨 Power-ups (Assignment 1)

### Nuke Power-up (빨간 큐브)
- 적이 죽을 때 일정 확률로 드랍
- 픽업 시 좌상단 `Nukes` 카운트 +1
- **우클릭** 시 씬의 모든 적 즉시 처치 (`FindObjectsByType<Enemy>` 활용)

### Gun Power-up (노란 큐브)
- 적이 죽을 때 일정 확률로 드랍
- 픽업 시 5초 동안 발사 속도 증가 (간격 0.25 → 0.08초)
- 플레이어 따라다니는 원형 게이지로 남은 시간 표시 (`Image.fillAmount` 활용)

## ✨ Polish (Assignment 2)

### Main Menu
- `MainMenuScene` — 게임 시작 시 보이는 메뉴
- START / INSTRUCTIONS / QUIT 버튼
- Instructions 패널에 게임 설명

### Game Over with High Score
- HP 0 도달 시 Game Over 패널 표시
- 현재 점수 + 하이스코어 표시 (PlayerPrefs로 영구 저장)
- Restart 버튼으로 씬 재시작

### Sound & Visual Effects
- **EffectsManager** — BGM + SFX + VFX 통합 매니저 (싱글톤)
- **Particle System** — 적 사망 시 폭발 파티클
- **Post Processing** — URP Bloom 적용 (네온 룩)

### Difficulty Scaling
- 시간 경과로 적 spawn 간격 점진적 감소
- 최소값(0.4초) 캡 적용

### HP System
- 좌상단 체력 바 (`Image.fillAmount`)
- HP 숫자 표시
- 피격 2초 후 초당 5HP 자동 회복

## 📁 Project Structure

```
Assets/
├── Scenes/
│   ├── MainMenuScene.unity    ← 메인 메뉴
│   └── MainScene.unity        ← 게임 플레이
├── Scripts/
│   ├── Player.cs              ← 이동, 발사, Nuke/Rapid Fire 입력, HP 회복, 사망 처리
│   ├── Enemy.cs               ← 적 베이스 (Die에서 점수/VFX/SFX/픽업 호출)
│   ├── ShooterEnemy.cs        ← 조준 후 사격
│   ├── MachineGunEnemy.cs     ← 연발 사격
│   ├── ExplodingEnemy.cs      ← 자폭
│   ├── Projectile.cs          ← 총알
│   ├── GameManager.cs         ← 적 스폰, 점수, 하이스코어, 난이도 스케일링 (싱글톤)
│   ├── Pickup.cs              ← 픽업 베이스 (추상 클래스)
│   ├── NukePickup.cs          ← Nuke 파워업
│   ├── GunPickup.cs           ← 연사 파워업
│   ├── PickupSpawner.cs       ← 가중치 기반 픽업 드랍 (싱글톤)
│   ├── UIManager.cs           ← HUD, 체력 바, 점수, Game Over (싱글톤)
│   ├── EffectsManager.cs      ← BGM/SFX/VFX 통합 (싱글톤)
│   └── MainMenu.cs            ← 메인 메뉴 컨트롤러
├── Prefabs/
│   ├── Enemy.prefab
│   ├── ShooterEnemy.prefab
│   ├── MachineGunEnemy.prefab
│   ├── ExplodingEnemy.prefab
│   ├── Bullet.prefab
│   ├── NukePickup.prefab
│   ├── Gun Pickup.prefab
│   └── EnemyDeathVFX.prefab   ← 적 사망 파티클
└── Settings/
    └── GlobalVolumeProfile.asset  ← URP Bloom 프로파일
```

## 🎯 사용 OOP 원칙

| 원칙 | 적용 |
|------|------|
| **Inheritance** | `Pickup` → `NukePickup`, `GunPickup` / `Enemy` → `ShooterEnemy`, `MachineGunEnemy`, `ExplodingEnemy` |
| **Abstraction** | `Pickup.OnPickedUp(Player)` 추상 메서드 |
| **Encapsulation** | `[SerializeField] private` + 공개 메서드 인터페이스 |
| **Singleton** | `UIManager`, `PickupSpawner`, `GameManager`, `EffectsManager` |

## ▶️ 실행

Unity 6 (6000.3.7f1 LTS)로 프로젝트 열고 `Assets/Scenes/MainMenuScene` 실행.

## 📦 Build

- **Build Settings**:
  - 0: MainMenuScene
  - 1: MainScene
- WebGL build deployed to Unity Play (URL은 강의 페이지 제출에 포함)

## 📝 Unity Version

`6000.3.7f1` (Unity 6.3 LTS)
