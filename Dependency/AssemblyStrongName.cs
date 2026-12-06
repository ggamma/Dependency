using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace WinCore.Dependency
{
    /// <summary>
    /// assembly strong name, which is a unique identifier for a .NET assembly. 
    /// It consists of the assembly's name, version, culture, public key token, and processor architecture. 
    /// This class provides properties to access these components and methods to compare and represent the strong name as a string.
    /// </summary>
    public partial class AssemblyStrongName
    {
        /// <summary>
        /// constructor for AssemblyStrongName class, which initializes the properties of the strong name based on the provided parameters.
        /// </summary>
        /// <param name="name">The name of the assembly.</param>
        /// <param name="version">The version of the assembly.</param>
        /// <param name="culture">The culture of the assembly.</param>
        /// <param name="publicKeyToken">The public key token of the assembly.</param>
        /// <param name="architecture">The processor architecture of the assembly.</param>
        public AssemblyStrongName(in string name, in Version version, in string culture, in string publicKeyToken, in ProcessorArchitecture architecture)
        {
            this.Name = name;
            this.Culture = culture;
            this.PublicKeyToken = publicKeyToken;
            this.Version = version;
            this.Architecture = architecture;
        }

        /// <summary>
        /// assemlby name, typically file name without extension, which is used to identify the assembly uniquely within the .NET framework.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the culture identifier associated with the current assembly.
        /// </summary>
        public string Culture { get; }

        /// <summary>
        /// public hash key of assembly, which is used to uniquely identify the assembly and ensure its authenticity.
        /// </summary>
        public string PublicKeyToken { get; }

        /// <summary>
        /// assemlby version, which is used to differentiate between different releases of the same assembly and manage compatibility between them.
        /// </summary>
        public Version Version { get; }

        /// <summary>
        /// processor architecture of the assembly, which indicates the type of CPU for which the assembly is intended to run.
        /// This can be x86, x64, ARM, or any other supported architecture.
        /// </summary>
        public ProcessorArchitecture Architecture { get; internal set; }

        /// <summary>
        /// Gets the Global Assembly Cache (GAC) folder name based on the assembly version and public key token.
        /// </summary>
        public string GacFolderName
            => $"v4.0_{this.Version}__{this.PublicKeyToken}";

        public override string ToString()
        {
            return this.Architecture != ProcessorArchitecture.None
                ? $"{this.Name}, Version={this.Version}, Culture={this.Culture ?? "neutral"}, PublicKeyToken={this.PublicKeyToken ?? "null"}, Architecture={this.Architecture}"
                : $"{this.Name}, Version={this.Version}, Culture={this.Culture ?? "neutral"}, PublicKeyToken={this.PublicKeyToken ?? "null"}";
        }
    }

    public partial class AssemblyStrongName
    {
        public static readonly IEqualityComparer<AssemblyStrongName> IgnoreArchitecture
            = new IgnoreArchitectureComparer();

        /// <summary>
        /// compare assembly strong name without considering the processor architecture,
        /// which allows to figure out wrong architecture assembly reference, for example, if a 32-bit assembly references a 64-bit assembly or vice versa.
        /// </summary>
        private class IgnoreArchitectureComparer : IEqualityComparer<AssemblyStrongName>
        {
            ///<inheritdoc />
            public bool Equals(AssemblyStrongName x, AssemblyStrongName y)
            {
                bool isEqual = (x == y);
                do
                {
                    if (x == null) break;
                    if (y == null) break;
                    if (string.Equals(x.Name, y.Name, StringComparison.OrdinalIgnoreCase) == false) break;
                    if (string.Equals(x.Culture, y.Culture, StringComparison.OrdinalIgnoreCase) == false) 
                    {
                        var sameNull = new[] { "neutral", null, };
                        if (!sameNull.Contains(x.Culture) || !sameNull.Contains(y.Culture))
                        {
                            break;
                        }
                    }
                    if (x.Version.Equals(y.Version) == false) break;
                    if (string.Equals(x.PublicKeyToken, y.PublicKeyToken, StringComparison.OrdinalIgnoreCase) == false) break;

                    isEqual = true;
                } while (false);

                return isEqual;
            }

            ///<inheritdoc />
            public int GetHashCode(AssemblyStrongName obj)
            {
                int hash = 0;
                if (obj != null)
                {
                    hash = 17;
                    hash = (hash << 1) ^ (obj.Name?.ToLowerInvariant().GetHashCode() ?? 0);
                    hash = (hash << 1) ^ (obj.Culture?.ToLowerInvariant().GetHashCode() ?? 0);
                    hash = (hash << 1) ^ (obj.Version?.GetHashCode() ?? 0);
                    hash = (hash << 1) ^ (obj.PublicKeyToken?.ToLowerInvariant().GetHashCode() ?? 0);
                }

                return hash;
            }
        }
    }

}
