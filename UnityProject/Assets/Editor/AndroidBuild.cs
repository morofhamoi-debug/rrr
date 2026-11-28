using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class EZIDBuild
{
    public static void BuildAndroid()
    {
        StarterSceneBuilder.EnsureStarterScene();

        if (!File.Exists(StarterSceneBuilder.ScenePath))
            throw new FileNotFoundException("The generated game scene was not created.", StarterSceneBuilder.ScenePath);

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(StarterSceneBuilder.ScenePath, true)
        };

        PlayerSettings.companyName = "EZID";
        PlayerSettings.productName = "EZID RUSSIA";
        PlayerSettings.applicationIdentifier = "com.morof.ezidrussia";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.defaultIsNativeResolution = true;
        PlayerSettings.runInBackground = true;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetManagedStrippingLevel(NamedBuildTarget.Android, ManagedStrippingLevel.Low);
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;

        EditorUserBuildSettings.buildAppBundle = false;

        string outputPath = Path.GetFullPath("build/Android/EZID-RUSSIA.apk");
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = new[] { StarterSceneBuilder.ScenePath },
            locationPathName = outputPath,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.None
        };

        Debug.Log("EZID: starting Android APK build: " + outputPath);
        BuildReport report = BuildPipeline.BuildPlayer(options);

        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Android build failed: " + report.summary.result + ". Check the Unity build log.");

        Debug.Log("EZID: Android APK build completed. Size: " + report.summary.totalSize + " bytes. Path: " + outputPath);
    }
}
