using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinCore.Dependency
{
    /// <summary>
    /// module summary
    /// </summary>
    public class ModuleSummary
    {
        /// <summary>
        /// construct a module dependency with the content.
        /// </summary>
        /// <param name="machine">machine architecture</param>
        /// <param name="corFlags">CLR flags</param>
        /// <param name="self">self strong name</param>
        /// <param name="references">referenced assemblies</param>
        /// <param name="dllImportModules">DLL import modules (referenced by managed code)</param>
        /// <param name="importNameTable">import name table (referenced by native code)</param>
        /// <param name="manifest">embedded manifest file in the executable file</param>
        public ModuleSummary(
            in Machine machine, 
            in CorFlags corFlags, 
            in AssemblyStrongName self, 
            in AssemblyStrongName[] references, 
            in string[] dllImportModules, 
            in string[] importNameTable,
            in string manifest,
            in string netRuntime)
        {
            this.Machine = machine;
            this.CorFlags = corFlags;
            this.StrongName = self;
            this.References = references ?? Array.Empty<AssemblyStrongName>();
            this.DllImportModules = dllImportModules ?? Array.Empty<string>();
            this.ImportNameTable = importNameTable ?? Array.Empty<string>();
            this.Manifest = manifest ?? string.Empty;
            this.NetRunTime = netRuntime;
        }

        /// <summary>
        /// machine architecture of the module (e.g., x86, x64, ARM).
        /// </summary>
        public Machine Machine { get; }

        /// <summary>
        /// Gets the CorFlags associated with the current assembly.
        /// </summary>
        public CorFlags CorFlags { get; }

        /// <summary>
        /// strong name of the module, if it is a managed assembly; otherwise, null for native modules.
        /// </summary>
        public AssemblyStrongName StrongName { get; }

        /// <summary>
        /// referenced assemblies by the module, if it is a managed assembly; otherwise, an empty array for native modules.
        /// </summary>
        public AssemblyStrongName[] References { get; }

        /// <summary>
        /// Gets the names of the DLL modules that are imported.
        /// </summary>
        public string[] DllImportModules { get; }   

        /// <summary>
        /// Gets an array containing the names of imported items.
        /// </summary>
        public string[] ImportNameTable { get; }

        /// <summary>
        /// Gets the embedded manifest file in the executable file.
        /// </summary>
        public string Manifest { get;}

        /// <summary>
        /// only independened code
        /// </summary>
        public bool IsAnyCPU
            => (this.Machine == Machine.I386) &&
                ((this.CorFlags & (CorFlags.ILOnly | CorFlags.Requires32Bit)) == CorFlags.ILOnly);

        /// <summary>
        /// contains managed code or not
        /// </summary>
        public bool HasManaged
            => this.StrongName != null;

        /// <summary>
        /// contains native code
        /// </summary>
        public bool HasNative
            => this.CorFlags.HasFlag(CorFlags.ILOnly) == false;

        /// <summary>
        /// true: is a .exe<br/>
        /// false: is a .dll
        /// </summary>
        public bool IsExe { get; internal set; }

        /// <summary>
        /// .net / .net framework
        /// </summary>
        public string NetRunTime { get; internal set; }
    }

    /// <summary>
    /// Represents a module's dependencies, including its strong name, referenced assemblies, imported modules, and
    /// manifest information.
    /// </summary>
    /// <remarks>Provides details about the machine architecture, CLR flags, and whether the module contains
    /// managed or native code. Also indicates if the module is an executable or targets AnyCPU.</remarks>
    public class ModuleDependency : ModuleSummary
    {
        public ModuleDependency(
            in Machine machine,
            in CorFlags corFlags,
            in AssemblyStrongName self,
            in AssemblyStrongName[] references,
            in string[] dllImportModules,
            in string[] importNameTable,
            in string manifest,
            in string netRuntime
            ) 
            : base(machine, corFlags, self, references, dllImportModules, importNameTable, manifest, netRuntime)
        {
        }

        /// <summary>
        /// read assembly meta from the PEReader, include its dependencies info.
        /// </summary>
        /// <param name="peReader">pe reader</param>
        /// <returns>assemby meta</returns>
        /// <exception cref="ArgumentNullException">peReader is null</exception>
        public static ModuleDependency From(in PEReader peReader)
        {
            if (peReader == null)
            {
                throw new ArgumentNullException($"{nameof(peReader)} cannot be null");
            }

            AssemblyStrongName selfStrongName = null;
            AssemblyStrongName[] references = Array.Empty<AssemblyStrongName>();
            string[] dllImports = Array.Empty<string>();
            string netRunTime = null;
            if (peReader.HasMetadata)
            {
                MetadataReader metadataReader = peReader.GetMetadataReader();

                var assemblyDefinition = metadataReader.GetAssemblyDefinition();
                selfStrongName = new AssemblyStrongName(
                    metadataReader.GetString(assemblyDefinition.Name),
                    assemblyDefinition.Version,
                    metadataReader.GetString(assemblyDefinition.Culture, null),
                    abstractPublicKeyToken(metadataReader.GetBlobBytes(assemblyDefinition.PublicKey)), //.ToHexString(null, null)?.ToLower(),
                    peReader.PEHeaders.CoffHeader.Machine == Machine.I386 && peReader.PEHeaders.CorHeader.Flags.HasFlag(CorFlags.Requires32Bit) == false
                        ? ProcessorArchitecture.MSIL
                        : peReader.PEHeaders.CoffHeader.Machine == Machine.I386
                            ? ProcessorArchitecture.X86
                            : peReader.PEHeaders.CoffHeader.Machine == Machine.Amd64
                                ? ProcessorArchitecture.Amd64
                                : ProcessorArchitecture.None);

                references = metadataReader.GetReferencedStrongNames().ToArray();
                dllImports = metadataReader.GetDllImports().ToArray();

                // Check TargetFrameworkAttribute (Exact target version)
                foreach (var handle in metadataReader.GetAssemblyDefinition().GetCustomAttributes())
                {
                    var attribute = metadataReader.GetCustomAttribute(handle);
                    if (attribute.Constructor.Kind == HandleKind.MemberReference)
                    {
                        var memberRef = metadataReader.GetMemberReference((MemberReferenceHandle)attribute.Constructor);
                        var typeRef = metadataReader.GetTypeReference((TypeReferenceHandle)memberRef.Parent);
                        var attributeName = metadataReader.GetString(typeRef.Name);
                        if (attributeName == "TargetFrameworkAttribute")
                        {
                            var blob = metadataReader.GetBlobReader(attribute.Value);
                            blob.ReadUInt16(); // Prolog (0x0001)
                            netRunTime = blob.ReadSerializedString();
                            break;
                        }
                        //else if (attributeName == "AssemblyMetadataAttribute")
                        //{
                        //    var blob = metadataReader.GetBlobReader(attribute.Value);

                        //    if (blob.ReadUInt16() == 0x0001) // Prolog (0x0001)
                        //    { 
                        //        var content = blob.ReadSerializedString();

                        //        if (content.StartsWith(".NETFramework", StringComparison.OrdinalIgnoreCase) || content.StartsWith(".NETCoreApp", StringComparison.OrdinalIgnoreCase))
                        //        {
                        //            netRunTime = content;
                        //        }                           
                        //    }
                        //}
                    }
                }

                if (netRunTime == null)
                {
                    foreach (var reference in references)
                    {
                        if (string.Equals(reference.Name, "mscorlib", StringComparison.OrdinalIgnoreCase))
                        {
                            netRunTime = ".NETFramework";
                            break;
                        }
                        else if (string.Equals(reference.Name, "System.Runtime", StringComparison.OrdinalIgnoreCase)
                            || string.Equals(reference.Name, "System.Private.CoreLib", StringComparison.OrdinalIgnoreCase)
                            || string.Equals(reference.Name, "netstandard", StringComparison.OrdinalIgnoreCase))
                        {
                            netRunTime = ".NETCoreApp";
                            break;
                        }// else continue
                    }
                }
            }

            var importNameTable = peReader.GetImportNameTable().ToArray();

            var manifest = peReader.GetManifest();

            return new ModuleDependency(
                peReader.PEHeaders.CoffHeader.Machine,
                peReader.PEHeaders?.CorHeader?.Flags ?? (CorFlags)0,
                selfStrongName,
                references,
                dllImports,
                importNameTable,
                manifest,
                netRunTime
                )
            {
                IsExe = peReader.PEHeaders.IsExe,
            };

            string abstractPublicKeyToken(byte[] publicKey)
            {
                var assemblyName = new AssemblyName();
                assemblyName.SetPublicKey(publicKey);

                byte[] token = assemblyName.GetPublicKeyToken();
                return token.ToHexString(null, null)?.ToLowerInvariant(); // Or BitConverter.ToString(token).Replace("-", "").ToLower()
            }
        }

        /// <summary>
        /// module path(file path)
        /// </summary>
        public string Path { get; internal set; }

        /// <summary>
        /// modules reference this module
        /// </summary>
        public ConcurrentBag<ModuleDependency> Owners { get; } 
            = new ConcurrentBag<ModuleDependency>();

        /// <summary>
        /// node expanded
        /// </summary>
        public bool IsExpand 
        { 
            get => this.fieldIsExpand; 
            set
            {
                if(this.fieldIsExpand != value)
                {
                    this.fieldIsExpand = value;
                    if(value == true)
                    {
                        foreach(var owner in this.Owners)
                        {
                            owner.IsExpand = true;
                        }
                    }
                }
            } 
        }

        /// <summary>
        /// referenced modules (dependencies)
        /// </summary>
        public ModuleDependency[] Children { get; internal set; }

        private bool fieldIsExpand = false;
    }

    /// <summary>
    /// psudo module
    /// </summary>
    public class ApiSetDependency : ModuleDependency
    {
        public ApiSetDependency(string name) 
            : base(Machine.Unknown, CorFlags.ILOnly, new AssemblyStrongName(name, new Version(0, 0, 0, 0), null, null, ProcessorArchitecture.None), Array.Empty<AssemblyStrongName>(), Array.Empty<string>(), Array.Empty<string>(), string.Empty, null)
        {
            this.Name = name;
        }

        public string Name { get; }
    }

    public class NullDependency : ModuleDependency
    {
        public NullDependency(string name) :this(name, null)
        {
        }

        public NullDependency(string name, AssemblyStrongName strongName) 
            : base(Machine.Unknown, CorFlags.ILOnly, strongName, Array.Empty<AssemblyStrongName>(), Array.Empty<string>(), Array.Empty<string>(), string.Empty, null)
        {
            this.Name = name;
        }

        public string Name { get; }

        public ModuleDependency BadModule { get; set; }
    }
    

    public static class ModuleExtensions
    {
        /// <summary>
        /// get strong-name of referenced assemblies from the metadata reader
        /// </summary>
        /// <param name="metadataReader">metadata reader</param>
        /// <returns>referenced strong names</returns>
        public static IEnumerable<AssemblyStrongName> GetReferencedStrongNames(this MetadataReader metadataReader)
        {
            if(metadataReader == null)
            {
                yield break;
            }

            foreach (var handle in metadataReader.AssemblyReferences)
            {
                if(handle.IsNil) continue;
                var reference = metadataReader.GetAssemblyReference(handle);
                if(reference.Name.IsNil) continue;
                var name = metadataReader.GetString(reference.Name);
                var culture = metadataReader.GetString(reference.Culture, null);
                var publicKeyToken = metadataReader.GetBlobBytes(reference.PublicKeyOrToken).ToHexString(null, null)?.ToLower();
                var version = reference.Version;
 
                yield return new AssemblyStrongName(name, version, culture, publicKeyToken, ProcessorArchitecture.None);    // unknown architecture, as it is not available in the metadata
            }
        }

        /// <summary>
        /// get dll-import modules from the metadata reader, which are referenced by managed code.
        /// </summary>
        /// <param name="metadataReader">metadata reader</param>
        /// <returns>dll-import modules</returns>
        public static IEnumerable<string> GetDllImports(this MetadataReader metadataReader)
        {
            if (metadataReader == null) yield break;

            HashSet<string> dllImports = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var define in metadataReader.MethodDefinitions)
            {
                if (define.IsNil) continue;
                var methodDefine = metadataReader.GetMethodDefinition(define);
                var methodImport = methodDefine.GetImport();
                if(methodImport.Module.IsNil) continue;
                var moduleDefine = metadataReader.GetModuleReference(methodImport.Module);

                var moduleName = metadataReader.GetString(moduleDefine.Name, null);
                if (string.IsNullOrWhiteSpace(moduleName)) continue;
                
                if(moduleName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase) == false)
                {
                    moduleName += ".dll";
                }

                if (dllImports.Contains(moduleName)) continue;

                yield return moduleName;

                dllImports.Add(moduleName);
            }
        }

        /// <summary>
        /// get native import name table from the PEReader, which are referenced by native code.
        /// </summary>
        /// <param name="headerReader">PEReader instance</param>
        /// <returns>imported module names</returns>
        public static IEnumerable<string> GetImportNameTable(this PEReader headerReader)
        {
            if(headerReader == null) yield break;

            if(headerReader.PEHeaders.PEHeader.ImportTableDirectory.RelativeVirtualAddress == 0) yield break;

            //headerReader.PEHeaders.SectionHeaders.First();

            PEMemoryBlock entireImage = headerReader.GetEntireImage();
            BlobReader reader = entireImage.GetReader();


            PEMemoryBlock importSection = headerReader.GetSectionData(headerReader.PEHeaders.PEHeader.ImportTableDirectory.RelativeVirtualAddress);
            BlobReader importTableReader = importSection.GetReader();

            HashSet<string> uniqueModule = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            // Each IMAGE_IMPORT_DESCRIPTOR is 20 bytes (five 32-bit integers)
            while (importTableReader.RemainingBytes >= 20)
            {
                int originalFirstThunk = importTableReader.ReadInt32(); // RVA to Import Lookup Table (ILT)
                int timeDateStamp = importTableReader.ReadInt32();
                int forwarderChain = importTableReader.ReadInt32();
                int nameRva = importTableReader.ReadInt32();            // RVA to ASCII DLL name
                int firstThunk = importTableReader.ReadInt32();         // RVA to Import Address Table (IAT)

                // A null-filled entry marks the end of the Import Directory Table
                if (originalFirstThunk == 0 && nameRva == 0 && firstThunk == 0)
                {
                    break;
                }

                // Read the string using a helper that clones the reader state
                string dllName = ReadAsciiStringAtRva(entireImage, headerReader.PEHeaders, nameRva);

                if (uniqueModule.Contains(dllName))
                {
                    continue;
                }

                yield return dllName;

                uniqueModule.Add(dllName);
            }

            yield break;

            int RvaToFileOffset(PEHeaders headers, int rva)
            {
                foreach (var section in headers.SectionHeaders)
                {
                    if (rva >= section.VirtualAddress && rva < section.VirtualAddress + section.VirtualSize)
                    {
                        return section.PointerToRawData + (rva - section.VirtualAddress);
                    }
                }
                return rva;
            }

            string ReadAsciiStringAtRva(PEMemoryBlock image, PEHeaders headers, int rva)
            {
                int offset = RvaToFileOffset(headers, (int)rva);

                // Get a reader locked to this offset without affecting the parent loop reader
                BlobReader stringReader = image.GetReader(offset, image.Length - offset);
                List<byte> bytes = new List<byte>();
                do
                {
                    byte b = stringReader.ReadByte();
                    if (b == 0)
                    {
                        break;
                    }
                    bytes.Add(b);
                } while (true);

                // Read until the null terminator (\0)
                return Encoding.UTF8.GetString(bytes.ToArray());
            }
        }

        /// <summary>
        /// get dll manifest file
        /// </summary>
        /// <param name="peReader">PEReader instance</param>
        /// <returns>manifest text</returns>
        public static string GetManifest(this PEReader peReader)
        {
            const int RT_MANIFEST = 24;

            string manifest = null;
            do
            {
                if(peReader == null)
                {
                    break;
                }

                // 1. Ensure the PE headers have a Resource Directory entry
                var resourceDirectoryEntry = peReader.PEHeaders.PEHeader?.ResourceTableDirectory ?? default;
                if (resourceDirectoryEntry.Size == 0 || resourceDirectoryEntry.RelativeVirtualAddress == 0)
                {
                    break; // No Win32 resources available
                }

                // 2. Read the raw Win32 resource directory section
                var resourceBlock = peReader.GetSectionData(resourceDirectoryEntry.RelativeVirtualAddress);
                var reader = resourceBlock.GetReader();

                try
                {
                    // 3. Traverse the Resource Directory Tree: Type -> Name/ID -> Language
                    // Root Level: Search for the RT_MANIFEST Type (ID = 24)
                    if (!tryFindDirectoryEntry(ref reader, resourceBlock, RT_MANIFEST, out int nameOffset)) break;

                    // Second Level: Manifest Identifier (Usually ID = 1 for executables, 2 for DLLs)
                    reader = resourceBlock.GetReader(nameOffset, resourceBlock.Length - nameOffset);
                    if (!tryFindDirectoryEntry(ref reader, resourceBlock, null, out int langOffset)) break;

                    // Third Level: Language Identifier (Usually 0 or 1033)
                    reader = resourceBlock.GetReader(langOffset, resourceBlock.Length - langOffset);
                    if (!tryFindDirectoryEntry(ref reader, resourceBlock, null, out int dataEntryOffset)) break;

                    // 4. Read the final Data Entry information
                    reader = resourceBlock.GetReader(dataEntryOffset, resourceBlock.Length - dataEntryOffset);
                    int dataRva = reader.ReadInt32();
                    int dataSize = reader.ReadInt32();

                    // 5. Convert the Data RVA back into an offset within our memory block
                    int rawDataOffset = peReader.PEHeaders.GetContainingSectionIndex(dataRva) != -1
                        ? dataRva - resourceDirectoryEntry.RelativeVirtualAddress
                        : -1;

                    if (rawDataOffset < 0 || rawDataOffset + dataSize > resourceBlock.Length) break;

                    // 6. Extract raw manifest string
                    var manifestBytes = resourceBlock.GetReader(rawDataOffset, dataSize).ReadBytes(dataSize);
                    manifest = Encoding.UTF8.GetString(manifestBytes);
                }
                catch
                {
                    manifest = null; // Parsing failed or malformed file
                }
            }while (false);


            return manifest;

            bool tryFindDirectoryEntry(ref BlobReader reader, PEMemoryBlock block, int? targetId, out int nextLevelOffset)
            {
                nextLevelOffset = 0;

                // Skip Characteristics, TimeDateStamp, Major/Minor Version
                reader.Offset += 12;

                int namedEntries = reader.ReadUInt16();
                int idEntries = reader.ReadUInt16();
                int totalEntries = namedEntries + idEntries;

                for (int i = 0; i < totalEntries; i++)
                {
                    uint nameOrId = reader.ReadUInt32();
                    uint dataOffsetOrSubDir = reader.ReadUInt32();

                    bool isNamed = (nameOrId & 0x80000000) != 0;
                    bool isSubDir = (dataOffsetOrSubDir & 0x80000000) != 0;
                    int actualOffset = (int)(dataOffsetOrSubDir & 0x7FFFFFFF);

                    // If we are looking for a specific ID (like RT_MANIFEST)
                    if (targetId.HasValue)
                    {
                        if (!isNamed && nameOrId == targetId.Value)
                        {
                            nextLevelOffset = actualOffset;
                            return true;
                        }
                    }
                    else
                    {
                        // If targetId is null, grab the very first available leaf/branch entry
                        nextLevelOffset = actualOffset;
                        return true;
                    }
                }
                return false;
            }
        }

        internal static string GetString(this MetadataReader metadataReader, StringHandle stringHandle, string defaultValue)
        {
            string text;
            if (metadataReader != null && stringHandle.IsNil == false)
            {
                text = metadataReader.GetString(stringHandle);
            }
            else
            {
                text = defaultValue;
            }

            return text;
        }

        internal static string ToHexString(this byte[] bytes, in string nullDefault, in string zeroDefault)
        {
            string text;
            if (bytes != null)
            {
                if (bytes.Length != 0)
                {
                    StringBuilder builder = new StringBuilder(bytes.Length * 2);
                    foreach (byte b in bytes)
                    {
                        builder.AppendFormat("{0:x2}", b);
                    }
                    text = builder.ToString();
                }
                else
                {
                    text = zeroDefault;                
                }
            }
            else
            {
                text = nullDefault;
            }
            return text;
        }

        internal static bool IsNetCoreAssembly(this ModuleDependency module)
        {
            return (module.NetRunTime != null) && (module.NetRunTime.StartsWith(".NETStandard") || module.NetRunTime.StartsWith(".NETCoreApp"));
        }
    }
}
