#if UNITY_EDITOR

using UnityEditor;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.IO;

public class PerformBuild
{
    static string[] SCENES = FindEnabledEditorScenes();


    private static string GetArg(string name)
    {
        var args = System.Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == name && args.Length > i + 1)
            {
                return args[i + 1];
            }
        }
        return null;
    }

    [MenuItem("UPMPoC/CI/Build Android")]
    static void BuildAndroid()
    {
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;

        PlayerSettings.applicationIdentifier = "com.upm.poc";

        var version = GetArg("-sdkVersion");
        if (version == null)
        {
            version = "1.0.1";
        }
        PlayerSettings.bundleVersion = version;

        var bundleVersion = GetArg("-bundleVersion");
        if (bundleVersion == null)
        {
            bundleVersion = "1";
        }
        PlayerSettings.Android.bundleVersionCode = Convert.ToInt32(bundleVersion);

        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel22;

        var buildTarget = BuildTarget.Android;
        var buildOptions = BuildOptions.None;

        string fileName = "UPMPoC_" + version + ".apk";
        PlayerSettings.productName = "UPMPoC";
        GenericBuild(SCENES, fileName, buildTarget, buildOptions);
    }

    [MenuItem("UPMPoC/CI/Build iOS")]
    static void BuildiOS()
    {
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.upm.poc");

        var version = GetArg("-sdkVersion");
        if (version == null)
        {
            version = "1.0.1";
        }
        PlayerSettings.bundleVersion = version;

        var bundleVersion = GetArg("-bundleVersion");
        if (bundleVersion == null)
        {
            bundleVersion = "1";
        }
        PlayerSettings.iOS.buildNumber = bundleVersion;

        PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
        PlayerSettings.iOS.targetOSVersionString = "13.0";

        var buildTarget = BuildTarget.iOS;
        var buildOptions = BuildOptions.None;
        string fileName = "UPMPoC_" + version;
        PlayerSettings.productName = "UPMPoC";
        GenericBuild(SCENES, fileName, buildTarget, buildOptions);
    }

    private static string[] FindEnabledEditorScenes()
    {
        List<string> EditorScenes = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
        {
            if (!scene.enabled) continue;
            EditorScenes.Add(scene.path);
        }
        return EditorScenes.ToArray();
    }

    static void GenericBuild(string[] scenes, string target_filename, BuildTarget buildTarget, BuildOptions buildOptions)
    {
        BuildPipeline.BuildPlayer(scenes, target_filename, buildTarget, buildOptions);
    }

    /********************************************** export sdk to unitypackage **********************************************/
    private static List<string> IGNORE_EXTS = new List<string>();
    private static List<string> IGNORE_FILES = new List<string>();
    private static List<string> IGNORE_DIRS = new List<string>();
    private static List<string> EXPORT_FILES = new List<string>();

    private static void SetIgnoresDefault()
    {
        IGNORE_EXTS.Clear();
        IGNORE_EXTS.Add(".DS_Store");
        IGNORE_EXTS.Add(".meta");

        IGNORE_FILES.Clear();

        IGNORE_DIRS.Clear();
        IGNORE_DIRS.Add("Plugins");
    }

    private static void GetReadyForExport()
    {
        EXPORT_FILES.Clear();
        SetIgnoresDefault();
    }

    [MenuItem("UPMPoC/CI/All Export")]
        public static void UPMPoCDeployExportEveryModule()
        {
            UPMPoCDeployExportSample();
            UPMPoCDeployExportAlert();
        }

    [MenuItem("UPMPoC/CI/Export/Full SDK with Sample")]
        public static void UPMPoCDeployExportSample()
        {
            GetReadyForExport();
            GetDirectories("Assets/UPMPoC/SDK");
            GetDirectories("Assets/UPMPoC/Sample");
            GetDirectories("Assets/UPMPoC/Plugins/iOS");
            GetDirectories("Assets/UPMPoC/Plugins/Android");

            RunExport("Sample");
        }

    [MenuItem("UPMPoC/CI/Export/Alert")]
        public static void UPMPoCDeployExportAlert()
        {
            GetReadyForExport();
            GetDirectories("Assets/UPMPoC/SDK/Alert");
            EXPORT_FILES.Add("Assets/UPMPoC/Plugins/iOS/UPMPoCNativeInterface.h");
            EXPORT_FILES.Add("Assets/UPMPoC/Plugins/iOS/UPMPoCNativeInterface.mm");
            EXPORT_FILES.Add("Assets/UPMPoC/Plugins/iOS/UPMPoCNativeCallbackPayload.h");
            EXPORT_FILES.Add("Assets/UPMPoC/Plugins/iOS/UPMPoCNativeCallbackPayload.m");
            EXPORT_FILES.Add("Assets/UPMPoC/Plugins/iOS/UPMPoCNativeNotifyPayload.h");
            EXPORT_FILES.Add("Assets/UPMPoC/Plugins/iOS/UPMPoCNativeNotifyPayload.m");
            EXPORT_FILES.Add("Assets/UPMPoC/Plugins/Android/AlertWrapper.kt");
            RunExport("Alert");
        }

    private static void RunExport(string fileName)
    {
        if (!string.IsNullOrEmpty(fileName))
        {
            string version = "1.0.1";
            string ext = ".unitypackage";
            AssetDatabase.ExportPackage(EXPORT_FILES.ToArray(), fileName + "-" + version + ext);
        }
    }

    public static void GetDirectories(string currentDir)
    {
        string[] directories = Directory.GetDirectories(currentDir);
        foreach (string dir in directories)
        {
            string dirName = Path.GetFileName(dir);
            bool isIgnoreDir = IGNORE_DIRS.Contains(dirName);
            if (isIgnoreDir)
                continue;

            GetDirectories(dir);
        }

        GetFiles(currentDir);
    }

    public static void GetFiles(string currentDir)
    {
        string[] files = Directory.GetFiles(currentDir);
        string name;
        string ext;

        foreach (string file in files)
        {
            name = Path.GetFileName(file);
            ext = Path.GetExtension(file);

            if (IGNORE_EXTS.Contains(ext))
                continue;

            if (IGNORE_FILES.Contains(name))
                continue;

            EXPORT_FILES.Add(file);
        }
    }
    /************************************************************************************************************************/
}

#endif
