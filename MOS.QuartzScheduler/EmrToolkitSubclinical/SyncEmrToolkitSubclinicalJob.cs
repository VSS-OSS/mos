using Inventec.Common.Logging;
using MOS.MANAGER.HisServiceReq.EmrToolkit;
using Quartz;
using System;
using System.Threading;

namespace MOS.QuartzScheduler.EmrToolkitSubclinical
{
    /// <summary>
    /// Tien trinh nen day ket qua can lam sang len cong EMRToolkit.
    /// Chu ky khai o Web.config: MOS.API.Scheduler.SyncEmrToolkitSubclinical
    /// </summary>
    class SyncEmrToolkitSubclinicalJob : IJob
    {
        void IJob.Execute(IJobExecutionContext context)
        {
            try
            {
                LogSystem.Info(String.Format("Begin SyncEmrToolkitSubclinicalJob. Thread: {0}; Time= {1}",
                    Thread.CurrentThread.ManagedThreadId, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")));

                EmrToolkitSubclinicalRetryScan.Run();

                LogSystem.Info(String.Format("End SyncEmrToolkitSubclinicalJob. Thread: {0}; Time= {1}",
                    Thread.CurrentThread.ManagedThreadId, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
