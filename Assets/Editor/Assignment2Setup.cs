using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// 과제2 한방 설정 도구.
/// </summary>
public static class Assignment2Setup
{
    private const string SCENES_FOLDER = "Assets/Scenes";
    private const string MAIN_MENU_SCENE_PATH = "Assets/Scenes/MainMenuScene.unity";
    private const string PREFABS_FOLDER = "Assets/Prefabs";

    // ===========================================
    // 1. MainMenu Scene 만들기
    // ===========================================
    [MenuItem("Tools/과제2/1. Create MainMenu Scene")]
    public static void CreateMainMenuScene()
    {
        if (!Directory.Exists(SCENES_FOLDER)) Directory.CreateDirectory(SCENES_FOLDER);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Camera
        GameObject camGo = new GameObject("Main Camera");
        Camera cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.05f, 0.05f, 0.08f);
        camGo.tag = "MainCamera";
        camGo.AddComponent<AudioListener>();

        // Canvas
        GameObject canvasGo = new GameObject("Canvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        // EventSystem
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        // Title
        TMP_Text titleText = CreateTMP(canvas.transform, "TitleText", "NEON SHOOTER", 140);
        titleText.color = new Color(0.4f, 0.9f, 1f);
        titleText.fontStyle = FontStyles.Bold;
        titleText.alignment = TextAlignmentOptions.Center;
        SetAnchors((RectTransform)titleText.transform, new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 250), new Vector2(1400, 220));

        // MainMenu manager GameObject
        GameObject menuMgrGo = new GameObject("MainMenuManager");
        MainMenu mainMenu = menuMgrGo.AddComponent<MainMenu>();

        // Buttons
        Button startBtn = CreateButton(canvas.transform, "StartButton", "START", new Vector2(0, 30), 50);
        Button instrBtn = CreateButton(canvas.transform, "InstructionsButton", "INSTRUCTIONS", new Vector2(0, -110), 42);
        Button quitBtn = CreateButton(canvas.transform, "QuitButton", "QUIT", new Vector2(0, -250), 50);

        UnityEventTools.AddPersistentListener(startBtn.onClick, new UnityAction(mainMenu.OnStartClicked));
        UnityEventTools.AddPersistentListener(instrBtn.onClick, new UnityAction(mainMenu.OnInstructionsClicked));
        UnityEventTools.AddPersistentListener(quitBtn.onClick, new UnityAction(mainMenu.OnQuitClicked));

        // Instructions Panel
        GameObject instrPanel = new GameObject("InstructionsPanel",
            typeof(RectTransform), typeof(CanvasRenderer));
        instrPanel.transform.SetParent(canvas.transform, false);
        Image instrBg = instrPanel.AddComponent<Image>();
        instrBg.color = new Color(0f, 0f, 0f, 0.85f);
        SetAnchors((RectTransform)instrPanel.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        TMP_Text instrText = CreateTMP(instrPanel.transform, "InstrText",
            "HOW TO PLAY\n\nWASD — Move\nMouse — Aim\nLeft Click — Shoot\nRight Click — Nuke (when picked up)\n\nDefeat enemies to get power-ups!\nRed cube = Nuke\nYellow cube = Rapid Fire", 36);
        instrText.color = Color.white;
        instrText.alignment = TextAlignmentOptions.Center;
        SetAnchors((RectTransform)instrText.transform, new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 50), new Vector2(1200, 700));

        Button closeBtn = CreateButton(instrPanel.transform, "CloseButton", "CLOSE", new Vector2(0, -350), 36);
        UnityEventTools.AddPersistentListener(closeBtn.onClick, new UnityAction(mainMenu.OnInstructionsCloseClicked));

        // Connect instructions panel to MainMenu
        SerializedObject mmSO = new SerializedObject(mainMenu);
        SerializedProperty panelProp = mmSO.FindProperty("instructionsPanel");
        if (panelProp != null) { panelProp.objectReferenceValue = instrPanel; mmSO.ApplyModifiedPropertiesWithoutUndo(); }

        // Hide instructions panel initially
        instrPanel.SetActive(false);

        // Save scene
        EditorSceneManager.SaveScene(scene, MAIN_MENU_SCENE_PATH);

        // Add to Build Settings
        AddSceneToBuildSettings(MAIN_MENU_SCENE_PATH, 0);
        AddSceneToBuildSettings("Assets/Scenes/MainScene.unity", 1);

        Debug.Log("[과제2] MainMenu 씬 생성 완료 + Build Settings 등록");
    }

    // ===========================================
    // 2. EffectsManager + Particle Prefabs 만들고 메인씬에 배치
    // ===========================================
    [MenuItem("Tools/과제2/2. Setup EffectsManager + Particle VFX in MainScene")]
    public static void SetupEffectsInMainScene()
    {
        // MainScene 열기
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/MainScene.unity", OpenSceneMode.Single);

        // 1. EffectsManager 생성
        EffectsManager em = Object.FindFirstObjectByType<EffectsManager>();
        if (em == null)
        {
            GameObject emGo = new GameObject("EffectsManager");
            em = emGo.AddComponent<EffectsManager>();

            GameObject bgmSrcGo = new GameObject("BGMSource", typeof(AudioSource));
            bgmSrcGo.transform.SetParent(emGo.transform);
            AudioSource bgmSrc = bgmSrcGo.GetComponent<AudioSource>();
            bgmSrc.playOnAwake = false; bgmSrc.loop = true;

            GameObject sfxSrcGo = new GameObject("SFXSource", typeof(AudioSource));
            sfxSrcGo.transform.SetParent(emGo.transform);
            AudioSource sfxSrc = sfxSrcGo.GetComponent<AudioSource>();
            sfxSrc.playOnAwake = false;

            SerializedObject so = new SerializedObject(em);
            so.FindProperty("bgmSource").objectReferenceValue = bgmSrc;
            so.FindProperty("sfxSource").objectReferenceValue = sfxSrc;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // 2. 적 사망 파티클 prefab 생성 (Prefabs/EnemyDeathVFX)
        if (!Directory.Exists(PREFABS_FOLDER)) Directory.CreateDirectory(PREFABS_FOLDER);

        GameObject vfxGo = CreateParticleSystemGO("EnemyDeathVFX",
            startColor: new Color(1f, 0.7f, 0.1f),
            burstCount: 25,
            duration: 0.8f,
            startSize: 0.15f,
            startSpeed: 4f);

        string vfxPrefabPath = Path.Combine(PREFABS_FOLDER, "EnemyDeathVFX.prefab");
        GameObject vfxPrefab = PrefabUtility.SaveAsPrefabAsset(vfxGo, vfxPrefabPath);
        Object.DestroyImmediate(vfxGo);

        // 3. EffectsManager에 prefab 연결
        SerializedObject emSO = new SerializedObject(em);
        var deathProp = emSO.FindProperty("enemyDeathVfxPrefab");
        if (deathProp != null) deathProp.objectReferenceValue = vfxPrefab;
        emSO.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(em);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("[과제2] EffectsManager + EnemyDeathVFX 생성 완료");
    }

    // ===========================================
    // 3. Score/HighScore UI + Game Over Final Score
    // ===========================================
    [MenuItem("Tools/과제2/3. Setup Score UI + Game Over Score")]
    public static void SetupScoreUI()
    {
        UIManager uim = Object.FindFirstObjectByType<UIManager>();
        if (uim == null) { Debug.LogError("UIManager 없음"); return; }
        Canvas canvas = Object.FindFirstObjectByType<Canvas>();
        if (canvas == null) { Debug.LogError("Canvas 없음"); return; }

        // 우상단 Score Text
        RemoveAllNamed(canvas.transform, "ScoreText");
        TMP_Text scoreText = CreateTMP(canvas.transform, "ScoreText", "Score: 0", 36);
        scoreText.color = Color.white;
        scoreText.fontStyle = FontStyles.Bold;
        scoreText.alignment = TextAlignmentOptions.TopRight;
        SetAnchors((RectTransform)scoreText.transform, new Vector2(1, 1), new Vector2(1, 1),
            new Vector2(1, 1), new Vector2(-20, -20), new Vector2(400, 60));

        // 우상단 High Score Text
        RemoveAllNamed(canvas.transform, "HighScoreText");
        TMP_Text hsText = CreateTMP(canvas.transform, "HighScoreText", "High Score: 0", 28);
        hsText.color = new Color(1f, 0.9f, 0.3f);
        hsText.fontStyle = FontStyles.Bold;
        hsText.alignment = TextAlignmentOptions.TopRight;
        SetAnchors((RectTransform)hsText.transform, new Vector2(1, 1), new Vector2(1, 1),
            new Vector2(1, 1), new Vector2(-20, -75), new Vector2(400, 50));

        // Game Over 패널 안 최종 점수 텍스트
        Transform goPanel = canvas.transform.Find("GameOverPanel");
        TMP_Text finalScore = null;
        if (goPanel != null)
        {
            RemoveAllNamed(goPanel, "FinalScoreText");
            finalScore = CreateTMP(goPanel, "FinalScoreText", "Score: 0\nHigh Score: 0", 48);
            finalScore.color = Color.white;
            finalScore.alignment = TextAlignmentOptions.Center;
            SetAnchors((RectTransform)finalScore.transform, new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(800, 200));
        }

        // UIManager 슬롯 연결
        SerializedObject so = new SerializedObject(uim);
        SetIfExists(so, "scoreText", scoreText);
        SetIfExists(so, "highScoreText", hsText);
        if (finalScore != null) SetIfExists(so, "finalScoreText", finalScore);
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(uim);

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[과제2] Score UI 추가 완료");
    }

    // ===========================================
    // 4. Post Processing (Bloom) 설정 — URP Volume
    // ===========================================
    [MenuItem("Tools/과제2/4. Setup Post Processing (Bloom)")]
    public static void SetupPostProcessing()
    {
        // Global Volume 생성
        GameObject existingVolume = GameObject.Find("Global Volume");
        if (existingVolume == null)
        {
            existingVolume = new GameObject("Global Volume");
            var volume = existingVolume.AddComponent<UnityEngine.Rendering.Volume>();
            volume.isGlobal = true;
            volume.priority = 0;

            // Profile 생성
            var profile = ScriptableObject.CreateInstance<UnityEngine.Rendering.VolumeProfile>();
            string profilePath = "Assets/Settings/GlobalVolumeProfile.asset";
            if (!Directory.Exists("Assets/Settings")) Directory.CreateDirectory("Assets/Settings");
            AssetDatabase.CreateAsset(profile, profilePath);
            volume.sharedProfile = profile;

            // Bloom 추가 (URP)
            var bloomType = System.Type.GetType("UnityEngine.Rendering.Universal.Bloom, Unity.RenderPipelines.Universal.Runtime");
            if (bloomType != null)
            {
                var bloom = profile.Add(bloomType, true);
                // Intensity / Threshold 설정 via reflection
                var intensityField = bloomType.GetField("intensity");
                if (intensityField != null)
                {
                    var intensityParam = intensityField.GetValue(bloom);
                    var valueProp = intensityParam.GetType().GetField("value");
                    if (valueProp != null) valueProp.SetValue(intensityParam, 1.5f);
                    var overrideProp = intensityParam.GetType().GetProperty("overrideState");
                    if (overrideProp != null) overrideProp.SetValue(intensityParam, true);
                }
                var thresholdField = bloomType.GetField("threshold");
                if (thresholdField != null)
                {
                    var thresholdParam = thresholdField.GetValue(bloom);
                    var valueProp = thresholdParam.GetType().GetField("value");
                    if (valueProp != null) valueProp.SetValue(thresholdParam, 0.9f);
                    var overrideProp = thresholdParam.GetType().GetProperty("overrideState");
                    if (overrideProp != null) overrideProp.SetValue(thresholdParam, true);
                }

                EditorUtility.SetDirty(profile);
            }

            // Main Camera에 Post Processing 활성화
            Camera mainCam = Camera.main;
            if (mainCam != null)
            {
                var urpCamData = mainCam.GetComponent("UniversalAdditionalCameraData");
                if (urpCamData != null)
                {
                    var soCam = new SerializedObject(urpCamData);
                    var ppProp = soCam.FindProperty("renderPostProcessing");
                    if (ppProp != null) { ppProp.boolValue = true; soCam.ApplyModifiedPropertiesWithoutUndo(); }
                }
            }
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[과제2] Post Processing (Bloom) 설정 완료");
    }

    // ===========================================
    // Helpers
    // ===========================================

    private static GameObject CreateParticleSystemGO(string name, Color startColor, int burstCount, float duration, float startSize, float startSpeed)
    {
        GameObject go = new GameObject(name);
        ParticleSystem ps = go.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.duration = duration;
        main.loop = false;
        main.startLifetime = 0.6f;
        main.startSpeed = startSpeed;
        main.startSize = startSize;
        main.startColor = startColor;
        main.stopAction = ParticleSystemStopAction.Destroy;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, burstCount) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.2f;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] { new GradientColorKey(startColor, 0f), new GradientColorKey(Color.red, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
        );
        colorOverLifetime.color = new ParticleSystem.MinMaxGradient(gradient);

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.material = new Material(Shader.Find("Sprites/Default"));

        return go;
    }

    private static TMP_Text CreateTMP(Transform parent, string name, string text, float fontSize)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
        go.transform.SetParent(parent, false);
        TMP_Text t = go.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = fontSize;
        t.color = Color.white;
        return t;
    }

    private static Button CreateButton(Transform parent, string name, string text, Vector2 pos, float fontSize)
    {
        GameObject btnGo = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer));
        btnGo.transform.SetParent(parent, false);
        Image img = btnGo.AddComponent<Image>();
        img.color = new Color(0.2f, 0.4f, 0.8f, 0.9f);
        Button btn = btnGo.AddComponent<Button>();
        btn.targetGraphic = img;
        SetAnchors((RectTransform)btnGo.transform, new Vector2(0.5f, 0.5f),
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(400, 100));

        TMP_Text t = CreateTMP(btnGo.transform, "Text", text, fontSize);
        t.color = Color.white;
        t.fontStyle = FontStyles.Bold;
        t.alignment = TextAlignmentOptions.Center;
        SetAnchors((RectTransform)t.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);

        return btn;
    }

    private static void SetAnchors(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPosition, Vector2 sizeDelta)
    {
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.anchoredPosition = anchoredPosition;
        rt.sizeDelta = sizeDelta;
    }

    private static void RemoveAllNamed(Transform parent, string name)
    {
        var list = new List<GameObject>();
        for (int i = 0; i < parent.childCount; i++)
            if (parent.GetChild(i).name == name) list.Add(parent.GetChild(i).gameObject);
        foreach (var go in list) Object.DestroyImmediate(go);
    }

    private static void SetIfExists(SerializedObject so, string fieldName, Object value)
    {
        var prop = so.FindProperty(fieldName);
        if (prop != null) prop.objectReferenceValue = value;
    }

    private static void AddSceneToBuildSettings(string path, int index)
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        scenes.RemoveAll(s => s.path == path);
        scenes.Insert(Mathf.Min(index, scenes.Count), new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
