using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using WinCore.Dependency.Properties;

namespace WinCore.Dependency
{
    /// <summary>
    /// option settings
    /// </summary>
    public class OptionsFormSettings
    {
        #region settings properties: application path
        /// <summary>
        /// enable to specified application path
        /// </summary>
        public bool EnableApplicationPath { get; set; }
        
        /// <summary>
        /// application path
        /// </summary>
        public string ApplicationPath { get; set; }
        #endregion

        #region settings of specifying current path
        /// <summary>
        /// enalbe to specify current path or not
        /// </summary>
        public bool EnableCurrentPath { get; set; }
        
        /// <summary>
        /// current path
        /// </summary>
        public string CurrentPath { get; set; }
        #endregion

        #region settings of probe paths
        /// <summary>
        /// enable specified probe paths or not
        /// </summary>
        public bool EnableProbePaths { get; set; }

        /// <summary>
        /// probe paths
        /// </summary>
        public string[] ProbePaths { get; set; } = Array.Empty<string>();
        #endregion

        #region settings of paths
        /// <summary>
        /// enable to specify paths or not
        /// </summary>
        public bool EnablePaths { get; set; }

        /// <summary>
        /// path variant
        /// </summary>
        public string[] Paths { get; set; } = Array.Empty<string>();
        #endregion

        /// <summary>
        /// slave archittecture
        /// </summary>
        public ProcessorArchitecture Architecture { get; set; } = ProcessorArchitecture.X86;

        public const string DefaultFileName = "dependency-settings.xml";
        public const string KeywordEnable = "enable";
        public const string KeywordApplicationPath = "application-path";
        public const string KeywordCurrentPath = "current-path";
        public const string KeywordProbePaths = "probe-paths";
        public const string KeywordSlaveArchitecture = "slave-architecture";
        public const string KeywordPaths = "paths";
        public const string KeywordPath = "path";
        public const string KeywordDependencySettings = "dependency-settings";

        /// <summary>
        /// save settings to stream
        /// </summary>
        /// <param name="stream">destinate stream</param>
        public void Save(System.IO.Stream stream)
        {
            if (stream != null)
            {
                // load empty document
                System.Xml.XmlDocument xmlDocument = new System.Xml.XmlDocument();
                xmlDocument.LoadXml($"<?xml version=\"1.0\"?><{OptionsFormSettings.KeywordDependencySettings} />");

                // create application path settings node
                {
                    var applicationPathNode = xmlDocument.CreateNode(System.Xml.XmlNodeType.Element, OptionsFormSettings.KeywordApplicationPath, string.Empty);
                    applicationPathNode.InnerText = this.ApplicationPath;
                    xmlDocument.DocumentElement.AppendChild(applicationPathNode);

                    var enableApplicationPath = xmlDocument.CreateAttribute(string.Empty, OptionsFormSettings.KeywordEnable, string.Empty);
                    enableApplicationPath.InnerText = this.EnableApplicationPath.ToString().ToLower();
                    applicationPathNode.Attributes.Append(enableApplicationPath);
                }

                // create current path settings
                {
                    var currentPathNode = xmlDocument.CreateNode(System.Xml.XmlNodeType.Element, OptionsFormSettings.KeywordCurrentPath, string.Empty);
                    currentPathNode.InnerText = this.CurrentPath;
                    xmlDocument.DocumentElement.AppendChild(currentPathNode);

                    var enableCurrentPath = xmlDocument.CreateAttribute(string.Empty, OptionsFormSettings.KeywordEnable, string.Empty);
                    enableCurrentPath.InnerText = this.EnableCurrentPath.ToString().ToLower();
                    currentPathNode.Attributes.Append(enableCurrentPath);
                }

                // create mangaged dll probe path settings
                {
                    var probePathNode = xmlDocument.CreateNode(System.Xml.XmlNodeType.Element, OptionsFormSettings.KeywordProbePaths, string.Empty);
                    xmlDocument.DocumentElement.AppendChild(probePathNode);

                    var enableProbePath = xmlDocument.CreateAttribute(string.Empty, OptionsFormSettings.KeywordEnable, string.Empty);
                    enableProbePath.InnerText = this.EnableProbePaths.ToString().ToLower();
                    probePathNode.Attributes.Append(enableProbePath);

                    foreach (var path in this.ProbePaths ?? Array.Empty<string>())
                    {
                        var pathItemNode = xmlDocument.CreateNode(System.Xml.XmlNodeType.Element, OptionsFormSettings.KeywordPath, string.Empty);
                        pathItemNode.InnerText = path;
                        probePathNode.AppendChild(pathItemNode);
                    }
                }

                // create priority probe architecture in any-cpu
                {
                    var slaveArchitectureNode = xmlDocument.CreateNode(System.Xml.XmlNodeType.Element, OptionsFormSettings.KeywordSlaveArchitecture, string.Empty);
                    slaveArchitectureNode.InnerText = this.Architecture.ToString().ToLower();
                    xmlDocument.DocumentElement.AppendChild(slaveArchitectureNode);
                }

                // create path enviroment variant settings
                {
                    var pathNode = xmlDocument.CreateNode(System.Xml.XmlNodeType.Element, OptionsFormSettings.KeywordPaths, string.Empty);
                    xmlDocument.DocumentElement.AppendChild(pathNode);

                    var enablePaths = xmlDocument.CreateAttribute(string.Empty, OptionsFormSettings.KeywordEnable, string.Empty);
                    enablePaths.InnerText = this.EnablePaths.ToString().ToLower();
                    pathNode.Attributes.Append(enablePaths);

                    foreach (var path in this.Paths ?? Array.Empty<string>())
                    {
                        var pathItemNode = xmlDocument.CreateNode(System.Xml.XmlNodeType.Element, OptionsFormSettings.KeywordPath, string.Empty);
                        pathItemNode.InnerText = path;
                        pathNode.AppendChild(pathItemNode);
                    }
                }

                xmlDocument.Save(stream);                
            }
        }

        /// <summary>
        /// load settings from stream
        /// </summary>
        /// <param name="stream">source stream</param>
        /// <returns></returns>
        public static OptionsFormSettings Load(System.IO.Stream stream)
        {
            var settings = new OptionsFormSettings();

            if(stream != null && stream.CanSeek)
            {
                System.Xml.XmlDocument xmlDocument = new System.Xml.XmlDocument();
                try
                {
                    xmlDocument.Load(stream);
                }
                catch(System.Xml.XmlException exception)
                {
                    System.Diagnostics.Trace.WriteLine($"Bad xml format settings file: {exception.Message}");
                }

                foreach (System.Xml.XmlNode node in xmlDocument.DocumentElement.ChildNodes)
                {
                    switch (node.LocalName)
                    {
                        case OptionsFormSettings.KeywordApplicationPath:
                            settings.ApplicationPath = node.InnerText;
                            if (node.Attributes[OptionsFormSettings.KeywordEnable] is System.Xml.XmlAttribute enableApplicationPathAttribute)
                            {
                                if (bool.TryParse(enableApplicationPathAttribute.InnerText, out bool enableApplicationPath))
                                {
                                    settings.EnableApplicationPath = enableApplicationPath;
                                }
                                else
                                {
                                    settings.EnableApplicationPath = false;
                                }
                            }
                            break;

                        case OptionsFormSettings.KeywordCurrentPath:
                            settings.CurrentPath = node.InnerText;
                            if (node.Attributes[OptionsFormSettings.KeywordEnable] is System.Xml.XmlAttribute enableCurrentPathAttribute)
                            {
                                if (bool.TryParse(enableCurrentPathAttribute.InnerText, out bool enableCurrentPath))
                                {
                                    settings.EnableCurrentPath = enableCurrentPath;
                                }
                                else
                                {
                                    settings.EnableCurrentPath = false;
                                }
                            }
                            break;

                        case OptionsFormSettings.KeywordPaths:
                            if (node.Attributes[OptionsFormSettings.KeywordEnable] is System.Xml.XmlAttribute enablePathsAttribute)
                            {
                                if (bool.TryParse(enablePathsAttribute.InnerText, out bool enablePaths))
                                {
                                    settings.EnablePaths = enablePaths;
                                }
                                else
                                {
                                    settings.EnablePaths = false;
                                }
                            }

                            {
                                List<string> paths = new List<string>();
                                foreach (System.Xml.XmlNode pathNode in node.ChildNodes)
                                {
                                    if (pathNode.LocalName != OptionsFormSettings.KeywordPath)
                                    {
                                        continue;
                                    }
                                    if (string.IsNullOrWhiteSpace(pathNode.InnerText))
                                    {
                                        continue;
                                    }
                                    paths.Add(pathNode.InnerText);
                                }
                                settings.Paths = paths.ToArray();
                            }

                            break;

                        case OptionsFormSettings.KeywordProbePaths:
                            if (node.Attributes[OptionsFormSettings.KeywordEnable] is System.Xml.XmlAttribute enableProbePathsAttribute)
                            {
                                if (bool.TryParse(enableProbePathsAttribute.InnerText, out bool enableProbePaths))
                                {
                                    settings.EnableProbePaths = enableProbePaths;
                                }
                                else
                                {
                                    settings.EnableProbePaths = false;
                                }
                            }

                            {
                                List<string> probePaths = new List<string>();
                                foreach (System.Xml.XmlNode pathNode in node.ChildNodes)
                                {
                                    if (pathNode.LocalName != OptionsFormSettings.KeywordPath)
                                    {
                                        continue;
                                    }
                                    if (string.IsNullOrWhiteSpace(pathNode.InnerText))
                                    {
                                        continue;
                                    }

                                    probePaths.Add(pathNode.InnerText);
                                }

                                settings.ProbePaths = probePaths.ToArray();
                            }
                            break;
                        case OptionsFormSettings.KeywordSlaveArchitecture:
                            if(Enum.TryParse<ProcessorArchitecture>(node.InnerText, true, out var architecture))
                            {
                                settings.Architecture = architecture;
                            }
                            else
                            {
                                settings.Architecture = ProcessorArchitecture.X86;
                            }

                            break;
                        default:
                            break;
                    }
                }
            }

            return settings;
        }

        /// <summary>
        /// hash text to verify update
        /// </summary>
        public string HashText
        {
            get
            {
                var hashText = string.Empty;
                using (var stream = new MemoryStream())
                {
                    this.Save(stream);
                    stream.Position = 0;

                    using (SHA256 sha256 = SHA256.Create())
                    {
                        byte[] hashBytes = sha256.ComputeHash(stream);

                        // Convert byte array to a hex string
                        hashText = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
                    }
                }

                return hashText;
            }
        }
    }

    internal static class SettingsExtensions
    {
        /// <summary>
        /// convert UI settings to probe settings
        /// </summary>
        /// <param name="formSettings">source UI settings</param>
        /// <param name="applicationDirectory">application directory</param>
        /// <returns>depenency probing settings</returns>
        public static Settings FromFormSettings(this OptionsFormSettings formSettings, string applicationDirectory)
        {
            var settings = new Settings();
            if(formSettings != null && System.IO.Directory.Exists(applicationDirectory))
            {
                if (formSettings.EnableApplicationPath && PathAid.IsRelativePath(formSettings.ApplicationPath) && System.IO.Directory.Exists(formSettings.ApplicationPath))
                {
                    settings.ApplicationDirectory = formSettings.ApplicationPath;
                }
                else
                {
                    settings.ApplicationDirectory = applicationDirectory;
                }

                if (formSettings.EnableCurrentPath && PathAid.IsRelativePath(formSettings.CurrentPath) && System.IO.Directory.Exists(formSettings.CurrentPath))
                {
                    settings.CurrentDirectory = formSettings.CurrentPath;
                }
                else
                {
                    settings.CurrentDirectory = applicationDirectory;
                }

                if (formSettings.EnableProbePaths)
                {
                    List<string> probePaths = new List<string>();
                    foreach(var path in formSettings.ProbePaths ?? Array.Empty<string>())
                    {
                        if(string.IsNullOrWhiteSpace(path))
                        {
                            continue;
                        }

                        if(PathAid.IsValidLocalPath(path, out _) == false)
                        {
                            continue;
                        }

                        string fullyPath;

                        if(PathAid.IsRootLocalPath(path))
                        {
                            fullyPath = path.TrimStart();
                        }
                        else
                        {
                            fullyPath = System.IO.Path.Combine(settings.ApplicationDirectory, path);
                        }

                        if (probePaths.Contains(fullyPath, StringComparer.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        probePaths.Add(fullyPath);
                    }

                    settings.ProbePaths = probePaths.ToArray();
                }

                settings.SlaveArchitecture = formSettings.Architecture;

                if (formSettings.EnablePaths)
                {
                    List<string> paths = new List<string>();
                    foreach (var path in formSettings.Paths ?? Array.Empty<string>())
                    {
                        if (string.IsNullOrWhiteSpace(path))
                        {
                            continue;
                        }
                        if (System.IO.Directory.Exists(path) == false)
                        {
                            continue;
                        }

                        if(PathAid.IsRootLocalPath(path) == false)
                        {
                            continue;
                        }

                        if (paths.Contains(path, StringComparer.OrdinalIgnoreCase))
                        {
                            continue;
                        }
                        paths.Add(path);
                    }
                    
                    settings.Paths = paths.ToArray();
                }
                else 
                {
                    List<string> paths = new List<string>();

                    string machinePath = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.Machine) ?? string.Empty;
                    string userPath = Environment.GetEnvironmentVariable("PATH", EnvironmentVariableTarget.User) ?? string.Empty;

                    foreach (var path in machinePath.Split(';').Union(userPath.Split(';')))
                    {
                        var trimmedPath = path.Trim(' ', '\t', '\'', '\"');

                        if(string.IsNullOrWhiteSpace(trimmedPath))
                        {
                            continue;
                        }
                        if(System.IO.Directory.Exists(trimmedPath) == false)
                        {
                            continue;
                        }

                        if(paths.Contains(trimmedPath, StringComparer.OrdinalIgnoreCase))
                        {
                            continue;
                        }

                        paths.Add(trimmedPath);
                    }
                    settings.Paths = paths.ToArray();
                }
            }   

            return settings;
        }
    }
}
