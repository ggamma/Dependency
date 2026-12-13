using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Pipes;
using System.Linq;
using System.Reflection;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using WinCore.Dependency.Properties;

namespace WinCore.Dependency
{
    public partial class OptionsForm : Form
    {
        public OptionsForm()
        {
            InitializeComponent();

            #region control enability
            this.textBoxApplicationPath.DataBindings.Add(new Binding(
                nameof(Control.Enabled),
                this.checkBoxEnableApplicationPath,
                nameof(CheckBox.Checked),
                false, 
                DataSourceUpdateMode.OnPropertyChanged));

            this.buttonBrowseAppoicationDirectory.DataBindings.Add(new Binding(
                nameof(Control.Enabled),
                this.textBoxApplicationPath,
                nameof(Control.Enabled),
                false, 
                DataSourceUpdateMode.OnPropertyChanged));

            this.dataGridViewProbePaths.DataBindings.Add(new Binding(
                nameof(Control.Enabled),
                this.checkBoxEnableProbePahts,
                nameof(CheckBox.Checked),
                false,
                DataSourceUpdateMode.OnPropertyChanged
                ));

            this.textBoxCurrentPath.DataBindings.Add(new Binding(
                
                nameof(Control.Enabled),
                this.checkBoxEnableCurrentPath,
                nameof(CheckBox.Checked),
                false,
                DataSourceUpdateMode.OnPropertyChanged));

            this.buttonBroweCurrentPath.DataBindings.Add(new Binding(
                nameof(Control.Enabled),
                this.textBoxCurrentPath,
                nameof(Control.Enabled),
                false,
                DataSourceUpdateMode.OnPropertyChanged
                ));

            this.dataGridViewPaths.DataBindings.Add(new Binding(
                nameof(Control.Enabled),
                this.checkBoxEnablePaths,
                nameof(CheckBox.Checked),
                false,
                DataSourceUpdateMode.OnPropertyChanged
                ));
            #endregion

            this.dataGridViewApiSet.DataSource = new BindingList<PathItem>(new List<PathItem>());
            this.dataGridViewApiSet.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.dataGridViewApiSet.CellFormatting += (sender, e) =>
            {
                if (sender is DataGridView dataGridView)
                {
                    if (dataGridView.Rows[e.RowIndex].IsNewRow && string.Equals(dataGridView.Columns[e.ColumnIndex].DataPropertyName, nameof(PathItem.Path)))
                    {
                        e.Value = $"Input API Set file name...";
                    }
                    else
                    {
                    }
                }
                else
                {
                    ;
                }
            };


            this.dataGridViewPaths.DataSource = new BindingList<PathItem>(new List<PathItem>());
            this.dataGridViewPaths.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            var browsePathColumn = new DataGridViewButtonColumn() {
                HeaderText = "Browse",
                DisplayIndex = 1,
                Text = "Browse...",
                UseColumnTextForButtonValue = true,
            };
            this.dataGridViewPaths.Columns.Add(browsePathColumn);
            this.dataGridViewPaths.CellFormatting += dataGridViewCellFormattingEventHandler;
            this.dataGridViewPaths.CellContentClick += dataGridViewCellEventHandler;

            this.dataGridViewProbePaths.DataSource = new BindingList<PathItem>(new List<PathItem>());
            this.dataGridViewProbePaths.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            var browseProbePathColumn = new DataGridViewButtonColumn()
            {
                HeaderText = "Browse",
                DisplayIndex = 1,
                Text = "Browse...",
                UseColumnTextForButtonValue = true,
            };
            this.dataGridViewProbePaths.Columns.Add(browseProbePathColumn);
            this.dataGridViewProbePaths.CellFormatting += dataGridViewCellFormattingEventHandler;
            this.dataGridViewProbePaths.CellContentClick += dataGridViewCellEventHandler;

            this.dataGridViewProbePaths.CellFormatting += (sender, e) =>
            {
                if (sender is DataGridView dataGridView)
                {
                    if (dataGridView.Rows[e.RowIndex].IsNewRow && string.Equals(dataGridView.Columns[e.ColumnIndex].DataPropertyName, nameof(PathItem.Path)))
                    {
                        e.Value = $"Input relative path...";
                    }
                    else
                    {
                    }
                }
                else
                {
                    ;
                }
            };

            this.dataGridViewPaths.CellFormatting += (sender, e) =>
            {
                if (sender is DataGridView dataGridView)
                {
                    if (dataGridView.Rows[e.RowIndex].IsNewRow && string.Equals(dataGridView.Columns[e.ColumnIndex].DataPropertyName, nameof(PathItem.Path)))
                    {
                        e.Value = $"Input absolute path...";
                    }
                    else
                    {
                    }
                }
                else
                {
                    ;
                }
            };

            return;

            void dataGridViewCellFormattingEventHandler(object sender, DataGridViewCellFormattingEventArgs e)
            {
                if (sender is DataGridView dataGridView) 
                {
                    if (dataGridView.Rows[e.RowIndex].IsNewRow && dataGridView.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
                    {
                        e.Value = $"Browse...";
                    }
                    else
                    {
                    }
                }
                else
                {
                    ;
                }
            }

            void dataGridViewCellEventHandler(object sender, DataGridViewCellEventArgs e)
            {
                if (sender is DataGridView dataGridView && dataGridView.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
                {
                    using (var fileOpenDialog = new Live.FileOpenDialog())
                    {
                        fileOpenDialog.Options |= Live.Shell.FILEOPENDIALOGOPTIONS.PickFolders;
                        if (fileOpenDialog.ShowDialog(this.Handle) == DialogResult.OK)
                        {
                            if (dataGridView.Rows[e.RowIndex].DataBoundItem is PathItem pathItem)
                            {
                                pathItem.Path = fileOpenDialog.Folder;
                            }
                            else if(dataGridView.Rows[e.RowIndex].IsNewRow)
                            {
                                dataGridView.BeginEdit(false);

                                // Force the grid to commit the new row and spawn a fresh IsNewRow underneath
                                dataGridView.NotifyCurrentCellDirty(true);
                                dataGridView.Rows[e.RowIndex].Cells[nameof(PathItem.Path)].Value = fileOpenDialog.Folder;
                                dataGridView.CommitEdit(DataGridViewDataErrorContexts.Commit);
                                dataGridView.NotifyCurrentCellDirty(false);

                                dataGridView.EndEdit();
                            }
                        }
                    }
                }
            }
        }

        public int SelectionIndex 
        {
            get => this.tabControlMain.SelectedIndex;
            set => this.tabControlMain.SelectedIndex = value; 
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            var configureFolder = System.IO.Path.Combine( Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "dependency.net");

            if (System.IO.Directory.Exists(configureFolder) == false)
            {
                System.IO.Directory.CreateDirectory(configureFolder);
            }

            var settings = this.FormSettings;
            if(this.hashText != settings.HashText)
            {
                using(var stream = System.IO.File.Open(System.IO.Path.Combine(configureFolder, "dependency.net.settings.xml"), System.IO.FileMode.Create))
                {
                    settings.Save(stream);
                    this.hashText = settings.HashText;
                }
            }

            base.Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            base.Close();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            using(var saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                saveFileDialog.Title = "Save Settings";
                if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
                {
                    using (var stream = System.IO.File.Open(saveFileDialog.FileName, System.IO.FileMode.Create))
                    {
                        var settings = this.FormSettings;
                        settings.Save(stream);
                    }
                }
            }
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            using(var OpenFileDialog = new OpenFileDialog())
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                openFileDialog.Title = "Load Settings";
                if (openFileDialog.ShowDialog(this) == DialogResult.OK)
                {
                    using (var stream = System.IO.File.Open(openFileDialog.FileName, System.IO.FileMode.Open))
                    {
                        var settings = OptionsFormSettings.Load(stream);
                        if(settings != null)
                        {
                            this.FormSettings = settings;
                            this.hashText = settings.HashText;
                        }
                    }
                }
            }
        }

        private void buttonBrowseAppoicationDirectory_Click(object sender, EventArgs e)
        {
            using(var fileOpenDialog = new Live.FileOpenDialog())
            {
                fileOpenDialog.Options |= Live.Shell.FILEOPENDIALOGOPTIONS.PickFolders;
                if (fileOpenDialog.ShowDialog(this.Handle) == DialogResult.OK)
                {
                    this.textBoxApplicationPath.Text = fileOpenDialog.Folder;
                }
            }
        }

        private void buttonBroweCurrentPath_Click(object sender, EventArgs e)
        {
            using(var fileOpenDialog = new Live.FileOpenDialog())
            {
                fileOpenDialog.Options |= Live.Shell.FILEOPENDIALOGOPTIONS.PickFolders;
                if (fileOpenDialog.ShowDialog(this.Handle) == DialogResult.OK)
                {
                    this.textBoxCurrentPath.Text = fileOpenDialog.Folder;
                }
            }
        }

        public OptionsFormSettings FormSettings
        {
            get
            {
                return new OptionsFormSettings()
                {
                    EnableApplicationPath = this.checkBoxEnableApplicationPath.Checked,
                    ApplicationPath = this.textBoxApplicationPath.Text,
                    EnableCurrentPath = this.checkBoxEnableCurrentPath.Checked,
                    CurrentPath = this.textBoxCurrentPath.Text,
                    EnableProbePaths = this.checkBoxEnableProbePahts.Checked,
                    ProbePaths = (from item in (this.dataGridViewProbePaths.DataSource as BindingList<PathItem>) select item.Path).ToArray(),
                    EnablePaths = this.checkBoxEnablePaths.Checked,
                    Paths = (from item in (this.dataGridViewPaths.DataSource as BindingList<PathItem>) select item.Path).ToArray(),
                    Architecture = string.Equals(this.comboBoxSaveProcessArchitecture.SelectedItem as string, "x86", StringComparison.OrdinalIgnoreCase) ? ProcessorArchitecture.X86 : ProcessorArchitecture.Amd64,
                    ApiSetArray = (from item in (this.dataGridViewProbePaths.DataSource as BindingList<PathItem>) select item.Path).ToArray(),
                };                
            }

            set
            {
                if (value != null)
                {
                    this.checkBoxEnableApplicationPath.Checked = value.EnableApplicationPath;
                    this.textBoxApplicationPath.Text = value.ApplicationPath;
                    this.checkBoxEnableCurrentPath.Checked = value.EnableCurrentPath;
                    this.textBoxCurrentPath.Text = value.CurrentPath;
                    this.checkBoxEnableProbePahts.Checked = value.EnableProbePaths;
                    this.dataGridViewProbePaths.DataSource = new BindingList<PathItem>(value.ProbePaths.Select(p => new PathItem() { Path = p }).ToList());
                    this.checkBoxEnablePaths.Checked = value.EnablePaths;
                    this.dataGridViewPaths.DataSource = new BindingList<PathItem>(value.Paths.Select(p => new PathItem() { Path = p }).ToList());
                    this.dataGridViewApiSet.DataSource = new BindingList<PathItem>(value.ApiSetArray.Select(p => new PathItem() { Path = p }).ToList());
                    this.comboBoxSaveProcessArchitecture.SelectedItem = value.Architecture == ProcessorArchitecture.X86 ? "x86" : "x64";

                    this.hashText = value.HashText;
                }
            }
        }

        private string hashText = string.Empty;
    }
}
