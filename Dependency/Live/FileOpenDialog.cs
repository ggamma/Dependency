using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinCore.Live.Shell;

namespace WinCore.Live
{
    public partial class FileOpenDialog
    {
        public FileOpenDialog()
        {
            this.dialog = new ShellFileOpenDialog() as IFileOpenDialog;

            this.eventCookie = this.dialog.Advise(new EventAdvisor(this));
        }

        public DialogResult ShowDialog(IntPtr hWnd)
        {
            return this.dialog.Show(hWnd) == 0 ? DialogResult.OK : DialogResult.Cancel;
        }

        //public void SetFileTypes([In] uint cFileTypes, [In] COMDLG_FILTERSPEC rgFilterSpec)
        //{
        //    throw new NotImplementedException();
        //}

        //public void SetFileTypeIndex([In] uint iFileType)
        //{
        //    throw new NotImplementedException();
        //}

        //public uint GetFileTypeIndex()
        //{
        //    throw new NotImplementedException();
        //}

        public FILEOPENDIALOGOPTIONS Options
        {
            get => this.dialog.GetOptions();
            set => this.dialog.SetOptions(value);
        }

        public bool SetDefaultFolder(string fullPath)
        {
            bool succeed = false;
            if (Helper.CreateShellItem(fullPath) is IShellItem item) 
            {
                this.dialog.SetDefaultFolder(item);
                Marshal.FinalReleaseComObject(item);

                succeed = true;
            }

            return succeed;
        }

        public string Folder
        {
            get
            {
            string path = null;

            if (this.dialog.GetFolder() is IShellItem shellItem)
            {
                path = Helper.GetShellItemPath(shellItem);
                Marshal.FinalReleaseComObject(shellItem);
            }

            return path;
            }
            set
            {
                if (Helper.CreateShellItem(value) is IShellItem item)
                {
                    this.dialog.SetFolder(item);
                    Marshal.FinalReleaseComObject(item);
                }
            }
        }

        public string GetCurrentSelection()
        {
            string path = null;

            if (this.dialog.GetCurrentSelection() is IShellItem shellItem)
            {
                path = Helper.GetShellItemPath(shellItem);
                Marshal.FinalReleaseComObject(shellItem);
            }

            return path;
        }

        public string FileName
        {
            get
            {

                string path = null;

                var handle = this.dialog.GetFileName();
                if (handle != IntPtr.Zero)
                {
                    path = Marshal.PtrToStringUni(handle);
                }

                return path;
            }

            set
            {
                if (value != null)
                {
                    this.dialog.SetFileName(value);
                }
            }
        }

        public void SetTitle(string pszTitle)
        {
            this.dialog.SetTitle(pszTitle); 
        }

        public void SetOkButtonLabel(string pszText)
        {
            this.dialog.SetOkButtonLabel(pszText);
        }

        public void SetFileNameLabel(string pszLabel)
        {
            this.dialog.SetFileNameLabel(pszLabel);
        }

        public string GetResult()
        {
            string path = null;
            if(this.dialog.GetResult() is IShellItem shellItem)
            {
                path = Helper.GetShellItemPath(shellItem);
                Marshal.FinalReleaseComObject(shellItem);
            }

            return path;
        }

        public void AddPlace(string path, FDAP fdap)
        {
            if (Helper.CreateShellItem(path) is IShellItem shellItem) 
            { 
                this.dialog.AddPlace(shellItem, fdap);
            }
        }

        public void SetDefaultExtension(string defaultExtension)
        {
            this.dialog.SetDefaultExtension(defaultExtension);
        }

        public void Close(uint hr)
        {
            this.dialog.Close(hr);
        }

        public void SetClientGuid(Guid guid)
        {
            this.dialog.SetClientGuid(guid);
        }

        public void ClearClientData()
        {
            this.dialog.ClearClientData();
        }

        //public void SetFilter(IShellItemFilter pFilter)
        //{
        //    throw new NotImplementedException();
        //}

        public string[] GetResults()
        {
            var paths = Array.Empty<string>();
            if(this.dialog.GetResults() is IShellItemArray shellItems)
            {
                paths = Helper.GetShellItemPaths(shellItems);
            }

            return paths;
        }

        public string[] GetSelectedItems()
        {
            var paths = Array.Empty<string>();
            if (this.dialog.GetSelectedItems() is IShellItemArray shellItems)
            {
                paths = Helper.GetShellItemPaths(shellItems);
                Marshal.FinalReleaseComObject(shellItems);
            }

            return paths;
        }

        private IFileOpenDialog dialog;

        [ComImport, Guid("DC1C5A9C-E88A-4dde-A5A1-60F82A20AEF7")]
        private class ShellFileOpenDialog
        {
        }

        private static class Helper
        {
            /// <summary>
            /// create shell from path.
            /// </summary>
            /// <param name="path">full path</param>
            /// <returns>
            /// succeed: IShellItem instnace<br/>
            /// failed: null
            /// </returns>
            /// <remarks>return instance must free by [Marshal.FinalReleaseComObject(item);]</remarks>
            public static IShellItem CreateShellItem(string path)
            {
                IShellItem item = null;
                if (string.IsNullOrEmpty(path) == false)
                {
                    if (NativeMethods.SHParseDisplayName(path, null, out IntPtr idl, 0, out _) == NativeMethods.S_OK)
                    {
                        if (NativeMethods.SHCreateShellItem(IntPtr.Zero, IntPtr.Zero, idl, out item) == NativeMethods.S_OK)
                        {
                        }
                        Marshal.FreeCoTaskMem(idl);
                    }
                }

                return item;
            }

            public static string GetShellItemPath(IShellItem item)
            {
                string path = null;
                if (item != null)
                {
                    var handle = item.GetDisplayName(SIGDN.DesktopAbsoluteParsing);
                    path = Marshal.PtrToStringUni(handle);
                }

                return path;
            }

            public static string[] GetShellItemPaths(IShellItemArray items)
            {
                List<string> paths = new List<string>();
                if(items != null)
                {
                    uint count = items.GetCount();
                    paths.Capacity = (int)count;
                    for (uint index = 0; index < count; index++) 
                    {
                        var item = items.GetItemAt(index);
                        var path = GetShellItemPath(item);
                        Marshal.FinalReleaseComObject(item);

                        if(string.IsNullOrEmpty(path) == false)
                        {
                            paths.Add(path);
                        }
                    }
                }

                return paths.ToArray();
            }
        }

        private static class NativeMethods
        {
            [DllImport("shell32.dll")]
            public static extern int SHCreateShellItem(IntPtr pidlParent, IntPtr psfParent, IntPtr pidl, out IShellItem ppsi);


            [DllImport("shell32.dll")]
            public static extern uint SHParseDisplayName(
                [MarshalAs(UnmanagedType.LPWStr)] string pszName,
                IBindCtx pbc,
                out IntPtr ppidl,
                uint sfgaoIn, // SFGAOF 
                out uint psfgaoOut);

            public const uint ERROR_CANCELLED = 0x800704C7;

            public const uint S_OK = 0;

        }
    }
}
