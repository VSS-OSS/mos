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
    /// Ghi nhan yeu cau da chuyen tiep len cong ty, chuyen sang "Da chuyen cong ty" (api/HisSupportRequest/Forward).
    /// Ma doi chieu ben cong ty khong bat buoc: he thong cong ty thuong khong tra ve ma
    /// </summary>
    class HisSupportRequestForward : BusinessBase
    {
        internal HisSupportRequestForward()
            : base()
        {
        }

        internal HisSupportRequestForward(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisSupportRequestForwardSDO data, ref HIS_SUPPORT_REQUEST resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                HIS_SUPPORT_REQUEST raw = null;

                bool valid = true;
                valid = valid && HisSupportRequestUtil.CheckEnable(param);
                valid = valid && IsNotNull(data);
                valid = valid && this.CheckAdmin(loginname);
                valid = valid && HisSupportRequestUtil.VerifyRequest(param, data.Id, ref raw);
                valid = valid && this.CheckStt(raw);
                valid = valid && this.CheckData(data);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    //Chong chuyen tiep 2 lan dua vao dieu kien trang thai (ma doi chieu thuong de trong nen khong dua vao ma);
                    //CRM_REQUEST_CODE IS NULL giu quy tac "chua co ma doi chieu cua cong ty"
                    sqls.Add("UPDATE HIS_SUPPORT_REQUEST SET SUPPORT_REQUEST_STT = " + HisSupportRequestUtil.STT__DA_CHUYEN_CONG_TY
                        + ", CRM_REQUEST_CODE = :" + SqlBind.AddP(sqlParams, HisSupportRequestUtil.TrimToNull(data.CrmRequestCode))
                        + ", FORWARD_LOGINNAME = :" + SqlBind.AddP(sqlParams, loginname)
                        + ", FORWARD_TIME = :" + SqlBind.AddP(sqlParams, now)
                        + ", FINISH_NOTE = :" + SqlBind.AddP(sqlParams, HisSupportRequestUtil.TrimToNull(data.FinishNote))
                        + ", MODIFIER = :" + SqlBind.AddP(sqlParams, loginname)
                        + ", APP_MODIFIER = :" + SqlBind.AddP(sqlParams, Constant.APPLICATION_CODE)
                        + " WHERE ID = :" + SqlBind.AddP(sqlParams, raw.ID)
                        + " AND SUPPORT_REQUEST_STT IN (" + HisSupportRequestUtil.STT__MOI_TAO + ", " + HisSupportRequestUtil.STT__DANG_XU_LY + ")"
                        + " AND CRM_REQUEST_CODE IS NULL"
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
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_KhongCoQuyenChuyenTiep);
                return false;
            }
            return true;
        }

        private bool CheckStt(HIS_SUPPORT_REQUEST raw)
        {
            if (raw.SUPPORT_REQUEST_STT != HisSupportRequestUtil.STT__MOI_TAO && raw.SUPPORT_REQUEST_STT != HisSupportRequestUtil.STT__DANG_XU_LY)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_DaKetThucKhongChuyenTiepDuoc);
                return false;
            }
            if (!String.IsNullOrWhiteSpace(raw.CRM_REQUEST_CODE))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_DaChuyenSangCongTy);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Ma doi chieu va ghi chu deu khong bat buoc, co nhap thi khong vuot qua kich thuoc cot
        /// </summary>
        private bool CheckData(HisSupportRequestForwardSDO data)
        {
            return HisSupportRequestUtil.CheckMaxByte(param, HisSupportRequestUtil.TrimToNull(data.CrmRequestCode), HisSupportRequestUtil.MAX_BYTE__CRM_REQUEST_CODE, HisSupportRequestUtil.LABEL__CRM_REQUEST_CODE)
                && HisSupportRequestUtil.CheckMaxByte(param, HisSupportRequestUtil.TrimToNull(data.FinishNote), HisSupportRequestUtil.MAX_BYTE__FINISH_NOTE, HisSupportRequestUtil.LABEL__FORWARD_NOTE);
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
            LogSystem.Warn("Chuyen tiep HIS_SUPPORT_REQUEST len cong ty that bai. ID: " + id);
        }
    }
}
