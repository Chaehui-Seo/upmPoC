#if UNITY_ANDROID
using System.IO;
using System.Xml;
using UnityEditor.Android;

namespace UPMPoC.Editor
{
    public class ChangeAndroidProject : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 999;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            string manifestPath = Path.Combine(path, "src", "main", "AndroidManifest.xml");
            if (!File.Exists(manifestPath))
                return;

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(manifestPath);

            XmlNode applicationNode = xmlDoc.SelectSingleNode("//application");
            if (applicationNode == null)
                return;

            XmlElement appElement = applicationNode as XmlElement;
            if (appElement != null)
            {
                string androidNs = "http://schemas.android.com/apk/res/android";
                appElement.SetAttribute("usesCleartextTraffic", androidNs, "true");
                appElement.SetAttribute("hardwareAccelerated", androidNs, "true");
            }

            xmlDoc.Save(manifestPath);
        }
    }
}
#endif
