using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinCore.Dependency
{
    /// <summary>
    /// find managed and native dependencies of a module. The module can be a managed assembly or a native DLL.
    /// </summary>
    public partial class DependencyFinder
    {
        /// <summary>
        /// API set is start with ext- or api-*.dll. This method checks if the API set is implemented in the current system.
        /// </summary>
        /// <param name="contract">api set contract name</param>
        /// <returns>True if the API set is implemented; otherwise, false.</returns>
        public static bool IsApiSetImplemented(string contract)
        {
            bool isImplemented;
            if (string.IsNullOrWhiteSpace(contract) == false &&
                (contract.StartsWith("ext-") || contract.StartsWith("api-")))
            {
                isImplemented = DependencyFinder.apiSet.Contains(contract);

                if(isImplemented == false)
                {
                    isImplemented = NativeMethods.IsApiSetImplemented(contract);
                    if (isImplemented)
                    {
                        DependencyFinder.apiSet.Add(contract);

                        System.Diagnostics.Debug.WriteLine(contract);
                    }
                }
            }
            else
            {
                isImplemented = false;
            }

            return isImplemented;
        }

        /// <summary>
        /// implemented API set contract names are cached in this set to avoid repeated P/Invoke calls.
        /// </summary>
        private static ConcurrentHashSet<string> apiSet = new ConcurrentHashSet<string>(StringComparer.OrdinalIgnoreCase);

        private static class NativeMethods
        {
            // Add any necessary P/Invoke methods here if needed in the future.
            // Note: Do not include the ".dll" suffix in the string argument passed to this API.
            [DllImport("api-ms-win-core-apiquery-l2-1-0.dll", CharSet = CharSet.Ansi, ExactSpelling = true)]
            [return: MarshalAs(UnmanagedType.Bool)]
            public static extern bool IsApiSetImplemented([MarshalAs(UnmanagedType.LPStr)] string contract);
        }

        private class ConcurrentHashSet<T>
        {
            public ConcurrentHashSet(IEqualityComparer<T> comparer)
            {
                this.map = new System.Collections.Concurrent.ConcurrentDictionary<T, byte>(comparer);
            }

            public bool Add(T item)
            {
                return this.map.TryAdd(item, 0);
            }

            public bool Contains(T item)
            {
                return this.map.ContainsKey(item);
            }

            private System.Collections.Concurrent.ConcurrentDictionary<T, byte> map { get; }
        }
    }

    partial class DependencyFinder
    {
        /// <summary>
        /// Loads a module dependency from the specified file path using the provided settings.
        /// </summary>
        /// <param name="modulePath">The absolute path to the module file.</param>
        /// <param name="settings">The settings to use when loading the module.</param>
        /// <returns>The loaded ModuleDependency instance, or null if loading fails.</returns>
        public ModuleDependency Load(string modulePath, Settings settings, out ModuleDependency[] moduleArray)
        {
            ModuleDependency module = null;
            do
            {
                if(string.IsNullOrWhiteSpace(modulePath))
                {
                    break;
                }

                if(Path.IsPathRooted(modulePath) == false)
                {
                    break;
                }

                if(File.Exists(modulePath) == false)
                {
                    break;
                }

                if(settings == null)
                {
                    break;
                }

                foreach(var apiSetName in settings.ApiSetConstracts ?? Array.Empty<string>())
                {
                    if (string.IsNullOrWhiteSpace(apiSetName)) continue;
                    if (System.IO.Path.GetInvalidFileNameChars().Intersect(apiSetName).Any()) continue;
                    this.predefinedApiSets.Add(apiSetName);
                }

                using (var stream = new FileStream(modulePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    using (var peReader = new System.Reflection.PortableExecutable.PEReader(stream))
                    {
                        module = ModuleDependency.From(peReader);
                    }
                }

                module.Path = modulePath;
                if (module.StrongName != null)
                {
                    this.loadedAssemblies.TryAdd(module.StrongName, module);
                }

                this.loadedModules.TryAdd(System.IO.Path.GetFileName(modulePath), module);

                ProcessorArchitecture processorArchitecture = ProcessorArchitecture.None;
                switch (module.Machine)
                {
                    case System.Reflection.PortableExecutable.Machine.Amd64:
                    case System.Reflection.PortableExecutable.Machine.IA64:
                        processorArchitecture = ProcessorArchitecture.Amd64;
                        break;

                    case System.Reflection.PortableExecutable.Machine.I386:
                        processorArchitecture = ProcessorArchitecture.X86;
                        if (module.IsAnyCPU)
                        {
                            processorArchitecture = ProcessorArchitecture.MSIL;

                            //if(module.CorFlags.HasFlag(System.Reflection.PortableExecutable.CorFlags.Prefers32Bit))
                            //{
                            //    settings.SlaveArchitecture = ProcessorArchitecture.X86;
                            //}
                        }
                        break;

                    default:
                        processorArchitecture = ProcessorArchitecture.X86;
                        break;
                }

                // load the assembly references
                using (var taskList = new TaskList<ModuleDependency>())
                {
                    // Load the assembly references
                    foreach (var reference in module.References)
                    {
                        taskList.Add(Task.Run(() => this.ProbeManaged(module, reference, processorArchitecture, settings, Settings.ProbeManaged)));
                    }

                    // load importr table
                    foreach (var reference in module.ImportNameTable)
                    {
                        taskList.Add(Task.Run(() => this.ProbeNative(module, reference, processorArchitecture, settings, Settings.ProbeNative)));
                    }

                    // load dllImports
                    foreach (var dllImport in module.DllImportModules)
                    {
                        taskList.Add(Task.Run(() => this.ProbeNative(module, dllImport, processorArchitecture, settings, Settings.ProbeNative)));
                    }

                    var results = taskList.WaitAll((index, result) =>
                    {
                        System.Diagnostics.Trace.WriteLine($"Loaded reference:[{index}] {result.Path}");
                    });

                    module.Children = results;
                }
            } while (false);

            moduleArray = this.loadedModules.Values.ToArray();
            return module;
        }

        private ModuleDependency Load<T>(
            T moduleKey, 
            string moduleName, 
            ProcessorArchitecture processorArchitecture, 
            Settings settings,
            ModuleDependency parent,
            Func<Settings, ProcessorArchitecture, ModuleDependency, T, IEnumerable<string>> enumeratePath)
        {
            ModuleDependency module = null;

            bool isNew = false;
            //if (SearchOrder.IsApiSetImplemented(moduleName))
            //{
            //    module = new ApiSetDependency(moduleName);
            //}
            //else 
            if (this.loadedModules.TryGetValue(moduleName, out var moduleDependency))
            {
                module = moduleDependency;
            }
            else
            {
                using (var mutex = new System.Threading.Mutex(false, $@"Local\WinCore.Dependency.{moduleName.Replace("\\", "/")}"))
                {
                    try
                    {
                        _ = mutex.WaitOne();
                        if (this.loadedModules.TryGetValue(moduleName, out moduleDependency))
                        {
                            module = moduleDependency;
                        }
                        else
                        {
                            string path = settings.Probe<T>(processorArchitecture, moduleKey, parent, enumeratePath);

                            if(path != null)
                            {
                                using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                                {
                                    using (var peReader = new System.Reflection.PortableExecutable.PEReader(stream))
                                    {
                                        moduleDependency = ModuleDependency.From(peReader);
                                    }
                                }
                                isNew = true;

                                moduleDependency.Path = path;
                                if (moduleDependency.StrongName != null)
                                {
                                    this.loadedAssemblies.TryAdd(moduleDependency.StrongName, moduleDependency);
                                }
                                this.loadedModules.TryAdd(moduleName, moduleDependency);

                                module = moduleDependency;

                            }
                        }
                    }
                    finally
                    {
                        mutex.ReleaseMutex();
                    }
                }//end using: mutex
            }

            if (isNew)
            {
                using (var taskList = new TaskList<ModuleDependency>())
                {
                    // Load the assembly references
                    foreach (var reference in module.References)
                    {
                        taskList.Add(Task.Run(() => this.ProbeManaged(module, reference, processorArchitecture, settings, Settings.ProbeManaged)));
                    }

                    // load import table
                    foreach (var reference in module.ImportNameTable)
                    {
                        taskList.Add(Task.Run(() => this.ProbeNative(module, reference, processorArchitecture, settings, Settings.ProbeNative)));
                    }

                    // load dllImports
                    foreach (var dllImport in module.DllImportModules)
                    {
                        bool isPredefined = false;
                        foreach (var runtimeDll in new string[] { "clr", "QCall", "perfcounter", "winspool.drv", "hhctrl.ocx", "Microsoft.Internal.Performance.CodeMarkers", })
                        {
                            isPredefined = string.Equals(dllImport, runtimeDll, StringComparison.OrdinalIgnoreCase) || string.Equals(dllImport, $"{runtimeDll}.dll", StringComparison.OrdinalIgnoreCase);
                            if (isPredefined) break;
                        }

                        if(isPredefined)
                        {
                            taskList.Add(Task.Run(() => new ApiSetDependency(dllImport) as ModuleDependency));
                        }
                        else
                        {
                            taskList.Add(Task.Run(() => this.ProbeNative(module, dllImport, processorArchitecture, settings, Settings.ProbeNative)));
                        }
                    }

                    var results = taskList.WaitAll((index, result) =>
                    {
                        System.Diagnostics.Trace.WriteLine($"Loaded reference[{index}]: {result.Path}");
                    });

                    module.Children = results;
                }
            }

            return module;
        }

        private ModuleDependency ProbeManaged(ModuleDependency parent, AssemblyStrongName strongName, ProcessorArchitecture processorArchitecture, Settings settings, Func<Settings, ProcessorArchitecture, ModuleDependency, AssemblyStrongName, IEnumerable<string>> enumeratePath)
        {
            var module = this.Load(strongName, strongName.Name, processorArchitecture, settings, parent, enumeratePath);
            if (module != null && 
                AssemblyStrongName.IgnoreArchitecture.Equals(strongName, module.StrongName) == false)
            {
                if(module.IsNetCoreAssembly() == false && isCompitable(module.StrongName, strongName) == false)
                {
                    module = new NullDependency(strongName.Name, strongName) { BadModule = module, };
                }
            }

            module = module ?? new NullDependency(strongName.Name, strongName);

            module.Owners.Add(parent);
            //parent.IsExpand = (module is NullDependency);

            return module;
            
            bool isCompitable(AssemblyStrongName alternate, AssemblyStrongName target)
            {
                bool compitable = false;

                do
                {
                    if (target.PublicKeyToken != null && string.Equals(alternate.PublicKeyToken, target.PublicKeyToken, StringComparison.OrdinalIgnoreCase) == false)
                    {
                        break;
                    }

                    if(alternate.Version < target.Version)
                    {
                        break;
                    }

                    compitable = true;
                } while (false);
                return compitable;
            }
        }

        private ModuleDependency ProbeNative(ModuleDependency parent, string moduleName, ProcessorArchitecture processorArchitecture, Settings settings, Func<Settings, ProcessorArchitecture, ModuleDependency, string, IEnumerable<string>> enumeratePath)
        {
            ModuleDependency module = null;

            if (this.predefinedApiSets.Contains(moduleName) || DependencyFinder.IsApiSetImplemented(moduleName))
            {
                module = new ApiSetDependency(moduleName);
            }
            else
            {
                module = this.Load(moduleName, moduleName, processorArchitecture, settings, null, enumeratePath);
            }

            module = module ?? new NullDependency(moduleName);

            module.Owners.Add(parent);
            //parent.IsExpand = (module is NullDependency);

            return module;
        }

        private System.Collections.Concurrent.ConcurrentDictionary<string, ModuleDependency> loadedModules =
            new System.Collections.Concurrent.ConcurrentDictionary<string, ModuleDependency>(StringComparer.OrdinalIgnoreCase);
        private System.Collections.Concurrent.ConcurrentDictionary<AssemblyStrongName, ModuleDependency> loadedAssemblies =
            new System.Collections.Concurrent.ConcurrentDictionary<AssemblyStrongName, ModuleDependency>(AssemblyStrongName.IgnoreArchitecture);
        private List<string> predefinedApiSets = new List<string>();
    }
}
