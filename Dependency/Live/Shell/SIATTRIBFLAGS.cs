using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinCore.Live.Shell
{
    public enum SIATTRIBFLAGS:uint
    {
        And = 0x1,
        Or = 0x2,
        AppCompat = 0x3,
        Mask = 0x3,
        AllItems = 0x4000,
    }
}
