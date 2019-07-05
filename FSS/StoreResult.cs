using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Windows.Services.Store;
using System.Runtime.InteropServices;

namespace FSS
{
    // Used for the shop to connect with the current form-window.. somehow.
    // https://docs.microsoft.com/en-us/windows/uwp/monetize/in-app-purchases-and-trials#desktop
    [ComImport]
    [Guid("3E68D4BD-7135-4D10-8018-9FB6D9F33FA1")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IInitializeWithWindow
    {
        void Initialize(IntPtr hwnd);
    }

    /**
     * Either Product are set or the ErrorMessage, explaining what went wrong.
     */
    public class StoreResult
    {
        public StoreProduct Product = null;
        public string ErrorMessage = "";
    }
}
