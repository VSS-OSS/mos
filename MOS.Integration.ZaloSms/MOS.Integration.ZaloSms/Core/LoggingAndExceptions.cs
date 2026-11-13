using System;
using System.Diagnostics;

namespace MOS.Integration.ZaloSms
{
    /// <summary>
    /// Very small logging abstraction so the library does not depend on any specific logging framework.
    /// </summary>
    public interface IZaloLogger
    {
        void LogInfo(string message);
        void LogWarning(string message);
        void LogError(string message, Exception exception);
    }

    /// <summary>
    /// Default logger implementation that writes to System.Diagnostics.Trace.
    /// </summary>
    public class ZaloLogger : IZaloLogger
    {
        public void LogInfo(string message)
        {
            Trace.TraceInformation(message);
        }

        public void LogWarning(string message)
        {
            Trace.TraceWarning(message);
        }

        public void LogError(string message, Exception exception)
        {
            if (exception != null)
            {
                Trace.TraceError(message + " Exception: " + exception);
            }
            else
            {
                Trace.TraceError(message);
            }
        }
    }

    /// <summary>
    /// Base exception type for all Zalo SMS related errors.
    /// </summary>
    public class ZaloSmsException : Exception
    {
        public ZaloSmsException()
        {
        }

        public ZaloSmsException(string message)
            : base(message)
        {
        }

        public ZaloSmsException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    /// <summary>
    /// Exception used when configuration for Zalo SMS is invalid or missing.
    /// </summary>
    public class ZaloConfigException : ZaloSmsException
    {
        public ZaloConfigException(string message)
            : base(message)
        {
        }
    }
}
