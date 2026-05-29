using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;

/// <summary>
/// WebGL 빌드 자동화.
/// </summary>
public static class Assignment2Build
{
    [MenuItem("Tools/과제2/5. Switch to WebGL Platform")]
    public static void SwitchToWebGL()
    {
        if (EditorUserBuildSettings.activeBuildTarget == BuildTarget.WebGL)
        {
            Debug.Log("[Build] 이미 WebGL 플랫폼");
            return;
        }
        Debug.Log("[Build] WebGL로 플랫폼 전환 중... 몇 분 걸릴 수 있어요");
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.WebGL, BuildTarget.WebGL);
        Debug.Log("[Build] WebGL 전환 완료");
    }

    [MenuItem("Tools/과제2/6. Configure WebGL Settings (Unity Play용)")]
    public static void ConfigureWebGLSettings()
    {
        // Compression: Disabled (Unity Play 업로드용)
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;

        // Memory size
        PlayerSettings.WebGL.memorySize = 256;

        // Product name
        PlayerSettings.productName = "Neon Shooter";

        // Default canvas resolution
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;

        Debug.Log("[Build] WebGL 설정 완료: Compression=Disabled, Product='Neon Shooter', 1280x720");
    }

    [MenuItem("Tools/과제2/7. Build WebGL (Builds/WebGL)")]
    public static void BuildWebGL()
    {
        string buildPath = "Builds/WebGL";
        if (!Directory.Exists("Builds")) Directory.CreateDirectory("Builds");

        BuildPlayerOptions opt = new BuildPlayerOptions();
        opt.scenes = new[] {
            "Assets/Scenes/MainMenuScene.unity",
            "Assets/Scenes/MainScene.unity"
        };
        opt.locationPathName = buildPath;
        opt.target = BuildTarget.WebGL;
        opt.options = BuildOptions.None;

        Debug.Log("[Build] WebGL 빌드 시작... 5~10분 걸려요. 진행 상황은 Console에서 확인");
        BuildReport report = BuildPipeline.BuildPlayer(opt);

        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"[Build] ✅ 빌드 성공! 위치: {Path.GetFullPath(buildPath)} / 크기: {report.summary.totalSize / 1024 / 1024} MB");
        }
        else
        {
            Debug.LogError($"[Build] ❌ 빌드 실패: {report.summary.result}");
        }
    }
}
