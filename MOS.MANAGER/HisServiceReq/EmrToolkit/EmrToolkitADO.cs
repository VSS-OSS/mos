using Inventec.Common.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.EmrToolkit
{
    /// <summary>Trang thai day ket qua CLS len cong EMRToolkit (cot HIS_SERVICE_REQ.EMR_TOOLKIT_RESULT)</summary>
    public enum EmrToolkitResultOption
    {
        /// <summary>Chua gui — gia tri NULL tren CSDL cung duoc hieu la chua gui</summary>
        NOT_SENT = 0,

        /// <summary>Day len cong thanh cong cho toan bo dich vu cua phieu</summary>
        SUCCESS = 1,

        /// <summary>Day that bai — tien trinh nen se quet day lai</summary>
        FAIL = 2
    }

    /// <summary>
    /// Loai can lam sang duoc lien thong. Nhan trong cau hinh la chu viet tat nghiep vu,
    /// moi nhan map sang mot hang IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__*
    /// (xem EmrToolkitSubclinicalTypeUtil) — KHONG dung so trong cau hinh.
    /// </summary>
    public enum EmrToolkitSubclinicalType
    {
        /// <summary>Xet nghiem — nhan cau hinh "XN". Trien khai lan nay</summary>
        TEST = 1,

        /// <summary>Chan doan hinh anh — nhan "CDHA". Cong chua mo API</summary>
        DIIM = 2,

        /// <summary>Tham do chuc nang — nhan "TDCN". Cong chua mo API</summary>
        TDCN = 3,

        /// <summary>Phau thuat, thu thuat — nhan "PTTT". Cong chua mo API</summary>
        SURG = 4
    }

    /// <summary>Chuyen doi giua nhan cau hinh, enum loai CLS va ma loai yeu cau dich vu cua HIS</summary>
    public class EmrToolkitSubclinicalTypeUtil
    {
        /// <summary>Doc nhan trong cau hinh (XN, CDHA, TDCN, PTTT) — khong phan biet hoa thuong</summary>
        public static EmrToolkitSubclinicalType? Parse(string label)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(label)) return null;

                switch (label.Trim().ToUpper())
                {
                    case "XN": return EmrToolkitSubclinicalType.TEST;
                    case "CDHA": return EmrToolkitSubclinicalType.DIIM;
                    case "TDCN": return EmrToolkitSubclinicalType.TDCN;
                    case "PTTT": return EmrToolkitSubclinicalType.SURG;
                    default: return null;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Ma loai yeu cau dich vu tuong ung trong HIS. Mot nhan co the ung voi nhieu loai
        /// (PTTT gom phau thuat va thu thuat). Danh sach rong -> caller bo qua nhan nay.
        /// </summary>
        public static List<long> ServiceReqTypeIds(EmrToolkitSubclinicalType type)
        {
            List<long> result = new List<long>();
            try
            {
                switch (type)
                {
                    case EmrToolkitSubclinicalType.TEST:
                        result.Add(IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN);
                        break;
                    case EmrToolkitSubclinicalType.DIIM:
                        result.Add(IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__CDHA);
                        break;
                    case EmrToolkitSubclinicalType.TDCN:
                        result.Add(IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TDCN);
                        break;
                    case EmrToolkitSubclinicalType.SURG:
                        result.Add(IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PT);
                        result.Add(IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TT);
                        break;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }
    }

    /// <summary>Ket qua mot lan day mot dich vu len cong</summary>
    public class EmrToolkitSyncResultADO
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        /// <summary>Ma ban ghi cong tra ve — luu vao HIS_SERE_SERV.EMR_TOOLKIT_RECORD_ID</summary>
        public string RecordId { get; set; }

        /// <summary>Het hieu luc lien thong, dang yyyyMMddHHmmss (cong tra ve dang ISO, da quy doi)</summary>
        public long? ValidUntil { get; set; }

        /// <summary>Token bi cong tu choi (401/403) — caller lay lai token va gui lai dung 1 lan</summary>
        public bool Unauthorized { get; set; }

        public static EmrToolkitSyncResultADO Fail(string message)
        {
            return new EmrToolkitSyncResultADO() { Success = false, Message = message };
        }

        public static EmrToolkitSyncResultADO Ok(string recordId, long? validUntil)
        {
            return new EmrToolkitSyncResultADO() { Success = true, RecordId = recordId, ValidUntil = validUntil };
        }
    }

    /// <summary>
    /// Thong tin cau hinh lien thong EMRToolkit — doc tu khoa
    /// HIS.Desktop.Plugins.EmrToolKit.ConnectionInfo (DUNG CHUNG voi luong import EMR va voi
    /// Frontend, khong tao khoa moi de mat khau chi nam o MOT cho).
    ///
    /// Dinh dang:
    ///   BaseUrl|TaiKhoan|MatKhau|IDMauPhieu|SyncTypes|ViewTypes|ScanDayNumber|MaCskcb|TimeoutSecond
    ///
    /// 3 truong dau BAT BUOC. Thieu cac vi tri phia sau KHONG phai loi -> dung mac dinh,
    /// nen luong import EMR dang khai 4 vi tri van chay binh thuong.
    /// </summary>
    public class EmrToolkitConnectionADO
    {
        /// <summary>So ngay quet mac dinh khi cau hinh de trong hoac khai sai</summary>
        public const int DEFAULT_SCAN_DAY_NUMBER = 3;

        /// <summary>Tran so ngay quet — chan viec quet toan bo CSDL gay qua tai</summary>
        public const int MAX_SCAN_DAY_NUMBER = 90;

        /// <summary>Timeout HTTP mac dinh (giay)</summary>
        public const int DEFAULT_TIMEOUT_SECOND = 120;

        public string BaseUrl { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        /// <summary>Loai CLS duoc DAY len cong</summary>
        public List<EmrToolkitSubclinicalType> SyncTypes { get; set; }

        /// <summary>Loai CLS duoc XEM tren Frontend — backend khong dung, giu de doc cau hinh cho du</summary>
        public List<EmrToolkitSubclinicalType> ViewTypes { get; set; }

        /// <summary>So ngay quet theo HIS_TREATMENT.OUT_TIME — luon nam trong [1, MAX_SCAN_DAY_NUMBER]</summary>
        public int ScanDayNumber { get; set; }

        /// <summary>Ma CSKCB gui len cong — trong thi lay theo token</summary>
        public string MaCskcb { get; set; }

        /// <summary>Timeout HTTP (giay)</summary>
        public int TimeoutSecond { get; set; }

        public EmrToolkitConnectionADO()
        {
            this.SyncTypes = new List<EmrToolkitSubclinicalType>();
            this.ViewTypes = new List<EmrToolkitSubclinicalType>();
            this.ScanDayNumber = DEFAULT_SCAN_DAY_NUMBER;
            this.TimeoutSecond = DEFAULT_TIMEOUT_SECOND;
        }

        /// <summary>Tra ve null khi khoa cau hinh thieu truong bat buoc -> caller bo qua lien thong</summary>
        public static EmrToolkitConnectionADO Parse(string configValue)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(configValue)) return null;

                string[] parts = configValue.Split('|');
                EmrToolkitConnectionADO result = new EmrToolkitConnectionADO();
                result.BaseUrl = (GetPart(parts, 0) ?? "").TrimEnd('/');
                result.Username = GetPart(parts, 1);
                result.Password = GetPart(parts, 2);
                //vi tri 3 la IDMauPhieu cua luong import EMR — lien thong CLS khong dung
                result.SyncTypes = ParseTypes(GetPart(parts, 4));
                result.ViewTypes = ParseTypes(GetPart(parts, 5));
                result.ScanDayNumber = ParseScanDayNumber(GetPart(parts, 6));
                result.MaCskcb = GetPart(parts, 7);
                result.TimeoutSecond = ParseTimeoutSecond(GetPart(parts, 8));

                if (string.IsNullOrEmpty(result.BaseUrl)
                    || string.IsNullOrEmpty(result.Username)
                    || string.IsNullOrEmpty(result.Password))
                {
                    LogSystem.Warn("EMRTOOLKIT: khoa HIS.Desktop.Plugins.EmrToolKit.ConnectionInfo thieu truong bat buoc. Can dinh dang: BaseUrl|TaiKhoan|MatKhau|IDMauPhieu|SyncTypes|ViewTypes|ScanDayNumber|MaCskcb|TimeoutSecond");
                    return null;
                }

                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>Danh sach ma loai yeu cau dich vu duoc phep day — bo qua nhan HIS chua dinh nghia</summary>
        public List<long> SyncServiceReqTypeIds()
        {
            List<long> result = new List<long>();
            try
            {
                foreach (EmrToolkitSubclinicalType type in this.SyncTypes)
                {
                    foreach (long typeId in EmrToolkitSubclinicalTypeUtil.ServiceReqTypeIds(type))
                    {
                        if (!result.Contains(typeId)) result.Add(typeId);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>Nhan phan tach bang dau phay. Nhan khong hop le bi bo qua kem canh bao</summary>
        private static List<EmrToolkitSubclinicalType> ParseTypes(string raw)
        {
            List<EmrToolkitSubclinicalType> result = new List<EmrToolkitSubclinicalType>();
            try
            {
                if (string.IsNullOrWhiteSpace(raw)) return result;

                foreach (string label in raw.Split(','))
                {
                    if (string.IsNullOrWhiteSpace(label)) continue;

                    EmrToolkitSubclinicalType? type = EmrToolkitSubclinicalTypeUtil.Parse(label);
                    if (!type.HasValue)
                    {
                        LogSystem.Warn("EMRTOOLKIT: nhan loai can lam sang khong hop le trong cau hinh: " + label.Trim());
                        continue;
                    }

                    if (!result.Contains(type.Value)) result.Add(type.Value);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>Luon tra ve gia tri trong [1, MAX_SCAN_DAY_NUMBER] — khong bao gio de quet khong gioi han</summary>
        private static int ParseScanDayNumber(string raw)
        {
            try
            {
                int value;
                if (!int.TryParse((raw ?? "").Trim(), out value) || value <= 0)
                {
                    return DEFAULT_SCAN_DAY_NUMBER;
                }
                return value > MAX_SCAN_DAY_NUMBER ? MAX_SCAN_DAY_NUMBER : value;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return DEFAULT_SCAN_DAY_NUMBER;
            }
        }

        private static int ParseTimeoutSecond(string raw)
        {
            try
            {
                int value;
                if (!int.TryParse((raw ?? "").Trim(), out value) || value <= 0)
                {
                    return DEFAULT_TIMEOUT_SECOND;
                }
                return value;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return DEFAULT_TIMEOUT_SECOND;
            }
        }

        private static string GetPart(string[] arr, int index)
        {
            return (arr != null && index < arr.Length && arr[index] != null) ? arr[index].Trim() : null;
        }
    }

    /// <summary>Mot chi so xet nghiem — 1 phan tu cua DanhSachThamSo</summary>
    public class EmrToolkitTestIndexADO
    {
        /// <summary>Ma dung chung cua chi so (HIS_TEST_INDEX.COMMON_CODE, trong thi TEST_INDEX_CODE)</summary>
        [JsonProperty("MaDungChung")]
        public string MaDungChung { get; set; }

        [JsonProperty("TenXetNghiem")]
        public string TenXetNghiem { get; set; }

        [JsonProperty("KetQua")]
        public string KetQua { get; set; }

        [JsonProperty("DonVi")]
        public string DonVi { get; set; }

        [JsonProperty("KhoangThamChieu")]
        public string KhoangThamChieu { get; set; }
    }

    /// <summary>
    /// Payload phieu ket qua xet nghiem gui len cong (POST api/EMR/MaHoaJson).
    /// Moi payload tuong ung 1 dich vu ky thuat kem danh sach chi so con.
    ///
    /// Ten truong bam theo tai lieu API_LabResult_LienThong_HISPRO: buoc MaHoaJson
    /// khong doc noi dung nhung buoc Submit GIAI MA roi doc theo mau phieu 1228,
    /// sai ten truong thi Submit bao loi 500 chu khong phai luc ma hoa.
    /// DanhSachThamSo la cho DUY NHAT duoc phep la mang.
    /// </summary>
    public class EmrToolkitTestPayloadADO
    {
        /// <summary>Mau phieu ket qua xet nghiem tren cong — tai lieu quy dinh co dinh 1228</summary>
        public const long ID_MAU_PHIEU_KQXN = 1228;

        public EmrToolkitTestPayloadADO()
        {
            this.IDMauPhieu = ID_MAU_PHIEU_KQXN;
            this.DanhSachThamSo = new List<EmrToolkitTestIndexADO>();
        }

        /// <summary>Luon la 1228 (mau phieu KQXN)</summary>
        [JsonProperty("IDMauPhieu")]
        public long IDMauPhieu { get; set; }

        /// <summary>
        /// Ma quan ly ho so dieu tri (HIS_TREATMENT.TREATMENT_CODE).
        /// BAT BUOC la so > 0 — cong convert sang decimal, de 0/rong/co chu se bao
        /// "Thong tin dieu tri khong hop le. MaQuanLy=0" hoac "Could not convert string to decimal".
        /// </summary>
        [JsonProperty("MaQuanLy")]
        public string MaQuanLy { get; set; }

        /// <summary>So dinh danh benh nhan (CCCD) — phai trung gia tri gui o buoc Submit</summary>
        [JsonProperty("SoDinhDanhBenhNhan")]
        public string SoDinhDanhBenhNhan { get; set; }

        /// <summary>Ma benh nhan tren he thong (HIS_PATIENT.PATIENT_CODE)</summary>
        [JsonProperty("MaBenhNhan")]
        public string MaBenhNhan { get; set; }

        [JsonProperty("TenBenhNhan")]
        public string TenBenhNhan { get; set; }

        [JsonProperty("Tuoi")]
        public string Tuoi { get; set; }

        /// <summary>Gioi tinh giu nguyen quy uoc HIS (HIS_GENDER.ID)</summary>
        [JsonProperty("GioiTinh")]
        public long GioiTinh { get; set; }

        /// <summary>Ma co so kham chua benh — phai khop CSKCB cua token</summary>
        [JsonProperty("MaCSKCB")]
        public string MaCSKCB { get; set; }

        /// <summary>Ma ky thuat dung chung — HIS_SERVICE.HEIN_SERVICE_BHYT_CODE</summary>
        [JsonProperty("MaDichVu")]
        public string MaDichVu { get; set; }

        [JsonProperty("TenDichVu")]
        public string TenDichVu { get; set; }

        [JsonProperty("BacSiChiDinh")]
        public string BacSiChiDinh { get; set; }

        [JsonProperty("KyThuatVien")]
        public string KyThuatVien { get; set; }

        /// <summary>ISO 8601 — yyyy-MM-ddTHH:mm:ss</summary>
        [JsonProperty("ThoiGianLayMau")]
        public string ThoiGianLayMau { get; set; }

        /// <summary>ISO 8601 — cong dung de tinh ValidUntil</summary>
        [JsonProperty("ThoiGianTraKetQua")]
        public string ThoiGianTraKetQua { get; set; }

        [JsonProperty("DanhSachThamSo")]
        public List<EmrToolkitTestIndexADO> DanhSachThamSo { get; set; }
    }

    /// <summary>Request body cho POST api/LabResult/Submit</summary>
    public class EmrToolkitSubmitRequestADO
    {
        [JsonProperty("MaCSKCB")]
        public string MaCSKCB { get; set; }

        [JsonProperty("SoDinhDanhBenhNhan")]
        public string SoDinhDanhBenhNhan { get; set; }

        /// <summary>Khoa gop nhieu ban ghi cung dot thanh 1 phieu in tren cong</summary>
        [JsonProperty("MaPhieuXN")]
        public string MaPhieuXN { get; set; }

        /// <summary>Ma dich vu de RO (khong ma hoa) — cong dung de loc va kiem tra hieu luc</summary>
        [JsonProperty("MaDungChung")]
        public string MaDungChung { get; set; }

        /// <summary>Ket qua noi kiem cua phieu — truoc day nam trong payload duoi dang object QC</summary>
        [JsonProperty("QCDatChuan")]
        public bool? QCDatChuan { get; set; }

        [JsonProperty("DuLieu")]
        public string DuLieu { get; set; }

        [JsonProperty("KeyGiaiMa")]
        public string KeyGiaiMa { get; set; }
    }

    /// <summary>
    /// Mot dich vu can lam sang cho day len cong, kem cac khoa cua HIS de ghi lai ket qua.
    /// Doc bang SQL truc tiep nen co ca cot EMR_TOOLKIT_* chua nam trong EFMODEL.
    /// </summary>
    public class EmrToolkitSereServADO
    {
        public long ID { get; set; }
        public Nullable<long> SERVICE_ID { get; set; }
        public Nullable<short> IS_NO_EXECUTE { get; set; }
        public string EMR_TOOLKIT_RECORD_ID { get; set; }
        public Nullable<long> EMR_TOOLKIT_VALID_UNTIL { get; set; }
    }

    /// <summary>Mot chi so ket qua cua dich vu, doc kem COMMON_CODE cua danh muc chi so</summary>
    public class EmrToolkitSereServTeinADO
    {
        public long SERE_SERV_ID { get; set; }
        public string VALUE { get; set; }
        public string TEST_INDEX_CODE { get; set; }
        public string TEST_INDEX_NAME { get; set; }
        public string TEST_INDEX_UNIT_NAME { get; set; }
        public string DESCRIPTION { get; set; }

        /// <summary>
        /// Ma dung chung khai o danh muc chi so. Rong khi CSDL chua bo sung cot
        /// hoac quan tri chua khai — khi do payload dung TEST_INDEX_CODE.
        /// </summary>
        public string COMMON_CODE { get; set; }

        /// <summary>Ma gui len cong: uu tien ma dung chung, thieu thi dung ma chi so cua vien</summary>
        public string MaDungChung()
        {
            return !string.IsNullOrWhiteSpace(this.COMMON_CODE)
                ? this.COMMON_CODE.Trim()
                : (this.TEST_INDEX_CODE ?? "").Trim();
        }
    }
}
