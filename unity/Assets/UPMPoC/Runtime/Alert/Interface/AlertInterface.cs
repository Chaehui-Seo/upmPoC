#if !UNITY_IOS && !UNITY_ANDROID

namespace UPMPoC
{
    public class AlertInterface
    {
        internal static void ShowAlert()
        {
#if UNITY_EDITOR
            UnityEditor.EditorUtility.DisplayDialog("", "유니티 플러그인/UPM PoC입니다. (유니티 에디터)", "확인");
#endif
        }
    }
}

#endif
