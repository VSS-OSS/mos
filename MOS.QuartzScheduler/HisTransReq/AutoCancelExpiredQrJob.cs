using Inventec.Common.Logging;
using MOS.MANAGER.HisTransReq.CreateByOutStockPres;
using Quartz;
using System;

namespace MOS.QuartzScheduler.HisTransReq
{
    /// <summary>
    /// Huy cac ma QR cua don thuoc mua ngoai da qua thoi han.
    /// </summary>
    class AutoCancelExpiredQrJob : IJob
    {
        void IJob.Execute(IJobExecutionContext context)
        {
            try
            {
                LogSystem.Info("AutoCancelExpiredQrJob bat dau");
                new HisTransReqAutoCancelExpiredQr().Run();
                LogSystem.Info("AutoCancelExpiredQrJob ket thuc");
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
