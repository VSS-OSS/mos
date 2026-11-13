using Inventec.Common.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Csdl4750
{
    /// <summary>
    /// Trang thai dong bo ghi vao cac cot CSDL4750_*_RESULT
    /// - Nhom CHECKIN/EXAM chi dung SEND_SUCCESS/SEND_FAIL (khong sinh file)
    /// - Nhom FINISH dung day du 4 muc (theo comment cot CSDL4750_FINISH_RESULT)
    /// </summary>
    public enum Csdl4750ResultOption
    {
        /// <summary>
        /// FINISH: tao file XML va luu FSS thanh cong (chua gui)
        /// CHECKIN/EXAM: gui thanh cong
        /// </summary>
        SUCCESS = 1,

        /// <summary>
        /// FINISH: tao file XML that bai hoac luu FSS that bai
        /// CHECKIN/EXAM: gui that bai
        /// </summary>
        FAIL = 2,

        /// <summary>
        /// FINISH: gui len cong thanh cong
        /// </summary>
        SEND_SUCCESS = 3,

        /// <summary>
        /// FINISH: gui len cong that bai
        /// </summary>
        SEND_FAIL = 4,
    }

    /// <summary>
    /// Loai su kien lien thong
    /// </summary>
    public enum Csdl4750EventType
    {
        CHECK_IN = 1,
        EXAM = 2,
        FINISH = 3,
    }

    /// <summary>
    /// Trang thai gui du lieu len cong
    /// </summary>
    public class Csdl4750SyncResultADO
    {
        public bool Success { get; set; }
        public string Message { get; set; }

        public static Csdl4750SyncResultADO Fail(string message)
        {
            return new Csdl4750SyncResultADO() { Success = false, Message = message };
        }

        public static Csdl4750SyncResultADO Ok()
        {
            return new Csdl4750SyncResultADO() { Success = true, Message = null };
        }
    }

    /// <summary>
    /// Thong tin ket noi cong CSDL 4750, parse tu cau hinh HIS.CSDL_4750.CONNECTION_INFO
    /// Dinh dang: address|username|password|loginApi|checkinApi|examApi|importXmlApi
    /// Cac slot tu [3] tro di co the de trong, khi do lay duong dan mac dinh theo
    /// tai lieu "API KCB Document 4750 v2" (address la Base URL, vi du https://api-csdl.kdlyt.vinhlong.vn/api/)
    /// </summary>
    public class Csdl4750ConnectionADO
    {
        private const string DEFAULT_LOGIN_API = "get-token";
        private const string DEFAULT_CHECK_IN_API = "csdl-4750/dong-bo-check-in-kcb";
        private const string DEFAULT_EXAM_API = "csdl-4750/dong-bo-bat-dau-kham-kcb";
        private const string DEFAULT_IMPORT_XML_API = "csdl-4750/import-csdl-4750-by-xml-file";

        public string Address { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string LoginApi { get; set; }
        public string CheckInApi { get; set; }
        public string ExamApi { get; set; }
        public string ImportXmlApi { get; set; }

        public static Csdl4750ConnectionADO Parse(string configValue)
        {
            Csdl4750ConnectionADO result = null;
            try
            {
                if (string.IsNullOrWhiteSpace(configValue))
                {
                    return null;
                }

                List<string> parts = configValue.Split('|').ToList();
                if (parts.Count < 3
                    || string.IsNullOrWhiteSpace(parts[0])
                    || string.IsNullOrWhiteSpace(parts[1])
                    || string.IsNullOrWhiteSpace(parts[2]))
                {
                    LogSystem.Warn("Cau hinh HIS.CSDL_4750.CONNECTION_INFO khong hop le, can it nhat 3 phan tu address|username|password");
                    return null;
                }

                result = new Csdl4750ConnectionADO();
                result.Address = parts[0].Trim();
                result.Username = parts[1].Trim();
                result.Password = parts[2].Trim();
                result.LoginApi = GetPart(parts, 3, DEFAULT_LOGIN_API);
                result.CheckInApi = GetPart(parts, 4, null);
                result.ExamApi = GetPart(parts, 5, null);
                result.ImportXmlApi = GetPart(parts, 6, null);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        /// <summary>
        /// Duong dan api theo loai su kien. Tra ve null neu chua duoc khai bao trong cau hinh
        /// </summary>
        public string GetApi(Csdl4750EventType eventType)
        {
            if (eventType == Csdl4750EventType.CHECK_IN) return this.CheckInApi;
            if (eventType == Csdl4750EventType.EXAM) return this.ExamApi;
            return this.ImportXmlApi;
        }

        private static string GetPart(List<string> parts, int index, string defaultValue)
        {
            if (parts.Count > index && !string.IsNullOrWhiteSpace(parts[index]))
            {
                return parts[index].Trim();
            }
            return defaultValue;
        }
    }
}
