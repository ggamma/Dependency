using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;
using WinCore.Live.Shell;

namespace WinCore.Live
{
    partial class FileOpenDialog
    {
        public event EventHandler OkButtonPressed;
        public event EventHandler FolderChanging;
        public event EventHandler FolderChanged;
        public event EventHandler SelectionChanged;
        public event EventHandler<FileOpenDialogResponsEventArgs> ShareViolation;
        public event EventHandler TypeChanged;
        public event EventHandler<FileOpenDialogResponsEventArgs> ConfirmOverwrite;

        protected virtual void OnOkButtonPressed(object sender, EventArgs e)
        {
            this.OkButtonPressed?.Invoke(this, e);
        }

        protected virtual void OnFolderChanging(object sender, EventArgs e)
        {
            this.FolderChanging?.Invoke(this, e);
        }        

        protected virtual void OnFolderChanged(object sender, EventArgs e)
        {
            this.FolderChanged?.Invoke(this, e);
        }  

        protected virtual void OnSelectionChanged(object sender, EventArgs e)
        {
            this.FolderChanged?.Invoke(this, e);
        }  

        protected virtual void OnShareViolation(object sender, FileOpenDialogResponsEventArgs e)
        {
            this.FolderChanged?.Invoke(this, e);
        }  

        protected virtual void OnTypeChanged(object sender, EventArgs e)
        {
            this.TypeChanged?.Invoke(this, e);
        }  

        protected virtual void OnOverwrite(object sender, FileOpenDialogResponsEventArgs e)
        {
            this.ConfirmOverwrite?.Invoke(this, e);
        }  

        private uint eventCookie;

        private class EventAdvisor: IFileDialogEvents
        {
            public EventAdvisor(FileOpenDialog source)
            { 
                this.eventSource = source;
            }

            public uint OnFileOk([In] IFileDialog pfd)
            {
                this.eventSource.OnOkButtonPressed(pfd, EventArgs.Empty);

                return 0;
            }

            public uint OnFolderChanging([In] IFileDialog pfd, [In] IShellItem psiFolder)
            {
                this.eventSource.OnFolderChanging(pfd, EventArgs.Empty);

                return 0;
            }

            public uint OnFolderChange([In] IFileDialog pfd)
            {
                this.eventSource.OnFolderChanged(pfd, EventArgs.Empty);

                return 0;
            }

            public uint OnSelectionChange([In] IFileDialog pfd)
            {
                this.eventSource.OnSelectionChanged(pfd, EventArgs.Empty);

                return 0;
            }

            public uint OnShareViolation([In] IFileDialog pfd, [In] IShellItem psi, [Out] OpenFileDialogResponse response)
            {
                var eventArgs = new FileOpenDialogResponsEventArgs(Helper.GetShellItemPath(psi));
                this.eventSource.OnShareViolation(pfd, eventArgs);
                response = eventArgs.Response;

                return 0;
            }

            public uint OnTypeChange([In] IFileDialog pfd)
            {
                this.eventSource.OnTypeChanged(pfd, EventArgs.Empty);

                return 0;
            }

            public uint OnOverwrite([In] IFileDialog pfd, [In] IShellItem psi, [Out] OpenFileDialogResponse response)
            {
                var eventArgs = new FileOpenDialogResponsEventArgs(Helper.GetShellItemPath(psi));
                this.eventSource.OnOverwrite(pfd, eventArgs);
                response = eventArgs.Response;

                return 0;
            }

            private FileOpenDialog eventSource;
        }
    }
}
