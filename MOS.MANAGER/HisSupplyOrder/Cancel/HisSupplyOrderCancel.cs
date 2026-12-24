using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisAnticipate;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Text;

namespace MOS.MANAGER.HisSupplyOrder
{
    /// <summary>
    /// Huy don da xac nhan dat (api/HisSupplyOrder/Cancel): Da xac nhan dat -> Da huy, hoan luong dat vao so con lai (O giam, R tang tu nhien).
    /// Don da co phieu nhap doi chieu (moi trang thai) thi tu choi (Q05). Khong tu huy phieu kho, khong gui thu thong bao huy (Q09).
    /// </summary>
    class HisSupplyOrderCancel : BusinessBase
    {
        internal HisSupplyOrderCancel()
            : base()
        {
        }

        internal HisSupplyOrderCancel(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisSupplyOrderCancelSDO data, ref HisSupplyOrderResultSDO resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                HIS_SUPPLY_ORDER raw = null;
                string reason = null;

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && this.CheckReason(data, ref reason);
                valid = valid && this.VerifyOrder(data, ref raw);
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, raw.MEDI_STOCK_ID);
                valid = valid && HisAnticipateSupplyUtil.CheckControl(param, HisAnticipateSupplyCFG.CONTROL_CODE__ORDER, LibraryMessage.Message.Enum.HisSupplyOrder_KhongCoQuyenDatHang);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    //Dieu kien "chua co phieu nhap doi chieu" nam trong cau UPDATE: phieu nhap tao cung luc thi 1 trong 2 that bai
                    string cancelSql = "UPDATE HIS_SUPPLY_ORDER SET SUPPLY_ORDER_STT = " + HisSupplyOrderUtil.STT__DA_HUY
                        + ", CANCEL_TIME = :" + SqlBind.AddP(ps, now)
                        + ", CANCEL_LOGINNAME = :" + SqlBind.AddP(ps, loginname)
                        + ", CANCEL_USERNAME = :" + SqlBind.AddP(ps, username)
                        + ", CANCEL_REASON = :" + SqlBind.AddP(ps, reason)
                        + ", MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                        + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                        + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                        + " WHERE ID = :" + SqlBind.AddP(ps, raw.ID)
                        + " AND NVL(MODIFY_TIME, 0) = :" + SqlBind.AddP(ps, raw.MODIFY_TIME ?? 0)
                        + " AND SUPPLY_ORDER_STT = " + HisSupplyOrderUtil.STT__DA_DAT
                        + " AND NOT EXISTS (SELECT 1 FROM HIS_IMP_MEST IMME WHERE IMME.SUPPLY_ORDER_ID = HIS_SUPPLY_ORDER.ID AND NVL(IMME.IS_DELETE, 0) = 0)";
                    if (HisAnticipateSupplyCFG.IS_NEW_PROCESS)
                    {
                        cancelSql += HisSupplyOrderUtil.SqlNotSending(ps);
                    }
                    sqls.Add(HisSupplyOrderUtil.WithRaise(cancelSql));

                    if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                    {
                        if (this.HasImpMest(raw.ID))
                        {
                            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_DaCoPhieuNhapKhongDuocHuy, raw.SUPPLY_ORDER_CODE);
                        }
                        else
                        {
                            HisSupplyOrderUtil.SetMessageWhenFail(param, new List<HIS_SUPPLY_ORDER> { raw }, "Huy");
                        }
                        return false;
                    }

                    new EventLogGenerator(EventLog.Enum.HisSupplyOrder_HuyDon, raw.SUPPLY_ORDER_CODE, reason).Run();
                    List<HisSupplyOrderResultSDO> results = HisSupplyOrderUtil.GetResults(new List<long> { raw.ID });
                    resultData = results.Count > 0 ? results[0] : null;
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

        private bool CheckReason(HisSupplyOrderCancelSDO data, ref string reason)
        {
            reason = data.CancelReason != null ? data.CancelReason.Trim() : null;
            if (String.IsNullOrEmpty(reason))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_ChuaNhapLyDoHuy);
                return false;
            }
            if (Encoding.UTF8.GetByteCount(reason) > HisSupplyOrderUtil.MAX_BYTE__CANCEL_REASON)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_LyDoHuyQuaDai, HisSupplyOrderUtil.MAX_BYTE__CANCEL_REASON.ToString());
                return false;
            }
            return true;
        }

        private bool VerifyOrder(HisSupplyOrderCancelSDO data, ref HIS_SUPPLY_ORDER raw)
        {
            raw = new HisSupplyOrderGet().GetById(data.OrderId);
            if (raw == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_KhongTimThayDon);
                return false;
            }
            if (raw.SUPPLY_ORDER_STT != HisSupplyOrderUtil.STT__DA_DAT)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_KhongODaXacNhanDat, raw.SUPPLY_ORDER_CODE);
                return false;
            }
            if ((raw.MODIFY_TIME ?? 0) != data.ModifyTime)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_DonDaDuocXuLy, raw.SUPPLY_ORDER_CODE);
                return false;
            }
            if (HisAnticipateSupplyCFG.IS_NEW_PROCESS && !HisSupplyOrderUtil.CheckNotSending(param, raw))
            {
                return false;
            }
            if (this.HasImpMest(raw.ID))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_DaCoPhieuNhapKhongDuocHuy, raw.SUPPLY_ORDER_CODE);
                return false;
            }
            return true;
        }

        private bool HasImpMest(long orderId)
        {
            return DAOWorker.SqlDAO.GetSqlSingle<decimal>("SELECT COUNT(1) FROM HIS_IMP_MEST WHERE SUPPLY_ORDER_ID = :param1 AND NVL(IS_DELETE, 0) = 0", orderId) > 0;
        }
    }
}
