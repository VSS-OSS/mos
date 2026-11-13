using Inventec.Common.Logging;
using MOS.Integration.ZaloSms;
using System;

namespace MOS.MANAGER.ZaloGateway
{
    /// <summary>
    /// Chuyển log của thư viện MOS.Integration.ZaloSms sang LogSystem chuẩn của MOS.
    /// ZaloLogger mặc định của thư viện ghi System.Diagnostics.Trace, mà MOS.API không khai nơi nhận Trace
    /// nên toàn bộ log tầng gửi tin (OneSMS/FNS/Zenify) bị mất.
    /// </summary>
    internal class LogSystemZaloLogger : IZaloLogger
    {
        public void LogInfo(string message)
        {
            LogSystem.Info(message);
        }

        public void LogWarning(string message)
        {
            LogSystem.Warn(message);
        }

        public void LogError(string message, Exception exception)
        {
            if (exception != null)
            {
                LogSystem.Error(message, exception);
            }
            else
            {
                LogSystem.Error(message);
            }
        }
    }
}
