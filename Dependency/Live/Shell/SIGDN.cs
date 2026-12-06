using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinCore.Live.Shell
{
    public enum SIGDN : uint
    {
        NormalDisplay = 0,
        ParentRelativeParsing = 0x80018001,
        DesktopAbsoluteParsing = 0x80028000,
        ParentRelativeEditing = 0x80031001,
        DesktopAbsoluteEditing = 0x8004c000,
        FileSysPATH = 0x80058000,
        Url = 0x80068000,
        ParentRelativeForAddressBar = 0x8007c001,
        ParentRelative = 0x80080001,
        ParentRelativeForUI = 0x80094001
    }
}
