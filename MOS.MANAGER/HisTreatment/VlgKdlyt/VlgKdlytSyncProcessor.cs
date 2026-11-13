using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.VlgKdlyt
{
    /// <summary>
    /// Day 2 su kien tiep don len Cong tiep nhan KDLYT Vinh Long (Phase 3 — phan viec cua BE):
    /// - POST /api/kham-chua-benh/check-in khi hoan tat tiep don ngoai tru
    /// - POST /api/kham-chua-benh/bat-dau-kham khi bat dau y lenh kham
    ///
    /// Ten truong theo tai lieu "API Document CongTiepNhan" V1.3 muc 3.1 va 3.2.
    /// CHI ap dung kham NGOAI TRU (tai lieu ghi ro "Chi dung voi truong hop kham ngoai tru") — noi tru bo qua.
    ///
    /// Toan bo loi cua tien trinh nay KHONG duoc chan nghiep vu goc: chi ghi log + ghi trang thai vao
    /// HIS_TREATMENT (VLG_CHECKIN_* / VLG_EXAM_*) de tien trinh nen day lai.
    /// </summary>
    public class VlgKdlytSyncProcessor : BusinessBase
    {
        /// <summary>
        /// MA_LOAI_KCB theo bang ma cua cong (giu nguyen quy uoc dang dung o cong CSDL 4750 cu cua tinh):
        /// 1 - Kham benh, 2 - DT Noi tru, 3 - DT Ngoai tru
        /// </summary>
        private const int MA_LOAI_KCB__KHAM_BENH = 1;
        private const int MA_LOAI_KCB__NGOAI_TRU = 3;

        /// <summary>GIOI_TINH: 1 - Nam, 2 - Nu, 3 - Chua xac dinh</summary>
        private const int GIOI_TINH__NAM = 1;
        private const int GIOI_TINH__NU = 2;
        private const int GIOI_TINH__CHUA_XAC_DINH = 3;

        private const string MA_YEU_CAU_PREFIX__CHECK_IN = "HIS-CHECKIN";
        private const string MA_YEU_CAU_PREFIX__EXAM = "HIS-EXAM";

        #region Su kien check-in tiep don

        /// <summary>
        /// Dong bo check-in sau khi hoan tat tiep don ngoai tru
        /// </summary>
        public void SyncCheckIn(HIS_TREATMENT treatment)
        {
            this.Sync(treatment, VlgKdlytEventType.CHECK_IN);
        }

        #endregion

        #region Su kien bat dau kham

        /// <summary>
        /// Dong bo thoi diem bat dau kham (goi khi bat dau xu ly y lenh kham ngoai tru)
        /// </summary>
        public void SyncExam(HIS_TREATMENT treatment)
        {
            this.Sync(treatment, VlgKdlytEventType.EXAM);
        }

        #endregion

        private void Sync(HIS_TREATMENT treatment, VlgKdlytEventType eventType)
        {
            try
            {
                if (treatment == null) return;

                //Log danh dau hook DA DUOC GOI — de phan biet "khong du dieu kien" voi "khong chay den day"
                LogSystem.Info(string.Format("VLG KDLYT: nhan yeu cau dong bo {0}. Ma dieu tri: {1}", eventType, treatment.TREATMENT_CODE));

                VlgKdlytConnectionADO connection = null;
                if (!this.IsEnable(treatment, ref connection))
                {
                    return;
                }

                string messageError = null;
                Dictionary<string, object> data = this.BuildData(treatment, connection, eventType, ref messageError);
                if (data == null)
                {
                    this.UpdateResult(eventType, treatment.ID, VlgKdlytResultOption.FAIL, messageError);
                    return;
                }

                VlgKdlytSyncResultADO result = new VlgKdlytApiClient().Send(treatment.BRANCH_ID, connection, eventType, data);
                if (result.Success)
                {
                    LogSystem.Info(string.Format("VLG KDLYT dong bo {0} THANH CONG. Ma dieu tri: {1}. {2}",
                        eventType, treatment.TREATMENT_CODE, result.Message));
                }
                else
                {
                    LogSystem.Error(string.Format("VLG KDLYT dong bo {0} THAT BAI. Ma dieu tri: {1}. Loi: {2}",
                        eventType, treatment.TREATMENT_CODE, result.Message));
                }

                this.UpdateResult(eventType, treatment.ID,
                    result.Success ? VlgKdlytResultOption.SUCCESS : VlgKdlytResultOption.FAIL, result.Message);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        #region Dieu kien

        /// <summary>
        /// Dieu kien bat lien thong: config bat + chi nhanh co thong tin ket noi hop le + ho so ngoai tru.
        /// Vien khong khai bao khoa cau hinh -> thoat ngay, khong them truy van/goi mang nao.
        /// Loi cau hinh chi ghi log, khong ghi trang thai loi (khong lam nhieu du lieu nghiep vu).
        /// </summary>
        private bool IsEnable(HIS_TREATMENT treatment, ref VlgKdlytConnectionADO connection)
        {
            if (!HisVlgKdlytCFG.IS_AUTO_SYNC)
            {
                LogSystem.Info("VLG KDLYT: bo qua - cau hinh MOS.CSDL_4750.IS_AUTO_SYNC chua bat (cot VALUE phai = 1, sua xong phai restart/recycle MOS API)");
                return false;
            }

            //Tai lieu muc 3.1/3.2: 2 API nay CHI dung cho kham ngoai tru
            if (!this.IsOutPatient(treatment))
            {
                LogSystem.Info(string.Format("VLG KDLYT: bo qua ho so {0} - khong phai kham/dieu tri ngoai tru (TDL_TREATMENT_TYPE_ID = {1})",
                    treatment.TREATMENT_CODE, treatment.TDL_TREATMENT_TYPE_ID));
                return false;
            }

            connection = VlgKdlytConnectionADO.Parse(HisVlgKdlytCFG.ConnectionInfo(treatment.BRANCH_ID));
            if (connection == null)
            {
                LogSystem.Warn("VLG KDLYT: chi nhanh chua co thong tin ket noi hop le (MOS.HIS_KSK_SYNC.VLG_2062_CONNECTION_INFO), bo qua dong bo");
                return false;
            }

            return true;
        }

        private bool IsOutPatient(HIS_TREATMENT treatment)
        {
            return treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM
                || treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU
                || treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTBANNGAY;
        }

        /// <summary>MA_LOAI_KCB: dieu tri ngoai tru / ban ngay = 3, con lai (kham benh) = 1</summary>
        private int GetMaLoaiKcb(HIS_TREATMENT treatment)
        {
            if (treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU
                || treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTBANNGAY)
            {
                return MA_LOAI_KCB__NGOAI_TRU;
            }
            return MA_LOAI_KCB__KHAM_BENH;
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

        #endregion

        #region Du lieu gui len cong

        private Dictionary<string, object> BuildData(HIS_TREATMENT treatment, VlgKdlytConnectionADO connection,
            VlgKdlytEventType eventType, ref string messageError)
        {
            if (!this.IsValidRequireField(treatment, connection, eventType, ref messageError))
            {
                return null;
            }

            Dictionary<string, object> result = eventType == VlgKdlytEventType.CHECK_IN
                ? this.BuildCheckInData(treatment, connection)
                : this.BuildExamData(treatment, connection);

            //MA_YEU_CAU gan hash noi dung: gui lai nguyen noi dung -> ACCEPTED_DUPLICATE (khong tao lan xu ly moi);
            //noi dung doi -> ma moi, khong bao gio dinh 409 REQUEST_ID_CONFLICT (tai lieu muc 7)
            string prefix = eventType == VlgKdlytEventType.CHECK_IN ? MA_YEU_CAU_PREFIX__CHECK_IN : MA_YEU_CAU_PREFIX__EXAM;
            result.Add("MA_YEU_CAU", BuildMaYeuCau(prefix, treatment.TREATMENT_CODE, result));
            return result;
        }

        /// <summary>Du lieu su kien check-in theo tai lieu muc 3.1</summary>
        private Dictionary<string, object> BuildCheckInData(HIS_TREATMENT treatment, VlgKdlytConnectionADO connection)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            result.Add("MA_LK", treatment.TREATMENT_CODE);
            result.Add("MA_CSKCB", connection.MaDonVi);
            result.Add("MA_LOAI_KCB", this.GetMaLoaiKcb(treatment));
            result.Add("MA_BN", treatment.TDL_PATIENT_CODE);
            result.Add("HO_TEN", treatment.TDL_PATIENT_NAME);
            result.Add("NGAY_SINH", ToDate8(treatment.TDL_PATIENT_DOB));
            result.Add("GIOI_TINH", this.GetGioiTinh(treatment));

            //Cac truong khong bat buoc: chi gui khi co du lieu
            AddIfNotEmpty(result, "DIA_CHI", treatment.TDL_PATIENT_ADDRESS);
            AddIfNotEmpty(result, "SO_CCCD", !string.IsNullOrWhiteSpace(treatment.TDL_PATIENT_CCCD_NUMBER)
                ? treatment.TDL_PATIENT_CCCD_NUMBER : treatment.TDL_PATIENT_CMND_NUMBER);
            AddIfNotEmpty(result, "MA_THE_BHYT", treatment.TDL_HEIN_CARD_NUMBER);
            AddIfNotEmpty(result, "NGAY_VAO", ToDateTime12(treatment.IN_TIME));
            return result;
        }

        /// <summary>Du lieu su kien bat dau kham theo tai lieu muc 3.2</summary>
        private Dictionary<string, object> BuildExamData(HIS_TREATMENT treatment, VlgKdlytConnectionADO connection)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            result.Add("MA_LK", treatment.TREATMENT_CODE);
            result.Add("MA_CSKCB", connection.MaDonVi);
            result.Add("MA_BN", treatment.TDL_PATIENT_CODE);
            //Dung cung MA_LOAI_KCB voi luc check-in de 1 ho so nhat quan tren cong
            result.Add("MA_LOAI_KCB", this.GetMaLoaiKcb(treatment));
            return result;
        }

        /// <summary>Kiem tra cac truong BAT BUOC theo tai lieu, thieu thi khong goi cong (tranh 400 vo ich)</summary>
        private bool IsValidRequireField(HIS_TREATMENT treatment, VlgKdlytConnectionADO connection,
            VlgKdlytEventType eventType, ref string messageError)
        {
            List<string> missing = new List<string>();
            if (string.IsNullOrWhiteSpace(treatment.TREATMENT_CODE)) missing.Add("MA_LK (mã điều trị)");
            bool missingConfig = string.IsNullOrWhiteSpace(connection.MaDonVi);
            if (missingConfig) missing.Add("MA_CSKCB (mã đơn vị trong cấu hình MOS.HIS_KSK_SYNC.VLG_2062_CONNECTION_INFO)");
            if (string.IsNullOrWhiteSpace(treatment.TDL_PATIENT_CODE)) missing.Add("MA_BN (mã bệnh nhân)");

            if (eventType == VlgKdlytEventType.CHECK_IN)
            {
                if (string.IsNullOrWhiteSpace(treatment.TDL_PATIENT_NAME)) missing.Add("HO_TEN (họ tên bệnh nhân)");
                if (string.IsNullOrWhiteSpace(ToDate8(treatment.TDL_PATIENT_DOB))) missing.Add("NGAY_SINH (ngày sinh bệnh nhân)");
            }

            if (missing.Count > 0)
            {
                //vCong 62522: khong goi cong vi thieu du lieu: thieu ma don vi = cau hinh tai vien, con lai = du lieu ho so
                string summary = "Chưa gửi Cổng KDLYT Vĩnh Long do thiếu dữ liệu bắt buộc: " + string.Join(", ", missing);
                messageError = IntegrationErrorMessage.ToShort(missingConfig
                    ? IntegrationErrorMessage.ConfigError(VlgKdlytApiClient.PARTNER, summary)
                    : IntegrationErrorMessage.BusinessError(VlgKdlytApiClient.PARTNER, summary), VlgKdlytApiClient.DESC_MAX_BYTES);
                LogSystem.Warn("VLG KDLYT: " + messageError + ". Ma dieu tri: " + treatment.TREATMENT_CODE);
                return false;
            }
            return true;
        }

        /// <summary>
        /// MA_YEU_CAU = "&lt;prefix&gt;-&lt;ma dieu tri&gt;-&lt;12 hex SHA256 noi dung&gt;".
        /// Gan hash de moi lan noi dung thay doi la mot ma moi (tai lieu muc 7: dung lai ma cu voi noi dung khac
        /// se bi 409 REQUEST_ID_CONFLICT va noi dung moi khong duoc xu ly).
        /// </summary>
        private static string BuildMaYeuCau(string prefix, string treatmentCode, Dictionary<string, object> data)
        {
            string code = !string.IsNullOrWhiteSpace(treatmentCode) ? treatmentCode.Trim() : "KCB";
            return prefix + "-" + code + "-" + Sha256Hex12(JsonConvert.SerializeObject(data));
        }

        private static string Sha256Hex12(string value)
        {
            try
            {
                using (System.Security.Cryptography.SHA256 sha = System.Security.Cryptography.SHA256.Create())
                {
                    byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(value ?? ""));
                    StringBuilder sb = new StringBuilder();
                    for (int i = 0; i < 6; i++)
                    {
                        sb.Append(hash[i].ToString("X2"));
                    }
                    return sb.ToString();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return Guid.NewGuid().ToString("N").Substring(0, 12).ToUpper();
            }
        }

        private static void AddIfNotEmpty(Dictionary<string, object> data, string key, string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                data.Add(key, value.Trim());
            }
        }

        /// <summary>Chuyen so thoi gian yyyyMMdd[HHmmss] sang chuoi yyyyMMdd (tai lieu muc 3.1: NGAY_SINH 8 so)</summary>
        private static string ToDate8(long? timeNumber)
        {
            if (!timeNumber.HasValue || timeNumber.Value <= 0) return null;
            string value = timeNumber.Value.ToString();
            return value.Length >= 8 ? value.Substring(0, 8) : null;
        }

        /// <summary>Chuyen so thoi gian yyyyMMddHHmmss sang chuoi yyyyMMddHHmm (tai lieu muc 3.1: NGAY_VAO 12 so)</summary>
        private static string ToDateTime12(long? timeNumber)
        {
            if (!timeNumber.HasValue || timeNumber.Value <= 0) return null;
            string value = timeNumber.Value.ToString();
            if (value.Length >= 12) return value.Substring(0, 12);
            if (value.Length == 8) return value + "0000";
            return null;
        }

        #endregion

        #region Ghi trang thai

        /// <summary>
        /// Ghi trang thai bang cau lenh SQL truc tiep (giong luong CSDL 4750): khong dua cot VLG_* vao
        /// EFMODEL de tranh sua edmx cua bang HIS_TREATMENT — luong nghiep vu hien co khong doi chut nao.
        /// </summary>
        private void UpdateResult(VlgKdlytEventType eventType, long treatmentId, VlgKdlytResultOption resultOption, string message)
        {
            try
            {
                string prefix = eventType == VlgKdlytEventType.CHECK_IN ? "VLG_CHECKIN" : "VLG_EXAM";
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                //prefix la ten cot lay tu hang cua ma nguon, khong phai du lieu dau vao
                string sql = string.Format("UPDATE HIS_TREATMENT SET {0}_RESULT = :{1}, {0}_DESC = :{2}, {0}_TIME = :{3} WHERE ID = :{4}", prefix,
                    SqlBind.AddP(sqlParams, (short)resultOption),
                    //vCong 62522: mo ta loi tieng Viet co dau -> dam bao khong vuot byte cua cot VLG_*_DESC (VARCHAR2(4000))
                    SqlBind.AddP(sqlParams, IntegrationErrorMessage.TruncateUtf8(VlgKdlytApiClient.Truncate(message), VlgKdlytApiClient.DESC_MAX_BYTES)),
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
