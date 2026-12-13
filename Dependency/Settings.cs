using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Remoting.Messaging;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinCore.Dependency.Properties;

namespace WinCore.Dependency
{
    /// <summary>
    /// setting to probe dlls
    /// </summary>
    public partial class Settings
    {
        /// <summary>
        /// constructor of probe settings
        /// </summary>
        public Settings()
        {
        }

        public string[] ApiSetConstracts { get; set; }

        /// <summary>
        /// application path
        /// </summary>
        public string ApplicationDirectory { get; set; }
        
        /// <summary>
        /// current path
        /// </summary>
        public string CurrentDirectory { get; set; }

        /// <summary>
        /// paths to probe native dlls
        /// </summary>
        public string[] Paths { get; set; } = Array.Empty<string>();

        /// <summary>
        /// paths to probe managed dlls
        /// </summary>
        public string[] ProbePaths { get; set; } = Array.Empty<string>();

        /// <summary>
        /// priority child dlls processor architecture for an AnyCPU host dll
        /// </summary>
        public ProcessorArchitecture SlaveArchitecture { get; set; } = ProcessorArchitecture.X86;
    }

    #region native module search order
    partial class Settings
    {
        /// <summary>
        /// probe for valid path
        /// </summary>
        /// <typeparam name="T">probe keyword type</typeparam>
        /// <param name="architecture">priority processor architecture</param>
        /// <param name="key">probe keyword, file name or strong-name</param>
        /// <param name="enumeratePath">enumerate path</param>
        /// <returns>highest priority existed file path</returns>
        public string Probe<T>(
            ProcessorArchitecture architecture, 
            T key, 
            Func<Settings, ProcessorArchitecture, T, IEnumerable<string>> enumeratePath)
        {
            string priortyPath = null;

            if (enumeratePath != null)
            {
                foreach(var path in enumeratePath(this, architecture, key))
                {
                    if(string.IsNullOrWhiteSpace(path))
                    {
                        continue;
                    }

                    if (System.IO.File.Exists(path) == false)
                    {
                        continue;
                    }

                    priortyPath = path;
                    break;
                }
            }

            return priortyPath;
        }

        /// <summary>
        /// probe for native dll path
        /// </summary>
        /// <param name="settings">probe settings</param>
        /// <param name="architecture">process architecture</param>
        /// <param name="fileName">dll file name</param>
        /// <returns>probe path sorting by probing priority</returns>
        public static IEnumerable<string> ProbeNative(Settings settings, ProcessorArchitecture architecture, string fileName)
        {
            if (settings == null)
            {
                yield break;
            }

            if (string.IsNullOrWhiteSpace(fileName))
            {
                yield break;
            }

            string[] fileNameArray = new string[] { fileName, };
            if (new string[] { ".dll", ".exe" }.Contains(System.IO.Path.GetExtension(fileName), StringComparer.OrdinalIgnoreCase) == false)
            {
                fileNameArray = new string[] { fileName, $"{fileName}.dll", $"{fileName}.exe", };
            }

            // this happend when the file name is a full path, for example, "C:\Windows\System32\kernel32.dll", 
            // in this case, we should not probe the file name in other paths, because the file name is already a full path.(it shoud happend in the managed code dll-import)
            if (PathAid.IsRootLocalPath(fileName))
            {
                foreach (var fullPathFileName in fileNameArray)
                {
                    yield return fullPathFileName;
                }
                yield break;
            }

            ProcessorArchitecture nativeArchitecture = architecture;
            if (architecture == ProcessorArchitecture.MSIL)
            {
                nativeArchitecture = settings.SlaveArchitecture;
            }
            else
            {
                nativeArchitecture = architecture;
            }

            yield return Settings.ProbeKnownDlls(settings, nativeArchitecture, fileName);

            foreach (var name in fileNameArray)
            {
                yield return Settings.ProbeApplicationPath(settings, nativeArchitecture, name);
            }

            foreach (var name in fileNameArray)
            {
                yield return Settings.ProbeSystemPath(settings, nativeArchitecture, name);
            }

            foreach (var name in fileNameArray)
            {
                yield return Settings.ProbeWindowsPath(settings, nativeArchitecture, name);
            }

            if(string.Equals(settings.ApplicationDirectory, settings.CurrentDirectory) == false)
            {
                foreach (var name in fileNameArray)
                {
                    yield return Settings.ProbeCurrentPath(settings, nativeArchitecture, name);
                }
            }

            foreach (var name in fileNameArray)
            {
                yield return Settings.ProbeCurrentPath(settings, nativeArchitecture, fileName);
            }

            foreach (var name in fileNameArray)
            {
                foreach (var item in Settings.ProbeEnviromentPaths(settings, nativeArchitecture, name))
                {
                    yield return item;
                }
            }

            if (ProcessorArchitecture.X86 == nativeArchitecture)
            {
                foreach (var name in fileNameArray)
                {
                    yield return Settings.ProbeSystemPath(settings, ProcessorArchitecture.Amd64, name);
                }
            }
            else
            {
                foreach (var name in fileNameArray)
                {
                    yield return Settings.ProbeSystemPath(settings, ProcessorArchitecture.X86, name);
                }
            }
        }

        /// <summary>
        /// probe for known dll path
        /// </summary>
        /// <param name="settings">probe settings</param>
        /// <param name="architecture">probing processor architecture</param>
        /// <param name="fileName">dll file name</param>
        /// <returns>full path of known dll</returns>
        public static string ProbeKnownDlls(Settings settings, ProcessorArchitecture architecture, string fileName)
        {
            _ = settings;

            string path;

            if (architecture == ProcessorArchitecture.Amd64)
            {
                path = System.IO.Path.Combine(SearchFolder.SystemDirectoryX64, fileName);
            }
            else if (architecture == ProcessorArchitecture.X86)
            {
                path = System.IO.Path.Combine(SearchFolder.SystemDirectoryX86, fileName);
            }
            else
            {
                path = null;
            }

            return path;
        }

        /// <summary>
        /// probe dll appliation path
        /// </summary>
        /// <param name="settings">probe settings</param>
        /// <param name="architecture">probing processor architecture</param>
        /// <param name="fileName">dll file name</param>
        /// <returns>full path of known dll</returns>
        public static string ProbeApplicationPath(Settings settings, ProcessorArchitecture architecture, string fileName)
        {
            _ = architecture;
            return System.IO.Path.Combine(settings.ApplicationDirectory, fileName);
        }

        /// <summary>
        /// probe native dll from sysetem folder
        /// </summary>
        /// <param name="settings">probe settings</param>
        /// <param name="architecture">probing processor architecture</param>
        /// <param name="fileName">dll file name</param>
        /// <returns>full path of known dll</returns>
        public static string ProbeSystemPath(Settings settings, ProcessorArchitecture architecture, string fileName)
        {
            string path;
            if (architecture == ProcessorArchitecture.Amd64)
            {
                path = System.IO.Path.Combine(SearchFolder.SystemDirectoryX64, fileName);
            }
            else if (architecture == ProcessorArchitecture.X86)
            {
                path = System.IO.Path.Combine(SearchFolder.SystemDirectoryX86, fileName);
            }
            else
            {
                path = null;
            }

            return path;
        }

        /// <summary>
        /// probe native dll from windows folder
        /// </summary>
        /// <param name="settings">probe settings</param>
        /// <param name="architecture">probing processor architecture</param>
        /// <param name="fileName">dll file name</param>
        /// <returns>full path of known dll</returns>
        public static string ProbeWindowsPath(Settings settings, ProcessorArchitecture architecture, string fileName)
        {
            _ = architecture;
            _ = settings;
            return System.IO.Path.Combine(SearchFolder.WindowsDirectory, fileName);
        }

        /// <summary>
        /// probe native dll from current path
        /// </summary>
        /// <param name="settings">probe settings</param>
        /// <param name="architecture">probing processor architecture</param>
        /// <param name="fileName">dll file name</param>
        /// <returns>full path of known dll</returns>
        public static string ProbeCurrentPath(Settings settings, ProcessorArchitecture architecture, string fileName)
        {
            _ = architecture;
            string path;
            if (string.IsNullOrWhiteSpace(settings.CurrentDirectory))
            {
                path = System.IO.Path.Combine(settings.CurrentDirectory, fileName);
            }
            else
            {
                path = null;
            }

            return path;
        }

        /// <summary>
        /// probe native dll from enviroment variant paths
        /// </summary>
        /// <param name="settings">probe settings</param>
        /// <param name="architecture">probing processor architecture</param>
        /// <param name="fileName">dll file name</param>
        /// <returns>full path of known dll</returns>
        public static IEnumerable<string> ProbeEnviromentPaths(Settings settings, ProcessorArchitecture architecture, string fileName)
        {
            foreach (var path in settings.Paths)
            {
                yield return System.IO.Path.Combine(path, fileName);
            }
        }
    }

    #endregion

    #region managed module search order
    partial class Settings
    {
        public static IEnumerable<string> ProbeManaged(Settings settings, ProcessorArchitecture architecture, AssemblyStrongName strongName)
        {
            if(settings == null)
            {
                yield break;
            }

            if(strongName == null)
            {
                yield break;
            }

            var fileNameArray = new string[] { $"{strongName.Name}.dll", $"{strongName.Name}.exe", };
            switch (architecture)
            {
                case ProcessorArchitecture.Amd64:
                    // GAC
                    if(string.IsNullOrWhiteSpace(strongName.PublicKeyToken) == false)
                    {
                        foreach(var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(Settings.GACPathx64, strongName.Name, strongName.GacFolderName, fileName);
                        }

                        foreach(var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(Settings.GACPathAnyCPU, strongName.Name, strongName.GacFolderName, fileName);
                        }
                    }

                    // application directory
                    foreach (var fileName in fileNameArray)
                    {
                        yield return System.IO.Path.Combine(settings.ApplicationDirectory, fileName);
                    }

                    foreach (var fileName in fileNameArray)
                    {
                        yield return System.IO.Path.Combine(settings.ApplicationDirectory, strongName.Name, fileName);
                    }

                    // application\culture\assemblyName\assemblyName.dll
                    if (strongName.Culture != null)
                    {
                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(settings.ApplicationDirectory, strongName.Culture, fileName);
                        }

                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(settings.ApplicationDirectory, strongName.Culture, strongName.Name, fileName);
                        }
                    }

                    // private bin path
                    // application\privatePath\culture\assemblyName.dll
                    foreach (var probePath in settings.ProbePaths)
                    {
                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(settings.ApplicationDirectory, probePath, fileName);
                        }

                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(settings.ApplicationDirectory, probePath, strongName.Name, fileName);
                        }

                        if (strongName.Culture != null)
                        {
                            foreach (var fileName in fileNameArray)
                            {
                                yield return System.IO.Path.Combine(settings.ApplicationDirectory, probePath, strongName.Culture, fileName);
                            }

                            foreach (var fileName in fileNameArray)
                            {
                                yield return System.IO.Path.Combine(settings.ApplicationDirectory, probePath, strongName.Culture, strongName.Name, fileName);
                            }
                        }
                    }

                    // detect bad dlls
                    if (string.IsNullOrWhiteSpace(strongName.PublicKeyToken) == false)
                    {
                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(Settings.GACPathx86, strongName.Name, strongName.GacFolderName, fileName);
                        }
                    }

                    break;

                case ProcessorArchitecture.X86:
                    // GAC
                    if (string.IsNullOrWhiteSpace(strongName.PublicKeyToken) == false)
                    {
                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(Settings.GACPathx86, strongName.Name, strongName.GacFolderName, fileName);
                        }
                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(Settings.GACPathAnyCPU, strongName.Name, strongName.GacFolderName, fileName);
                        }
                    }

                    // application directory
                    foreach (var fileName in fileNameArray)
                    {
                        yield return System.IO.Path.Combine(settings.ApplicationDirectory, fileName);
                    }
                    foreach (var fileName in fileNameArray)
                    {
                        yield return System.IO.Path.Combine(settings.ApplicationDirectory, strongName.Name, fileName);
                    }

                    // application\culture\assemblyName\assemblyName.dll
                    if (strongName.Culture != null)
                    {
                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(settings.ApplicationDirectory, strongName.Culture, fileName);
                        }
                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(settings.ApplicationDirectory, strongName.Culture, strongName.Name, fileName);
                        }
                    }

                    // private bin path
                    // application\privatePath\culture\assemblyName.dll
                    foreach (var probePath in settings.ProbePaths)
                    {
                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(settings.ApplicationDirectory, probePath, fileName);
                        }
                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(settings.ApplicationDirectory, probePath, strongName.Name, fileName);
                        }

                        if (strongName.Culture != null)
                        {
                            foreach (var fileName in fileNameArray)
                            {
                                yield return System.IO.Path.Combine(settings.ApplicationDirectory, probePath, strongName.Culture, fileName);
                            }
                            foreach (var fileName in fileNameArray)
                            {
                                yield return System.IO.Path.Combine(settings.ApplicationDirectory, probePath, strongName.Culture, strongName.Name, fileName);
                            }
                        }
                    }

                    // detect bad dlls
                    if (string.IsNullOrWhiteSpace(strongName.PublicKeyToken) == false)
                    {
                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(Settings.GACPathx64, strongName.Name, strongName.GacFolderName, fileName);
                        }
                    }

                    break;

                case ProcessorArchitecture.MSIL:
                    // GAC
                    if (string.IsNullOrWhiteSpace(strongName.PublicKeyToken) == false)
                    {
                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(Settings.GACPathAnyCPU, strongName.Name, strongName.GacFolderName, fileName);
                        }

                        if (settings.SlaveArchitecture == ProcessorArchitecture.X86)
                        {
                            foreach (var fileName in fileNameArray)
                            {
                                yield return System.IO.Path.Combine(Settings.GACPathx86, strongName.Name, strongName.GacFolderName, fileName);
                            }
                        }
                        else if (settings.SlaveArchitecture == ProcessorArchitecture.Amd64)
                        {
                            foreach (var fileName in fileNameArray)
                            {
                                yield return System.IO.Path.Combine(Settings.GACPathx64, strongName.Name, strongName.GacFolderName, fileName);
                            }
                        }
                        else
                        {

                        }
                    }

                    // application directory
                    foreach (var fileName in fileNameArray)
                    {
                        yield return System.IO.Path.Combine(settings.ApplicationDirectory, fileName);
                    }

                    foreach (var fileName in fileNameArray)
                    {
                        yield return System.IO.Path.Combine(settings.ApplicationDirectory, strongName.Name, fileName);
                    }

                    // application\culture\assemblyName\assemblyName.dll
                    if (strongName.Culture != null)
                    {
                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(settings.ApplicationDirectory, strongName.Culture, fileName);
                        }

                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(settings.ApplicationDirectory, strongName.Culture, strongName.Name, fileName);
                        }
                    }

                    // private bin path
                    // application\privatePath\culture\assemblyName.dll
                    foreach (var probePath in settings.ProbePaths)
                    {
                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(settings.ApplicationDirectory, probePath, fileName);
                        }
                        foreach (var fileName in fileNameArray)
                        {
                            yield return System.IO.Path.Combine(settings.ApplicationDirectory, probePath, strongName.Name, fileName);
                        }

                        if (strongName.Culture != null)
                        {
                            foreach (var fileName in fileNameArray)
                            {
                                yield return System.IO.Path.Combine(settings.ApplicationDirectory, probePath, strongName.Culture, fileName);
                            }

                            foreach (var fileName in fileNameArray)
                            {
                                yield return System.IO.Path.Combine(settings.ApplicationDirectory, probePath, strongName.Culture, strongName.Name, fileName);
                            }
                        }
                    }

                    // detect bad dlls
                    if (string.IsNullOrWhiteSpace(strongName.PublicKeyToken) == false)
                    {
                        if (settings.SlaveArchitecture == ProcessorArchitecture.X86)
                        {
                            foreach (var fileName in fileNameArray)
                            {
                                yield return System.IO.Path.Combine(Settings.GACPathx64, strongName.Name, strongName.GacFolderName, fileName);
                            }
                        }
                        else if (settings.SlaveArchitecture == ProcessorArchitecture.Amd64)
                        {
                            foreach (var fileName in fileNameArray)
                            {
                                yield return System.IO.Path.Combine(Settings.GACPathx86, strongName.Name, strongName.GacFolderName, fileName);
                            }
                        }
                        else
                        {

                        }
                    }

                    break;

                default:
                    break;
            }

        }

        private static readonly string GACPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Microsoft.NET", "assembly");
        private static readonly string GACPathx64 = System.IO.Path.Combine(Settings.GACPath, "GAC_64");
        private static readonly string GACPathx86 = System.IO.Path.Combine(Settings.GACPath, "GAC_32");
        private static readonly string GACPathAnyCPU = System.IO.Path.Combine(Settings.GACPath, "GAC_MSIL");

    }
    #endregion


    #region system folder
    partial class Settings
    {
        /// <summary>
        /// known dll name list
        /// </summary>
        public static string[] KnownDlls { get; }
            = SearchFolder.KnownDlls.ToArray();

        private static class SearchFolder
        {
            public static string SystemDirectoryX64
                => Environment.GetFolderPath(Environment.SpecialFolder.System);
            public static string SystemDirectoryX86
                => Environment.GetFolderPath(Environment.SpecialFolder.SystemX86);

            public static string SystemDirectory16Bit
                => Environment.GetFolderPath(Environment.SpecialFolder.SystemX86); // There is no direct method to get the 16-bit system directory, but it is typically the same as the 32-bit system directory on 64-bit systems.

            public static string WindowsDirectory
                => Environment.GetFolderPath(Environment.SpecialFolder.Windows);

            public static HashSet<string> KnownDlls { get; }
                = SearchFolder.GetKnownDlls();

            private static HashSet<string> GetKnownDlls()
            {
                var knownDllDirectory = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                // This method should return the list of known DLLs from the registry.
                using (var localMachine = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64))
                {
                    using (var knownDllsKey = localMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Session Manager\KnownDLLs", false))
                    {
                        if (knownDllsKey != null)
                        {
                            foreach (var knownDlls in knownDllsKey.GetValueNames())
                            {
                                var fileName = knownDllsKey.GetValue(knownDlls)?.ToString();
                                if (string.IsNullOrWhiteSpace(fileName)) continue;
                                knownDllDirectory.Add(fileName);
                            }
                        }
                    }
                }

                return knownDllDirectory;
            }
        }

    }

    #endregion
}
