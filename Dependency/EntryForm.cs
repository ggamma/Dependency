using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management.Instrumentation;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace WinCore.Dependency
{
    public partial class EntryForm : Form
    {
        public EntryForm()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            {
                OptionsFormSettings settingsFromFile = null;
                var configureFolder = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "dependency.net", "dependency.net.settings.xml");
                if(System.IO.File.Exists(configureFolder))
                {
                    using(var stream = System.IO.File.Open(configureFolder, System.IO.FileMode.Open))
                    {
                        settingsFromFile = OptionsFormSettings.Load(stream);
                    }
                }

                this.settings = settingsFromFile ?? new OptionsFormSettings();
            }

            var path = Application.ExecutablePath;// @"C:\Windows\hh.exe"; // Application.ExecutablePath

            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                // Initialize the PE Reader
                using (var peReader = new PEReader(stream)) 
                {
                    ModuleDependency moduleDependency = ModuleDependency.From(peReader);
                    moduleDependency.Path = path;
                    if (moduleDependency.StrongName != null)
                    {
                        System.Diagnostics.Trace.WriteLine(moduleDependency.StrongName.ToString());
                    }

                    // This line seems to be unused, consider removing it if not needed
                    if (peReader.PEHeaders.CoffHeader.Machine == Machine.I386 && peReader.PEHeaders.CorHeader.Flags.HasFlag(CorFlags.Requires32Bit) == false)
                    {
                        System.Diagnostics.Trace.WriteLine("Any CPU");
                    }
                    else
                    {
                        System.Diagnostics.Trace.WriteLine(peReader.PEHeaders.CoffHeader.Machine.ToString());
                    }

                    moduleDependency.References.ToList().ForEach(reference =>
                    {
                        System.Diagnostics.Trace.WriteLine($"reference: {reference}");
                    });

                    moduleDependency.DllImportModules.ToList().ForEach(dllImport =>
                    {
                        System.Diagnostics.Trace.WriteLine($"dllImport: {dllImport}");
                    });

                    moduleDependency.ImportNameTable.ToList().ForEach(import =>
                    {
                        System.Diagnostics.Trace.WriteLine($"import: {import}");
                    });

                    System.Diagnostics.Trace.WriteLine($"Manifest: {moduleDependency.Manifest}");

                    //// Ensure the DLL actually contains CLI/managed metadata
                    //if (peReader.HasMetadata == true)
                    //{
                    //    var metadataReader = peReader.GetMetadataReader();

                    //    var assemblyDefinition = metadataReader.GetAssemblyDefinition();

                    //    metadataReader.GetReferencedStrongNames().ToList().ForEach(sn =>
                    //    {
                    //        System.Diagnostics.Trace.WriteLine(sn.ToString());
                    //        //System.Diagnostics.Trace.WriteLine($"{sn.Name}, Version={sn.Version}, Culture ={sn.Culture}, PublicKeyToken={sn.PublicKeyToken}, Architecture={sn.Architecture}");
                    //    });

                    //    metadataReader.GetDllImports().ToList().ForEach(dllImport =>
                    //    {
                    //        System.Diagnostics.Trace.WriteLine(dllImport);
                    //    });
                    //}

                    //peReader.GetImportNameTable().ToList().ForEach(import =>
                    //{
                    //    System.Diagnostics.Trace.WriteLine(import);
                    //});


                } 

            }
        }

        protected override void OnClosed(EventArgs e)
        {
            base.Hide();
            this.treeViewModule.BeginUpdate();
            try
            {
                this.treeViewModule.Nodes.Clear();
            }
            finally
            {
                this.treeViewModule.EndUpdate();
            }
            base.OnClosed(e);
        }
        private void MakeModuleTree(string filePath)
        {
            var cursor = this.Cursor;
            this.Cursor = Cursors.WaitCursor;
            this.tableLayoutPanel1.Enabled = false;
            this.fileToolStripMenuItem.Enabled = false;


            Task.Run(() =>
            {
                DependencyFinder dependencyFinder = new DependencyFinder();

                var applicationDirectory = Path.GetDirectoryName(filePath);

                this.Invoke(new Action(() =>
                {
                    this.toolStripStatusLabel.Text = $"Loading: {filePath}";
                    this.toolStripProgressBar.Value = 5;
                }));
                Application.DoEvents();

                var settings = this.settings.FromFormSettings(applicationDirectory);
                var mainModule = dependencyFinder.Load(filePath, settings);

                this.Invoke(new Action(() =>
                {
                    this.toolStripStatusLabel.Text = $"Create tree nodes...";
                    this.toolStripProgressBar.Value = 50;
                }));
                Application.DoEvents();

                TreeNode<ModuleDependency> rootNode;
                using (var autoEvent = new AutoResetEvent(true))
                {
                    var psudoNode = new TreeNode<ModuleDependency>(new ApiSetDependency(string.Empty));
                    makeTree(psudoNode, autoEvent, mainModule);
                    rootNode = psudoNode.Nodes.Cast<TreeNode<ModuleDependency>>().First();
                    psudoNode.Nodes.Clear(); 
                }
                rootNode.Expand();  // exapand top level

                this.Invoke(new Action(() =>
                {
                    this.toolStripStatusLabel.Text = $"Displaying tree...";
                    this.toolStripProgressBar.Value = 75;
                }));
                Application.DoEvents();

                this.Invoke(new Action(() =>
                {
                    this.treeViewModule.Nodes.Add(rootNode);

                    this.toolStripStatusLabel.Text = $"Ready";

                    this.fileToolStripMenuItem.Enabled = true;
                    this.tableLayoutPanel1.Enabled = true;
                    this.Cursor = cursor;

                    this.toolStripProgressBar.Value = 0;
                }));
            });


            return;

            TreeNode<ModuleDependency> makeTree(TreeNode<ModuleDependency> parentNode, AutoResetEvent parentLock, ModuleDependency module)
            {
                //System.Diagnostics.Trace.WriteLine($"Create node: {module.Path}");

                string text;
                if (module is ApiSetDependency apiModule)
                {
                    text = apiModule.Name;
                }
                else if (module is NullDependency nullDependency)
                {
                    text = $"<Want> {nullDependency.StrongName?.ToString() ?? nullDependency.Name}";
                }
                else if (module.Path != null)
                {
                    text = System.IO.Path.GetFileName(module.Path);
                }
                else
                {
                    text = string.Empty;
                }

                ModuleTypeIndex index = ModuleTypeIndex.Undefined;
                if (module is NullDependency)
                {
                    index = ModuleTypeIndex.Unknow;
                }
                else if (module is ApiSetDependency)
                {
                    index = ModuleTypeIndex.Constract;
                }
                else
                {
                    if (module.HasManaged)
                    {
                        if (module.HasNative)
                        {
                            if (module.Machine == Machine.Amd64)
                            {
                                index = ModuleTypeIndex.MixedX64;
                            }
                            else
                            {
                                index = ModuleTypeIndex.MixedX86;
                            }
                        }
                        else
                        {
                            if (module.IsAnyCPU)
                            {
                                index = ModuleTypeIndex.ManagedAnyCPU;
                            }
                            else if (module.Machine == Machine.Amd64)
                            {
                                index = ModuleTypeIndex.ManagedX64;
                            }
                            else
                            {
                                index = ModuleTypeIndex.ManagedX86;
                            }
                        }
                    }
                    else
                    {
                        if (Settings.KnownDlls.Contains(System.IO.Path.GetFileName(module.Path), StringComparer.OrdinalIgnoreCase))
                        {
                            index = ModuleTypeIndex.NativeAnyCPU;
                        }
                        else if (module.Machine == Machine.Amd64)
                        {
                            index = ModuleTypeIndex.NativeAnyX64;
                        }
                        else
                        {
                            index = ModuleTypeIndex.NativeAnyX86;
                        }
                    }
                }

                if ((module as NullDependency)?.BadModule is ModuleDependency underlyModule)
                {
                    text = $"<Want> {module.StrongName}";

                    if (underlyModule.IsAnyCPU)
                    {
                        index = ModuleTypeIndex.BadAnyCPU;
                    }
                    else if (underlyModule.Machine == Machine.Amd64)
                    {
                        index = ModuleTypeIndex.BadX64;
                    }
                    else
                    {
                        index = ModuleTypeIndex.BadX86;
                    }

                    module = underlyModule;
                }

                var node = new TreeNode<ModuleDependency>(module)
                {
                    Text = text,
                    ToolTipText = module.Path ?? "not found",
                    ImageIndex = (int)index,
                    SelectedImageIndex = (int)index,
                };
                parentNode.Add(node, parentLock);

                if(new[] { ModuleTypeIndex.Unknow, ModuleTypeIndex.BadAnyCPU, ModuleTypeIndex.BadX64, ModuleTypeIndex.BadX86, }.Contains(index))
                {
                    node.ForeColor = Color.Red;
                }

                if (module.Children?.Length > 0)
                {
                    var virtualModules = new ConcurrentBag<ApiSetDependency>();

                    using(var autoEvent = new AutoResetEvent(true))
                    {
                        Parallel.ForEach(module.Children, child => {
                            do
                            {
                                bool isLoop = false;
                                for(var checkNode = node; checkNode != null; checkNode = checkNode.Parent as TreeNode<ModuleDependency>)
                                {
                                    isLoop = checkNode.Data == child;
                                    if (isLoop) break;
                                }
                                if(isLoop) break;

                                if (child is ApiSetDependency virtualDependency)
                                {
                                    virtualModules.Add(virtualDependency);
                                    break;
                                }

                                makeTree(node, autoEvent, child);
                            } while (false);
                        });
                    }

                    foreach (var childNode in node.Nodes.Cast<TreeNode<ModuleDependency>>())
                    {
                        if (childNode.Data is NullDependency)
                        {
                            node.Expand();
                            break;
                        }
                        else if (childNode.IsExpanded)
                        {
                            node.Expand();
                            break;
                        }
                        else
                        {
                            ;
                        }
                    }

                    if (virtualModules.Count > 3)
                    {
                        node.Nodes.Add(new TreeNode<ModuleDependency[]>(virtualModules.ToArray())
                        {
                            Text = "API features...",
                            ImageIndex = (int)ModuleTypeIndex.Constract,
                            SelectedImageIndex = (int)ModuleTypeIndex.Constract,
                        });
                    }
                    else
                    {
                        foreach(var child in virtualModules)
                        {
                            node.Nodes.Add(new TreeNode<ModuleDependency>(child)
                            {
                                Text = child.Name,
                                ImageIndex = (int)ModuleTypeIndex.Constract,
                                SelectedImageIndex = (int)ModuleTypeIndex.Constract,
                            });
                        }
                    }
                }

                return node;
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ = sender;
            _ = e;
            using(var openFileDialog = new OpenFileDialog())
            {
                openFileDialog.CheckFileExists = true;
                openFileDialog.Filter = "Executable Files (*.exe;*.dll)|*.exe;*.dll|All Files (*.*)|*.*";
                openFileDialog.Title = "Select an Executable or DLL File";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    var selectedFilePath = openFileDialog.FileName;
                    System.Diagnostics.Trace.WriteLine($"Selected file: {selectedFilePath}");
                    // You can add additional logic here to handle the selected file

                    this.MakeModuleTree(selectedFilePath);
                }
            }
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ = sender;
            _ = e;

            this.treeViewModule.Nodes.Clear();
            this.textBoxDetail.Clear();
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ = sender;
            _ = e;
            base.Close();
        }

        private void treeViewModule_AfterSelect(object sender, TreeViewEventArgs e)
        {
            var treeView = sender as TreeView;
            if (treeView?.SelectedNode is TreeNode<ModuleDependency> node)
            {
                if (node.Data is ApiSetDependency apiSetModule)
                {
                    this.textBoxDetail.Text = apiSetModule.Name;
                }
                else if (node.Data is NullDependency nullDependency)
                {
                    this.textBoxDetail.Text = nullDependency.StrongName?.ToString() ?? nullDependency.Name;
                }
                else
                {
                    if (new[] { ModuleTypeIndex.Unknow, ModuleTypeIndex.BadAnyCPU, ModuleTypeIndex.BadX64, ModuleTypeIndex.BadX86, }.Contains((ModuleTypeIndex)node.ImageIndex))
                    {
                        this.textBoxDetail.Text = $"<{node.Data.StrongName}> {node.Data.Path}";
                    }
                    else
                    {
                        this.textBoxDetail.Text = node.Data.Path;
                    }
                }
            }
            else if (treeView?.SelectedNode is TreeNode<ModuleDependency[]> apiSetNode)
            {
                this.textBoxDetail.Text = string.Join(", ", from item in apiSetNode.Data where item is ApiSetDependency select (item as ApiSetDependency).Name);
            }
            else
            {

            }
        }

        private void commonSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.showOptionDialog(0);
        }

        private void nativeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.showOptionDialog(2);
        }

        private void managedSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.showOptionDialog(1);
        }

        private void showOptionDialog(int index)
        {
            using(var dialog = new OptionsForm())
            {
                dialog.FormSettings = this.settings;
                dialog.SelectionIndex = index;
                if(dialog.ShowDialog(this) == DialogResult.OK)
                {
                    this.settings = dialog.FormSettings;
                }
            }
        }

        private OptionsFormSettings settings;
    }
}
