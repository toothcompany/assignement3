using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// 중복 생성된 HUD 정리 + 재설정 도구.
/// 메뉴 [Tools/과제1/Cleanup + Resetup HUD] 한 번 클릭으로:
///   - Canvas 자식의 중복 HealthBarBG / NukeCountText 모두 제거
///   - Player 자식의 중복 PlayerFollowCanvas 제거
///   - 하나씩만 깔끔하게 재생성
///   - UIManager 슬롯 자동 연결
///
/// 다이얼로그는 띄우지 않음 (MCP 호출 시 타임아웃 방지).
/// </summary>
public static class HUDCleanupTool
{
    [MenuItem("Tools/과제1/Cleanup + Resetup HUD")]
    public static void CleanupAndSetup()
    {
        // 1. UIManager
        UIManager uiManager = Object.FindFirstObjectByType<UIManager>();
        if (uiManager == null)
        {
            Debug.LogError("[HUDCleanup] UIManager가 씬에 없습니다.");
            return;
        }

        // 2. Canvas 확보
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGo = new GameObject("Canvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler s = canvasGo.GetComponent<CanvasScaler>();
            s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            s.referenceResolution = new Vector2(1920, 1080);
            s.matchWidthOrHeight = 0.5f;
        }

        // 3. EventSystem
        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            new GameObject("EventSystem",
                typeof(EventSystem), typeof(StandaloneInputModule));
        }

        // 4. Canvas 자식에서 NukeCountText / HealthBarBG 모두 제거 (중복 청소)
        RemoveAllNamed(canvas.transform, "NukeCountText");
        RemoveAllNamed(canvas.transform, "HealthBarBG");
        RemoveAllNamed(canvas.transform, "HealthFill"); // 혹시 잘못된 위치에 있을까봐

        // 5. NukeCountText 새로 만들기
        TMP_Text nukeText;
        {
            GameObject go = new GameObject("NukeCountText",
                typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(canvas.transform, false);
            nukeText = go.AddComponent<TextMeshProUGUI>();
            nukeText.text = "Nukes: 0";
            nukeText.fontSize = 36;
            nukeText.color = Color.white;
            nukeText.alignment = TextAlignmentOptions.TopLeft;

            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(20, -20);
            rt.sizeDelta = new Vector2(400, 60);
        }

        // 6. HealthBarBG 새로 만들기
        Image healthBG;
        {
            GameObject go = new GameObject("HealthBarBG",
                typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(canvas.transform, false);
            healthBG = go.AddComponent<Image>();
            healthBG.color = new Color(0.2f, 0.2f, 0.2f, 1f);

            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(20, -90);
            rt.sizeDelta = new Vector2(400, 30);
        }

        // 7. HealthFill 새로 만들기 (HealthBarBG 자식)
        Image healthFill;
        {
            GameObject go = new GameObject("HealthFill",
                typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(healthBG.transform, false);
            healthFill = go.AddComponent<Image>();
            healthFill.color = new Color(0.2f, 1f, 0.3f, 1f);
            healthFill.type = Image.Type.Filled;
            healthFill.fillMethod = Image.FillMethod.Horizontal;
            healthFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            healthFill.fillAmount = 1f;

            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        // 8. Player 자식 정리 + PlayerFollowCanvas 재생성
        Player player = Object.FindFirstObjectByType<Player>();
        Canvas rapidFireCanvas = null;
        Image rapidFireFill = null;

        if (player != null)
        {
            RemoveAllNamed(player.transform, "PlayerFollowCanvas");

            GameObject canvasGo = new GameObject("PlayerFollowCanvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(player.transform, false);
            canvasGo.transform.localPosition = new Vector3(0, 1.2f, 0);
            canvasGo.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);

            rapidFireCanvas = canvasGo.GetComponent<Canvas>();
            rapidFireCanvas.renderMode = RenderMode.WorldSpace;
            RectTransform crt = (RectTransform)canvasGo.transform;
            crt.sizeDelta = new Vector2(100, 100);

            // RapidFireFill
            GameObject fillGo = new GameObject("RapidFireFill",
                typeof(RectTransform), typeof(CanvasRenderer));
            fillGo.transform.SetParent(rapidFireCanvas.transform, false);
            rapidFireFill = fillGo.AddComponent<Image>();
            rapidFireFill.color = new Color(1f, 0.9f, 0.2f, 0.85f);
            rapidFireFill.type = Image.Type.Filled;
            rapidFireFill.fillMethod = Image.FillMethod.Radial360;
            rapidFireFill.fillOrigin = (int)Image.Origin360.Top;
            rapidFireFill.fillClockwise = true;
            rapidFireFill.fillAmount = 1f;

            RectTransform rt = (RectTransform)fillGo.transform;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(80, 80);

            rapidFireCanvas.gameObject.SetActive(false);
        }

        // 9. UIManager 슬롯 연결
        SerializedObject so = new SerializedObject(uiManager);
        AssignField(so, "healthFillImage", healthFill);
        AssignField(so, "nukeCountText", nukeText);
        if (rapidFireCanvas != null) AssignField(so, "rapidFireRoot", rapidFireCanvas.gameObject);
        if (rapidFireFill != null) AssignField(so, "rapidFireFillImage", rapidFireFill);
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(uiManager);

        // 10. 씬 더티 처리 (저장은 사용자에게 맡김)
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        // 다이얼로그 없이 로그만
        Debug.Log("[HUDCleanup] 완료. Canvas 자식: " + canvas.transform.childCount +
                  ", Player 자식: " + (player != null ? player.transform.childCount : 0));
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
        if (prop == null) return;
        prop.objectReferenceValue = value;
    }
}
