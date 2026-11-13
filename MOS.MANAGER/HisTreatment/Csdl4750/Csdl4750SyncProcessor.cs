using Inventec.Common.Logging;
using Inventec.Fss.Client;
using Inventec.Fss.Utility;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTreatment.Xml;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Csdl4750
{
    /// <summary>
    /// Xu ly dong bo du lieu len cong CSDL 4750 (3 su kien: check-in tiep nhan, bat dau kham, ket thuc dieu tri)
    /// Ten truong va ma hoa gia tri theo tai lieu "API KCB Document 4750 v2"
    /// Toan bo loi cua tien trinh nay KHONG duoc chan nghiep vu goc: chi ghi log + ghi trang thai vao HIS_TREATMENT
    /// </summary>
    public class Csdl4750SyncProcessor : BusinessBase
    {
        /// <summary>
        /// TRANG_THAI: 1 - da tiep nhan ho so, 2 - dang kham benh
        /// </summary>
        private const int TRANG_THAI__DA_TIEP_NHAN = 1;
        private const int TRANG_THAI__DANG_KHAM = 2;

        /// <summary>
        /// MA_LOAI_KCB: 1 - Kham benh, 2 - DT Noi tru, 3 - DT Ngoai tru
        /// </summary>
        private const int MA_LOAI_KCB__KHAM_BENH = 1;
        private const int MA_LOAI_KCB__NOI_TRU = 2;
        private const int MA_LOAI_KCB__NGOAI_TRU = 3;

        /// <summary>
        /// GIOI_TINH: 1 - Nam, 2 - Nu, 3 - Chua xac dinh
        /// </summary>
        private const int GIOI_TINH__NAM = 1;
        private const int GIOI_TINH__NU = 2;
        private const int GIOI_TINH__CHUA_XAC_DINH = 3;

        #region Su kien check-in tiep nhan

        /// <summary>
        /// Dong bo check-in sau khi tiep don/tiep nhan nhap vien - nhap khoa thanh cong
        /// </summary>
        /// <param name="onlyIfNotSuccess">true khi goi tu tien trinh nen day lai (bo qua ho so da gui thanh cong)</param>
        public void SyncCheckIn(HIS_TREATMENT treatment, bool onlyIfNotSuccess = false)
        {
            try
            {
                if (treatment == null) return;

                if (onlyIfNotSuccess && treatment.CSDL4750_CHECKIN_RESULT == (short)Csdl4750ResultOption.SUCCESS)
                {
                    return;
                }

                Csdl4750ConnectionADO connection = null;
                HIS_BRANCH branch = null;
                if (!this.IsEnable(treatment, ref connection, ref branch))
                {
                    return;
                }

                string messageError = null;
                Dictionary<string, object> data = this.BuildCheckInData(treatment, branch, ref messageError);
                if (data == null)
                {
                    this.UpdateResult(Csdl4750EventType.CHECK_IN, treatment.ID, Csdl4750ResultOption.FAIL, messageError);
                    return;
                }

                Csdl4750SyncResultADO result = new Csdl4750ApiClient().Send(treatment.BRANCH_ID, connection, Csdl4750EventType.CHECK_IN, data);
                if (result.Success)
                {
                    LogSystem.Info(string.Format("CSDL 4750 dong bo check-in THANH CONG. Ma dieu tri: {0}", treatment.TREATMENT_CODE));
                }
                else
                {
                    LogSystem.Error(string.Format("CSDL 4750 dong bo check-in THAT BAI. Ma dieu tri: {0}. Loi: {1}", treatment.TREATMENT_CODE, result.Message));
                }
                this.UpdateResult(Csdl4750EventType.CHECK_IN, treatment.ID,
                    result.Success ? Csdl4750ResultOption.SUCCESS : Csdl4750ResultOption.FAIL, result.Message);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        #endregion

        #region Su kien bat dau kham

        /// <summary>
        /// Dong bo trang thai "dang kham benh" sau khi bat dau xu ly y lenh kham ngoai tru
        /// </summary>
        public void SyncExam(HIS_TREATMENT treatment, bool onlyIfNotSuccess = false)
        {
            try
            {
                if (treatment == null) return;

                if (onlyIfNotSuccess && treatment.CSDL4750_EXAM_RESULT == (short)Csdl4750ResultOption.SUCCESS)
                {
                    return;
                }

                //Chi ap dung cho kham benh ngoai tru, khong dung cho dieu tri noi tru
                if (!this.IsOutPatientExam(treatment))
                {
                    return;
                }

                Csdl4750ConnectionADO connection = null;
                HIS_BRANCH branch = null;
                if (!this.IsEnable(treatment, ref connection, ref branch))
                {
                    return;
                }

                string messageError = null;
                Dictionary<string, object> data = this.BuildExamData(treatment, branch, ref messageError);
                if (data == null)
                {
                    this.UpdateResult(Csdl4750EventType.EXAM, treatment.ID, Csdl4750ResultOption.FAIL, messageError);
                    return;
                }

                Csdl4750SyncResultADO result = new Csdl4750ApiClient().Send(treatment.BRANCH_ID, connection, Csdl4750EventType.EXAM, data);
                if (result.Success)
                {
                    LogSystem.Info(string.Format("CSDL 4750 dong bo bat dau kham THANH CONG. Ma dieu tri: {0}", treatment.TREATMENT_CODE));
                }
                else
                {
                    LogSystem.Error(string.Format("CSDL 4750 dong bo bat dau kham THAT BAI. Ma dieu tri: {0}. Loi: {1}", treatment.TREATMENT_CODE, result.Message));
                }
                this.UpdateResult(Csdl4750EventType.EXAM, treatment.ID,
                    result.Success ? Csdl4750ResultOption.SUCCESS : Csdl4750ResultOption.FAIL, result.Message);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        #endregion

        #region Dieu kien va du lieu

        /// <summary>
        /// Kiem tra dieu kien bat lien thong: config bat + chi nhanh co thong tin ket noi + doi tuong benh nhan ap dung
        /// Loi cau hinh chi ghi log, khong ghi trang thai loi (khong lam nhieu du lieu nghiep vu)
        /// </summary>
        private bool IsEnable(HIS_TREATMENT treatment, ref Csdl4750ConnectionADO connection, ref HIS_BRANCH branch)
        {
            if (!HisCsdl4750CFG.IS_AUTO_SYNC)
            {
                return false;
            }

            branch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == treatment.BRANCH_ID);
            if (branch == null)
            {
                LogSystem.Warn("CSDL 4750: khong xac dinh duoc chi nhanh cua ho so " + treatment.TREATMENT_CODE);
                return false;
            }

            connection = Csdl4750ConnectionADO.Parse(HisCsdl4750CFG.ConnectionInfo(treatment.BRANCH_ID));
            if (connection == null)
            {
                LogSystem.Warn("CSDL 4750: chi nhanh chua co thong tin ket noi hop le (HIS.CSDL_4750.CONNECTION_INFO), bo qua dong bo");
                return false;
            }

            List<long> patientTypeIds = HisCsdl4750CFG.PATIENT_TYPE_IDs;
            if (patientTypeIds != null && patientTypeIds.Count > 0)
            {
                if (!treatment.TDL_PATIENT_TYPE_ID.HasValue || !patientTypeIds.Contains(treatment.TDL_PATIENT_TYPE_ID.Value))
                {
                    LogSystem.Info("CSDL 4750: doi tuong benh nhan khong thuoc dien ap dung, bo qua ho so " + treatment.TREATMENT_CODE);
                    return false;
                }
            }

            return true;
        }

        private bool IsOutPatientExam(HIS_TREATMENT treatment)
        {
            return treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM
                || treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU
                || treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTBANNGAY;
        }

        /// <summary>
        /// MA_LOAI_KCB: noi tru = 2, ngoai tru = 3, con lai (kham benh) = 1
        /// </summary>
        private int GetMaLoaiKcb(HIS_TREATMENT treatment)
        {
            if (treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU)
            {
                return MA_LOAI_KCB__NOI_TRU;
            }
            if (treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU
                || treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTBANNGAY)
            {
                return MA_LOAI_KCB__NGOAI_TRU;
            }
            return MA_LOAI_KCB__KHAM_BENH;
        }

        /// <summary>
        /// Du lieu su kien check-in (14 truong theo muc 4.2 tai lieu)
        /// Tra ve null neu thieu truong bat buoc (khi do ghi trang thai loi kem mo ta)
        /// </summary>
        private Dictionary<string, object> BuildCheckInData(HIS_TREATMENT treatment, HIS_BRANCH branch, ref string messageError)
        {
            if (!this.IsValidRequireField(treatment, branch, ref messageError))
            {
                return null;
            }

            Dictionary<string, object> result = new Dictionary<string, object>();
            result.Add("MA_LK", treatment.TREATMENT_CODE);
            result.Add("MA_CSKCB", branch.HEIN_MEDI_ORG_CODE);
            result.Add("HO_TEN", treatment.TDL_PATIENT_NAME);
            result.Add("NGAY_SINH", ToDateString(treatment.TDL_PATIENT_DOB));
            result.Add("GIOI_TINH", this.GetGioiTinh(treatment));
            result.Add("DIA_CHI", treatment.TDL_PATIENT_ADDRESS);
            result.Add("MA_THE", treatment.TDL_HEIN_CARD_NUMBER);
            result.Add("GT_THE_TU", ToDateString(treatment.TDL_HEIN_CARD_FROM_TIME));
            result.Add("GT_THE_DEN", ToDateString(treatment.TDL_HEIN_CARD_TO_TIME));
            result.Add("SO_CCCD", !string.IsNullOrWhiteSpace(treatment.TDL_PATIENT_CCCD_NUMBER) ? treatment.TDL_PATIENT_CCCD_NUMBER : treatment.TDL_PATIENT_CMND_NUMBER);
            result.Add("MA_DKBD", treatment.TDL_HEIN_MEDI_ORG_CODE);
            result.Add("MA_BN", treatment.TDL_PATIENT_CODE);
            result.Add("MA_LOAI_KCB", this.GetMaLoaiKcb(treatment));
            result.Add("TRANG_THAI", TRANG_THAI__DA_TIEP_NHAN);
            return result;
        }

        /// <summary>
        /// Du lieu su kien bat dau kham (5 truong theo muc 5.2 tai lieu)
        /// </summary>
        private Dictionary<string, object> BuildExamData(HIS_TREATMENT treatment, HIS_BRANCH branch, ref string messageError)
        {
            if (!this.IsValidRequireField(treatment, branch, ref messageError))
            {
                return null;
            }

            Dictionary<string, object> result = new Dictionary<string, object>();
            result.Add("MA_LK", treatment.TREATMENT_CODE);
            result.Add("MA_CSKCB", branch.HEIN_MEDI_ORG_CODE);
            result.Add("MA_BN", treatment.TDL_PATIENT_CODE);
            result.Add("MA_LOAI_KCB", MA_LOAI_KCB__KHAM_BENH);
            result.Add("TRANG_THAI", TRANG_THAI__DANG_KHAM);
            return result;
        }

        private bool IsValidRequireField(HIS_TREATMENT treatment, HIS_BRANCH branch, ref string messageError)
        {
            List<string> missing = new List<string>();
            if (string.IsNullOrWhiteSpace(treatment.TREATMENT_CODE)) missing.Add("MA_LK (mã hồ sơ điều trị)");
            if (string.IsNullOrWhiteSpace(branch.HEIN_MEDI_ORG_CODE)) missing.Add("MA_CSKCB (mã cơ sở KCB của chi nhánh)");
            if (string.IsNullOrWhiteSpace(treatment.TDL_PATIENT_CODE)) missing.Add("MA_BN (mã bệnh nhân)");

            if (missing.Count > 0)
            {
                //vCong 62522: thieu du lieu tren HIS, khong goi cong -> nguon loi la du lieu (khong phai cong)
                messageError = IntegrationErrorMessage.ToShort(IntegrationErrorMessage.BusinessError(Csdl4750ApiClient.PARTNER,
                    "Chưa gửi CSDL 4750 do thiếu dữ liệu bắt buộc: " + string.Join(", ", missing)), Csdl4750ApiClient.DESC_MAX_BYTES);
                LogSystem.Warn("CSDL 4750: " + messageError + ". Ho so: " + treatment.TREATMENT_CODE);
                return false;
            }
            return true;
        }

        private int GetGioiTinh(HIS_TREATMENT treatment)
        {
            if (treatment.TDL_PATIENT_GENDER_ID == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__MALE)
            {
                return GIOI_TINH__NAM;
            }
            if (treatment.TDL_PATIENT_GENDER_ID == IMSys.DbConfig.HIS_RS.HIS_GENDER.ID__FEMALE)
            {
                return GIOI_TINH__NU;
            }
            return GIOI_TINH__CHUA_XAC_DINH;
        }

        /// <summary>
        /// Chuyen so thoi gian yyyyMMdd[HHmmss] sang chuoi dd/mm/yyyy theo yeu cau cua cong
        /// </summary>
        private static string ToDateString(long? timeNumber)
        {
            if (!timeNumber.HasValue || timeNumber.Value <= 0) return null;
            string value = timeNumber.Value.ToString();
            if (value.Length < 8) return null;
            return string.Format("{0}/{1}/{2}", value.Substring(6, 2), value.Substring(4, 2), value.Substring(0, 4));
        }

        #endregion

        #region Ghi trang thai

        private void UpdateResult(Csdl4750EventType eventType, long treatmentId, Csdl4750ResultOption resultOption, string message)
        {
            try
            {
                string prefix = eventType == Csdl4750EventType.CHECK_IN ? "CSDL4750_CHECKIN" : "CSDL4750_EXAM";
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                //prefix la ten cot lay tu hang cua ma nguon, khong phai du lieu dau vao
                string sql = string.Format("UPDATE HIS_TREATMENT SET {0}_RESULT = :{1}, {0}_DESC = :{2}, {0}_TIME = :{3} WHERE ID = :{4}", prefix,
                    SqlBind.AddP(sqlParams, (short)resultOption),
                    //vCong 62522: mo ta loi tieng Viet co dau -> cat theo byte (VARCHAR2(4000)) thay vi theo ky tu
                    SqlBind.AddP(sqlParams, IntegrationErrorMessage.TruncateUtf8(message, Csdl4750ApiClient.DESC_MAX_BYTES)),
                    SqlBind.AddP(sqlParams, Inventec.Common.DateTime.Get.Now().Value),
                    SqlBind.AddP(sqlParams, treatmentId));

                if (!DAOWorker.SqlDAO.Execute(sql, sqlParams))
                {
                    LogSystem.Error(string.Format("Cap nhat {0}_RESULT cho HIS_TREATMENT that bai. TreatmentId: {1}", prefix, treatmentId));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        #endregion
    }
}
