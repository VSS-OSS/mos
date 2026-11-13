using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisSupportRequest;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequestCmt
{
    /// <summary>
    /// Them noi dung trao doi tren yeu cau ho tro (api/HisSupportRequestCmt/Create).
    /// Chi nguoi tao yeu cau hoac nguoi co quyen quan tri duoc trao doi
    /// </summary>
    class HisSupportRequestCmtCreateByUser : BusinessBase
    {
        internal HisSupportRequestCmtCreateByUser()
            : base()
        {
        }

        internal HisSupportRequestCmtCreateByUser(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisSupportRequestCmtSDO data, ref HIS_SUPPORT_REQUEST_CMT resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                HIS_SUPPORT_REQUEST request = null;

                bool valid = true;
                valid = valid && HisSupportRequestUtil.CheckEnable(param);
                valid = valid && IsNotNull(data);
                valid = valid && HisSupportRequestCmtUtil.VerifyVisibleRequest(param, data.SupportRequestId, loginname, ref request);
                valid = valid && HisSupportRequestCmtUtil.CheckContent(param, data.Content);
                if (valid)
                {
                    HIS_SUPPORT_REQUEST_CMT cmt = new HIS_SUPPORT_REQUEST_CMT();
                    cmt.SUPPORT_REQUEST_ID = request.ID;
                    cmt.CONTENT = data.Content.Trim();
                    cmt.CMT_TIME = Inventec.Common.DateTime.Get.Now().Value;
                    cmt.CMT_LOGINNAME = loginname;
                    cmt.CMT_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                    cmt.CMT_TYPE = HisSupportRequestUtil.CMT_TYPE__NGUOI_DUNG;
                    if (!new HisSupportRequestCmtCreate(param).Create(cmt))
                    {
                        throw new Exception("Tao HIS_SUPPORT_REQUEST_CMT that bai. Ket thuc nghiep vu");
                    }
                    resultData = cmt;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
