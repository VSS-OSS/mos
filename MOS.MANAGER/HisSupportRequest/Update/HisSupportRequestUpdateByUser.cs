using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequest
{
    /// <summary>
    /// Nguoi tao sua tieu de, noi dung, thong tin lien lac khi yeu cau chua co nguoi tiep nhan (api/HisSupportRequest/Update)
    /// </summary>
    class HisSupportRequestUpdateByUser : BusinessBase
    {
        internal HisSupportRequestUpdateByUser()
            : base()
        {
        }

        internal HisSupportRequestUpdateByUser(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisSupportRequestUpdateSDO data, ref HIS_SUPPORT_REQUEST resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                HIS_SUPPORT_REQUEST raw = null;

                bool valid = true;
                valid = valid && HisSupportRequestUtil.CheckEnable(param);
                valid = valid && IsNotNull(data);
                valid = valid && HisSupportRequestUtil.VerifyRequest(param, data.Id, ref raw);
                valid = valid && this.CheckAllowUpdate(raw, loginname);
                valid = valid && HisSupportRequestUtil.CheckTitleAndContent(param, data.Title, data.Content);
                valid = valid && HisSupportRequestUtil.CheckMaxByte(param, HisSupportRequestUtil.TrimToNull(data.ContactInfo), HisSupportRequestUtil.MAX_BYTE__CONTACT_INFO, HisSupportRequestUtil.LABEL__CONTACT_INFO);
                if (valid)
                {
                    //Chi ghi 3 cot duoc sua, dieu kien trang thai nam trong cau UPDATE de khong de len thao tac Tiep nhan xay ra cung luc
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    string sql = "UPDATE HIS_SUPPORT_REQUEST SET TITLE = :" + SqlBind.AddP(sqlParams, data.Title.Trim())
                        + ", CONTENT = :" + SqlBind.AddP(sqlParams, data.Content.Trim())
                        + ", CONTACT_INFO = :" + SqlBind.AddP(sqlParams, HisSupportRequestUtil.TrimToNull(data.ContactInfo))
                        + ", MODIFIER = :" + SqlBind.AddP(sqlParams, loginname)
                        + ", APP_MODIFIER = :" + SqlBind.AddP(sqlParams, Constant.APPLICATION_CODE)
                        + " WHERE ID = :" + SqlBind.AddP(sqlParams, raw.ID)
                        + " AND SUPPORT_REQUEST_STT = " + HisSupportRequestUtil.STT__MOI_TAO
                        + " AND RECEIVE_LOGINNAME IS NULL"
                        + " AND REQUEST_LOGINNAME = :" + SqlBind.AddP(sqlParams, raw.REQUEST_LOGINNAME)
                        + " AND " + HisSupportRequestUtil.SQL__NOT_DELETED;
                    sqls.Add(sql);
                    sqls.Add(HisSupportRequestUtil.SQL__RAISE_IF_NO_ROW_UPDATED);

                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        this.SetMessageWhenFail(raw.ID, loginname);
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

        private bool CheckAllowUpdate(HIS_SUPPORT_REQUEST raw, string loginname)
        {
            if (!HisSupportRequestUtil.IsOwner(raw.REQUEST_LOGINNAME, loginname))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_ChiDuocSuaYeuCauDoMinhTao);
                return false;
            }
            if (raw.SUPPORT_REQUEST_STT != HisSupportRequestUtil.STT__MOI_TAO || !String.IsNullOrWhiteSpace(raw.RECEIVE_LOGINNAME))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_ChiDuocSuaKhiChuaTiepNhan);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Cau UPDATE khong ghi duoc: doc lai de bao dung ly do (vua bi xoa / vua duoc tiep nhan) hoac loi CSDL
        /// </summary>
        private void SetMessageWhenFail(long id, string loginname)
        {
            HIS_SUPPORT_REQUEST current = new HisSupportRequestGet().GetById(id);
            if (current == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_KhongTimThayYeuCau);
            }
            else if (this.CheckAllowUpdate(current, loginname))
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisSupportRequest_CapNhatThatBai);
            }
            LogSystem.Warn("Cap nhat HIS_SUPPORT_REQUEST that bai. ID: " + id);
        }
    }
}
