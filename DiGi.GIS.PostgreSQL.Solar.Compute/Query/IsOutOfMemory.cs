using System;
using System.Collections.Generic;

namespace DiGi.GIS.PostgreSQL.Solar.Compute
{
    public static partial class Query
    {
        /// <summary>
        /// Gets whether an exception was, or was caused by, a lack of memory (DiGi-Organization/DiGi.Node#59).
        /// <para>True when the exception itself is an <see cref="OutOfMemoryException"/>, when any exception of its <see cref="Exception.InnerException"/> chain is one, or when any exception of an <see cref="AggregateException"/>'s <see cref="AggregateException.InnerExceptions"/> is one, recursively.</para>
        /// <para>Used to recognise which building and radius solves of a batch ran out of memory; it mirrors DiGi.Node.UI's DiGi.Node.Worker <c>Query.IsOutOfMemory</c> and never throws.</para>
        /// </summary>
        /// <param name="exception">The exception to test, or null.</param>
        /// <returns>True when the exception or anything that caused it is an <see cref="OutOfMemoryException"/>; false for null and for every other exception.</returns>
        public static bool IsOutOfMemory(this Exception? exception)
        {
            if (exception is null)
            {
                return false;
            }

            // Breadth-first walk of the inner exception chain and of the inner exceptions of every aggregate; each exception is
            // visited once, so a chain that refers back to itself cannot loop.
            Queue<Exception> exceptions_ToCheck = new();
            HashSet<Exception> exceptions_Checked = [];

            exceptions_ToCheck.Enqueue(exception);

            while (exceptions_ToCheck.Count > 0)
            {
                Exception exception_ToCheck = exceptions_ToCheck.Dequeue();
                if (!exceptions_Checked.Add(exception_ToCheck))
                {
                    continue;
                }

                if (exception_ToCheck is OutOfMemoryException)
                {
                    return true;
                }

                Exception? exception_ToCheck_InnerException = exception_ToCheck.InnerException;
                if (exception_ToCheck_InnerException is not null)
                {
                    exceptions_ToCheck.Enqueue(exception_ToCheck_InnerException);
                }

                if (exception_ToCheck is AggregateException aggregateException)
                {
                    foreach (Exception exception_ToCheck_InnerException_InnerExceptions in aggregateException.InnerExceptions)
                    {
                        if (exception_ToCheck_InnerException_InnerExceptions is not null)
                        {
                            exceptions_ToCheck.Enqueue(exception_ToCheck_InnerException_InnerExceptions);
                        }
                    }
                }
            }

            return false;
        }
    }
}