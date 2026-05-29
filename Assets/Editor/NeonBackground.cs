using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;

/// <summary>
/// 카메라 배경 어둡게 + Bloom 강화.
/// </summary>
public static class NeonBackground
{
    [MenuItem("Tools/과제2/네온/▶▶▶▶ Dark BG + Strong Bloom")]
    public static void Apply()
    {
        // 1. Main Camera 배경 검정
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.backgroundColor = new Color(0.01f, 0.01f, 0.03f); // 거의 검정 (살짝 푸르스름)
            EditorUtility.SetDirty(mainCam);
            Debug.Log("[Neon] Main Camera 배경 검정으로 설정");
        }

        // 2. Global Light 2D 강도 줄이기 (너무 밝으면 글로우 안 보임)
        var globalLight = GameObject.Find("Global Light 2D");
        if (globalLight != null)
        {
            var light2DType = System.Type.GetType("UnityEngine.Rendering.Universal.Light2D, Unity.RenderPipelines.Universal.Runtime");
            if (light2DType != null)
            {
                var lightComp = globalLight.GetComponent(light2DType);
                if (lightComp != null)
                {
                    var so = new SerializedObject(lightComp);
                    var intensityProp = so.FindProperty("m_Intensity");
                    if (intensityProp != null)
                    {
                        intensityProp.floatValue = 0.3f; // 어둡게
                        so.ApplyModifiedPropertiesWithoutUndo();
                        EditorUtility.SetDirty(lightComp);
                        Debug.Log("[Neon] Global Light 2D intensity 0.3으로 감소");
                    }
                }
            }
        }

        // 3. Bloom 강화
        string profilePath = "Assets/Settings/GlobalVolumeProfile.asset";
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
        if (profile != null)
        {
            var bloomType = System.Type.GetType("UnityEngine.Rendering.Universal.Bloom, Unity.RenderPipelines.Universal.Runtime");
            if (bloomType != null)
            {
                VolumeComponent bloom;
                if (!profile.TryGet(bloomType, out bloom))
                    bloom = profile.Add(bloomType, true);

                SetParamValue(bloom, "intensity", 1.5f);
                SetParamValue(bloom, "threshold", 0.6f);
                SetParamValue(bloom, "scatter", 0.7f);

                EditorUtility.SetDirty(profile);
                AssetDatabase.SaveAssets();
                Debug.Log("[Neon] Bloom intensity=1.5, threshold=0.6 (배경 검정 기준 적절한 강도)");
            }
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Debug.Log("[Neon] 🌟 어두운 배경 + Bloom 적용 완료!");
    }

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
}
