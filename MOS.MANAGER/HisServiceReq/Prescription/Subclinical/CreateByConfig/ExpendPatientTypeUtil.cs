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
    /// With MOS.HIS_SERE_SERV.AUTO_EXPEND_PRES_PATIENT_TYPE_OPTION = 1 or 2, by the patient type of the patient (the patient
    /// type alter applied at the instruction time), as the cabinet prescription does on the client (AssignPrescriptionPK,
    /// ChoosePatientTypeDefaultlService):
    /// - patient BHYT and the medicine/material has the BHYT information: BHYT, also when the service is not BHYT
    ///   (only while the BHYT card is valid at the instruction time: a BHYT line would be refused otherwise);
    /// - patient BHYT and the medicine/material lacks it: when the service is BHYT, hospital fee (option 1,
    ///   MOS.HIS_PATIENT_TYPE.PATIENT_TYPE_CODE.HOSPITAL_FEE) or service (option 2, ...PATIENT_TYPE_CODE.SERVICE);
    ///   when the service is not BHYT, the patient type of the service (already allowed for this patient);
    /// - patient not BHYT: the patient type of the service, never BHYT (as before).
    /// Other values of the key (default 0): unchanged, the patient type of the service.
    /// </summary>
    internal static class ExpendPatientTypeUtil
    {
        /// <summary>True when the key asks for the patient type by line (1 or 2): the caller then loads the patient type alter of the patient.</summary>
        internal static bool IsByPatient
        {
            get
            {
                int option = HisSereServCFG.AUTO_EXPEND_PRES_PATIENT_TYPE_OPTION;
                return option == 1 || option == 2;
            }
        }

        /// <param name="parent">The service the expend prescription belongs to</param>
        /// <param name="serviceId">SERVICE_ID of the medicine/material type</param>
        /// <param name="patientTypeAlter">Patient type alter of the patient applied at the instruction time (null: not loaded or none)</param>
        /// <param name="instructionTime">Instruction time of the expend prescription</param>
        internal static long Choose(HIS_SERE_SERV parent, long? serviceId, HIS_PATIENT_TYPE_ALTER patientTypeAlter, long instructionTime)
        {
            long parentPatientTypeId = parent.PATIENT_TYPE_ID;
            try
            {
                int option = HisSereServCFG.AUTO_EXPEND_PRES_PATIENT_TYPE_OPTION;
                if (option != 1 && option != 2) return parentPatientTypeId;
                long bhytId = HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT;
                //No patient type alter, or patient not BHYT: as before, by the service
                if (patientTypeAlter == null || patientTypeAlter.PATIENT_TYPE_ID != bhytId) return parentPatientTypeId;
                if (!serviceId.HasValue) return parentPatientTypeId;
                V_HIS_SERVICE service = HisServiceCFG.DATA_VIEW != null ? HisServiceCFG.DATA_VIEW.Where(o => o.ID == serviceId.Value).FirstOrDefault() : null;
                if (service == null) return parentPatientTypeId;

                bool isParentBhyt = parentPatientTypeId == bhytId;
                if (HasBhytInfo(service))
                {
                    if (isParentBhyt) return bhytId;
                    return IsBhytCardValid(patientTypeAlter, instructionTime) ? bhytId : parentPatientTypeId;
                }
                //Lacks the BHYT information: a service that is not BHYT already has a patient type allowed for this patient
                if (!isParentBhyt) return parentPatientTypeId;
                long otherId = option == 2 ? HisPatientTypeCFG.PATIENT_TYPE_ID__SERVICE : HisPatientTypeCFG.PATIENT_TYPE_ID__HOSPITAL_FEE;
                return otherId > 0 ? otherId : parentPatientTypeId;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return parentPatientTypeId;
            }
        }

        /// <summary>
        /// Same conditions as HisSereServCheck.IsAllowUsingPatientType for a BHYT line (card dates around the instruction
        /// date, with the days allowed over the card for inpatients), without messages.
        /// </summary>
        private static bool IsBhytCardValid(HIS_PATIENT_TYPE_ALTER pta, long instructionTime)
        {
            try
            {
                if (pta.IS_NO_CHECK_EXPIRE.HasValue && pta.IS_NO_CHECK_EXPIRE == MOS.UTILITY.Constant.IS_TRUE) return true;
                if (!pta.HEIN_CARD_FROM_TIME.HasValue || !pta.HEIN_CARD_TO_TIME.HasValue) return false;
                int exceedDayAllow = pta.TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU || pta.TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTBANNGAY ? HisHeinBhytCFG.EXCEED_DAY_ALLOW_FOR_IN_PATIENT : 0;
                DateTime toTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(pta.HEIN_CARD_TO_TIME.Value).Value.AddDays(exceedDayAllow);
                long toTimeNum = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(toTime).Value;
                long? heinCardFromDate = Inventec.Common.DateTime.Get.StartDay(pta.HEIN_CARD_FROM_TIME.Value);
                long? heinCardToDate = Inventec.Common.DateTime.Get.StartDay(toTimeNum);
                long? instructionDate = Inventec.Common.DateTime.Get.StartDay(instructionTime);
                return !(heinCardFromDate > instructionDate || heinCardToDate < instructionDate);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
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
