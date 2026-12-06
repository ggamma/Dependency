using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinCore.Live.Shell;

namespace WinCore.Live
{
    public class FileOpenDialogResponsEventArgs : EventArgs
    {
        public FileOpenDialogResponsEventArgs(string path)
        {
            this.Path = path;
        }

        public string Path { get; }

        public OpenFileDialogResponse Response { get; set; } = OpenFileDialogResponse.Default;
    }
}
