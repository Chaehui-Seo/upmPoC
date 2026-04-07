#if UNITY_IOS

namespace UPMPoC
{
    using System.Runtime.InteropServices;

    public class AlertInterface
    {
        [DllImport("__Internal")]
        private static extern void upmpoc_showAlert();

        internal static void ShowAlert()
        {
            upmpoc_showAlert();
        }
    }
}

#endif
