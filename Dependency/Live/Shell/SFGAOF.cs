using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinCore.Live.Shell
{
    public enum SFGAOF : uint
    {
        None = 0,
        CanCopy = 0x00000001,
        CanMove = 0x00000002,
        CanLink = 0x00000004,
        Storage = 0x00000008,     
        CanRename = 0x00000010,     
        CanDelete = 0x00000020,     
        HasPropSheet = 0x00000040,     
        DropTarget = 0x00000100,     
        CapabilityMask = 0x00000177,
        PlaceHolder = 0x00000800,     
        System = 0x00001000,     
        Encrypted = 0x00002000,     
        IsSlow = 0x00004000,     
        Ghosted = 0x00008000,     
        Link = 0x00010000,     
        Share = 0x00020000,     
        ReadOnly = 0x00040000,     
        Hidden = 0x00080000,     
        DisplayAttrMask = 0x000fc000,
        FileSysAncestor = 0x10000000,     
        Folder = 0x20000000,     
        FileSystem = 0x40000000,    
        HasSubFolder = 0x80000000,     
        ContentsMask = 0x80000000,
        Validate = 0x01000000,     
        Removable = 0x02000000,     
        Compressed = 0x04000000,     
        Browsable = 0x08000000,     
        NoneNumerated = 0x00100000,     
        NewContent = 0x00200000,     
        CanMoniker = 0x00400000,     
        HasStorage = 0x00400000,     
        Stream = 0x00400000,     
        StorageAncestor = 0x00800000,     
        StorageCapmask = 0x70c50008,     
        PKeyMask = 0x81044000,     
    }
}
