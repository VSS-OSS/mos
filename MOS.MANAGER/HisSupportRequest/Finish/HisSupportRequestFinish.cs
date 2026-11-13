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
    /// Bo phan quan tri dong viec: "Dang xu ly" -> "Hoan thanh" hoac "Tu choi" kem ghi chu (api/HisSupportRequest/Finish)
    /// </summary>
    class HisSupportRequestFinish : BusinessBase
    {
        internal HisSupportRequestFinish()
            : base()
        {
        }

        internal HisSupportRequestFinish(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisSupportRequestFinishSDO data, ref HIS_SUPPORT_REQUEST resultData)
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
                    sqls.Add("UPDATE HIS_SUPPORT_REQUEST SET SUPPORT_REQUEST_STT = :" + SqlBind.AddP(sqlParams, data.SupportRequestStt)
                        + ", FINISH_NOTE = :" + SqlBind.AddP(sqlParams, HisSupportRequestUtil.TrimToNull(data.FinishNote))
                        + ", FINISH_TIME = :" + SqlBind.AddP(sqlParams, now)
                        + ", MODIFIER = :" + SqlBind.AddP(sqlParams, loginname)
                        + ", APP_MODIFIER = :" + SqlBind.AddP(sqlParams, Constant.APPLICATION_CODE)
                        + " WHERE ID = :" + SqlBind.AddP(sqlParams, raw.ID)
                        + " AND SUPPORT_REQUEST_STT = " + HisSupportRequestUtil.STT__DANG_XU_LY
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
            if (raw.SUPPORT_REQUEST_STT != HisSupportRequestUtil.STT__DANG_XU_LY)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_ChiDuocDongKhiDangXuLy);
                return false;
            }
            return true;
        }

        private bool CheckData(HisSupportRequestFinishSDO data)
        {
            if (data.SupportRequestStt != HisSupportRequestUtil.STT__HOAN_THANH && data.SupportRequestStt != HisSupportRequestUtil.STT__TU_CHOI)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_TrangThaiChuyenDenKhongHopLe);
                return false;
            }
            string note = HisSupportRequestUtil.TrimToNull(data.FinishNote);
            if (data.SupportRequestStt == HisSupportRequestUtil.STT__TU_CHOI && note == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupportRequest_ChuaNhapLyDoTuChoi);
                return false;
            }
            return HisSupportRequestUtil.CheckMaxByte(param, note, HisSupportRequestUtil.MAX_BYTE__FINISH_NOTE, HisSupportRequestUtil.LABEL__FINISH_NOTE);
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
            LogSystem.Warn("Dong HIS_SUPPORT_REQUEST that bai. ID: " + id);
        }
    }
}
