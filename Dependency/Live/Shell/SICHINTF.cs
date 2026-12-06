using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinCore.Live.Shell
{
    public enum SICHINTF : uint
    {
        Display = 0,
        AllFields = 0x80000000,
        Canonical = 0x10000000,
        TestFileSysPathIfNotEqual = 0x20000000
    }
}
