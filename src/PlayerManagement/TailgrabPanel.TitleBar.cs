using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace Tailgrab.PlayerManagement
{
    public partial class TailgrabPanel
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            int dark = 1; // DWMWA_USE_IMMERSIVE_DARK_MODE = 20; ignored by older Windows
            _ = DwmSetWindowAttribute(new WindowInteropHelper(this).Handle, 20, ref dark, sizeof(int));
        }
    }
}
