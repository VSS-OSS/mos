using Inventec.Common.Logging;
using Quartz;
using Quartz.Impl;
using System;
using System.Configuration;

namespace MOS.QuartzScheduler.HisTransReq
{
    /// <summary>
    /// Lich chay tien trinh bu giao dich QR: ngan hang da bao thanh toan nhung HIS chua ghi nhan duoc giao dich.
    /// Key web.config MOS.API.Scheduler.BankRecover (mili giay):
    /// - khong khai bao: mac dinh 5 phut/lan (tien trinh chi dong toi yeu cau dang cho bu, khong phat sinh thi khong lam gi);
    /// - &lt;= 0: tat tien trinh.
    /// </summary>
    class BankRecoverTrigger
    {
        private const string REPEAT_TIME_KEY = "MOS.API.Scheduler.BankRecover";
        private const int DEFAULT_REPEAT_TIME = 300000;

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

                    IJobDetail job = JobBuilder.Create<BankRecoverJob>().WithIdentity("BankRecoverJob", "BankRecover").Build();

                    ITrigger trigger = TriggerBuilder.Create()
                      .WithIdentity("BankRecoverTrigger", "BankRecover")
                      .StartAt(DateBuilder.FutureDate(1, IntervalUnit.Minute))
                      .WithSimpleSchedule(x => x.WithInterval(repeatTime).RepeatForever()).Build();
                    sched.ScheduleJob(job, trigger);
                    LogSystem.Info("Khoi dong tien trinh bu giao dich QR (BankRecover), chu ky " + repeatTime.TotalSeconds + " giay.");
                }
                else
                {
                    LogSystem.Info("Cau hinh " + REPEAT_TIME_KEY + " <= 0 => khong khoi dong tien trinh bu giao dich QR (BankRecover)");
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private static bool GetRepetitionIntervalTime(ref TimeSpan repeatTime)
        {
            int time = DEFAULT_REPEAT_TIME;
            try
            {
                string value = ConfigurationManager.AppSettings[REPEAT_TIME_KEY];
                if (!String.IsNullOrWhiteSpace(value))
                {
                    time = int.Parse(value.Trim());
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Gia tri " + REPEAT_TIME_KEY + " khong hop le, dung mac dinh " + DEFAULT_REPEAT_TIME + " ms. " + ex.Message);
                time = DEFAULT_REPEAT_TIME;
            }
            if (time <= 0) return false;
            repeatTime = TimeSpan.FromMilliseconds(time);
            return true;
        }
    }
}
