using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryHein.Bhyt;
using MOS.LibraryHein.Bhyt.HeinHasBirthCertificate;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisMediRecordType;
using MOS.MANAGER.HisPatient;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisBaby.CreateTreatment
{
    /// <summary>
    /// TK-751: build the register data (patient, inpatient treatment, patient type) of a newborn,
    /// following the rules of the desktop screen (frmInfantInformation BuildBabyProfile)
    /// </summary>
    class HisBabyProfileBuilder : BusinessBase
    {
        //"CON BA " - name prefix when the baby has no name yet
        private const string NO_NAME_PREFIX = "CON B\u00C0 ";
        //"Me" - relative type of the mother
        private const string RELATIVE_TYPE_MOTHER = "M\u1EB9";
        //"Tao tu dong tu thong tin tre so sinh, ho so me {0}"
        private const string NOTE_FORMAT = "T\u1EA1o t\u1EF1 \u0111\u1ED9ng t\u1EEB th\u00F4ng tin tr\u1EBB s\u01A1 sinh, h\u1ED3 s\u01A1 m\u1EB9 {0}";
        //", giay chung sinh so {0}"
        private const string NOTE_BIRTH_CERT_FORMAT = ", gi\u1EA5y ch\u1EE9ng sinh s\u1ED1 {0}";

        internal HisBabyProfileBuilder()
            : base()
        {
        }

        internal HisBabyProfileBuilder(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Build the data for HisPatientRegister.RegisterProfile. Return null (with message) when it cannot be built.
        /// </summary>
        internal HisPatientProfileSDO Build(HisBabyCreateTreatmentSDO data, HIS_BABY baby, HIS_TREATMENT motherTreatment, HIS_PATIENT mother, long departmentId, V_HIS_ROOM requestRoom)
        {
            HisPatientProfileSDO result = null;
            try
            {
                HIS_PATIENT patient = this.BuildPatient(baby, motherTreatment, mother);

                HIS_PATIENT_TYPE_ALTER pta = this.BuildPatientTypeAlter(baby, patient, requestRoom);
                if (pta == null)
                {
                    return null;
                }

                HIS_TREATMENT treatment = new HIS_TREATMENT();
                treatment.MEDI_RECORD_TYPE_ID = this.GetMediRecordTypeId();
                if (!String.IsNullOrWhiteSpace(data.InCode))
                {
                    //Only when the hospital enters the in-code manually; RegisterProfile checks it (IsValidInCode)
                    treatment.IN_CODE = data.InCode.Trim();
                }

                result = new HisPatientProfileSDO();
                result.HisPatient = patient;
                result.HisTreatment = treatment;
                result.HisPatientTypeAlter = pta;
                result.DepartmentId = departmentId;
                result.TreatmentTime = baby.BORN_TIME.Value;
                result.RequestRoomId = data.RequestRoomId;
                result.ProvinceCode = patient.PROVINCE_CODE;
                result.DistrictCode = patient.DISTRICT_CODE;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        private HIS_PATIENT BuildPatient(HIS_BABY baby, HIS_TREATMENT motherTreatment, HIS_PATIENT mother)
        {
            HIS_PATIENT patient = new HIS_PATIENT();

            string motherName = mother != null && !String.IsNullOrWhiteSpace(mother.VIR_PATIENT_NAME) ? mother.VIR_PATIENT_NAME : motherTreatment.TDL_PATIENT_NAME;
            string fullName = !String.IsNullOrWhiteSpace(baby.BABY_NAME) ? baby.BABY_NAME : NO_NAME_PREFIX + (motherName ?? "");
            fullName = (HisPatientUtil.NormalizeName(fullName) ?? "").ToUpper();
            int lastSpace = fullName.LastIndexOf(' ');
            if (lastSpace > 0)
            {
                patient.LAST_NAME = fullName.Substring(0, lastSpace);
                patient.FIRST_NAME = fullName.Substring(lastSpace + 1);
            }
            else
            {
                patient.FIRST_NAME = fullName;
            }

            patient.DOB = baby.BORN_TIME.Value;
            patient.GENDER_ID = baby.GENDER_ID.Value;

            //Ethnic of the baby, empty -> of the mother. Nationality of the mother
            if (!String.IsNullOrWhiteSpace(baby.ETHNIC_CODE) || !String.IsNullOrWhiteSpace(baby.ETHNIC_NAME))
            {
                patient.ETHNIC_CODE = baby.ETHNIC_CODE;
                patient.ETHNIC_NAME = baby.ETHNIC_NAME;
            }
            else if (mother != null)
            {
                patient.ETHNIC_CODE = mother.ETHNIC_CODE;
                patient.ETHNIC_NAME = mother.ETHNIC_NAME;
            }

            patient.FATHER_NAME = baby.FATHER_NAME;
            patient.NOTE = String.Format(NOTE_FORMAT, motherTreatment.TREATMENT_CODE)
                + (baby.BIRTH_CERT_NUM.HasValue ? String.Format(NOTE_BIRTH_CERT_FORMAT, baby.BIRTH_CERT_NUM.Value) : "");

            if (mother != null)
            {
                patient.NATIONAL_CODE = mother.NATIONAL_CODE;
                patient.NATIONAL_NAME = mother.NATIONAL_NAME;
                patient.MPS_NATIONAL_CODE = mother.MPS_NATIONAL_CODE;

                //Address: current address of the mother, none -> permanent address
                bool hasCurrentAddress = !String.IsNullOrWhiteSpace(mother.HT_PROVINCE_CODE) || !String.IsNullOrWhiteSpace(mother.HT_ADDRESS);
                if (hasCurrentAddress)
                {
                    patient.PROVINCE_CODE = mother.HT_PROVINCE_CODE;
                    patient.PROVINCE_NAME = mother.HT_PROVINCE_NAME;
                    patient.DISTRICT_CODE = mother.HT_DISTRICT_CODE;
                    patient.DISTRICT_NAME = mother.HT_DISTRICT_NAME;
                    patient.COMMUNE_CODE = mother.HT_COMMUNE_CODE;
                    patient.COMMUNE_NAME = mother.HT_COMMUNE_NAME;
                    patient.ADDRESS = mother.HT_ADDRESS;
                }
                else
                {
                    patient.PROVINCE_CODE = mother.PROVINCE_CODE;
                    patient.PROVINCE_NAME = mother.PROVINCE_NAME;
                    patient.DISTRICT_CODE = mother.DISTRICT_CODE;
                    patient.DISTRICT_NAME = mother.DISTRICT_NAME;
                    patient.COMMUNE_CODE = mother.COMMUNE_CODE;
                    patient.COMMUNE_NAME = mother.COMMUNE_NAME;
                    patient.ADDRESS = mother.ADDRESS;
                }
                patient.HT_PROVINCE_CODE = mother.HT_PROVINCE_CODE;
                patient.HT_PROVINCE_NAME = mother.HT_PROVINCE_NAME;
                patient.HT_DISTRICT_CODE = mother.HT_DISTRICT_CODE;
                patient.HT_DISTRICT_NAME = mother.HT_DISTRICT_NAME;
                patient.HT_COMMUNE_CODE = mother.HT_COMMUNE_CODE;
                patient.HT_COMMUNE_NAME = mother.HT_COMMUNE_NAME;
                patient.HT_ADDRESS = mother.HT_ADDRESS;

                //Mother and relative (= mother): name, identity number, phone
                string motherIdentity = !String.IsNullOrWhiteSpace(mother.CCCD_NUMBER) ? mother.CCCD_NUMBER
                    : (!String.IsNullOrWhiteSpace(mother.CMND_NUMBER) ? mother.CMND_NUMBER : mother.PASSPORT_NUMBER);
                string motherPhone = !String.IsNullOrWhiteSpace(mother.MOBILE) ? mother.MOBILE : mother.PHONE;
                patient.MOTHER_NAME = motherName;
                patient.RELATIVE_TYPE = RELATIVE_TYPE_MOTHER;
                patient.RELATIVE_NAME = motherName;
                patient.RELATIVE_CMND_NUMBER = motherIdentity;
                patient.RELATIVE_MOBILE = motherPhone;
                patient.RELATIVE_PHONE = mother.PHONE;
                patient.RELATIVE_ADDRESS = mother.VIR_ADDRESS;
            }
            else
            {
                patient.MOTHER_NAME = motherName;
            }
            return patient;
        }

        /// <summary>
        /// Inpatient. Baby has a temporary card (HEIN_CARD_NUMBER_TMP) -> BHYT with that card number,
        /// other card data built like the card MOS generates for a child with a birth certificate
        /// (HAS_BIRTH_CERTIFICATE = C: from = birth time, KCBBD by province, right route). Pending BA confirmation.
        /// No temporary card -> patient type of key ...AutoCreateTreatment.PatientTypeCode.
        /// </summary>
        private HIS_PATIENT_TYPE_ALTER BuildPatientTypeAlter(HIS_BABY baby, HIS_PATIENT patient, V_HIS_ROOM requestRoom)
        {
            HIS_PATIENT_TYPE_ALTER pta = new HIS_PATIENT_TYPE_ALTER();
            pta.TREATMENT_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU;

            if (!String.IsNullOrWhiteSpace(baby.HEIN_CARD_NUMBER_TMP))
            {
                //KCBBD of a child card is taken by province: the address copied from the mother must have one
                if (String.IsNullOrWhiteSpace(patient.PROVINCE_CODE))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisBaby_DiaChiMeChuaCoTinhKhongLapDuocThe, baby.HEIN_CARD_NUMBER_TMP.Trim());
                    return null;
                }
                HIS_BRANCH branch =HisBranchCFG.DATA != null ? HisBranchCFG.DATA.FirstOrDefault(o => o.ID == requestRoom.BRANCH_ID) : null;
                BhytPatientTypeData card = new BhytPatientTypeData();
                card.HAS_BIRTH_CERTIFICATE = HeinHasBirthCertificateCode.TRUE;
                DateTime dob = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(patient.DOB) ?? DateTime.MinValue;
                bool built = branch != null && card.UpdateInCaseOfHavingBirthCertificate(new List<string>(), dob,
                    patient.DISTRICT_CODE, patient.DISTRICT_NAME, patient.PROVINCE_CODE, patient.PROVINCE_NAME,
                    patient.COMMUNE_NAME, patient.ADDRESS, branch.HEIN_LEVEL_CODE);
                if (!built)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisPatientTypeAlter_ThieuThongTinTheBhyt);
                    LogSystem.Warn("Khong lap duoc doi tuong BHYT tu the tam cua tre (chi nhanh cua phong yeu cau khong co tuyen hop le). BABY_ID=" + baby.ID);
                    return null;
                }
                pta.PATIENT_TYPE_ID = HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT;
                pta.HEIN_CARD_NUMBER = baby.HEIN_CARD_NUMBER_TMP.Trim();
                pta.HAS_BIRTH_CERTIFICATE = card.HAS_BIRTH_CERTIFICATE;
                pta.HEIN_CARD_FROM_TIME = card.HEIN_CARD_FROM_TIME;
                pta.HEIN_CARD_TO_TIME = card.HEIN_CARD_TO_TIME;
                pta.HEIN_MEDI_ORG_CODE = card.HEIN_MEDI_ORG_CODE;
                pta.HEIN_MEDI_ORG_NAME = card.HEIN_MEDI_ORG_NAME;
                pta.LEVEL_CODE = card.LEVEL_CODE;
                pta.RIGHT_ROUTE_CODE = card.RIGHT_ROUTE_CODE;
                pta.JOIN_5_YEAR = card.JOIN_5_YEAR;
                pta.PAID_6_MONTH = card.PAID_6_MONTH;
                pta.ADDRESS = this.BuildCardAddress(patient);
                return pta;
            }

            string patientTypeCode = HisBabyCFG.AUTO_CREATE_TREATMENT_PATIENT_TYPE_CODE;
            HIS_PATIENT_TYPE patientType = !String.IsNullOrWhiteSpace(patientTypeCode) && HisPatientTypeCFG.DATA != null
                ? HisPatientTypeCFG.DATA.FirstOrDefault(o => o.PATIENT_TYPE_CODE == patientTypeCode)
                : null;
            if (patientType == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisBaby_ChuaCauHinhDoiTuongHoSoTre, patientTypeCode);
                return null;
            }
            pta.PATIENT_TYPE_ID = patientType.ID;
            return pta;
        }

        /// <summary>
        /// Card address "address - commune - district - province" like BhytPatientTypeData builds it,
        /// skipping empty parts (two-level addresses have no district).
        /// </summary>
        private string BuildCardAddress(HIS_PATIENT patient)
        {
            List<string> parts = new List<string>() { patient.ADDRESS, patient.COMMUNE_NAME, patient.DISTRICT_NAME, patient.PROVINCE_NAME };
            return String.Join(" - ", parts.Where(o => !String.IsNullOrWhiteSpace(o)).Select(o => o.Trim()));
        }

        private long? GetMediRecordTypeId()
        {
            string code = HisBabyCFG.AUTO_CREATE_TREATMENT_MEDI_RECORD_TYPE_CODE;
            if (String.IsNullOrWhiteSpace(code))
            {
                return null;
            }
            HIS_MEDI_RECORD_TYPE mediRecordType = new HisMediRecordTypeGet().GetByCode(code);
            if (mediRecordType == null)
            {
                LogSystem.Warn("Ma loai benh an trong khoa HIS.Desktop.Plugins.InfantInformation.AutoCreateTreatment.MediRecordTypeCode khong ton tai: " + code);
                return null;
            }
            return mediRecordType.ID;
        }
    }
}
