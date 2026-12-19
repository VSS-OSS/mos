using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.Prescription.Subclinical.CreateByConfig
{
    /// <summary>
    /// Patient type of a medicine/material of the automatic expend prescription ("Ke tieu hao" of a subclinical service).
    /// Before, every line took the patient type of the service; a BHYT service with a medicine/material that BHYT does not
    /// pay (no BHYT group...) failed with "thieu thong tin nhom BHYT" and no prescription was created.
    /// With MOS.HIS_SERE_SERV.AUTO_EXPEND_PRES_PATIENT_TYPE_OPTION = 1 or 2, as the cabinet prescription does on the client
    /// (AssignPrescriptionPK, ChoosePatientTypeDefaultlService):
    /// - service not BHYT: the patient type of the service;
    /// - service BHYT and the medicine/material has the BHYT information: BHYT;
    /// - service BHYT and the medicine/material lacks it: hospital fee (option 1,
    ///   MOS.HIS_PATIENT_TYPE.PATIENT_TYPE_CODE.HOSPITAL_FEE) or service (option 2, ...PATIENT_TYPE_CODE.SERVICE).
    /// Other values of the key (default 0): unchanged, the patient type of the service.
    /// </summary>
    internal static class ExpendPatientTypeUtil
    {
        internal static long Choose(HIS_SERE_SERV parent, long? serviceId)
        {
            long parentPatientTypeId = parent.PATIENT_TYPE_ID;
            try
            {
                int option = HisSereServCFG.AUTO_EXPEND_PRES_PATIENT_TYPE_OPTION;
                if (option != 1 && option != 2) return parentPatientTypeId;
                if (parentPatientTypeId != HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT) return parentPatientTypeId;
                long otherId = option == 2 ? HisPatientTypeCFG.PATIENT_TYPE_ID__SERVICE : HisPatientTypeCFG.PATIENT_TYPE_ID__HOSPITAL_FEE;
                if (otherId <= 0 || !serviceId.HasValue) return parentPatientTypeId;
                V_HIS_SERVICE service = HisServiceCFG.DATA_VIEW != null ? HisServiceCFG.DATA_VIEW.Where(o => o.ID == serviceId.Value).FirstOrDefault() : null;
                if (service == null) return parentPatientTypeId;
                return HasBhytInfo(service) ? parentPatientTypeId : otherId;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return parentPatientTypeId;
            }
        }

        /// <summary>
        /// Same conditions as HisSereServPriceUtil.IsHasBhytInfo for a medicine or a material (the check that rejects a BHYT
        /// line), without messages. That check allows the off-list groups (VT_NDM, TH_NDM) for some card prefixes
        /// (ALLOW_ASSIGN_OFF_LIST...PREFIX), from the card number of the new line; in this flow the new line has no card
        /// number yet when its price is set (SereServProcessor), so the check never allows them here: neither does this one.
        /// </summary>
        private static bool HasBhytInfo(V_HIS_SERVICE service)
        {
            if (!service.HEIN_SERVICE_TYPE_ID.HasValue) return false;

            long heinServiceTypeId = service.HEIN_SERVICE_TYPE_ID.Value;
            if (service.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__VT)
            {
                return heinServiceTypeId == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__VT_TDM
                    || heinServiceTypeId == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__VT_TL
                    || heinServiceTypeId == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__VT_TT
                    || heinServiceTypeId == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__MAU
                    || heinServiceTypeId == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__CPM;
            }
            if (service.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC)
            {
                if (String.IsNullOrWhiteSpace(service.ACTIVE_INGR_BHYT_CODE)) return false;
                return heinServiceTypeId == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__TH_TDM
                    || heinServiceTypeId == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__TH_TL
                    || heinServiceTypeId == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__TH_UT
                    || heinServiceTypeId == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__MAU
                    || heinServiceTypeId == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__CPM;
            }
            return true;
        }
    }
}
