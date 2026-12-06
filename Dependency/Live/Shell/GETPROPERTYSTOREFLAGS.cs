using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinCore.Live.Shell
{
    public enum GETPROPERTYSTOREFLAGS
    {
        Default = 0,
        HandlerPropertiesOnly = 0x1,
        ReadWrite = 0x2,
        Temporary = 0x4,
        FastPropertiesOnly = 0x8,
        OpenSlowItem = 0x10,
        DelayCreation = 0x20,
        BestEffort = 0x40,
        NoOpLock = 0x80,
        PreferQueryProperties = 0x100,
        ExtrinsicProperties = 0x200,
        ExtrinsicPropertiesOnly = 0x400,
        VolatileProperties = 0x800,
        VolatilePropertiesOnly = 0x1000,
        MaskValid = 0x1fff,
    }
}
