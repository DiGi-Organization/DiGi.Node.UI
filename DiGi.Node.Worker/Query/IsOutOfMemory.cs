using System;
using System.Linq;

namespace DiGi.Node.Worker
{
    internal static partial class Query
    {
        /// <summary>
        /// Gets whether an exception, or one it wraps, says that there was no more memory.
        /// </summary>
        /// <param name="exception">The exception, or null.</param>
        /// <returns>True when the memory was short.</returns>
        internal static bool IsOutOfMemory(Exception? exception)
        {
            return exception switch
            {
                null => false,
                OutOfMemoryException => true,
                AggregateException aggregateException => aggregateException.InnerExceptions.Any(IsOutOfMemory),
                _ => IsOutOfMemory(exception.InnerException),
            };
        }
    }
}
