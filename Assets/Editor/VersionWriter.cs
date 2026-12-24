using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.Callbacks;
using UnityEngine;

public class VersionWrither : IPreprocessBuildWithReport
{
    private const string targetFile = "Scripts/Global/GameVersion.cs";

    public int callbackOrder { get { return 0; } }
    public void OnPreprocessBuild(BuildReport report)
    {
        WriteVersion();
    }

    public static void WriteVersion()
    {
        string finalPath = Path.Combine(Application.dataPath, targetFile);

        string newText = $"public static class GameVersion\r\n" +
            "{\r\n" +
            FormatVar("iOS_BuildNumber", PlayerSettings.iOS.buildNumber) +
            FormatVar("Android_BuildNumber", PlayerSettings.Android.bundleVersionCode.ToString()) +
            "}";

        string currentText = File.ReadAllText(finalPath);

        if (currentText != newText)
        {
            Debug.Log("Updated GameVersion.cs");

            File.WriteAllText(finalPath, newText);
            AssetDatabase.Refresh();
        }
    }

    private static string FormatVar(string varName, string varValue)
    {
        return $"    public const string {varName} = \"{varValue}\";\r\n";
    }
}

//public class VersionWriter : IPreprocessBuildWithReport
//{
//    private const string targetFile = "Scripts/Global/GameVersion.cs";

//    public int callbackOrder => 0;

//    public void OnPreprocessBuild(BuildReport report)
//    {
//        WriteVersion();
//    }

//    [DidReloadScripts]
//    public static void WriteVersion()
//    {
//        string finalPath = Path.Combine(Application.dataPath, targetFile);

//        string newText = $"public static class GameVersion\r\n" +
//            "{\r\n" +
//            FormatVar("iOS_BuildNumber", PlayerSettings.iOS.buildNumber) +
//            FormatVar("Android_BuildNumber", PlayerSettings.Android.bundleVersionCode.ToString()) +
//            "}";

//        string currentText = File.ReadAllText(finalPath);

//        if (currentText != newText)
//        {
//            Debug.Log("Updated GameVersion.cs");

//            File.WriteAllText(finalPath, newText);
//            //AssetDatabase.Refresh();
//        }
//    }

//    private static string FormatVar(string varName, string varValue)
//    {
//        return $"    public const string {varName} = \"{varValue}\";\r\n";
//    }
//}
