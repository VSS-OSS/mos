using MOS.MANAGER.Config;

namespace MOS.MANAGER.NmsNotification
{
    /// <summary>
    /// Public bridge so MOS.QuartzScheduler can decide between the legacy "once-a-day" cron
    /// and the PA2 "every-5-min" cron without touching the internal SmsCFG class.
    /// </summary>
    public static class NotifyAppointmentSchedulerHelper
    {
        /// <summary>
        /// True when MOS.HIS_TREATMENT.APPOINTMENT_ZALO_SCHEDULE is configured with at least one slot.
        /// </summary>
        public static bool HasMultiSlotSchedule
        {
            get
            {
                var slots = SmsCFG.APPOINTMENT_ZALO_SCHEDULE;
                return slots != null && slots.Count > 0;
            }
        }
    }
}
