using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 메인 메뉴 컨트롤러. 각 버튼의 OnClick에 메서드 연결.
/// </summary>
public class MainMenu : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "MainScene";
    [SerializeField] private GameObject instructionsPanel;

    private void Start()
    {
        if (instructionsPanel != null) instructionsPanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void OnStartClicked()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OnInstructionsClicked()
    {
        if (instructionsPanel != null) instructionsPanel.SetActive(true);
    }

    public void OnInstructionsCloseClicked()
    {
        if (instructionsPanel != null) instructionsPanel.SetActive(false);
    }

    public void OnQuitClicked()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
