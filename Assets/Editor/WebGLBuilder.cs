using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// One-click browser build for the Pixelwarp Studios Play page.
/// Menu: Pixelwarp > Build WebGL (Play page)
/// Command line:
///   Unity -batchmode -quit -projectPath "path/to/CousinJimmy-personal" -executeMethod WebGLBuilder.BuildFromCommandLine -logFile -
/// Output: Builds/WebGL/CousinJimmy (ignored by git)
/// </summary>
public static class WebGLBuilder
{
    private const string OutputFolder = "Builds/WebGL/CousinJimmy";

    // Portrait canvas, matching the phone layout the game was designed for.
    private const int CanvasWidth = 540;
    private const int CanvasHeight = 960;

    [MenuItem("Pixelwarp/Build WebGL (Play page)")]
    public static void BuildFromMenu()
    {
        Build(false);
    }

    [MenuItem("Pixelwarp/Apply WebGL settings only")]
    public static void ApplyWebGLSettings()
    {
        // URP needs WebGL 2.0, so WebGL 1.0 is left out.
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.WebGL, false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.WebGL, new[] { GraphicsDeviceType.OpenGLES3 });

        PlayerSettings.defaultWebScreenWidth = CanvasWidth;
        PlayerSettings.defaultWebScreenHeight = CanvasHeight;

        PlayerSettings.WebGL.linkerTarget = WebGLLinkerTarget.Wasm;
        PlayerSettings.WebGL.memorySize = 256;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        PlayerSettings.WebGL.dataCaching = true;

        // Gzip with the decompression fallback runs on any static host,
        // even one that does not send Content-Encoding headers.
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;

        AssetDatabase.SaveAssets();
        Debug.Log("[WebGLBuilder] WebGL player settings applied.");
    }

    public static void BuildFromCommandLine()
    {
        Build(true);
    }

    // Used by the GitHub Actions workflow (game-ci/unity-builder), which reads
    // the exit code and the Unity log itself, so this one does not call Exit.
    public static void BuildForCI()
    {
        bool succeeded = Build(false, revealWhenDone: false);
        if (!succeeded)
            throw new System.Exception("WebGL build failed, see the log above.");
    }

    private static bool Build(bool exitWhenDone, bool revealWhenDone = true)
    {
        ApplyWebGLSettings();

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = OutputFolder,
            target = BuildTarget.WebGL,
            targetGroup = BuildTargetGroup.WebGL,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        bool succeeded = report.summary.result == BuildResult.Succeeded;

        if (succeeded)
            Debug.Log($"[WebGLBuilder] Build succeeded: {OutputFolder} ({report.summary.totalSize / (1024 * 1024)} MB)");
        else
            Debug.LogError($"[WebGLBuilder] Build failed: {report.summary.result}, {report.summary.totalErrors} errors. See the Console for details.");

        if (exitWhenDone)
            EditorApplication.Exit(succeeded ? 0 : 1);
        else if (succeeded && revealWhenDone)
            EditorUtility.RevealInFinder(OutputFolder);

        return succeeded;
    }
}
