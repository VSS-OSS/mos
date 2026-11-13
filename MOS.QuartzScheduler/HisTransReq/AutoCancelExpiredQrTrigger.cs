using Inventec.Common.Logging;
using Quartz;
using Quartz.Impl;
using System;
using System.Configuration;

namespace MOS.QuartzScheduler.HisTransReq
{
    /// <summary>
    /// Lich chay tien trinh huy ma QR don thuoc mua ngoai qua han.
    /// Cau hinh la gio bat dau trong ngay; khong khai bao hoac am thi khong khoi dong tien trinh.
    /// </summary>
    class AutoCancelExpiredQrTrigger
    {
        internal static void AddJob()
        {
            try
            {
                int hours = 0;
                if (GetRepetitionIntervalTime(ref hours))
                {
                    ISchedulerFactory schedFact = new StdSchedulerFactory();

                    IScheduler sched = schedFact.GetScheduler();
                    sched.Start();

                    IJobDetail job = JobBuilder.Create<AutoCancelExpiredQrJob>()
                        .WithIdentity("AutoCancelExpiredQrJob", "AutoCancelExpiredQr").Build();

                    ITrigger trigger = TriggerBuilder.Create()
                      .WithDailyTimeIntervalSchedule(s => s.WithIntervalInHours(24).OnEveryDay()
                          .StartingDailyAt(TimeOfDay.HourAndMinuteOfDay(hours, 0))).Build();
                    sched.ScheduleJob(job, trigger);
                }
                else
                {
                    LogSystem.Info("Khong cau hinh thoi gian chay => khong khoi dong tien trinh AutoCancelExpiredQrJob");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        public static bool GetRepetitionIntervalTime(ref int repeatHours)
        {
            try
            {
                int time = int.Parse(ConfigurationManager.AppSettings["MOS.API.Scheduler.AutoCancelExpiredQr"]);
                if (time < 0) return false;
                repeatHours = time;
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }
    }
}
