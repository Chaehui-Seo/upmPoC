#if UNITY_IOS
using System.IO;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;

namespace UPMPoC.Editor
{
    public class XcodeSettingsPostProcesser
    {
        [PostProcessBuild(999)]
        public static void OnPostProcessBuild(BuildTarget buildTarget, string path)
        {
            if (buildTarget != BuildTarget.iOS)
                return;

            string projectPath = PBXProject.GetPBXProjectPath(path);
            PBXProject project = new PBXProject();
            project.ReadFromFile(projectPath);

            string mainTargetGuid = project.GetUnityMainTargetGuid();
            string frameworkTargetGuid = project.GetUnityFrameworkTargetGuid();

            // Swift settings
            project.SetBuildProperty(frameworkTargetGuid, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "NO");
            project.SetBuildProperty(mainTargetGuid, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "YES");

            // Disable bitcode
            project.SetBuildProperty(mainTargetGuid, "ENABLE_BITCODE", "NO");
            project.SetBuildProperty(frameworkTargetGuid, "ENABLE_BITCODE", "NO");

            // Disable Mac Catalyst
            project.SetBuildProperty(mainTargetGuid, "SUPPORTS_MACCATALYST", "NO");
            project.SetBuildProperty(frameworkTargetGuid, "SUPPORTS_MACCATALYST", "NO");

            project.WriteToFile(projectPath);
        }
    }
}
#endif
