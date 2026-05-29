using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using UnityEditor.SceneManagement;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

/// <summary>
/// 네온 룩 자동 설정:
///   1. 모든 SpriteRenderer 컬러를 HDR (밝기 * 3~5)
///   2. Bloom 임계값 낮추고 강도 높이기 (threshold 0.3, intensity 3)
///   3. (선택) Player + Enemy에 Light2D 추가
/// </summary>
public static class NeonLookSetup
{
    [MenuItem("Tools/과제2/네온/1. Boost Bloom (강한 글로우)")]
    public static void BoostBloom()
    {
        string profilePath = "Assets/Settings/GlobalVolumeProfile.asset";
        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
        if (profile == null)
        {
            Debug.LogError("[Neon] GlobalVolumeProfile.asset 없음. 먼저 Tools/과제2/4. Setup Post Processing 실행");
            return;
        }

        var bloomType = System.Type.GetType("UnityEngine.Rendering.Universal.Bloom, Unity.RenderPipelines.Universal.Runtime");
        if (bloomType == null) { Debug.LogError("Bloom 타입 못 찾음 (URP 없음?)"); return; }

        VolumeComponent bloom = null;
        if (!profile.TryGet(bloomType, out bloom))
            bloom = profile.Add(bloomType, true);

        SetParamValue(bloom, "intensity", 4.0f);
        SetParamValue(bloom, "threshold", 0.3f);
        SetParamValue(bloom, "scatter", 0.85f);

        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();
        Debug.Log("[Neon] Bloom 강화 완료: intensity=4, threshold=0.3, scatter=0.85");
    }

    [MenuItem("Tools/과제2/네온/2. Make Sprites HDR (네온 컬러)")]
    public static void MakeSpritesHDR()
    {
        // 씬의 모든 SpriteRenderer
        var renderers = Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);
        int count = 0;
        foreach (var sr in renderers)
        {
            Color c = sr.color;
            // HDR로 강도 ~3~5
            float h, s, v;
            Color.RGBToHSV(c, out h, out s, out v);
            // 채도 보장 + value를 HDR로 부스트
            s = Mathf.Max(s, 0.9f);
            Color hdrColor = Color.HSVToRGB(h, s, 1f) * 4f;
            hdrColor.a = c.a;
            sr.color = hdrColor;
            EditorUtility.SetDirty(sr);
            count++;
        }

        // 모든 Prefab의 SpriteRenderer도
        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" });
        int prefabCount = 0;
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = PrefabUtility.LoadPrefabContents(path);
            var srs = prefab.GetComponentsInChildren<SpriteRenderer>(true);
            foreach (var sr in srs)
            {
                Color c = sr.color;
                float h, s, v;
                Color.RGBToHSV(c, out h, out s, out v);
                s = Mathf.Max(s, 0.9f);
                Color hdrColor = Color.HSVToRGB(h, s, 1f) * 4f;
                hdrColor.a = c.a;
                sr.color = hdrColor;
                prefabCount++;
            }
            PrefabUtility.SaveAsPrefabAsset(prefab, path);
            PrefabUtility.UnloadPrefabContents(prefab);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log($"[Neon] HDR 부스트 완료. 씬: {count}개, Prefab: {prefabCount}개 처리");
    }

    [MenuItem("Tools/과제2/네온/3. Add Light2D to Player + Enemies (글로우 라이트)")]
    public static void AddLight2D()
    {
        var light2DType = System.Type.GetType("UnityEngine.Rendering.Universal.Light2D, Unity.RenderPipelines.Universal.Runtime");
        if (light2DType == null)
        {
            Debug.LogWarning("[Neon] Light2D 타입 못 찾음. 그래도 HDR + Bloom 만으로도 빛나 보입니다");
            return;
        }

        // 씬의 Player
        Player player = Object.FindFirstObjectByType<Player>();
        if (player != null && player.GetComponentInChildren(light2DType) == null)
        {
            AddPointLight2D(player.gameObject, light2DType, new Color(0f, 1f, 1f), 2f, 4f);
        }

        // 모든 Enemy Prefab에 Light2D 추가
        string[] enemyPrefabs = { "Enemy", "ShooterEnemy", "MachineGunEnemy", "ExplodingEnemy", "NukePickup", "Gun Pickup", "Bullet" };
        foreach (string name in enemyPrefabs)
        {
            string path = $"Assets/Prefabs/{name}.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;
            GameObject contents = PrefabUtility.LoadPrefabContents(path);
            if (contents.GetComponentInChildren(light2DType) == null)
            {
                Color color = GetColorForObject(name);
                float intensity = name == "Bullet" ? 1.5f : 2f;
                float radius = name == "Bullet" ? 1.5f : 3f;
                AddPointLight2D(contents, light2DType, color, intensity, radius);
                PrefabUtility.SaveAsPrefabAsset(contents, path);
            }
            PrefabUtility.UnloadPrefabContents(contents);
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("[Neon] Light2D 추가 완료 (Player + Enemies + Pickups + Bullets)");
    }

    [MenuItem("Tools/과제2/네온/▶ 한방에 모두 적용")]
    public static void ApplyAll()
    {
        BoostBloom();
        MakeSpritesHDR();
        AddLight2D();
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Debug.Log("[Neon] 🌟 모든 네온 설정 완료!");
    }

    // === Helpers ===

    private static void SetParamValue(VolumeComponent component, string fieldName, float value)
    {
        var field = component.GetType().GetField(fieldName);
        if (field == null) return;
        object param = field.GetValue(component);
        if (param == null) return;
        var valField = param.GetType().GetField("value");
        if (valField != null) valField.SetValue(param, value);
        var overrideProp = param.GetType().GetProperty("overrideState");
        if (overrideProp != null) overrideProp.SetValue(param, true);
    }

    private static void AddPointLight2D(GameObject parent, System.Type light2DType, Color color, float intensity, float radius)
    {
        GameObject lightGo = new GameObject("Light2D");
        lightGo.transform.SetParent(parent.transform, false);
        var light = lightGo.AddComponent(light2DType) as Component;

        // Light2D 속성 설정 via reflection
        var lightTypeEnum = light2DType.GetField("m_LightType",
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (lightTypeEnum != null) lightTypeEnum.SetValue(light, 1); // 1 = Point

        var colorField = light2DType.GetField("m_Color",
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (colorField != null) colorField.SetValue(light, color);

        var intensityField = light2DType.GetField("m_Intensity",
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (intensityField != null) intensityField.SetValue(light, intensity);

        var outerRadiusField = light2DType.GetField("m_PointLightOuterRadius",
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (outerRadiusField != null) outerRadiusField.SetValue(light, radius);

        var innerRadiusField = light2DType.GetField("m_PointLightInnerRadius",
            BindingFlags.NonPublic | BindingFlags.Instance);
        if (innerRadiusField != null) innerRadiusField.SetValue(light, 0f);
    }

    private static Color GetColorForObject(string name)
    {
        switch (name)
        {
            case "Enemy": return new Color(1f, 0.3f, 0.3f);
            case "ShooterEnemy": return new Color(1f, 0.5f, 0f);
            case "MachineGunEnemy": return new Color(1f, 0.2f, 0.8f);
            case "ExplodingEnemy": return new Color(1f, 1f, 0f);
            case "NukePickup": return new Color(1f, 0f, 0f);
            case "Gun Pickup": return new Color(1f, 1f, 0f);
            case "Bullet": return new Color(0.5f, 1f, 1f);
            default: return Color.white;
        }
    }
}
