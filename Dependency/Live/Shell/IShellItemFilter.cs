using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace WinCore.Live.Shell
{
    [ComImport, Guid("2659B475-EEB8-48b7-8F07-B378810F48CF"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    public interface IShellItemFilter
    {
        [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
        void IncludeItem([In] IShellItem psi);

        [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
        SHCONTF GetEnumFlagsForItem([In] IShellItem psi);

    }
}
