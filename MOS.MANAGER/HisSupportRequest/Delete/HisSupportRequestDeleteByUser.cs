using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequest
{
    /// <summary>
    /// Nguoi tao huy yeu cau gui nham khi chua ai tiep nhan (api/HisSupportRequest/Delete).
    /// Xoa mem yeu cau cung toan bo trao doi va tep dinh kem trong 1 khoi lenh (QT13)
    /// </summary>
    class HisSupportRequestDeleteByUser : BusinessBase
    {
        internal HisSupportRequestDeleteByUser()
            : base()
        {
        }

        internal HisSupportRequestDeleteByUser(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(long id)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                HIS_SUPPORT_REQUEST raw = null;

                bool valid = true;
                valid = valid && HisSupportRequestUtil.CheckEnable(param);
                valid = valid && HisSupportRequestUtil.VerifyRequest(param, id, ref raw);
                valid = valid && this.CheckAllowDelete(raw, loginname);
                if (valid)
                {
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    sqls.Add("UPDATE HIS_SUPPORT_REQUEST SET IS_DELETE = 1"
                        + ", MODIFIER = :" + SqlBind.AddP(sqlParams, loginname)
                        + ", APP_MODIFIER = :" + SqlBind.AddP(sqlParams, Constant.APPLICATION_CODE)
                        + " WHERE ID = :" + SqlBind.AddP(sqlParams, raw.ID)
                        + " AND SUPPORT_REQUEST_STT = " + HisSupportRequestUtil.STT__MOI_TAO
                        + " AND RECEIVE_LOGINNAME IS NULL"
                        + " AND REQUEST_LOGINNAME = :" + SqlBind.AddP(sqlParams, raw.REQUEST_LOGINNAME)
                        + " AND " + HisSupportRequestUtil.SQL__NOT_DELETED);
                    sqls.Add(HisSupportRequestUtil.SQL__RAISE_IF_NO_ROW_UPDATED);
                    sqls.Add("UPDATE HIS_SUPPORT_REQUEST_CMT SET IS_DELETE = 1"
                        + ", MODIFIER = :" + SqlBind.AddP(sqlParams, loginname)
                        + ", APP_MODIFIER = :" + SqlBind.AddP(sqlParams, Constant.APPLICATION_CODE)
                        + " WHERE SUPPORT_REQUEST_ID = :" + SqlBind.AddP(sqlParams, raw.ID)
                        + " AND " + HisSupportRequestUtil.SQL__NOT_DELETED);
                    sqls.Add("UPDATE HIS_SUPPORT_REQUEST_FILE SET IS_DELETE = 1"
                        + ", MODIFIER = :" + SqlBind.AddP(sqlParams, loginname)
                        + ", APP_MODIFIER = :" + SqlBind.AddP(sqlParams, Constant.APPLICATION_CODE)
                        + " WHERE SUPPORT_REQUEST_ID = :" + SqlBind.AddP(sqlParams, raw.ID)
                        + " AND " + HisSupportRequestUtil.SQL__NOT_DELETED);

                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        this.SetMessageWhenFail(raw.ID, loginname);
                        return false;
                    }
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

        private bool CheckAllowDelete(HIS_SUPPORT_REQUEST raw, string loginname)
        {
            if (!HisSupportRequestUtil.IsOwner(raw.REQUEST_LOGINNAME, loginname))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_ChiDuocXoaYeuCauDoMinhTao);
                return false;
            }
            if (raw.SUPPORT_REQUEST_STT != HisSupportRequestUtil.STT__MOI_TAO || !String.IsNullOrWhiteSpace(raw.RECEIVE_LOGINNAME))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_ChiDuocXoaKhiChuaTiepNhan);
                return false;
            }
            return true;
        }

        private void SetMessageWhenFail(long id, string loginname)
        {
            HIS_SUPPORT_REQUEST current = new HisSupportRequestGet().GetById(id);
            if (current == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_KhongTimThayYeuCau);
            }
            else if (this.CheckAllowDelete(current, loginname))
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisSupportRequest_CapNhatThatBai);
            }
            LogSystem.Warn("Xoa HIS_SUPPORT_REQUEST that bai. ID: " + id);
        }
    }
}
