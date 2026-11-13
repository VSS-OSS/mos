using Inventec.Common.Logging;
using MOS.MANAGER.HisTransReq.QrPayment.AutoQueryOrder;
using Quartz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.QuartzScheduler.AutoQueryOrder
{
    class AutoQueryOrderJob : IJob
    {
        void IJob.Execute(IJobExecutionContext context)
        {
            try
            {
                LogSystem.Info("Begin AutoQueryOrderJob.");
                new HisTransReqAutoQueryOrder().Run();
                LogSystem.Info("End AutoQueryOrderJob.");
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
