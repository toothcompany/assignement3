using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEditor;
using UnityEditor.Events;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// HP 숫자 + Game Over UI 자동 생성 + UIManager 슬롯 연결.
/// 메뉴 [Tools/과제1/Setup HP Text + Game Over]
/// </summary>
public static class HUDGameOverSetup
{
    [MenuItem("Tools/과제1/Setup HP Text + Game Over")]
    public static void Setup()
    {
        UIManager uiManager = Object.FindFirstObjectByType<UIManager>();
        if (uiManager == null)
        {
            Debug.LogError("[HUDGameOver] UIManager가 씬에 없습니다.");
            return;
        }

        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("[HUDGameOver] Canvas가 씬에 없습니다.");
            return;
        }

        // 1. HealthBarBG 찾기 (이미 있어야 함)
        Transform healthBG = canvas.transform.Find("HealthBarBG");
        if (healthBG == null)
        {
            Debug.LogError("[HUDGameOver] HealthBarBG가 없음. 먼저 'Cleanup + Resetup HUD' 실행하세요.");
            return;
        }

        // 2. HealthText 추가 (HealthBarBG 자식, 중앙 정렬)
        RemoveAllNamed(healthBG, "HealthText");
        TMP_Text healthText;
        {
            GameObject go = new GameObject("HealthText",
                typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(healthBG, false);
            healthText = go.AddComponent<TextMeshProUGUI>();
            healthText.text = "HP 100 / 100";
            healthText.fontSize = 20;
            healthText.color = Color.white;
            healthText.alignment = TextAlignmentOptions.Center;
            healthText.fontStyle = FontStyles.Bold;

            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        // 3. GameOverPanel 만들기 (Canvas 전체 덮음, 시작 시 비활성화)
        RemoveAllNamed(canvas.transform, "GameOverPanel");
        GameObject gameOverPanel;
        TMP_Text gameOverInfoText;
        Button restartButton;
        {
            gameOverPanel = new GameObject("GameOverPanel",
                typeof(RectTransform), typeof(CanvasRenderer));
            gameOverPanel.transform.SetParent(canvas.transform, false);

            // 반투명 검은 배경
            Image bgImg = gameOverPanel.AddComponent<Image>();
            bgImg.color = new Color(0f, 0f, 0f, 0.75f);

            RectTransform panelRt = (RectTransform)gameOverPanel.transform;
            panelRt.anchorMin = Vector2.zero;
            panelRt.anchorMax = Vector2.one;
            panelRt.pivot = new Vector2(0.5f, 0.5f);
            panelRt.offsetMin = Vector2.zero;
            panelRt.offsetMax = Vector2.zero;

            // 3-1. GAME OVER 큰 텍스트
            {
                GameObject go = new GameObject("GameOverTitle",
                    typeof(RectTransform), typeof(CanvasRenderer));
                go.transform.SetParent(gameOverPanel.transform, false);
                TMP_Text t = go.AddComponent<TextMeshProUGUI>();
                t.text = "GAME OVER";
                t.fontSize = 120;
                t.color = new Color(1f, 0.2f, 0.2f, 1f);
                t.alignment = TextAlignmentOptions.Center;
                t.fontStyle = FontStyles.Bold;

                RectTransform rt = (RectTransform)go.transform;
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0, 150);
                rt.sizeDelta = new Vector2(1000, 200);
            }

            // 3-2. 안내 텍스트
            {
                GameObject go = new GameObject("GameOverInfo",
                    typeof(RectTransform), typeof(CanvasRenderer));
                go.transform.SetParent(gameOverPanel.transform, false);
                gameOverInfoText = go.AddComponent<TextMeshProUGUI>();
                gameOverInfoText.text = "Click Restart to play again";
                gameOverInfoText.fontSize = 36;
                gameOverInfoText.color = Color.white;
                gameOverInfoText.alignment = TextAlignmentOptions.Center;

                RectTransform rt = (RectTransform)go.transform;
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0, 0);
                rt.sizeDelta = new Vector2(1000, 80);
            }

            // 3-3. Restart 버튼
            {
                GameObject btnGo = new GameObject("RestartButton",
                    typeof(RectTransform), typeof(CanvasRenderer));
                btnGo.transform.SetParent(gameOverPanel.transform, false);

                Image btnImg = btnGo.AddComponent<Image>();
                btnImg.color = new Color(0.2f, 0.6f, 0.9f, 1f);

                restartButton = btnGo.AddComponent<Button>();
                restartButton.targetGraphic = btnImg;

                RectTransform rt = (RectTransform)btnGo.transform;
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0, -150);
                rt.sizeDelta = new Vector2(300, 100);

                // 버튼 텍스트
                GameObject txtGo = new GameObject("Text",
                    typeof(RectTransform), typeof(CanvasRenderer));
                txtGo.transform.SetParent(btnGo.transform, false);
                TMP_Text btnText = txtGo.AddComponent<TextMeshProUGUI>();
                btnText.text = "RESTART";
                btnText.fontSize = 42;
                btnText.color = Color.white;
                btnText.alignment = TextAlignmentOptions.Center;
                btnText.fontStyle = FontStyles.Bold;

                RectTransform txtRt = (RectTransform)txtGo.transform;
                txtRt.anchorMin = Vector2.zero;
                txtRt.anchorMax = Vector2.one;
                txtRt.pivot = new Vector2(0.5f, 0.5f);
                txtRt.offsetMin = Vector2.zero;
                txtRt.offsetMax = Vector2.zero;

                // Restart 버튼 클릭 → UIManager.RestartGame()
                UnityEventTools.AddPersistentListener(
                    restartButton.onClick,
                    new UnityAction(uiManager.RestartGame));
            }

            // 시작 시 비활성화
            gameOverPanel.SetActive(false);
        }

        // 4. UIManager 슬롯 연결
        SerializedObject so = new SerializedObject(uiManager);
        AssignField(so, "healthText", healthText);
        AssignField(so, "gameOverPanel", gameOverPanel);
        AssignField(so, "gameOverInfoText", gameOverInfoText);
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(uiManager);

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        Debug.Log("[HUDGameOver] 완료! HealthText + GameOverPanel + RestartButton 연결됨");
    }

    private static void RemoveAllNamed(Transform parent, string name)
    {
        List<GameObject> toRemove = new List<GameObject>();
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform c = parent.GetChild(i);
            if (c.name == name) toRemove.Add(c.gameObject);
        }
        foreach (var go in toRemove) Object.DestroyImmediate(go);
    }

    private static void AssignField(SerializedObject so, string fieldName, Object value)
    {
        SerializedProperty prop = so.FindProperty(fieldName);
        if (prop == null)
        {
            Debug.LogWarning($"[HUDGameOver] '{fieldName}' 필드를 UIManager에서 못 찾았습니다.");
            return;
        }
        prop.objectReferenceValue = value;
    }
}
