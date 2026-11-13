using Inventec.Common.Logging;
using Quartz;
using Quartz.Impl;
using System;
using System.Configuration;

namespace MOS.QuartzScheduler.EmergencyInPatient
{
    /// <summary>
    /// Tien trinh quet ho so benh nhan luu phong Cap cuu du so gio khai bao de chuyen sang dien Noi tru.
    /// Chu ky khai trong tep cau hinh dich vu API, don vi MILI GIAY, de xuat 60000 (60 giay).
    /// De trong hoac <= 0 thi tien trinh KHONG khoi dong - dung nguyen tac mac dinh tat voi vien khong dung.
    /// </summary>
    class EmergencyInPatientTrigger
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

                    IJobDetail job = JobBuilder.Create<EmergencyInPatientJob>().WithIdentity("EmergencyInPatientJob", "EmergencyInPatient").Build();

                    ITrigger trigger = TriggerBuilder.Create()
                      .WithIdentity("EmergencyInPatientTrigger", "EmergencyInPatient").StartNow().WithSimpleSchedule(x => x.WithInterval(repeatTime).RepeatForever()).Build();
                    sched.ScheduleJob(job, trigger);
                }
                else
                {
                    LogSystem.Info("Khong cau hinh repeatTime tien trinh => khong khoi dong tien trinh EmergencyInPatient");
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
                int time = int.Parse(ConfigurationManager.AppSettings["MOS.API.Scheduler.EmergencyInPatientJob"]);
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
