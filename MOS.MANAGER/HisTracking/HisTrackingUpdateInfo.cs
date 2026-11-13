using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTracking
{
    partial class HisTrackingUpdateInfo: BusinessBase
    {
        private List<HIS_TRACKING> beforeUpdateHisTrackings = new List<HIS_TRACKING>();
        private static string FORMAT_EDIT = "{0}({1}=>{2})";

        internal HisTrackingUpdateInfo()
            : base()
        {
        }

        internal HisTrackingUpdateInfo(CommonParam paramUpdate)
            : base(paramUpdate)
        {
        }

        internal bool UpdateTrackingInfo(UpdateTrackingInfoSDO data, ref HIS_TRACKING resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTrackingCheck checker = new HisTrackingCheck(param);
                HIS_TRACKING raw = null;
                HIS_TREATMENT treatment = null;
                HisTreatmentCheck treatmentCheck = new HisTreatmentCheck(param);
                valid = valid && checker.IsValidId(data.TrackingId, ref raw);
                valid = valid && checker.ValiTrackingSheetOrder(data.SheetOrder, raw.SHEET_ORDER);
                valid = valid && treatmentCheck.VerifyId(raw.TREATMENT_ID, ref treatment);
                if (valid)
                {
                    List<string> eventLogService = null;
                    this.beforeUpdateHisTrackings.Add(raw);
                    raw.SHEET_ORDER = data.SheetOrder;

                    if (!DAOWorker.HisTrackingDAO.Update(raw))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTracking_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTracking that bai." + LogUtil.TraceData("raw", raw));
                    }
                    string eventLog = "";
                    ProcessEventLog(raw, data, eventLogService, ref eventLog);
                    new EventLogGenerator(EventLog.Enum.HisTracking_SuaToDieuTri, eventLog)
                        .TreatmentCode(treatment.TREATMENT_CODE)
                        .Run();

                    resultData = raw;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                this.RollbackData();
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private void ProcessEventLog(HIS_TRACKING raw, UpdateTrackingInfoSDO data, List<string> eventLogService, ref string eventLog)
        {
            try
            {
                List<string> editFields = new List<string>();
                if (IsDiffLong(raw.SHEET_ORDER, data.SheetOrder))
                {
                    string newValue = data.SheetOrder.HasValue ? data.SheetOrder.ToString() : null;
                    string oldValue = raw.SHEET_ORDER.HasValue ? raw.SHEET_ORDER.Value.ToString() : null;
                    string fieldName = LogCommonUtil.GetEventLogContent(LibraryEventLog.EventLog.Enum.HisTracking_SoPhieu);
                    editFields.Add(String.Format(FORMAT_EDIT, fieldName, oldValue, newValue));
                }

                if (IsNotNullOrEmpty(eventLogService))
                {
                    editFields.Add(string.Join(", ", eventLogService));
                }

                eventLog = String.Join(". ", editFields);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private static bool IsDiffLong(long? oldValue, long? newValue)
        {
            return (oldValue ?? -1) != (newValue ?? -1);
        }

        internal void RollbackData()
        {
            if (IsNotNullOrEmpty(this.beforeUpdateHisTrackings))
            {
                if (!new HisTrackingUpdate(param).UpdateList(this.beforeUpdateHisTrackings))
                {
                    LogSystem.Warn("Rollback du lieu HisTracking that bai, can kiem tra lai." + LogUtil.TraceData("beforeUpdateHisTrackings", this.beforeUpdateHisTrackings));
                }
            }
        }
    }
}
