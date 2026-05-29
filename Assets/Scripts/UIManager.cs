using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

/// <summary>
/// 게임 내 HUD 통합 관리.
/// - 체력 바 (Image fillAmount) + 체력 숫자
/// - Nuke 보유 카운트 텍스트
/// - Rapid Fire 남은 시간 게이지 (Image fillAmount)
/// - Game Over 패널 (사망 시 표시 + Restart)
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Health")]
    [Tooltip("체력 바로 쓸 Image (Image Type=Filled 권장)")]
    [SerializeField] private Image healthFillImage;
    [Tooltip("체력 수치 텍스트 (예: HP 100/100)")]
    [SerializeField] private TMP_Text healthText;

    [Header("Nuke")]
    [Tooltip("좌상단 Nuke 보유 개수 텍스트")]
    [SerializeField] private TMP_Text nukeCountText;

    [Header("Rapid Fire")]
    [Tooltip("연사 게이지 부모 (보통 Player 자식의 World Space Canvas)")]
    [SerializeField] private GameObject rapidFireRoot;
    [Tooltip("Image Type=Filled (Radial 또는 Horizontal)")]
    [SerializeField] private Image rapidFireFillImage;

    [Header("Score")]
    [Tooltip("우상단 현재 점수 텍스트")]
    [SerializeField] private TMP_Text scoreText;
    [Tooltip("우상단 하이스코어 텍스트")]
    [SerializeField] private TMP_Text highScoreText;

    [Header("Game Over")]
    [Tooltip("Game Over 화면 패널 (시작 시 비활성화)")]
    [SerializeField] private GameObject gameOverPanel;
    [Tooltip("Game Over 최종 텍스트 (선택)")]
    [SerializeField] private TMP_Text gameOverInfoText;
    [Tooltip("Game Over 시 보여줄 최종 점수")]
    [SerializeField] private TMP_Text finalScoreText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (rapidFireRoot != null) rapidFireRoot.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        // HealthFill 초기화 — 시작 시 가득 차도록
        if (healthFillImage != null) healthFillImage.fillAmount = 1f;

        Time.timeScale = 1f;
    }

    public void UpdateHealth(float current, float max)
    {
        float ratio = (max > 0f) ? Mathf.Clamp01(current / max) : 0f;

        if (healthFillImage != null)
        {
            healthFillImage.fillAmount = ratio;
        }

        if (healthText != null)
            healthText.text = "HP " + Mathf.Max(0f, current).ToString("F0") + " / " + max.ToString("F0");
    }

    public void UpdateNukeCount(int count)
    {
        if (nukeCountText != null) nukeCountText.text = "Nukes: " + count;
    }

    public void UpdateRapidFireUI(bool active, float ratio01)
    {
        if (rapidFireRoot != null && rapidFireRoot.activeSelf != active)
            rapidFireRoot.SetActive(active);
        if (rapidFireFillImage != null)
            rapidFireFillImage.fillAmount = Mathf.Clamp01(ratio01);
    }

    // === Game Over ===

    public void UpdateScoreAndHighScore(int score, int highScore)
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (highScoreText != null) highScoreText.text = "High Score: " + highScore;
    }

    public void ShowGameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (gameOverInfoText != null)
            gameOverInfoText.text = "Click Restart to play again";
        if (finalScoreText != null && GameManager.Instance != null)
            finalScoreText.text = $"Score: {GameManager.Instance.Score}\nHigh Score: {GameManager.Instance.HighScore}";
        if (EffectsManager.Instance != null) EffectsManager.Instance.PlayGameOver();
        Time.timeScale = 0f;
    }

    public void HideGameOver()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    /// <summary>Restart 버튼에서 호출됨. 씬을 다시 로드한다.</summary>
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
