using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisSupportRequest;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequestCmt
{
    /// <summary>
    /// Kiem tra dung chung cho cac thao tac tren noi dung trao doi cua yeu cau ho tro
    /// </summary>
    class HisSupportRequestCmtUtil
    {
        /// <summary>
        /// Yeu cau phai ton tai, chua bi xoa va nguoi goi duoc phep nhin thay (nguoi tao hoac quan tri)
        /// </summary>
        internal static bool VerifyVisibleRequest(CommonParam param, long supportRequestId, string loginname, ref HIS_SUPPORT_REQUEST request)
        {
            request = supportRequestId > 0 ? new HisSupportRequestGet().GetById(supportRequestId) : null;
            if (request == null || !HisSupportRequestUtil.IsVisible(request, loginname))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_KhongTimThayYeuCau);
                LogSystem.Warn("Khong tim thay HIS_SUPPORT_REQUEST hoac nguoi goi khong duoc phep xem. SUPPORT_REQUEST_ID: " + supportRequestId + ", loginname: " + loginname);
                request = null;
                return false;
            }
            return true;
        }

        internal static bool CheckContent(CommonParam param, string content)
        {
            string c = HisSupportRequestUtil.TrimToNull(content);
            if (c == null || HisSupportRequestUtil.IsOverMaxByte(c, HisSupportRequestUtil.MAX_BYTE__CONTENT))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequestCmt_NoiDungKhongHopLe);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Lay noi dung trao doi can sua/xoa (chua bi xoa) va kiem tra nguoi goi con duoc xem yeu cau chua no
        /// </summary>
        internal static bool VerifyVisibleCmt(CommonParam param, long id, string loginname, ref HIS_SUPPORT_REQUEST_CMT raw)
        {
            raw = id > 0 ? new HisSupportRequestCmtGet().GetById(id) : null;
            if (raw == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequestCmt_KhongTimThayNoiDungTraoDoi);
                LogSystem.Warn("Khong tim thay HIS_SUPPORT_REQUEST_CMT hoac da bi xoa. ID: " + id);
                return false;
            }
            HIS_SUPPORT_REQUEST request = null;
            return VerifyVisibleRequest(param, raw.SUPPORT_REQUEST_ID, loginname, ref request);
        }

        /// <summary>
        /// Chi sua/xoa duoc noi dung do chinh minh viet va la dong nguoi dung (thu tu kiem tra theo thiet ke)
        /// </summary>
        internal static bool CheckEditable(CommonParam param, HIS_SUPPORT_REQUEST_CMT raw, string loginname)
        {
            if (!HisSupportRequestUtil.IsOwner(raw.CMT_LOGINNAME, loginname))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequestCmt_ChiDuocSuaXoaCuaMinh);
                return false;
            }
            if (raw.CMT_TYPE == HisSupportRequestUtil.CMT_TYPE__HE_THONG)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequestCmt_KhongDuocSuaXoaDongHeThong);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Cau lenh ghi khong thanh cong: doc lai de bao dung ly do (vua bi xoa) hoac loi CSDL
        /// </summary>
        internal static void SetMessageWhenFail(CommonParam param, long id)
        {
            HIS_SUPPORT_REQUEST_CMT current = new HisSupportRequestCmtGet().GetById(id);
            if (current == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequestCmt_KhongTimThayNoiDungTraoDoi);
            }
            else
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisSupportRequestCmt_CapNhatThatBai);
            }
            LogSystem.Warn("Cap nhat HIS_SUPPORT_REQUEST_CMT that bai. ID: " + id);
        }
    }
}
