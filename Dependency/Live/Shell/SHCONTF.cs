using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinCore.Live.Shell
{
    public enum SHCONTF : uint
    {
        CheckingForChildren = 0x10,
        Folders = 0x20,
        NonFolders = 0x40,
        IncludeHidden = 0x80,
        InitOnFirstNext = 0x100,
        NetPrinterSrch = 0x200,
        Shareable = 0x400,
        Storage = 0x800,
        NavigationEnum = 0x1000,
        FastItems = 0x2000,
        FlatList = 0x4000,
        EnableAsync = 0x8000,
        IncludeSuperHidden = 0x10000
    }
}
