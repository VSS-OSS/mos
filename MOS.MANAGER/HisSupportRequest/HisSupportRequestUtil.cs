using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisEmployee;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisSupportRequest
{
    /// <summary>
    /// Hang so va ham dung chung cho nghiep vu yeu cau ho tro gui bo phan quan tri benh vien
    /// </summary>
    class HisSupportRequestUtil
    {
        //Trang thai yeu cau (HIS_SUPPORT_REQUEST.SUPPORT_REQUEST_STT), khong co bang danh muc
        internal const short STT__MOI_TAO = 1;
        internal const short STT__DANG_XU_LY = 2;
        internal const short STT__HOAN_THANH = 3;
        internal const short STT__TU_CHOI = 4;
        internal const short STT__DA_CHUYEN_CONG_TY = 5;

        //Phan loai dong trao doi (HIS_SUPPORT_REQUEST_CMT.CMT_TYPE), null cung la dong nguoi dung
        internal const short CMT_TYPE__NGUOI_DUNG = 1;
        internal const short CMT_TYPE__HE_THONG = 2;

        //Loai tep (HIS_SUPPORT_REQUEST_FILE.FILE_KIND)
        internal const short FILE_KIND__NGUOI_DUNG_DINH_KEM = 1;
        internal const short FILE_KIND__NHAT_KY_HE_THONG = 3;

        //Gioi han do dai tinh theo byte UTF-8, bang kich thuoc cot VARCHAR2(n BYTE) tren CSDL
        internal const int MAX_BYTE__TITLE = 500;
        internal const int MAX_BYTE__CONTENT = 4000;
        internal const int MAX_BYTE__CONTACT_INFO = 200;
        internal const int MAX_BYTE__ANYDESK_ID = 50;
        internal const int MAX_BYTE__MODULE_LINK = 200;
        internal const int MAX_BYTE__FINISH_NOTE = 2000;
        internal const int MAX_BYTE__CRM_REQUEST_CODE = 50;
        internal const int MAX_BYTE__FILE_NAME = 500;
        internal const int MAX_BYTE__FILE_URL = 1000;
        internal const int MAX_BYTE__TRANSFER_REASON = 2000;
        internal const int MAX_LENGTH__KEY_WORD = 200;
        internal const long MAX_FILE_SIZE = 20 * 1024 * 1024;

        //Dat ngay sau cau UPDATE co dieu kien trong cung khoi PL/SQL: khong co dong nao thoa man
        //(du lieu vua bi thao tac khac thay doi) thi dung ca khoi lenh, khong ghi gi
        internal const string SQL__RAISE_IF_NO_ROW_UPDATED = "IF SQL%ROWCOUNT = 0 THEN RAISE_APPLICATION_ERROR(-20001, 'HIS_SUPPORT_REQUEST_DATA_CHANGED'); END IF";
        internal const string SQL__NOT_DELETED = "(IS_DELETE IS NULL OR IS_DELETE <> 1)";

        //Ten truong hien thi trong thong bao vuot qua do dai
        internal const string LABEL__CONTACT_INFO = "Thông tin liên lạc";
        internal const string LABEL__ANYDESK_ID = "Mã điều khiển từ xa";
        internal const string LABEL__MODULE_LINK = "Màn hình đang mở";
        internal const string LABEL__FILE_NAME = "Tên tệp đính kèm";
        internal const string LABEL__FILE_URL = "Đường dẫn tệp đính kèm";
        internal const string LABEL__FINISH_NOTE = "Ghi chú kết quả";
        internal const string LABEL__FORWARD_NOTE = "Ghi chú chuyển tiếp";
        internal const string LABEL__CRM_REQUEST_CODE = "Mã đối chiếu yêu cầu bên công ty";

        //Noi dung dong trao doi he thong tu sinh khi chuyen viec: nguoi thao tac, nguoi giu viec truoc, nguoi nhan moi, thoi diem, ly do
        private const string TRANSFER_CONTENT_FORMAT = "{0} chuyển việc từ {1} sang {2} lúc {3}. Lý do: {4}";
        private const string SHARED_QUEUE_NAME = "danh sách chung";

        private static readonly Dictionary<short, string> STT_NAMES = new Dictionary<short, string>()
        {
            { STT__MOI_TAO, "Mới tạo" },
            { STT__DANG_XU_LY, "Đang xử lý" },
            { STT__HOAN_THANH, "Hoàn thành" },
            { STT__TU_CHOI, "Từ chối" },
            { STT__DA_CHUYEN_CONG_TY, "Đã chuyển công ty" }
        };

        internal static string GetSttName(short stt)
        {
            string name = null;
            return STT_NAMES.TryGetValue(stt, out name) ? name : null;
        }

        /// <summary>
        /// Kiem tra khoa cau hinh MOS.HIS_SUPPORT_REQUEST.ENABLE (QT01), khac 1 thi tu choi
        /// </summary>
        internal static bool CheckEnable(CommonParam param)
        {
            if (!HisSupportRequestCFG.IS_ENABLE)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_ChucNangChuaDuocBat);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Lay nhan vien dang hoat dong co tich "Quan tri" (IS_ADMIN = 1) theo tai khoan (QT12).
        /// Doc thang CSDL, khong dung HisEmployeeCFG, de tich/bo tich "Quan tri" co hieu luc ngay
        /// </summary>
        internal static HIS_EMPLOYEE GetActiveAdmin(string loginname)
        {
            if (String.IsNullOrWhiteSpace(loginname))
            {
                return null;
            }
            HisEmployeeFilterQuery filter = new HisEmployeeFilterQuery();
            filter.LOGINNAME__EXACT = loginname.Trim();
            List<HIS_EMPLOYEE> employees = new HisEmployeeGet().Get(filter);
            return employees != null ? employees.FirstOrDefault(o => o.IS_ADMIN == Constant.IS_TRUE
                && o.IS_ACTIVE == Constant.IS_TRUE
                && o.IS_DELETE != Constant.IS_TRUE) : null;
        }

        internal static bool IsAdmin(string loginname)
        {
            return GetActiveAdmin(loginname) != null;
        }

        /// <summary>
        /// Tai khoan co phai nguoi tao yeu cau hay khong
        /// </summary>
        internal static bool IsOwner(string ownerLoginname, string loginname)
        {
            return !String.IsNullOrWhiteSpace(ownerLoginname)
                && !String.IsNullOrWhiteSpace(loginname)
                && String.Equals(ownerLoginname.Trim(), loginname.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// So sanh nguoi giu viec, de trong (danh sach chung) duoc coi la bang nhau
        /// </summary>
        internal static bool IsSameHolder(string a, string b)
        {
            string x = a != null ? a.Trim() : "";
            string y = b != null ? b.Trim() : "";
            return String.Equals(x, y, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Nguoi goi duoc xem yeu cau khi la nguoi tao yeu cau hoac co quyen quan tri
        /// </summary>
        internal static bool IsVisible(HIS_SUPPORT_REQUEST request, string loginname)
        {
            if (request == null)
            {
                return false;
            }
            return IsOwner(request.REQUEST_LOGINNAME, loginname) || IsAdmin(loginname);
        }

        /// <summary>
        /// Lay yeu cau chua bi xoa theo id, khong co thi bao "Khong tim thay yeu cau ho tro"
        /// </summary>
        internal static bool VerifyRequest(CommonParam param, long id, ref HIS_SUPPORT_REQUEST raw)
        {
            raw = id > 0 ? new HisSupportRequestGet().GetById(id) : null;
            if (raw == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_KhongTimThayYeuCau);
                LogSystem.Warn("Khong tim thay HIS_SUPPORT_REQUEST hoac da bi xoa. ID: " + id);
                return false;
            }
            return true;
        }

        internal static string TrimToNull(string value)
        {
            return String.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        internal static bool IsOverMaxByte(string value, int maxByte)
        {
            return !String.IsNullOrEmpty(value) && Encoding.UTF8.GetByteCount(value) > maxByte;
        }

        /// <summary>
        /// Kiem tra do dai truong khong bat buoc, vuot qua thi bao "{ten truong} vuot qua do dai cho phep"
        /// </summary>
        internal static bool CheckMaxByte(CommonParam param, string value, int maxByte, string label)
        {
            if (IsOverMaxByte(value, maxByte))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_TruongVuotQuaDoDaiChoPhep, label, maxByte.ToString());
                return false;
            }
            return true;
        }

        /// <summary>
        /// Tieu de va noi dung bat buoc, khong vuot qua kich thuoc cot
        /// </summary>
        internal static bool CheckTitleAndContent(CommonParam param, string title, string content)
        {
            string t = TrimToNull(title);
            if (t == null || IsOverMaxByte(t, MAX_BYTE__TITLE))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_TieuDeKhongHopLe);
                return false;
            }
            string c = TrimToNull(content);
            if (c == null || IsOverMaxByte(c, MAX_BYTE__CONTENT))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_NoiDungKhongHopLe);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Lay ten tep tu duong dan (phan sau dau / hoac \ cuoi cung, bo query string)
        /// </summary>
        internal static string GetFileNameFromUrl(string url)
        {
            if (String.IsNullOrWhiteSpace(url))
            {
                return url;
            }
            string path = url.Trim();
            int queryIndex = path.IndexOf('?');
            if (queryIndex >= 0)
            {
                path = path.Substring(0, queryIndex);
            }
            int slashIndex = path.LastIndexOfAny(new char[] { '/', '\\' });
            string name = slashIndex >= 0 ? path.Substring(slashIndex + 1) : path;
            return String.IsNullOrWhiteSpace(name) ? url.Trim() : name;
        }

        /// <summary>
        /// Noi dung dong trao doi he thong ghi lai 1 lan chuyen viec
        /// </summary>
        internal static string BuildTransferContent(string actorLoginname, string actorUsername, string oldLoginname, string oldUsername, string newLoginname, string newUsername, long time, string reason)
        {
            return String.Format(TRANSFER_CONTENT_FORMAT,
                DisplayName(actorLoginname, actorUsername),
                String.IsNullOrWhiteSpace(oldLoginname) ? SHARED_QUEUE_NAME : DisplayName(oldLoginname, oldUsername),
                String.IsNullOrWhiteSpace(newLoginname) ? SHARED_QUEUE_NAME : DisplayName(newLoginname, newUsername),
                Inventec.Common.DateTime.Convert.TimeNumberToTimeString(time),
                reason);
        }

        private static string DisplayName(string loginname, string username)
        {
            if (String.IsNullOrWhiteSpace(username))
            {
                return loginname;
            }
            return String.Format("{0} ({1})", username.Trim(), loginname);
        }
    }
}
