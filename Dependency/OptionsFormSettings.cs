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

        /// <summary>
        /// api set
        /// </summary>
        public string[] ApiSetArray { get; set; } = OptionsFormSettings.apiSet;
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
        public const string KeywordApiSet = "api-set";
        public const string KeywordFileName = "name";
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

                {
                    var apiSetNode = xmlDocument.CreateNode(System.Xml.XmlNodeType.Element, OptionsFormSettings.KeywordFileName, string.Empty);
                    xmlDocument.DocumentElement.AppendChild(apiSetNode);

                    foreach (var apiSetName in this.ApiSetArray ?? Array.Empty<string>())
                    {
                        var nameItemNode = xmlDocument.CreateNode(System.Xml.XmlNodeType.Element, OptionsFormSettings.KeywordFileName, string.Empty);
                        nameItemNode.InnerText = apiSetName;
                        apiSetNode.AppendChild(nameItemNode);
                    }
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

            if (stream != null && stream.CanSeek)
            {
                System.Xml.XmlDocument xmlDocument = new System.Xml.XmlDocument();
                try
                {
                    xmlDocument.Load(stream);
                }
                catch (System.Xml.XmlException exception)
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

                        case OptionsFormSettings.KeywordApiSet:
                            {
                                List<string> names = new List<string>();
                                foreach (System.Xml.XmlNode pathNode in node.ChildNodes)
                                {
                                    if (pathNode.LocalName != OptionsFormSettings.KeywordFileName)
                                    {
                                        continue;
                                    }
                                    if (string.IsNullOrWhiteSpace(pathNode.InnerText))
                                    {
                                        continue;
                                    }
                                    names.Add(pathNode.InnerText);
                                }
                                settings.ApiSetArray = names.ToArray();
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
                            if (Enum.TryParse<ProcessorArchitecture>(node.InnerText, true, out var architecture))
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

        private static string[] apiSet = new string[]{
            "api-ms-win-core-rtlsupport-l1-1-0.dll",
            "api-ms-win-core-rtlsupport-l1-2-2.dll",
            "api-ms-win-core-processthreads-l1-1-3.dll",
            "api-ms-win-core-processthreads-l1-1-2.dll",
            "api-ms-win-core-processthreads-l1-1-1.dll",
            "api-ms-win-core-processthreads-l1-1-0.dll",
            "api-ms-win-core-registry-l1-1-0.dll",
            "api-ms-win-core-heap-l1-1-0.dll",
            "api-ms-win-core-heap-l2-1-0.dll",
            "api-ms-win-core-memory-l1-1-1.dll",
            "api-ms-win-core-memory-l1-1-0.dll",
            "api-ms-win-core-memory-l1-1-2.dll",
            "api-ms-win-core-handle-l1-1-0.dll",
            "api-ms-win-core-synch-l1-1-0.dll",
            "api-ms-win-core-synch-l1-2-1.dll",
            "api-ms-win-core-synch-l1-2-0.dll",
            "api-ms-win-core-file-l1-1-0.dll",
            "api-ms-win-core-file-l1-2-5.dll",
            "api-ms-win-core-file-l1-2-0.dll",
            "api-ms-win-core-file-l1-2-2.dll",
            "api-ms-win-core-file-l1-2-3.dll",
            "api-ms-win-core-file-l1-2-1.dll",
            "api-ms-win-core-delayload-l1-1-0.dll",
            "api-ms-win-core-io-l1-1-0.dll",
            "api-ms-win-core-io-l1-1-1.dll",
            "api-ms-win-core-job-l1-1-0.dll",
            "api-ms-win-core-threadpool-legacy-l1-1-0.dll",
            "api-ms-win-core-threadpool-private-l1-1-0.dll",
            "api-ms-win-core-largeinteger-l1-1-0.dll",
            "api-ms-win-core-libraryloader-l1-2-3.dll",
            "api-ms-win-core-libraryloader-l1-2-2.dll",
            "api-ms-win-core-libraryloader-l1-2-0.dll",
            "api-ms-win-core-libraryloader-l1-2-1.dll",
            "api-ms-win-core-libraryloader-l2-1-0.dll",
            "api-ms-win-core-namedpipe-l1-2-2.dll",
            "api-ms-win-core-namedpipe-l1-1-0.dll",
            "api-ms-win-core-namedpipe-l1-2-1.dll",
            "api-ms-win-core-datetime-l1-1-1.dll",
            "api-ms-win-core-datetime-l1-1-0.dll",
            "api-ms-win-core-datetime-l1-1-2.dll",
            "api-ms-win-core-sysinfo-l1-2-0.dll",
            "api-ms-win-core-sysinfo-l1-2-1.dll",
            "api-ms-win-core-sysinfo-l1-1-0.dll",
            "api-ms-win-core-sysinfo-l1-2-3.dll",
            "api-ms-win-core-timezone-l1-1-0.dll",
            "api-ms-win-core-localization-l1-2-0.dll",
            "api-ms-win-core-processsnapshot-l1-1-0.dll",
            "api-ms-win-core-processenvironment-l1-1-0.dll",
            "api-ms-win-core-processenvironment-l1-2-0.dll",
            "api-ms-win-core-string-l1-1-0.dll",
            "api-ms-win-core-debug-l1-1-0.dll",
            "api-ms-win-core-debug-l1-1-1.dll",
            "api-ms-win-core-errorhandling-l1-1-3.dll",
            "api-ms-win-core-errorhandling-l1-1-0.dll",
            "api-ms-win-core-fibers-l1-1-0.dll",
            "api-ms-win-core-util-l1-1-0.dll",
            "api-ms-win-core-profile-l1-1-0.dll",
            "api-ms-win-security-base-l1-1-0.dll",
            "api-ms-win-security-base-l1-2-0.dll",
            "api-ms-win-security-appcontainer-l1-1-0.dll",
            "api-ms-win-core-comm-l1-1-0.dll",
            "api-ms-win-core-realtime-l1-1-0.dll",
            "api-ms-win-core-wow64-l1-1-1.dll",
            "api-ms-win-core-wow64-l1-1-0.dll",
            "api-ms-win-core-wow64-l1-1-3.dll",
            "api-ms-win-core-systemtopology-l1-1-1.dll",
            "api-ms-win-core-systemtopology-l1-1-0.dll",
            "api-ms-win-core-processtopology-l1-1-0.dll",
            "api-ms-win-core-namespace-l1-1-0.dll",
            "api-ms-win-core-file-l2-1-2.dll",
            "api-ms-win-core-file-l2-1-0.dll",
            "api-ms-win-core-file-l2-1-1.dll",
            "api-ms-win-core-file-l2-1-4.dll",
            "api-ms-win-core-file-l2-1-3.dll",
            "api-ms-win-core-xstate-l2-1-0.dll",
            "api-ms-win-core-xstate-l2-1-1.dll",
            "api-ms-win-core-xstate-l2-1-2.dll",
            "api-ms-win-core-localization-l2-1-0.dll",
            "api-ms-win-core-normalization-l1-1-0.dll",
            "api-ms-win-core-heap-obsolete-l1-1-0.dll",
            "api-ms-win-core-fibers-l2-1-0.dll",
            "api-ms-win-core-fibers-l2-1-1.dll",
            "api-ms-win-core-localization-private-l1-1-0.dll",
            "api-ms-win-core-sidebyside-l1-1-0.dll",
            "api-ms-win-core-appcompat-l1-1-0.dll",
            "api-ms-win-core-windowserrorreporting-l1-1-1.dll",
            "api-ms-win-core-windowserrorreporting-l1-1-2.dll",
            "api-ms-win-core-windowserrorreporting-l1-1-0.dll",
            "api-ms-win-core-windowserrorreporting-l1-1-3.dll",
            "api-ms-win-core-console-l1-1-0.dll",
            "api-ms-win-core-console-l1-2-2.dll",
            "api-ms-win-core-console-l1-2-0.dll",
            "api-ms-win-core-console-l1-2-1.dll",
            "api-ms-win-core-console-l2-1-0.dll",
            "api-ms-win-core-console-l2-2-0.dll",
            "api-ms-win-core-console-l3-2-0.dll",
            "api-ms-win-core-psapi-l1-1-0.dll",
            "api-ms-win-core-psapi-ansi-l1-1-0.dll",
            "api-ms-win-eventing-provider-l1-1-0.dll",
            "api-ms-win-core-apiquery-l1-1-0.dll",
            "api-ms-win-core-delayload-l1-1-1.dll",
            "api-ms-win-core-appcompat-l1-1-1.dll",
            "api-ms-win-core-winrt-error-l1-1-1.dll",
            "api-ms-win-core-winrt-string-l1-1-0.dll",
            "api-ms-win-crt-string-l1-1-0.dll",
            "api-ms-win-crt-runtime-l1-1-0.dll",
            "api-ms-win-crt-private-l1-1-0.dll",
            "api-ms-win-core-localization-l1-2-0.dll",
            "api-ms-win-core-processthreads-l1-1-0.dll",
            "api-ms-win-core-heap-l1-1-0.dll",
            "api-ms-win-core-libraryloader-l1-2-0.dll",
            "api-ms-win-core-debug-l1-1-0.dll",
            "api-ms-win-core-errorhandling-l1-1-0.dll",
            "api-ms-win-core-synch-l1-1-0.dll",
            "api-ms-win-core-handle-l1-1-0.dll",
            "api-ms-win-core-threadpool-l1-2-0.dll",
            "api-ms-win-security-base-l1-1-0.dll",
            "api-ms-win-core-wow64-l1-1-1.dll",
            "api-ms-win-core-registry-l1-1-0.dll",
            "api-ms-win-core-string-l1-1-0.dll",
            "api-ms-win-core-processenvironment-l1-1-0.dll",
            "api-ms-win-core-file-l1-1-0.dll",
            "api-ms-win-core-wow64-l1-1-0.dll",
            "api-ms-win-core-memory-l1-1-0.dll",
            "api-ms-win-core-sysinfo-l1-1-0.dll",
            "api-ms-win-core-processenvironment-l1-2-0.dll",
            "api-ms-win-eventing-provider-l1-1-0.dll",
            "api-ms-win-core-localization-l2-1-0.dll",
            "api-ms-win-core-datetime-l1-1-0.dll",
            "api-ms-win-core-synch-l1-2-0.dll",
            "api-ms-win-core-processthreads-l1-1-1.dll",
            "api-ms-win-core-profile-l1-1-0.dll",
            "api-ms-win-core-interlocked-l1-1-0.dll",
            "api-ms-win-core-kernel32-private-l1-1-0.dll",
            "api-ms-win-core-localization-private-l1-1-0.dll",
            "api-ms-win-core-delayload-l1-1-1.dll",
            "api-ms-win-core-delayload-l1-1-0.dll",
            "api-ms-win-core-apiquery-l1-1-0.dll",
            "api-ms-win-crt-locale-l1-1-0.dll",
            "api-ms-win-eventing-controller-l1-1-0.dll",
            "api-ms-win-core-errorhandling-l1-1-2.dll",
            "api-ms-win-eventing-consumer-l1-1-0.dll",
            "api-ms-win-eventing-consumer-l1-1-1.dll",
            "api-ms-win-core-rtlsupport-l1-2-0.dll",
            "api-ms-win-crt-time-l1-1-0.dll",
            "api-ms-win-core-crt-l1-1-0.dll",
            "api-ms-win-core-string-l2-1-0.dll",
            "api-ms-win-core-kernel32-legacy-l1-1-0.dll",
            "api-ms-win-core-stringansi-l1-1-0.dll",
            "api-ms-win-core-atoms-l1-1-0.dll",
            "api-ms-win-core-crt-l2-1-0.dll",
            "api-ms-win-core-psm-key-l1-1-0.dll",
            "api-ms-win-core-quirks-l1-1-0.dll",
            "api-ms-win-core-libraryloader-l1-1-0.dll",
            "api-ms-win-service-core-l1-1-0.dll",
            "api-ms-win-service-core-l1-1-1.dll",
            "api-ms-win-core-psapi-obsolete-l1-1-0.dll",
            "api-ms-win-service-core-l1-1-2.dll",
            "api-ms-win-service-management-l1-1-0.dll",
            "api-ms-win-service-management-l2-1-0.dll",
            "api-ms-win-service-private-l1-1-4.dll",
            "api-ms-win-service-private-l1-1-2.dll",
            "api-ms-win-service-private-l1-1-3.dll",
            "api-ms-win-service-private-l1-1-0.dll",
            "api-ms-win-service-winsvc-l1-1-0.dll",
            "api-ms-win-security-base-private-l1-1-0.dll",
            "api-ms-win-core-registry-l1-1-1.dll",
            "api-ms-win-core-version-l1-1-0.dll",
            "api-ms-win-core-registry-l1-1-2.dll",
            "api-ms-win-mm-time-l1-1-0.dll",
            "api-ms-win-security-audit-l1-1-1.dll",
            "api-ms-win-security-audit-l1-1-0.dll",
            "api-ms-win-core-pcw-l1-1-0.dll",
            "api-ms-win-core-version-l1-1-1.dll",
            "api-ms-win-gdi-internal-uap-l1-1-0.dll",
            "api-ms-win-core-memory-l1-1-3.dll",
            "api-ms-win-core-privateprofile-l1-1-0.dll",
            "api-ms-win-core-string-obsolete-l1-1-0.dll",
            "api-ms-win-core-localization-obsolete-l1-2-0.dll",
            "api-ms-win-core-kernel32-legacy-l1-1-1.dll",
            "api-ms-win-core-appinit-l1-1-0.dll",
            "api-ms-win-stateseparation-helpers-l1-1-0.dll",
            "api-ms-win-core-path-l1-1-0.dll",
            "api-ms-win-core-localization-l1-2-2.dll",
            "api-ms-win-core-shlwapi-obsolete-l1-1-0.dll",
            "api-ms-win-security-activedirectoryclient-l1-1-0.dll",
            "api-ms-win-core-url-l1-1-0.dll",
            "api-ms-win-core-kernel32-legacy-l1-1-2.dll",
            "api-ms-win-core-registryuserspecific-l1-1-0.dll",
            "api-ms-win-core-fibers-l1-1-1.dll",
            "api-ms-win-core-job-l2-1-0.dll",
            "api-ms-win-security-sddl-l1-1-0.dll",
            "api-ms-win-security-lsapolicy-l1-1-0.dll",
            "api-ms-win-core-marshal-l1-1-0.dll",
            "api-ms-win-core-versionansi-l1-1-0.dll",
            "api-ms-win-core-versionansi-l1-1-1.dll",
            "api-ms-win-core-perfcounters-l1-1-0.dll",
            "api-ms-win-core-version-private-l1-1-0.dll",
            "api-ms-win-http-time-l1-1-0.dll",
            "api-ms-win-security-grouppolicy-l1-1-0.dll",
            "api-ms-win-shell-namespace-l1-1-0.dll",
            "api-ms-win-core-commandlinetoargv-l1-1-0.dll",
            "api-ms-win-core-misc-l1-1-0.dll",
            "api-ms-win-core-threadpool-l1-1-0.dll",
            "api-ms-win-core-localization-l1-1-0.dll",
            "api-ms-win-core-com-l1-1-0.dll",
            "api-ms-win-core-localregistry-l1-1-0.dll",
            "api-ms-win-core-winrt-error-l1-1-0.dll",
            "api-ms-win-eventing-obsolete-l1-1-0.dll",
            "api-ms-win-core-localization-obsolete-l1-1-0.dll",
            "api-ms-win-core-winrt-l1-1-0.dll",
            "api-ms-win-core-kernel32-private-l1-1-2.dll",
            "api-ms-win-core-com-l1-1-1.dll",
            "api-ms-win-shcore-scaling-l1-1-1.dll",
            "api-ms-win-shcore-unicodeansi-l1-1-0.dll",
            "api-ms-win-shcore-stream-l1-1-0.dll",
            "api-ms-win-shcore-comhelpers-l1-1-0.dll",
            "api-ms-win-shcore-obsolete-l1-1-0.dll",
            "api-ms-win-shell-shellcom-l1-1-0.dll",
            "api-ms-win-shcore-path-l1-1-0.dll",
            "api-ms-win-shcore-registry-l1-1-0.dll",
            "api-ms-win-shcore-thread-l1-1-0.dll",
            "api-ms-win-shcore-taskpool-l1-1-0.dll",
            "api-ms-win-core-registry-l2-1-0.dll",
            "api-ms-win-core-toolhelp-l1-1-0.dll",
            "api-ms-win-security-credentials-l1-1-0.dll",
            "api-ms-win-core-com-midlproxystub-l1-1-0.dll",
            "api-ms-win-core-realtime-l1-1-1.dll",
            "api-ms-win-downlevel-shlwapi-l1-1-0.dll",
            "api-ms-win-oobe-notification-l1-1-0.dll",
            "api-ms-win-core-processtopology-obsolete-l1-1-0.dll",
            "api-ms-win-rtcore-ntuser-wmpointer-l1-1-0.dll",
            "api-ms-win-rtcore-ntuser-wmpointer-l1-1-2.dll",
            "api-ms-win-rtcore-ntuser-winevent-l1-1-0.dll",
            "api-ms-win-rtcore-ntuser-private-l1-1-7.dll",
            "api-ms-win-rtcore-ntuser-private-l1-1-9.dll",
            "api-ms-win-rtcore-ntuser-private-l1-1-4.dll",
            "api-ms-win-downlevel-advapi32-l1-1-0.dll",
            "api-ms-win-devices-query-l1-1-0.dll",
            "api-ms-win-rtcore-ntuser-window-l1-1-0.dll",
            "api-ms-win-core-string-l2-1-1.dll",
            "api-ms-win-eventing-classicprovider-l1-1-0.dll",
            "api-ms-win-crt-math-l1-1-0.dll",
            "api-ms-win-core-shlwapi-legacy-l1-1-0.dll",
        };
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
            if (formSettings != null && System.IO.Directory.Exists(applicationDirectory))
            {
                if (formSettings.EnableApplicationPath && PathAid.IsRelativePath(formSettings.ApplicationPath) && System.IO.Directory.Exists(formSettings.ApplicationPath))
                {
                    settings.ApplicationDirectory = formSettings.ApplicationPath;
                }
                else
                {
                    settings.ApplicationDirectory = applicationDirectory;
                }

                if(formSettings.ApiSetArray != null)
                {
                    settings.ApiSetConstracts = formSettings.ApiSetArray;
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
                    foreach (var path in formSettings.ProbePaths ?? Array.Empty<string>())
                    {
                        if (string.IsNullOrWhiteSpace(path))
                        {
                            continue;
                        }

                        if (PathAid.IsValidLocalPath(path, out _) == false)
                        {
                            continue;
                        }

                        string fullyPath;

                        if (PathAid.IsRootLocalPath(path))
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

                        if (PathAid.IsRootLocalPath(path) == false)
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

                        if (string.IsNullOrWhiteSpace(trimmedPath))
                        {
                            continue;
                        }
                        if (System.IO.Directory.Exists(trimmedPath) == false)
                        {
                            continue;
                        }

                        if (paths.Contains(trimmedPath, StringComparer.OrdinalIgnoreCase))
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
