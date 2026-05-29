using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Reflection;

/// <summary>
/// 네온 글로우가 안 보이는 문제 자동 수정.
/// </summary>
public static class NeonGlowFix
{
    [MenuItem("Tools/과제2/네온/▶▶ Fix Glow (PP 활성화)")]
    public static void FixGlow()
    {
        int fixCount = 0;

        // 1. Main Camera PP 활성화
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            var urpCamData = mainCam.GetUniversalAdditionalCameraData();
            if (urpCamData != null)
            {
                urpCamData.renderPostProcessing = true;
                EditorUtility.SetDirty(urpCamData);
                Debug.Log("[Fix] ✅ Main Camera Post Processing 활성화");
                fixCount++;
            }
        }

        // 2. URP Asset HDR
        UniversalRenderPipelineAsset urpAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (urpAsset != null)
        {
            var soRP = new SerializedObject(urpAsset);
            var hdrProp = soRP.FindProperty("m_SupportsHDR");
            if (hdrProp != null && hdrProp.boolValue == false)
            {
                hdrProp.boolValue = true;
                soRP.ApplyModifiedPropertiesWithoutUndo();
                EditorUtility.SetDirty(urpAsset);
                Debug.Log("[Fix] ✅ URP Asset HDR 활성화");
                fixCount++;
            }
            else
            {
                Debug.Log("[Fix] URP Asset HDR 이미 활성화");
            }

            // 3. Renderer Data PostProcessData
            var renderersField = urpAsset.GetType().GetField("m_RendererDataList",
                BindingFlags.NonPublic | BindingFlags.Instance);
            if (renderersField != null)
            {
                var rendererList = renderersField.GetValue(urpAsset) as ScriptableRendererData[];
                if (rendererList != null)
                {
                    foreach (var renderer in rendererList)
                    {
                        if (renderer == null) continue;
                        Debug.Log($"[Fix] Renderer 발견: {renderer.GetType().Name}");
                        var rendererSO = new SerializedObject(renderer);
                        var ppProp = rendererSO.FindProperty("m_PostProcessData");
                        if (ppProp != null && ppProp.objectReferenceValue == null)
                        {
                            string[] guids = AssetDatabase.FindAssets("t:PostProcessData");
                            if (guids.Length > 0)
                            {
                                var path = AssetDatabase.GUIDToAssetPath(guids[0]);
                                var ppData = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
                                ppProp.objectReferenceValue = ppData;
                                rendererSO.ApplyModifiedPropertiesWithoutUndo();
                                EditorUtility.SetDirty(renderer);
                                Debug.Log($"[Fix] ✅ PostProcessData = {ppData.name}");
                                fixCount++;
                            }
                        }
                    }
                }
            }
        }

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log($"[Fix] 완료. 총 {fixCount}개 수정");
    }

    [MenuItem("Tools/과제2/네온/▶▶▶ Strong Bloom (더 강하게)")]
    public static void StrongerBloom()
    {
        string profilePath = "Assets/Settings/GlobalVolumeProfile.asset";
        var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
        if (profile == null) { Debug.LogError("VolumeProfile 없음"); return; }

        var bloomType = System.Type.GetType("UnityEngine.Rendering.Universal.Bloom, Unity.RenderPipelines.Universal.Runtime");
        if (bloomType == null) return;

        VolumeComponent bloom;
        if (!profile.TryGet(bloomType, out bloom))
            bloom = profile.Add(bloomType, true);

        SetParamValue(bloom, "intensity", 8.0f);
        SetParamValue(bloom, "threshold", 0.0f);
        SetParamValue(bloom, "scatter", 0.95f);

        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();
        Debug.Log("[Fix] Bloom intensity=8, threshold=0 — 매우 강함");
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
