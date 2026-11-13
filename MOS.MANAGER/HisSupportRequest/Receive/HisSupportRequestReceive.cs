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
    /// Bo phan quan tri tiep nhan yeu cau: "Moi tao" -> "Dang xu ly", ghi nguoi tiep nhan (api/HisSupportRequest/Receive)
    /// </summary>
    class HisSupportRequestReceive : BusinessBase
    {
        internal HisSupportRequestReceive()
            : base()
        {
        }

        internal HisSupportRequestReceive(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(long id, ref HIS_SUPPORT_REQUEST resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                HIS_SUPPORT_REQUEST raw = null;

                bool valid = true;
                valid = valid && HisSupportRequestUtil.CheckEnable(param);
                valid = valid && this.CheckAdmin(loginname);
                valid = valid && HisSupportRequestUtil.VerifyRequest(param, id, ref raw);
                valid = valid && this.CheckStt(raw);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    //Dieu kien trang thai nam trong cau UPDATE: 2 quan tri bam Tiep nhan cung luc thi chi 1 nguoi thanh cong
                    sqls.Add("UPDATE HIS_SUPPORT_REQUEST SET SUPPORT_REQUEST_STT = " + HisSupportRequestUtil.STT__DANG_XU_LY
                        + ", RECEIVE_LOGINNAME = :" + SqlBind.AddP(sqlParams, loginname)
                        + ", RECEIVE_USERNAME = :" + SqlBind.AddP(sqlParams, username)
                        + ", RECEIVE_TIME = :" + SqlBind.AddP(sqlParams, now)
                        + ", MODIFIER = :" + SqlBind.AddP(sqlParams, loginname)
                        + ", APP_MODIFIER = :" + SqlBind.AddP(sqlParams, Constant.APPLICATION_CODE)
                        + " WHERE ID = :" + SqlBind.AddP(sqlParams, raw.ID)
                        + " AND SUPPORT_REQUEST_STT = " + HisSupportRequestUtil.STT__MOI_TAO
                        + " AND " + HisSupportRequestUtil.SQL__NOT_DELETED);
                    sqls.Add(HisSupportRequestUtil.SQL__RAISE_IF_NO_ROW_UPDATED);

                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        this.SetMessageWhenFail(raw.ID);
                        return false;
                    }
                    resultData = new HisSupportRequestGet().GetById(raw.ID);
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

        private bool CheckAdmin(string loginname)
        {
            if (!HisSupportRequestUtil.IsAdmin(loginname))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_KhongCoQuyenXuLy);
                return false;
            }
            return true;
        }

        private bool CheckStt(HIS_SUPPORT_REQUEST raw)
        {
            if (raw.SUPPORT_REQUEST_STT != HisSupportRequestUtil.STT__MOI_TAO)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_DaTiepNhanHoacDaKetThuc);
                return false;
            }
            return true;
        }

        private void SetMessageWhenFail(long id)
        {
            HIS_SUPPORT_REQUEST current = new HisSupportRequestGet().GetById(id);
            if (current == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_KhongTimThayYeuCau);
            }
            else if (this.CheckStt(current))
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisSupportRequest_CapNhatThatBai);
            }
            LogSystem.Warn("Tiep nhan HIS_SUPPORT_REQUEST that bai. ID: " + id);
        }
    }
}
