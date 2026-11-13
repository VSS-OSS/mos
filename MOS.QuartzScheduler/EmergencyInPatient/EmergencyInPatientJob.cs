using Inventec.Common.Logging;
using MOS.MANAGER.HisTreatment.Update.Emergency;
using Quartz;
using System;
using System.Threading;

namespace MOS.QuartzScheduler.EmergencyInPatient
{
    class EmergencyInPatientJob : IJob
    {
        void IJob.Execute(IJobExecutionContext context)
        {
            try
            {
                LogSystem.Debug(String.Format("Begin EmergencyInPatient. Thread: {0}; Time= {1}", Thread.CurrentThread.ManagedThreadId, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")));
                HisTreatmentEmergencyInPatientProcessor.Run();
                LogSystem.Debug(String.Format("End EmergencyInPatient. Thread: {0}; Time= {1}", Thread.CurrentThread.ManagedThreadId, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")));
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
