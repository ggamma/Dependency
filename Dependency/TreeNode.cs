using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace WinCore.Dependency
{
    /// <summary>
    /// tree node with extend data
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class TreeNode<T> : System.Windows.Forms.TreeNode
    {
        /// <summary>
        /// construct from extension data
        /// </summary>
        /// <param name="data"></param>
        public TreeNode(T data)
            : base()
        {
            this.Data = data;
        }

        /// <summary>
        /// external data
        /// </summary>
        public T Data { get; set; }
    }
}
