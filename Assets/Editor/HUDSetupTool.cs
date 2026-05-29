using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEngine.EventSystems;
using TMPro;

/// <summary>
/// 과제1 HUD 자동 설정 도구.
///
/// 메뉴 [Tools/과제1/Setup HUD (전체)] 한 번 클릭으로:
///   - Canvas + EventSystem 확인/생성
///   - 좌상단 NukeCountText 생성
///   - 좌상단 HealthBarBG + HealthFill 생성
///   - Player 자식 PlayerFollowCanvas (World Space) + RapidFireFill 생성
///   - UIManager의 모든 슬롯 자동 연결
/// </summary>
public static class HUDSetupTool
{
    [MenuItem("Tools/과제1/Setup HUD (전체)")]
    public static void SetupHUD()
    {
        // 1. UIManager 찾기
        UIManager uiManager = Object.FindFirstObjectByType<UIManager>();
        if (uiManager == null)
        {
            EditorUtility.DisplayDialog("HUD Setup", "씬에 UIManager가 없습니다. 먼저 UIManager 게임오브젝트를 만들어주세요.", "OK");
            return;
        }

        // 2. Canvas + EventSystem 확보
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasGo = new GameObject("Canvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
        }

        EventSystem eventSystem = Object.FindFirstObjectByType<EventSystem>();
        if (eventSystem == null)
        {
            new GameObject("EventSystem",
                typeof(EventSystem), typeof(StandaloneInputModule));
        }

        // 3. NukeCountText (좌상단)
        TMP_Text nukeText = FindOrCreateChild<TMP_Text>(canvas.transform, "NukeCountText", () =>
        {
            GameObject go = new GameObject("NukeCountText", typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(canvas.transform, false);
            TMP_Text t = go.AddComponent<TextMeshProUGUI>();
            t.text = "Nukes: 0";
            t.fontSize = 36;
            t.color = Color.white;
            t.alignment = TextAlignmentOptions.TopLeft;

            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(20, -20);
            rt.sizeDelta = new Vector2(400, 60);
            return t;
        });

        // 4. HealthBarBG (좌상단, 회색 배경)
        Image healthBG = FindOrCreateChild<Image>(canvas.transform, "HealthBarBG", () =>
        {
            GameObject go = new GameObject("HealthBarBG", typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(canvas.transform, false);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.2f, 1f);

            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(20, -90);
            rt.sizeDelta = new Vector2(400, 30);
            return img;
        });

        // 5. HealthFill (HealthBarBG 자식, 초록 Filled)
        Image healthFill = FindOrCreateChild<Image>(healthBG.transform, "HealthFill", () =>
        {
            GameObject go = new GameObject("HealthFill", typeof(RectTransform), typeof(CanvasRenderer));
            go.transform.SetParent(healthBG.transform, false);
            Image img = go.AddComponent<Image>();
            img.color = new Color(0.2f, 1f, 0.3f, 1f);
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillOrigin = (int)Image.OriginHorizontal.Left;
            img.fillAmount = 1f;

            RectTransform rt = (RectTransform)go.transform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            return img;
        });

        // 6. Player 자식 World Space Canvas (연사 게이지용)
        Player player = Object.FindFirstObjectByType<Player>();
        Canvas rapidFireCanvas = null;
        Image rapidFireFill = null;

        if (player != null)
        {
            Transform existingFollowCanvas = player.transform.Find("PlayerFollowCanvas");
            if (existingFollowCanvas == null)
            {
                GameObject canvasGo = new GameObject("PlayerFollowCanvas",
                    typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
                canvasGo.transform.SetParent(player.transform, false);
                canvasGo.transform.localPosition = new Vector3(0, 1.2f, 0);
                canvasGo.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);

                rapidFireCanvas = canvasGo.GetComponent<Canvas>();
                rapidFireCanvas.renderMode = RenderMode.WorldSpace;
                RectTransform crt = (RectTransform)canvasGo.transform;
                crt.sizeDelta = new Vector2(100, 100);
            }
            else
            {
                rapidFireCanvas = existingFollowCanvas.GetComponent<Canvas>();
            }

            // RapidFireFill (Radial 360 노랑)
            rapidFireFill = FindOrCreateChild<Image>(rapidFireCanvas.transform, "RapidFireFill", () =>
            {
                GameObject go = new GameObject("RapidFireFill", typeof(RectTransform), typeof(CanvasRenderer));
                go.transform.SetParent(rapidFireCanvas.transform, false);
                Image img = go.AddComponent<Image>();
                img.color = new Color(1f, 0.9f, 0.2f, 0.85f);
                img.type = Image.Type.Filled;
                img.fillMethod = Image.FillMethod.Radial360;
                img.fillOrigin = (int)Image.Origin360.Top;
                img.fillClockwise = true;
                img.fillAmount = 1f;

                RectTransform rt = (RectTransform)go.transform;
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.sizeDelta = new Vector2(80, 80);
                return img;
            });

            // 시작 시 비활성화
            rapidFireCanvas.gameObject.SetActive(false);
        }

        // 7. UIManager 슬롯 자동 연결 (SerializedObject 사용)
        SerializedObject so = new SerializedObject(uiManager);

        AssignField(so, "healthFillImage", healthFill);
        AssignField(so, "nukeCountText", nukeText);
        if (rapidFireCanvas != null) AssignField(so, "rapidFireRoot", rapidFireCanvas.gameObject);
        if (rapidFireFill != null) AssignField(so, "rapidFireFillImage", rapidFireFill);

        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(uiManager);

        // 8. 씬 저장
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

        EditorUtility.DisplayDialog("HUD Setup 완료",
            "✅ HealthBarBG + HealthFill\n" +
            "✅ NukeCountText\n" +
            (player != null ? "✅ PlayerFollowCanvas + RapidFireFill\n" : "⚠️ Player 없음 — 연사 게이지 생성 안됨\n") +
            "✅ UIManager 슬롯 자동 연결\n\n" +
            "씬 저장하는 거 잊지 마세요 (Cmd+S)!", "확인");

        Debug.Log("[HUDSetupTool] HUD 자동 설정 완료!");
    }

    // === Helpers ===

    private static T FindOrCreateChild<T>(Transform parent, string name, System.Func<T> creator) where T : Component
    {
        Transform existing = parent.Find(name);
        if (existing != null)
        {
            T comp = existing.GetComponent<T>();
            if (comp != null) return comp;
        }
        return creator();
    }

    private static void AssignField(SerializedObject so, string fieldName, Object value)
    {
        SerializedProperty prop = so.FindProperty(fieldName);
        if (prop == null)
        {
            Debug.LogWarning($"[HUDSetupTool] '{fieldName}' 필드를 UIManager에서 못 찾았습니다.");
            return;
        }
        prop.objectReferenceValue = value;
    }
}
