using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    public class BabySyncInfo
    {
        public string HeinMediOrgCode { get; set; }
        public string User { get; set; }
        public string Password { get; set; }
        public string Url { get; set; }
        public string CertificateLink { get; set; }
        public string CertificatePass { get; set; }
    }

    class HisBabyCFG
    {
        private const string CONNECTION_INFO_CFG = "MOS.HIS_BABY.CONNECTION_INFO";

        //TK-751: shared with the desktop screen "Thong tin tre so sinh" (HIS.Desktop.Plugins.InfantInformation),
        //so the hospital only sets them once
        private const string IS_AUTO_CREATE_TREATMENT_CFG = "HIS.Desktop.Plugins.InfantInformation.IsAutoCreateTreatment";
        private const string AUTO_CREATE_TREATMENT_PATIENT_TYPE_CODE_CFG = "HIS.Desktop.Plugins.InfantInformation.AutoCreateTreatment.PatientTypeCode";
        private const string AUTO_CREATE_TREATMENT_MEDI_RECORD_TYPE_CODE_CFG = "HIS.Desktop.Plugins.InfantInformation.AutoCreateTreatment.MediRecordTypeCode";

        /// <summary>
        /// TK-751: ACS control "Tao ho so tre so sinh" (api/HisBaby/CreateTreatment)
        /// </summary>
        public const string ControlCode_CreateBabyTreatment = "HIS000067";

        private static bool? isAutoCreateTreatment;
        /// <summary>
        /// 1: allow creating the inpatient treatment of a newborn from HIS_BABY (api/HisBaby/CreateTreatment)
        /// </summary>
        public static bool IS_AUTO_CREATE_TREATMENT
        {
            get
            {
                if (!isAutoCreateTreatment.HasValue)
                {
                    isAutoCreateTreatment = ConfigUtil.GetStrConfig(IS_AUTO_CREATE_TREATMENT_CFG) == "1";
                }
                return isAutoCreateTreatment.Value;
            }
        }

        private static string autoCreateTreatmentPatientTypeCode;
        /// <summary>
        /// Patient type code of the newborn treatment when the baby has no temporary BHYT card
        /// </summary>
        public static string AUTO_CREATE_TREATMENT_PATIENT_TYPE_CODE
        {
            get
            {
                if (autoCreateTreatmentPatientTypeCode == null)
                {
                    autoCreateTreatmentPatientTypeCode = (ConfigUtil.GetStrConfig(AUTO_CREATE_TREATMENT_PATIENT_TYPE_CODE_CFG) ?? "").Trim();
                }
                return autoCreateTreatmentPatientTypeCode;
            }
        }

        private static string autoCreateTreatmentMediRecordTypeCode;
        /// <summary>
        /// Medi record type code of the newborn treatment (empty = not set)
        /// </summary>
        public static string AUTO_CREATE_TREATMENT_MEDI_RECORD_TYPE_CODE
        {
            get
            {
                if (autoCreateTreatmentMediRecordTypeCode == null)
                {
                    autoCreateTreatmentMediRecordTypeCode = (ConfigUtil.GetStrConfig(AUTO_CREATE_TREATMENT_MEDI_RECORD_TYPE_CODE_CFG) ?? "").Trim();
                }
                return autoCreateTreatmentMediRecordTypeCode;
            }
        }

        private static List<BabySyncInfo> babySyncInfo;
        public static List<BabySyncInfo> BABY_SYNC_INFO
        {
            get
            {
                if (babySyncInfo == null)
                {
                    babySyncInfo = GetByKey(CONNECTION_INFO_CFG);
                }
                return babySyncInfo;
            }
            set
            {
                babySyncInfo = value;
            }
        }

        private static List<BabySyncInfo> GetByKey(string code)
        {
            List<BabySyncInfo> result = new List<BabySyncInfo>();
            try
            {
                new List<BabySyncInfo>();
                string data = ConfigUtil.GetStrConfig(code);
                if (!string.IsNullOrWhiteSpace(data))
                {
                    string[] branchGroup = data.Split('|');
                    foreach (var item in branchGroup)
                    {
                        string[] sp = item.Split(';');
                        if (sp.Length > 4)
                        {
                            BabySyncInfo info = new BabySyncInfo();
                            info.HeinMediOrgCode = sp[0];
                            info.User = sp[1];
                            info.Password = sp[2];
                            info.Url = sp[3];
                            if (sp.Length > 4)
                            {
                                info.CertificateLink = sp[4];
                            }
                            if (sp.Length > 5)
                            {
                                info.CertificatePass = sp[5];
                            }

                            result.Add(info);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = new List<BabySyncInfo>();
            }

            return result;
        }

        public static void Reload()
        {
            try
            {
                babySyncInfo = GetByKey(CONNECTION_INFO_CFG);
                isAutoCreateTreatment = ConfigUtil.GetStrConfig(IS_AUTO_CREATE_TREATMENT_CFG) == "1";
                autoCreateTreatmentPatientTypeCode = (ConfigUtil.GetStrConfig(AUTO_CREATE_TREATMENT_PATIENT_TYPE_CODE_CFG) ?? "").Trim();
                autoCreateTreatmentMediRecordTypeCode = (ConfigUtil.GetStrConfig(AUTO_CREATE_TREATMENT_MEDI_RECORD_TYPE_CODE_CFG) ?? "").Trim();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
