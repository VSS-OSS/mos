using Inventec.Common.Logging;
using MOS.MANAGER.HisTransaction.Repay.CheckBankRepay;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.QuartzScheduler.CheckBankRepay
{
    class CheckBankRepayJob : IJob
    {
        void IJob.Execute(IJobExecutionContext context)
        {
            try
            {
                LogSystem.Info("Begin CheckBankDepoistJob.");
                new HisTransactionCheckBankRepay().Run();
                LogSystem.Info("End CheckBankDepoistJob.");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
