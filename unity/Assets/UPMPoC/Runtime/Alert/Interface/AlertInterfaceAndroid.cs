#if UNITY_ANDROID

namespace UPMPoC
{
    using UnityEngine;

    public class AlertInterface
    {
        static AndroidJavaObject wrapper = new AndroidJavaObject("com.upm.poc.unity.AlertWrapper");

        public static void ShowAlert()
        {
            wrapper.CallStatic("showAlert");
        }
    }
}

#endif
