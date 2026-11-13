using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisAnticipate;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupplyOrder
{
    /// <summary>
    /// Xoa don dat hang o trang thai Nhap (api/HisSupplyOrder/Delete): xoa dong + don trong cung 1 khoi
    /// </summary>
    class HisSupplyOrderDeleteDraft : BusinessBase
    {
        internal HisSupplyOrderDeleteDraft()
            : base()
        {
        }

        internal HisSupplyOrderDeleteDraft(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisSupplyOrderVersionSDO data)
        {
            bool result = false;
            try
            {
                HIS_SUPPLY_ORDER raw = null;
                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && this.VerifyOrder(data, ref raw);
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, raw.MEDI_STOCK_ID);
                if (valid)
                {
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    sqls.Add("DELETE FROM HIS_SUPPLY_ORDER_DETAIL WHERE SUPPLY_ORDER_ID = :" + SqlBind.AddP(ps, raw.ID)
                        + " AND EXISTS (SELECT 1 FROM HIS_SUPPLY_ORDER WHERE ID = :" + SqlBind.AddP(ps, raw.ID) + " AND SUPPLY_ORDER_STT = " + HisSupplyOrderUtil.STT__NHAP + ")");
                    sqls.Add("DELETE FROM HIS_SUPPLY_ORDER WHERE ID = :" + SqlBind.AddP(ps, raw.ID)
                        + " AND NVL(MODIFY_TIME, 0) = :" + SqlBind.AddP(ps, raw.MODIFY_TIME ?? 0)
                        + " AND SUPPLY_ORDER_STT = " + HisSupplyOrderUtil.STT__NHAP);
                    sqls.Add(HisSupplyOrderUtil.SQL__RAISE_IF_NO_ROW_UPDATED);

                    if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                    {
                        HisSupplyOrderUtil.SetMessageWhenFail(param, new List<HIS_SUPPLY_ORDER> { raw }, "Xoa");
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

        private bool VerifyOrder(HisSupplyOrderVersionSDO data, ref HIS_SUPPLY_ORDER raw)
        {
            raw = new HisSupplyOrderGet().GetById(data.OrderId);
            if (raw == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_KhongTimThayDon);
                return false;
            }
            if (raw.SUPPLY_ORDER_STT != HisSupplyOrderUtil.STT__NHAP)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_ChiXoaDonNhap);
                return false;
            }
            if ((raw.MODIFY_TIME ?? 0) != data.ModifyTime)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_DonDaDuocXuLy, raw.SUPPLY_ORDER_CODE);
                return false;
            }
            return true;
        }
    }
}
