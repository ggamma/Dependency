using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinCore.Dependency
{
    partial class EntryForm
    {
        private enum ModuleTypeIndex : int
        {
            Undefined = -1,
            Unknow = 0,
            Constract,
            ManagedAnyCPU,
            ManagedX64,
            ManagedX86,
            NativeAnyCPU,
            NativeAnyX64,
            NativeAnyX86,
            MixedAnyCPU,
            MixedX64,
            MixedX86,
            BadAnyCPU,
            BadX64,
            BadX86,
        }
    }
}
