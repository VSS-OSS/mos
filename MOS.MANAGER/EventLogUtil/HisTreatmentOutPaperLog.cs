using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.EventLogUtil
{
    /// <summary>
    /// Event log (SDA_EVENT_LOG) for the separate discharge paper (HIS_TREATMENT_OUT_PAPER).
    /// </summary>
    class HisTreatmentOutPaperLog
    {
        private const string FORMAT_EDIT = "{0}: {1} => {2}";
        private const int MAX_VALUE_LENGTH = 200;

        /// <param name="before">null when the paper is created</param>
        internal static void Run(HIS_TREATMENT treatment, HIS_TREATMENT_OUT_PAPER before, HIS_TREATMENT_OUT_PAPER after)
        {
            try
            {
                if (treatment == null || after == null) return;

                List<string> editFields = new List<string>();
                AddIfDiff(editFields, EventLog.Enum.HisTreatment_PhuongPhapDieuTri, before != null ? before.TREATMENT_METHOD : null, after.TREATMENT_METHOD);
                AddIfDiff(editFields, EventLog.Enum.LoiDan, before != null ? before.ADVISE : null, after.ADVISE);
                AddIfDiff(editFields, EventLog.Enum.HisTreatment_QuaTrinhBenhLy, before != null ? before.CLINICAL_NOTE : null, after.CLINICAL_NOTE);
                AddIfDiff(editFields, EventLog.Enum.HisTreatment_GiaiPhauBenh, before != null ? before.SURGERY : null, after.SURGERY);
                AddIfDiff(editFields, EventLog.Enum.HisTreatment_KetQuaCamLamSang, before != null ? before.SUBCLINICAL_RESULT : null, after.SUBCLINICAL_RESULT);

                if (editFields.Count == 0) return;

                new EventLogGenerator(EventLog.Enum.HisTreatment_SuaGiayRaVien, String.Join(". ", editFields))
                    .TreatmentCode(treatment.TREATMENT_CODE)
                    .Run();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private static void AddIfDiff(List<string> editFields, EventLog.Enum fieldEnum, string oldValue, string newValue)
        {
            if ((oldValue ?? "") == (newValue ?? "")) return;
            string fieldName = LogCommonUtil.GetEventLogContent(fieldEnum);
            editFields.Add(String.Format(FORMAT_EDIT, fieldName, Shorten(oldValue), Shorten(newValue)));
        }

        private static string Shorten(string value)
        {
            if (String.IsNullOrEmpty(value)) return "";
            return value.Length > MAX_VALUE_LENGTH ? value.Substring(0, MAX_VALUE_LENGTH) + "..." : value;
        }
    }
}
