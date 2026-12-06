using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinCore.Dependency
{
    partial class OptionsForm
    {
        private class PathItem : INotifyPropertyChanged
        {
            public event PropertyChangedEventHandler PropertyChanged;
            private string path;
            public string Path
            {
                get => path;
                set
                {
                    if (path != value)
                    {
                        path = value;
                        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Path)));
                    }
                }
            }
        }
    }
}
