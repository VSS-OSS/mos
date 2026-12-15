using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.UTILITY;
using System;
using System.Linq;

namespace MOS.MANAGER.HisBedLog.HeldBed
{
    /// <summary>
    /// Viec 63227: ghi nhat ky tac dong khi nguoi dung xac nhan doi sang giuong khac giuong duoc chi dinh gan nhat
    /// (khoa 01412 bat). Lay giuong gan nhat TRUOC khi luu, ghi nhat ky SAU khi luu thanh cong.
    /// </summary>
    class ConfirmChangeBedLog
    {
        private string oldBedName;
        private string newBedName;

        /// <summary>
        /// Ghi nhan giuong cu, giuong moi truoc khi luu. Khong co xac nhan, khoa tat hoac khong doi giuong thi bo qua.
        /// </summary>
        internal void Prepare(short? isConfirmedChangeBed, long treatmentId, long newBedId)
        {
            try
            {
                this.oldBedName = null;
                this.newBedName = null;
                if (!HisServiceReqCFG.DEFAULT_BED_BY_LAST_ASSIGNED || !isConfirmedChangeBed.HasValue || isConfirmedChangeBed.Value != Constant.IS_TRUE)
                {
                    return;
                }

                HIS_BED_LOG lastBedLog = new HisBedLogGet().GetLastAssignedInCurrentBedRoom(treatmentId);
                if (lastBedLog == null || lastBedLog.BED_ID == newBedId)
                {
                    return;
                }

                this.oldBedName = this.GetBedName(lastBedLog.BED_ID);
                this.newBedName = this.GetBedName(newBedId);
            }
            catch (Exception ex)
            {
                //Chi phuc vu ghi nhat ky, khong lam hong nghiep vu
                LogSystem.Error(ex);
                this.oldBedName = null;
                this.newBedName = null;
            }
        }

        /// <summary>
        /// Ghi nhat ky sau khi luu thanh cong
        /// </summary>
        internal void Run(string treatmentCode)
        {
            try
            {
                if (this.oldBedName == null || this.newBedName == null)
                {
                    return;
                }
                new EventLogGenerator(EventLog.Enum.HisBedLog_XacNhanChuyenGiuong, this.oldBedName, this.newBedName).TreatmentCode(treatmentCode).Run();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private string GetBedName(long bedId)
        {
            HIS_BED bed = HisBedCFG.DATA != null ? HisBedCFG.DATA.FirstOrDefault(o => o.ID == bedId) : null;
            if (bed == null)
            {
                bed = new MOS.MANAGER.HisBed.HisBedGet().GetById(bedId);
            }
            return bed != null ? bed.BED_NAME : "";
        }
    }
}
