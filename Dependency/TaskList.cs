using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinCore.Dependency
{
    /// <summary>
    /// task list
    /// </summary>
    /// <typeparam name="T">result value</typeparam>
    public class TaskList<T> : IDisposable
    {
        private List<Task<T>> tasks = new List<Task<T>>();
        private bool disposedValue;

        /// <summary>
        /// add task to list
        /// </summary>
        /// <param name="task">task</param>
        public void Add(Task<T> task)
        {
            lock (this.tasks)
            {
                tasks.Add(task);
            }
        }

        /// <summary>
        /// task array
        /// </summary>
        /// <returns></returns>
        public Task<T>[] ToArray()
        {
            lock (this.tasks)
            {
                return tasks.ToArray();
            }
        }

        /// <summary>
        /// wait test ends and return result value
        /// </summary>
        /// <param name="callback">callback when a task ends</param>
        /// <returns>result array</returns>
        public T[] WaitAll(Action<int, T> callback)
        {
            T[] results = new T[this.tasks.Count];

            var tasks = new List<Task<T>>(this.tasks);
            while(tasks.Count > 0)
            {
                int completedTaskIndex = Task.WaitAny(tasks.ToArray());
                var completedTask = tasks[completedTaskIndex];
                int indexInOriginalList = this.tasks.IndexOf(completedTask);
                var result = completedTask.Result;
                tasks.RemoveAt(completedTaskIndex);
                completedTask.Dispose();
                results[indexInOriginalList] = result;
                callback?.Invoke(indexInOriginalList, result);
            }

            this.tasks.Clear();
            
            return results;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // dispose managed state (managed objects)
                }

                // free unmanaged resources (unmanaged objects) and override finalizer
                // set large fields to null
                _ = this.WaitAll(null);

                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~TaskList()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
