using Inventec.Common.Logging;
using MOS.MANAGER.HisTransReq.BankRecover;
using Quartz;
using System;

namespace MOS.QuartzScheduler.HisTransReq
{
    /// <summary>
    /// Bu giao dich QR: ngan hang da bao thanh toan (da luu callback co chu ky) nhung HIS chua ghi nhan duoc giao dich.
    /// </summary>
    class BankRecoverJob : IJob
    {
        void IJob.Execute(IJobExecutionContext context)
        {
            try
            {
                new HisTransReqBankRecover().RunAuto();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
