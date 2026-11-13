using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.CodeGenerator.HisTreatment;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisMediRecord;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Update
{
    class HisTreatmentInCode
    {
        /// <summary>
        /// Xu ly de set ma vao vien (ko thuc hien update vao DB)
        /// </summary>
        /// <param name="treatment"></param>
        /// <param name="departmentId">ID cua khoa ma ho so se duoc nhap vao</param>
        internal static void SetInCode(HIS_TREATMENT treatment, long clinicalInTime, long? departmentId, long? treatmentTypeId)
        {
            if (clinicalInTime <= 0)
            {
                throw new Exception("Thieu thong tin clinicalInTime");
            }

            //Neu cau hinh nhap so vao vien thu cong thi bo qua
            if (HisTreatmentCFG.IS_MANUAL_IN_CODE)
            {
                return;
            }

            //Lay 2 chu so cuoi cua nam
            string year = clinicalInTime.ToString().Substring(2, 2);

            string incode = getInCodeTreatment(treatment, treatmentTypeId, clinicalInTime);
            if (HisTreatmentCFG.IN_CODE_FORMAT_OPTION == (int)HisTreatmentCFG.InCodeFormatOption.OPTION1)
            {
                // Lay so nha vien theo thu tu
                if (HisTreatmentCFG.IS_ALLOW_IN_CODE_GENERATE_TYPE_OPTION)
                {
                    treatment.IN_CODE = !string.IsNullOrWhiteSpace(incode) ? incode : InCodeGenerator.GetInCode(year);
                }
                else
                {
                    treatment.IN_CODE = !string.IsNullOrWhiteSpace(incode) ? incode : InCodeGenerator.GetNext(year);
                }
                treatment.IN_CODE_SEED_CODE = year;
            }
            else if (HisTreatmentCFG.IN_CODE_FORMAT_OPTION == (int)HisTreatmentCFG.InCodeFormatOption.OPTION2
                || HisTreatmentCFG.IN_CODE_FORMAT_OPTION == (int)HisTreatmentCFG.InCodeFormatOption.OPTION3)
            {
                if (!departmentId.HasValue)
                {
                    throw new Exception("Thieu thong tin departmentId");
                }

                HIS_DEPARTMENT department = HisDepartmentCFG.DATA.Where(o => o.ID == departmentId.Value).FirstOrDefault();
                if (department == null)
                {
                    throw new Exception("Ko co thong tin department");
                }

                if (!treatmentTypeId.HasValue)
                {
                    throw new Exception("Thieu thong tin treatmentTypeId");
                }

                HIS_TREATMENT_TYPE treatmentType = HisTreatmentTypeCFG.DATA.Where(o => o.ID == treatmentTypeId.Value).FirstOrDefault();
                if (treatmentType == null)
                {
                    throw new Exception("Ko co thong tin treatmentType");
                }

                if (HisTreatmentCFG.IN_CODE_FORMAT_OPTION == (int)HisTreatmentCFG.InCodeFormatOption.OPTION3 && string.IsNullOrWhiteSpace(department.BHYT_CODE))
                {
                    throw new Exception("Khoa chua khai bao ma BHYT");
                }

                string departmentCode = HisTreatmentCFG.IN_CODE_FORMAT_OPTION == (int)HisTreatmentCFG.InCodeFormatOption.OPTION2 ? department.DEPARTMENT_CODE : department.BHYT_CODE;

                string seedCode = string.Format("{0}/{1}/{2}", departmentCode, treatmentType.TREATMENT_TYPE_CODE, year);

                // Lay so nha vien theo thu tu
                if (HisTreatmentCFG.IS_ALLOW_IN_CODE_GENERATE_TYPE_OPTION)
                {
                    treatment.IN_CODE = !string.IsNullOrWhiteSpace(incode) ? incode : InCodeGenerator.GetInCode(seedCode);
                }
                else
                {
                    treatment.IN_CODE = !string.IsNullOrWhiteSpace(incode) ? incode : InCodeGenerator.GetNext(seedCode);
                }
                treatment.IN_CODE_SEED_CODE = seedCode;
            }
            else if (HisTreatmentCFG.IN_CODE_FORMAT_OPTION == (int)HisTreatmentCFG.InCodeFormatOption.OPTION4)
            {
                if (!treatmentTypeId.HasValue)
                {
                    throw new Exception("Thieu thong tin treatmentTypeId");
                }
                HIS_TREATMENT_TYPE treatmentType = HisTreatmentTypeCFG.DATA.FirstOrDefault(o => o.ID == treatmentTypeId.Value);
                if(treatmentType == null)
                {
                    throw new Exception("Thieu thong tin treatmentType với ID" + treatmentTypeId.Value);
                }
                string seedCode = string.Format("{0}/{1}", treatmentType.TREATMENT_TYPE_CODE, year);
                treatment.IN_CODE = !string.IsNullOrWhiteSpace(incode) ? incode : InCodeGenerator.GetInCode(seedCode);
                treatment.IN_CODE_SEED_CODE = seedCode;
            }
            else if (HisTreatmentCFG.IN_CODE_FORMAT_OPTION == (int)HisTreatmentCFG.InCodeFormatOption.OPTION5)
            {
                if (!departmentId.HasValue)
                {
                    throw new Exception("Thieu thong tin departmentId");
                }

                HIS_DEPARTMENT department = HisDepartmentCFG.DATA.Where(o => o.ID == departmentId.Value).FirstOrDefault();
                if (department == null)
                {
                    throw new Exception("Ko co thong tin department");
                }

                if (!treatmentTypeId.HasValue)
                {
                    throw new Exception("Thieu thong tin treatmentTypeId");
                }

                HIS_TREATMENT_TYPE treatmentType = HisTreatmentTypeCFG.DATA.Where(o => o.ID == treatmentTypeId.Value).FirstOrDefault();
                if (treatmentType == null)
                {
                    throw new Exception("Ko co thong tin treatmentType");
                }

                string seedCode;

                if (treatment.IS_CAPD == Constant.IS_TRUE)
                {
                    seedCode = string.Format("{0}/{1}/CAPD/{2}", department.DEPARTMENT_CODE, treatmentType.TREATMENT_TYPE_CODE, year);
                }
                else
                {
                    seedCode = string.Format("{0}/{1}/{2}", department.DEPARTMENT_CODE, treatmentType.TREATMENT_TYPE_CODE, year);
                }
                treatment.IN_CODE = !string.IsNullOrWhiteSpace(incode) ? incode : InCodeGenerator.GetInCode(seedCode);
                treatment.IN_CODE_SEED_CODE = seedCode;
            }
        }

        private static string getInCodeTreatment(HIS_TREATMENT treatment, long? treatmentTypeId, long clinicalInTime)
        {
            if (!treatmentTypeId.HasValue
                || treatmentTypeId.Value != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU
                || !string.IsNullOrWhiteSpace(treatment.IN_CODE))
            {
                return null;
            }

            int option = HisTreatmentCFG.USE_OUTPATIENT_IN_CODE_BY_YEAR_OPTION;

            if (option == (int)HisTreatmentCFG.UseOutpatientInCodeByYearOption.BY_YEAR)
            {
                return GetInCodeByYear(treatment, clinicalInTime);
            }
            if (option == (int)HisTreatmentCFG.UseOutpatientInCodeByYearOption.BY_OPEN_MEDI_RECORD)
            {
                return GetInCodeByOpenMediRecord(treatment, clinicalInTime);
            }

            return null;
        }

        /// <summary>
        /// Nam nghiep vu cua dot dieu tri = nam BAT DAU DIEU TRI cua chinh dot do.
        /// Khong dung DateTime.Now: neu tao ho so ngay 31/12 cho dot bat dau 01/01 nam sau
        /// thi phai cap so vao vien theo nam sau, khong duoc dung lai so cua nam cu.
        /// </summary>
        private static int GetBusinessYear(long clinicalInTime)
        {
            string value = clinicalInTime.ToString();
            if (value.Length < 4)
            {
                throw new Exception("clinicalInTime khong hop le de xac dinh nam nghiep vu: " + clinicalInTime);
            }
            return int.Parse(value.Substring(0, 4));
        }

        private static string GetInCodeByYear(HIS_TREATMENT treatment, long clinicalInTime)
        {
            //Chi duoc dung lai so vao vien cua cac dot dieu tri TRONG CUNG NAM NGHIEP VU
            int year = GetBusinessYear(clinicalInTime);

            HisTreatmentFilterQuery filter = new HisTreatmentFilterQuery();
            filter.PATIENT_ID = treatment.PATIENT_ID;
            filter.TREATMENT_ID_OTHER = treatment.ID;
            filter.PROGRAM_ID = treatment.PROGRAM_ID;
            filter.TDL_TREATMENT_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU;
            //IN_DATE la time number 14 chu so (yyyyMMddHHmmss)
            filter.IN_DATE_FROM = long.Parse(string.Format("{0}0101000000", year));
            filter.IN_DATE_TO = long.Parse(string.Format("{0}1231235959", year));
            List<HIS_TREATMENT> lstTreatment = new HisTreatmentGet().Get(filter);
            if (lstTreatment != null && lstTreatment.Count > 0 && lstTreatment.Any(o => !string.IsNullOrWhiteSpace(o.IN_CODE)))
            {
                lstTreatment = lstTreatment.Where(o => !string.IsNullOrWhiteSpace(o.IN_CODE) && (treatment.PROGRAM_ID.HasValue || !o.PROGRAM_ID.HasValue)).ToList();
                if (lstTreatment != null && lstTreatment.Count > 0)
                {
                    return lstTreatment.OrderBy(o => o.IN_TIME).FirstOrDefault().IN_CODE;
                }
            }
            return null;
        }

        private static string GetInCodeByOpenMediRecord(HIS_TREATMENT treatment, long clinicalInTime)
        {
            if (!treatment.PROGRAM_ID.HasValue)
            {
                return null;
            }

            HisMediRecordFilterQuery mrFilter = new HisMediRecordFilterQuery();
            mrFilter.PATIENT_ID = treatment.PATIENT_ID;
            mrFilter.PROGRAM_ID = treatment.PROGRAM_ID.Value;
            mrFilter.IS_NOT_STORED__EQUAL = MOS.UTILITY.Constant.IS_TRUE;
            //Ho so "chua dong kho" cua nam truoc khong duoc dung cho dot dieu tri nam moi
            mrFilter.VIR_STORE_YEAR__EQUAL = GetBusinessYear(clinicalInTime);
            List<HIS_MEDI_RECORD> lstMr = new HisMediRecordGet().Get(mrFilter);
            if (lstMr == null || lstMr.Count == 0)
            {
                return null;
            }

            HIS_MEDI_RECORD mediRecord = lstMr.OrderBy(o => o.CREATE_TIME).FirstOrDefault();
            if (mediRecord == null)
            {
                return null;
            }

            HisTreatmentFilterQuery trFilter = new HisTreatmentFilterQuery();
            trFilter.MEDI_RECORD_ID = mediRecord.ID;
            trFilter.TDL_TREATMENT_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU;
            trFilter.TREATMENT_ID_OTHER = treatment.ID;
            List<HIS_TREATMENT> lstTreatment = new HisTreatmentGet().Get(trFilter);
            if (lstTreatment == null || lstTreatment.Count == 0)
            {
                return null;
            }

            lstTreatment = lstTreatment.Where(o => !string.IsNullOrWhiteSpace(o.IN_CODE)).ToList();
            if (lstTreatment.Count == 0)
            {
                return null;
            }

            return lstTreatment.OrderBy(o => o.IN_TIME).FirstOrDefault().IN_CODE;
        }

        internal static void FinishDB(HIS_TREATMENT treatment)
        {
            if (treatment != null && !string.IsNullOrWhiteSpace(treatment.IN_CODE))
            {
                InCodeGenerator.FinishUpdateDB(treatment.IN_CODE);
            }
        }
    }
}
