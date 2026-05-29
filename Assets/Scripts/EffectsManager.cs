using UnityEngine;

/// <summary>
/// 사운드 + 비주얼 이펙트 통합 매니저 (싱글톤).
/// </summary>
public class EffectsManager : MonoBehaviour
{
    public static EffectsManager Instance { get; private set; }

    [Header("BGM")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioClip bgmClip;
    [Range(0f, 1f)] [SerializeField] private float bgmVolume = 0.4f;

    [Header("SFX")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioClip shootSfx;
    [SerializeField] private AudioClip enemyDeathSfx;
    [SerializeField] private AudioClip pickupSfx;
    [SerializeField] private AudioClip playerHitSfx;
    [SerializeField] private AudioClip nukeSfx;
    [SerializeField] private AudioClip gameOverSfx;
    [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.8f;

    [Header("VFX Prefabs")]
    [SerializeField] private GameObject enemyDeathVfxPrefab;
    [SerializeField] private GameObject pickupVfxPrefab;
    [SerializeField] private GameObject nukeVfxPrefab;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        PlayBGM();
    }

    public void PlayBGM()
    {
        if (bgmSource == null || bgmClip == null) return;
        if (bgmSource.isPlaying && bgmSource.clip == bgmClip) return;
        bgmSource.clip = bgmClip;
        bgmSource.volume = bgmVolume;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    // ===== SFX =====
    public void PlayShoot()       => PlayOneShot(shootSfx);
    public void PlayEnemyDeathSFX() => PlayOneShot(enemyDeathSfx);
    public void PlayPickup()      => PlayOneShot(pickupSfx);
    public void PlayPlayerHit()   => PlayOneShot(playerHitSfx);
    public void PlayNuke()        => PlayOneShot(nukeSfx);
    public void PlayGameOver()    => PlayOneShot(gameOverSfx);

    private void PlayOneShot(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
            sfxSource.PlayOneShot(clip, sfxVolume);
    }

    // ===== VFX =====
    public void SpawnEnemyDeathVFX(Vector3 pos)
    {
        if (enemyDeathVfxPrefab != null)
            Instantiate(enemyDeathVfxPrefab, pos, Quaternion.identity);
    }

    public void SpawnPickupVFX(Vector3 pos)
    {
        if (pickupVfxPrefab != null)
            Instantiate(pickupVfxPrefab, pos, Quaternion.identity);
    }

    public void SpawnNukeVFX(Vector3 pos)
    {
        if (nukeVfxPrefab != null)
            Instantiate(nukeVfxPrefab, pos, Quaternion.identity);
    }
}
