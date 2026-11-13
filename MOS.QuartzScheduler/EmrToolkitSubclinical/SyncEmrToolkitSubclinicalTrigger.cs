using Inventec.Common.Logging;
using Quartz;
using Quartz.Impl;
using System;
using System.Configuration;

namespace MOS.QuartzScheduler.EmrToolkitSubclinical
{
    /// <summary>
    /// Dang ky tien trinh day ket qua can lam sang len cong EMRToolkit.
    /// Khoa Web.config: MOS.API.Scheduler.SyncEmrToolkitSubclinical (milliseconds).
    /// Gia tri 0 hoac de trong -> KHONG khoi dong tien trinh (vien khong lien thong).
    /// </summary>
    class SyncEmrToolkitSubclinicalTrigger
    {
        internal static void AddJob()
        {
            try
            {
                TimeSpan repeatTime = TimeSpan.FromMilliseconds(0);
                if (GetRepetitionIntervalTime(ref repeatTime))
                {
                    ISchedulerFactory schedFact = new StdSchedulerFactory();

                    IScheduler sched = schedFact.GetScheduler();
                    sched.Start();

                    IJobDetail job = JobBuilder.Create<SyncEmrToolkitSubclinicalJob>()
                        .WithIdentity("SyncEmrToolkitSubclinicalJob", "SyncEmrToolkitSubclinical").Build();

                    ITrigger trigger = TriggerBuilder.Create()
                        .WithIdentity("SyncEmrToolkitSubclinicalTrigger", "SyncEmrToolkitSubclinical")
                        .StartNow()
                        .WithSimpleSchedule(x => x.WithInterval(repeatTime).RepeatForever())
                        .Build();

                    sched.ScheduleJob(job, trigger);
                }
                else
                {
                    LogSystem.Info("Khong cau hinh repeatTime tien trinh => khong khoi dong tien trinh SyncEmrToolkitSubclinical");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        public static bool GetRepetitionIntervalTime(ref TimeSpan repeatTime)
        {
            try
            {
                int time = int.Parse(ConfigurationManager.AppSettings["MOS.API.Scheduler.SyncEmrToolkitSubclinical"]);
                if (time <= 0) return false;
                repeatTime = TimeSpan.FromMilliseconds(time);
                return true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
        }
    }
}
