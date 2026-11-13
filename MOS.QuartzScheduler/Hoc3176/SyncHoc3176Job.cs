using Inventec.Common.Logging;
using MOS.MANAGER.HisTreatment.Hoc3176;
using Quartz;
using System;
using System.Threading;

namespace MOS.QuartzScheduler.Hoc3176
{
    class SyncHoc3176Job : IJob
    {
        void IJob.Execute(IJobExecutionContext context)
        {
            try
            {
                LogSystem.Info(String.Format("Begin SyncHoc3176Job. Thread: {0}; Time= {1}", Thread.CurrentThread.ManagedThreadId, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")));
                Hoc3176RetryScan.Run();
                LogSystem.Info(String.Format("End SyncHoc3176Job. Thread: {0}; Time= {1}", Thread.CurrentThread.ManagedThreadId, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
