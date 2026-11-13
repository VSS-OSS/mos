using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisSupportRequest;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequestFile
{
    /// <summary>
    /// Lay danh sach tep dinh kem cua 1 yeu cau ho tro (api/HisSupportRequestFile/Get).
    /// Chi nguoi tao yeu cau hoac nguoi co quyen quan tri duoc xem
    /// </summary>
    class HisSupportRequestFileGetByUser : BusinessBase
    {
        private const string ORDER_FIELD__ID = "ID";
        private const string ORDER_DIRECTION__ASC = "ASC";

        internal HisSupportRequestFileGetByUser()
            : base()
        {
        }

        internal HisSupportRequestFileGetByUser(CommonParam param)
            : base(param)
        {
        }

        internal List<HIS_SUPPORT_REQUEST_FILE> Run(HisSupportRequestFileFilterQuery filter)
        {
            List<HIS_SUPPORT_REQUEST_FILE> result = null;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();

                bool valid = true;
                valid = valid && HisSupportRequestUtil.CheckEnable(param);
                valid = valid && this.CheckFilter(filter);
                valid = valid && this.VerifyVisibleRequest(filter.SUPPORT_REQUEST_ID.Value, loginname);
                if (valid)
                {
                    //Chi lay tep cua dung yeu cau da kiem tra quyen xem
                    filter.SUPPORT_REQUEST_IDs = null;
                    filter.ORDER_FIELD = ORDER_FIELD__ID;
                    filter.ORDER_DIRECTION = ORDER_DIRECTION__ASC;
                    result = new HisSupportRequestFileGet(param).Get(filter);
                    if (result == null)
                    {
                        result = new List<HIS_SUPPORT_REQUEST_FILE>();
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        private bool CheckFilter(HisSupportRequestFileFilterQuery filter)
        {
            if (filter == null || !filter.SUPPORT_REQUEST_ID.HasValue)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn("Thieu SUPPORT_REQUEST_ID khi lay danh sach tep dinh kem");
                return false;
            }
            return true;
        }

        private bool VerifyVisibleRequest(long supportRequestId, string loginname)
        {
            HIS_SUPPORT_REQUEST request = supportRequestId > 0 ? new HisSupportRequestGet().GetById(supportRequestId) : null;
            if (request == null || !HisSupportRequestUtil.IsVisible(request, loginname))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_KhongTimThayYeuCau);
                LogSystem.Warn("Khong tim thay HIS_SUPPORT_REQUEST hoac nguoi goi khong duoc phep xem. SUPPORT_REQUEST_ID: " + supportRequestId + ", loginname: " + loginname);
                return false;
            }
            return true;
        }
    }
}
