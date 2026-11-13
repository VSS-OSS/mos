using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisAnticipateMaty;
using MOS.MANAGER.HisAnticipateMety;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAnticipate
{
    /// <summary>
    /// Ke toan khong duyet (api/HisAnticipate/SupplyReturn): Cho ke toan -> Tra ve, giu so phieu, khong cong vao so da duyet.
    /// Xoa SL duyet tren dong de lan duyet sau mac dinh lai = SL xin moi. Phieu can Duoc xac nhan khi gui lai se qua Duoc lai (Q07 - de xuat).
    /// </summary>
    class HisAnticipateSupplyReturn : BusinessBase
    {
        internal HisAnticipateSupplyReturn()
            : base()
        {
        }

        internal HisAnticipateSupplyReturn(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisAnticipateSupplyReturnSDO data, ref HisAnticipateSupplyResultSDO resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                HIS_ANTICIPATE raw = null;
                string reason = null;

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && this.CheckReason(data, ref reason);
                valid = valid && HisAnticipateSupplyUtil.VerifySupplyAnticipate(param, data.Id, ref raw);
                valid = valid && this.CheckSttAndVersion(raw, data.ModifyTime);
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, raw.RECEIVE_MEDI_STOCK_ID ?? 0);
                valid = valid && HisAnticipateSupplyUtil.CheckControl(param, HisAnticipateSupplyCFG.CONTROL_CODE__APPROVE, LibraryMessage.Message.Enum.HisAnticipateSupply_KhongCoQuyenDuyet);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    sqls.Add("UPDATE HIS_ANTICIPATE SET SUPPLY_STT = " + HisAnticipateSupplyUtil.SUPPLY_STT__TRA_VE
                        + ", RETURN_TIME = :" + SqlBind.AddP(ps, now)
                        + ", RETURN_LOGINNAME = :" + SqlBind.AddP(ps, loginname)
                        + ", RETURN_USERNAME = :" + SqlBind.AddP(ps, username)
                        + ", RETURN_REASON = :" + SqlBind.AddP(ps, reason)
                        + ", MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                        + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                        + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                        + " WHERE ID = :" + SqlBind.AddP(ps, raw.ID)
                        + " AND NVL(MODIFY_TIME, 0) = :" + SqlBind.AddP(ps, raw.MODIFY_TIME ?? 0)
                        + " AND SUPPLY_STT = " + HisAnticipateSupplyUtil.SUPPLY_STT__CHO_KE_TOAN);
                    sqls.Add(HisAnticipateSupplyUtil.SQL__RAISE_IF_NO_ROW_UPDATED);
                    sqls.Add("UPDATE HIS_ANTICIPATE_METY SET APPROVAL_AMOUNT = NULL WHERE ANTICIPATE_ID = :" + SqlBind.AddP(ps, raw.ID) + " AND APPROVAL_AMOUNT IS NOT NULL");
                    sqls.Add("UPDATE HIS_ANTICIPATE_MATY SET APPROVAL_AMOUNT = NULL WHERE ANTICIPATE_ID = :" + SqlBind.AddP(ps, raw.ID) + " AND APPROVAL_AMOUNT IS NOT NULL");

                    if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                    {
                        HisAnticipateSupplyUtil.SetMessageWhenFail(param, raw, "Khong duyet");
                        return false;
                    }

                    this.WriteEventLog(raw, reason, data.Lines);
                    resultData = HisAnticipateSupplyUtil.GetResult(raw.ID);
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

        /// <summary>
        /// Ly do khong duyet: tam bat buoc (Q07)
        /// </summary>
        private bool CheckReason(HisAnticipateSupplyReturnSDO data, ref string reason)
        {
            reason = data.Reason != null ? data.Reason.Trim() : null;
            if (String.IsNullOrEmpty(reason))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_ChuaNhapLyDoKhongDuyet);
                return false;
            }
            if (HisAnticipateSupplyUtil.IsTooLong(reason, HisAnticipateSupplyUtil.MAX_BYTE__RETURN_REASON))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_LyDoKhongDuyetQuaDai, HisAnticipateSupplyUtil.MAX_BYTE__RETURN_REASON.ToString());
                return false;
            }
            return true;
        }

        private bool CheckSttAndVersion(HIS_ANTICIPATE raw, long modifyTime)
        {
            if (raw.SUPPLY_STT != HisAnticipateSupplyUtil.SUPPLY_STT__CHO_KE_TOAN || (raw.MODIFY_TIME ?? 0) != modifyTime)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_DaDuocXuLyHoacThayDoi);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Ghi ly do va SL duyet dang nhap do (neu may tram gui kem); loi ghi nhat ky khong lam hong nghiep vu
        /// </summary>
        private void WriteEventLog(HIS_ANTICIPATE raw, string reason, List<HisAnticipateSupplyApproveLineSDO> lines)
        {
            try
            {
                string detail = "";
                if (lines != null && lines.Count > 0)
                {
                    List<HIS_ANTICIPATE_METY> meties = new HisAnticipateMetyGet().GetByAnticipateId(raw.ID) ?? new List<HIS_ANTICIPATE_METY>();
                    List<HIS_ANTICIPATE_MATY> maties = new HisAnticipateMatyGet().GetByAnticipateId(raw.ID) ?? new List<HIS_ANTICIPATE_MATY>();
                    detail = HisAnticipateSupplyApprove.BuildLineDetail(lines, meties, maties);
                }
                new EventLogGenerator(EventLog.Enum.HisAnticipate_KhongDuyetDuTruCungUng, raw.ANTICIPATE_CODE, reason,
                    HisAnticipateSupplyUtil.Cut(detail, HisAnticipateSupplyUtil.MAX_LENGTH__EVENT_LOG_DETAIL)).Run();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
