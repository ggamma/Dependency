using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinCore.Live.Shell
{
    public enum FILEOPENDIALOGOPTIONS:uint
    {
        OverWritePrompt = 0x2,
        StrictFileTypes = 0x4,
        NoChangeDir = 0x8,
        PickFolders = 0x20,
        ForceFileSystem = 0x40,
        AllNonStorageItems = 0x80,
        NoValidate = 0x100,
        AllowMultiSelect = 0x200,
        PathMustExist = 0x800,
        FileMustExist = 0x1000,
        CreatePrompt = 0x2000,
        ShareAware = 0x4000,
        NoreadOnlyReturn = 0x8000,
        NoTestFileCreate = 0x10000,
        HideMruPlaces = 0x20000,
        HidePinnedPlaces = 0x40000,
        NodeReferenceLinks = 0x100000,
        OKButtonNeedsInteraction = 0x200000,
        DontAddToRecent = 0x2000000,
        ForceShowHidden = 0x10000000,
        DefaultNoMiniMode = 0x20000000,
        ForcepreviewPaneon = 0x40000000,
        SupportStreamableItems = 0x80000000
    }
}
