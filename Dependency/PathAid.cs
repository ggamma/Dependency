using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace WinCore.Dependency
{
    /// <summary>
    /// path assistant
    /// </summary>
    public static class PathAid
    {
        /// <summary>
        /// check if the path is absolute local windows path
        /// </summary>
        /// <param name="path">path string to be check</param>
        /// <returns>
        /// true: root path<br/>
        /// false: not a path or is a relative path
        /// </returns>
        public static bool IsRootLocalPath(string path)
        {
            bool isValid = PathAid.IsValidLocalPath(path, out var isRoot);
            return isRoot && isRoot;
        }

        /// <summary>
        /// is a valid windows relative path or not
        /// </summary>
        /// <param name="path">path string to be check</param>
        /// <returns>
        /// true: is a valid windows relative path<br/>
        /// false: not a path or not a relative path 
        /// </returns>
        public static bool IsRelativePath(string path)
        {
            bool isValid = PathAid.IsValidLocalPath(path, out var isRoot);
            return isValid && !isRoot;
        }

        /// <summary>
        /// is a valid local path or not
        /// </summary>
        /// <param name="path">path string to be check</param>
        /// <param name="isRoot">is a root path or not</param>
        /// <returns>
        /// true: valid local windows path<br/>
        /// false: not a windows local path
        /// </returns>
        public static bool IsValidLocalPath(string path, out bool isRoot)
        {
            bool isValid = false;
            isRoot = false;

            do
            {
                int index = 0;
                if(index >= path.Length)
                {
                    break;
                }

                while (index < path.Length && char.IsWhiteSpace(path[index]) == true) { index++; }
                if (index >= path.Length)
                {
                    break;
                }

                if (char.IsLetter(path[index]))
                {
                    index++;

                    while (index < path.Length && char.IsWhiteSpace(path[index]) == true) { index++; }
                    if (index >= path.Length)
                    {
                        isValid = true;
                        break;
                    }

                    if (path[index] == ':')
                    {
                        index++;
                        while (index < path.Length && char.IsWhiteSpace(path[index]) == true) { index++; }
                        if (index >= path.Length)
                        {
                            break;
                        }

                        if (path[index] != '\\')
                        {
                            break;
                        }

                        isRoot = true;
                    }
                    else
                    {
                    }
                }
                else
                {
                }

                var badChars = System.IO.Path.GetInvalidFileNameChars().Except(new[] { '\\', '/' });

                isValid = true;
                while (index < path.Length) 
                {
                    if (badChars.Contains(path[index]))
                    {
                        isValid = false;
                        break;
                    }
                    index++;
                }

            } while (false);

            return isValid;

        }//end method: IsValidPath
    }
}
