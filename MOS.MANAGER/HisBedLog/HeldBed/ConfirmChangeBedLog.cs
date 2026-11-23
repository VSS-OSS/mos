using System;
using System.Linq;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisBed;

namespace MOS.MANAGER.HisBedLog.HeldBed
{
    internal class ConfirmChangeBedLog
    {
        private string oldBedName;

        private string newBedName;

        internal void Prepare(short? isConfirmedChangeBed, long treatmentId, long newBedId)
        {
            try
            {
                oldBedName = null;
                newBedName = null;
                if (HisServiceReqCFG.DEFAULT_BED_BY_LAST_ASSIGNED && isConfirmedChangeBed.HasValue && isConfirmedChangeBed.Value == 1)
                {
                    HIS_BED_LOG lastAssignedInCurrentBedRoom = new HisBedLogGet().GetLastAssignedInCurrentBedRoom(treatmentId);
                    if (lastAssignedInCurrentBedRoom != null && lastAssignedInCurrentBedRoom.BED_ID != newBedId)
                    {
                        oldBedName = GetBedName(lastAssignedInCurrentBedRoom.BED_ID);
                        newBedName = GetBedName(newBedId);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                oldBedName = null;
                newBedName = null;
            }
        }

        internal void Run(string treatmentCode)
        {
            try
            {
                if (oldBedName != null && newBedName != null)
                {
                    new EventLogGenerator(EventLog.Enum.HisBedLog_XacNhanChuyenGiuong, oldBedName, newBedName).TreatmentCode(treatmentCode).Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private string GetBedName(long bedId)
        {
            HIS_BED hIS_BED = ((HisBedCFG.DATA != null) ? HisBedCFG.DATA.FirstOrDefault((HIS_BED o) => o.ID == bedId) : null);
            if (hIS_BED == null)
            {
                hIS_BED = new HisBedGet().GetById(bedId);
            }
            return (hIS_BED != null) ? hIS_BED.BED_NAME : "";
        }
    }
}
