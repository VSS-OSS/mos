using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisSupportRequest;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequestCmt
{
    /// <summary>
    /// Sua noi dung trao doi do chinh minh viet (api/HisSupportRequestCmt/Update). Dong he thong khong ai sua duoc
    /// </summary>
    class HisSupportRequestCmtUpdateByUser : BusinessBase
    {
        internal HisSupportRequestCmtUpdateByUser()
            : base()
        {
        }

        internal HisSupportRequestCmtUpdateByUser(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisSupportRequestCmtSDO data, ref HIS_SUPPORT_REQUEST_CMT resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                HIS_SUPPORT_REQUEST_CMT raw = null;

                bool valid = true;
                valid = valid && HisSupportRequestUtil.CheckEnable(param);
                valid = valid && IsNotNull(data);
                valid = valid && HisSupportRequestCmtUtil.VerifyVisibleCmt(param, data.Id, loginname, ref raw);
                valid = valid && HisSupportRequestCmtUtil.CheckContent(param, data.Content);
                valid = valid && HisSupportRequestCmtUtil.CheckEditable(param, raw, loginname);
                if (valid)
                {
                    //Chi ghi cot CONTENT; CMT_TIME giu nguyen thoi diem viet, MODIFY_TIME do trigger cap nhat
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    sqls.Add("UPDATE HIS_SUPPORT_REQUEST_CMT SET CONTENT = :" + SqlBind.AddP(sqlParams, data.Content.Trim())
                        + ", MODIFIER = :" + SqlBind.AddP(sqlParams, loginname)
                        + ", APP_MODIFIER = :" + SqlBind.AddP(sqlParams, Constant.APPLICATION_CODE)
                        + " WHERE ID = :" + SqlBind.AddP(sqlParams, raw.ID)
                        + " AND CMT_LOGINNAME = :" + SqlBind.AddP(sqlParams, raw.CMT_LOGINNAME)
                        + " AND (CMT_TYPE IS NULL OR CMT_TYPE <> " + HisSupportRequestUtil.CMT_TYPE__HE_THONG + ")"
                        + " AND " + HisSupportRequestUtil.SQL__NOT_DELETED);
                    sqls.Add(HisSupportRequestUtil.SQL__RAISE_IF_NO_ROW_UPDATED);

                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        HisSupportRequestCmtUtil.SetMessageWhenFail(param, raw.ID);
                        return false;
                    }
                    resultData = new HisSupportRequestCmtGet().GetById(raw.ID);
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
