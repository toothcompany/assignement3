using System.Collections;
using UnityEngine;

/// <summary>
/// 게임 전반 관리: 적 스폰 + 점수/하이스코어 + 난이도 스케일링.
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Spawning")]
    [SerializeField] private Enemy[] enemyPrefabs;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnDelay = 2f;

    [Header("Difficulty Scaling")]
    [Tooltip("매초 spawn delay에서 차감되는 양 (난이도 증가율)")]
    [SerializeField] private float difficultyDecreasePerSecond = 0.02f;
    [Tooltip("spawn delay 최소값 (너무 빠르지 않도록)")]
    [SerializeField] private float minSpawnDelay = 0.4f;

    [Header("Scoring")]
    [Tooltip("적 1마리 처치당 점수")]
    [SerializeField] private int scorePerKill = 10;

    private float currentSpawnDelay;
    private int score;
    private int highScore;
    private const string HIGHSCORE_KEY = "HighScore";

    public int Score => score;
    public int HighScore => highScore;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        currentSpawnDelay = spawnDelay;
        score = 0;
        highScore = PlayerPrefs.GetInt(HIGHSCORE_KEY, 0);

        // UI 초기화
        if (UIManager.Instance != null)
            UIManager.Instance.UpdateScoreAndHighScore(score, highScore);

        StartCoroutine(SpawnEnemyRoutine());
    }

    private void Update()
    {
        // 시간 경과로 spawn delay 감소 (난이도 증가)
        currentSpawnDelay = Mathf.Max(minSpawnDelay,
            currentSpawnDelay - difficultyDecreasePerSecond * Time.deltaTime);
    }

    private IEnumerator SpawnEnemyRoutine()
    {
        while (true)
        {
            int randomIndex = Random.Range(0, enemyPrefabs.Length);
            Instantiate(enemyPrefabs[randomIndex], spawnPoint.position, Quaternion.identity);
            yield return new WaitForSeconds(currentSpawnDelay);
        }
    }

    /// <summary>적이 죽을 때 호출 — 점수 증가.</summary>
    public void OnEnemyKilled()
    {
        score += scorePerKill;
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt(HIGHSCORE_KEY, highScore);
            PlayerPrefs.Save();
        }
        if (UIManager.Instance != null)
            UIManager.Instance.UpdateScoreAndHighScore(score, highScore);
    }
}
