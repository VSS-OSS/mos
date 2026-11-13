using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisAnticipate;
using MOS.MANAGER.HisSupplier;
using MOS.MANAGER.HisSupplyOrderDetail;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupplyOrder
{
    /// <summary>
    /// Xac nhan dat (api/HisSupplyOrder/Confirm): Nhap -> Da xac nhan dat, ghi nhan luong dat (tru so con lai R mot lan).
    /// Chot gia, thue, he so quy doi, R truoc dat vao dong. Moi don trong 1 lan goi cung thanh cong hoac cung that bai.
    /// Co dong dat vuot R ma chua xac nhan canh bao: tra danh sach canh bao, khong luu.
    /// </summary>
    class HisSupplyOrderConfirm : BusinessBase
    {
        private class LineInfo
        {
            public HIS_SUPPLY_ORDER Order;
            public HIS_SUPPLY_ORDER_DETAIL Detail;
            public bool IsMaterial;
            public long TypeId;
            public decimal? ImpPrice;
            public decimal? ImpVatRatio;
            public decimal ConvertRatio;
            public decimal RemainBefore;
        }

        internal HisSupplyOrderConfirm()
            : base()
        {
        }

        internal HisSupplyOrderConfirm(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisSupplyOrderConfirmSDO data, ref HisSupplyOrderConfirmResultSDO resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                List<HIS_SUPPLY_ORDER> orders = null;
                List<HIS_SUPPLY_ORDER_DETAIL> details = null;
                Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes = null;
                Dictionary<long, HIS_MATERIAL_TYPE> materialTypes = null;
                Dictionary<long, HIS_SUPPLIER> suppliers = null;

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && HisAnticipateSupplyUtil.CheckControl(param, HisAnticipateSupplyCFG.CONTROL_CODE__ORDER, LibraryMessage.Message.Enum.HisSupplyOrder_KhongCoQuyenDatHang);
                valid = valid && this.CheckOrders(data, ref orders);
                valid = valid && this.CheckDetails(orders, ref details, ref medicineTypes, ref materialTypes);
                valid = valid && this.CheckSuppliers(orders, ref suppliers);
                if (valid)
                {
                    List<LineInfo> lines = this.BuildLines(orders, details, medicineTypes, materialTypes);
                    List<HisSupplyOrderOverWarningSDO> warnings = this.GetOverWarnings(lines, medicineTypes, materialTypes);
                    if (warnings.Count > 0 && !data.IsOverWarningConfirmed)
                    {
                        resultData = new HisSupplyOrderConfirmResultSDO();
                        resultData.OverWarnings = warnings;
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_CoMatHangDatVuot);
                        return false;
                    }

                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    foreach (HIS_SUPPLY_ORDER order in orders)
                    {
                        bool hasOver = warnings.Exists(o => o.OrderId == order.ID);
                        sqls.Add("UPDATE HIS_SUPPLY_ORDER SET SUPPLY_ORDER_STT = " + HisSupplyOrderUtil.STT__DA_DAT
                            + ", ORDER_TIME = :" + SqlBind.AddP(ps, now)
                            + ", ORDER_LOGINNAME = :" + SqlBind.AddP(ps, loginname)
                            + ", ORDER_USERNAME = :" + SqlBind.AddP(ps, username)
                            + ", IS_OVER_WARNING_CONFIRMED = " + (hasOver ? "1" : "NULL")
                            + ", MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                            + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                            + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                            + " WHERE ID = :" + SqlBind.AddP(ps, order.ID)
                            + " AND NVL(MODIFY_TIME, 0) = :" + SqlBind.AddP(ps, order.MODIFY_TIME ?? 0)
                            + " AND SUPPLY_ORDER_STT = " + HisSupplyOrderUtil.STT__NHAP);
                        sqls.Add(HisSupplyOrderUtil.SQL__RAISE_IF_NO_ROW_UPDATED);
                    }
                    foreach (LineInfo l in lines)
                    {
                        sqls.Add("UPDATE HIS_SUPPLY_ORDER_DETAIL SET IMP_PRICE = :" + SqlBind.AddP(ps, l.ImpPrice)
                            + ", IMP_VAT_RATIO = :" + SqlBind.AddP(ps, l.ImpVatRatio)
                            + ", IMP_UNIT_CONVERT_RATIO = :" + SqlBind.AddP(ps, l.ConvertRatio)
                            + ", IMP_UNIT_AMOUNT = :" + SqlBind.AddP(ps, l.Detail.AMOUNT / l.ConvertRatio)
                            + ", REMAIN_AMOUNT_BEFORE = :" + SqlBind.AddP(ps, l.RemainBefore)
                            + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                            + " WHERE ID = :" + SqlBind.AddP(ps, l.Detail.ID)
                            + " AND SUPPLY_ORDER_ID = :" + SqlBind.AddP(ps, l.Order.ID));
                        sqls.Add(HisSupplyOrderUtil.SQL__RAISE_IF_NO_ROW_UPDATED);
                    }

                    if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                    {
                        HisSupplyOrderUtil.SetMessageWhenFail(param, orders, "Xac nhan dat");
                        return false;
                    }

                    this.WriteEventLog(orders, lines, warnings, suppliers, medicineTypes, materialTypes);
                    resultData = new HisSupplyOrderConfirmResultSDO();
                    resultData.OverWarnings = warnings;
                    resultData.Orders = HisSupplyOrderUtil.GetResults(orders.Select(o => o.ID).ToList());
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
        /// Don ton tai, o trang thai Nhap, dung phien ban da doc, kho trong pham vi
        /// </summary>
        private bool CheckOrders(HisSupplyOrderConfirmSDO data, ref List<HIS_SUPPLY_ORDER> orders)
        {
            if (data.Orders == null || data.Orders.Count == 0 || data.Orders.Exists(o => o == null))
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                return false;
            }
            List<long> ids = data.Orders.Select(o => o.OrderId).Distinct().ToList();
            if (ids.Count != data.Orders.Count)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                return false;
            }
            HisSupplyOrderFilterQuery filter = new HisSupplyOrderFilterQuery();
            filter.IDs = ids;
            orders = new HisSupplyOrderGet().Get(filter) ?? new List<HIS_SUPPLY_ORDER>();
            if (orders.Count != ids.Count)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_KhongTimThayDon);
                return false;
            }
            foreach (HIS_SUPPLY_ORDER order in orders)
            {
                HisSupplyOrderVersionSDO v = data.Orders.First(o => o.OrderId == order.ID);
                if (order.SUPPLY_ORDER_STT != HisSupplyOrderUtil.STT__NHAP || (order.MODIFY_TIME ?? 0) != v.ModifyTime)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_DonDaDuocXuLy, order.SUPPLY_ORDER_CODE);
                    return false;
                }
                if (!HisAnticipateSupplyUtil.CheckMediStockInScope(param, order.MEDI_STOCK_ID))
                {
                    return false;
                }
            }
            //Thu tu xu ly theo thu tu may tram gui (R truoc dat cua dong sau tru dong truoc cung mat hang)
            List<HIS_SUPPLY_ORDER> found = orders;
            orders = ids.Select(id => found.First(o => o.ID == id)).ToList();
            return true;
        }

        /// <summary>
        /// Moi don phai co dong; moi mat hang con hoat dong va co gia nhap, thue suat nhap tren danh muc (thieu -> tu choi, Q03)
        /// </summary>
        private bool CheckDetails(List<HIS_SUPPLY_ORDER> orders, ref List<HIS_SUPPLY_ORDER_DETAIL> details, ref Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes, ref Dictionary<long, HIS_MATERIAL_TYPE> materialTypes)
        {
            HisSupplyOrderDetailFilterQuery filter = new HisSupplyOrderDetailFilterQuery();
            filter.SUPPLY_ORDER_IDs = orders.Select(o => o.ID).ToList();
            List<HIS_SUPPLY_ORDER_DETAIL> list = new HisSupplyOrderDetailGet().Get(filter) ?? new List<HIS_SUPPLY_ORDER_DETAIL>();
            details = list;
            HIS_SUPPLY_ORDER empty = orders.FirstOrDefault(o => !list.Exists(d => d.SUPPLY_ORDER_ID == o.ID));
            if (empty != null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_ChuaCoMatHang);
                return false;
            }
            HisSupplyOrderUtil.LoadTypes(details.Where(o => o.MEDICINE_TYPE_ID.HasValue).Select(o => o.MEDICINE_TYPE_ID.Value).ToList(),
                details.Where(o => o.MATERIAL_TYPE_ID.HasValue).Select(o => o.MATERIAL_TYPE_ID.Value).ToList(), ref medicineTypes, ref materialTypes);
            List<string> missing = new List<string>();
            foreach (HIS_SUPPLY_ORDER_DETAIL d in details)
            {
                if (d.MEDICINE_TYPE_ID.HasValue)
                {
                    HIS_MEDICINE_TYPE t = null;
                    if (!medicineTypes.TryGetValue(d.MEDICINE_TYPE_ID.Value, out t) || t.IS_ACTIVE != Constant.IS_TRUE)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_MatHangKhongHopLe, t != null ? t.MEDICINE_TYPE_CODE + " - " + t.MEDICINE_TYPE_NAME : d.MEDICINE_TYPE_ID.Value.ToString());
                        return false;
                    }
                    if (!HisAnticipateSupplyUtil.HasPriceAndVat(t.IMP_PRICE, t.IMP_VAT_RATIO))
                    {
                        missing.Add(t.MEDICINE_TYPE_CODE);
                    }
                }
                else
                {
                    HIS_MATERIAL_TYPE t = null;
                    if (!d.MATERIAL_TYPE_ID.HasValue || !materialTypes.TryGetValue(d.MATERIAL_TYPE_ID.Value, out t) || t.IS_ACTIVE != Constant.IS_TRUE)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_MatHangKhongHopLe, t != null ? t.MATERIAL_TYPE_CODE + " - " + t.MATERIAL_TYPE_NAME : (d.MATERIAL_TYPE_ID ?? 0).ToString());
                        return false;
                    }
                    if (!HisAnticipateSupplyUtil.HasPriceAndVat(t.IMP_PRICE, t.IMP_VAT_RATIO))
                    {
                        missing.Add(t.MATERIAL_TYPE_CODE);
                    }
                }
            }
            if (missing.Count > 0)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_MatHangChuaCoGiaThue, String.Join(", ", missing.Distinct()));
                return false;
            }
            return true;
        }

        /// <summary>
        /// NCC cua don con hoat dong
        /// </summary>
        private bool CheckSuppliers(List<HIS_SUPPLY_ORDER> orders, ref Dictionary<long, HIS_SUPPLIER> suppliers)
        {
            HisSupplierFilterQuery filter = new HisSupplierFilterQuery();
            filter.IDs = orders.Select(o => o.SUPPLIER_ID).Distinct().ToList();
            suppliers = (new HisSupplierGet().Get(filter) ?? new List<HIS_SUPPLIER>()).ToDictionary(o => o.ID);
            foreach (HIS_SUPPLY_ORDER order in orders)
            {
                HIS_SUPPLIER s = null;
                if (!suppliers.TryGetValue(order.SUPPLIER_ID, out s) || s.IS_ACTIVE != Constant.IS_TRUE)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_NhaCungCapKhongHopLe, s != null ? s.SUPPLIER_NAME : order.SUPPLIER_ID.ToString());
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Gia/thue/he so lay tu danh muc tai thoi diem xac nhan; R truoc dat = R hien tai tru cac dong cung mat hang, cung kho dat truoc trong lan goi nay
        /// </summary>
        private List<LineInfo> BuildLines(List<HIS_SUPPLY_ORDER> orders, List<HIS_SUPPLY_ORDER_DETAIL> details, Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes, Dictionary<long, HIS_MATERIAL_TYPE> materialTypes)
        {
            List<LineInfo> lines = new List<LineInfo>();
            Dictionary<long, Dictionary<string, HisSupplyOrderBalanceSDO>> balances = new Dictionary<long, Dictionary<string, HisSupplyOrderBalanceSDO>>();
            foreach (long stockId in orders.Select(o => o.MEDI_STOCK_ID).Distinct())
            {
                List<long> orderIds = orders.Where(o => o.MEDI_STOCK_ID == stockId).Select(o => o.ID).ToList();
                List<HIS_SUPPLY_ORDER_DETAIL> ds = details.Where(o => orderIds.Contains(o.SUPPLY_ORDER_ID)).ToList();
                balances[stockId] = HisSupplyOrderUtil.GetBalance(stockId,
                    ds.Where(o => o.MEDICINE_TYPE_ID.HasValue).Select(o => o.MEDICINE_TYPE_ID.Value).ToList(),
                    ds.Where(o => o.MATERIAL_TYPE_ID.HasValue).Select(o => o.MATERIAL_TYPE_ID.Value).ToList());
            }
            Dictionary<string, decimal> used = new Dictionary<string, decimal>();
            foreach (HIS_SUPPLY_ORDER order in orders)
            {
                foreach (HIS_SUPPLY_ORDER_DETAIL d in details.Where(o => o.SUPPLY_ORDER_ID == order.ID).OrderBy(o => o.ID))
                {
                    LineInfo l = new LineInfo();
                    l.Order = order;
                    l.Detail = d;
                    l.IsMaterial = d.MATERIAL_TYPE_ID.HasValue;
                    l.TypeId = d.MATERIAL_TYPE_ID ?? d.MEDICINE_TYPE_ID.Value;
                    if (l.IsMaterial)
                    {
                        HIS_MATERIAL_TYPE t = materialTypes[l.TypeId];
                        l.ImpPrice = t.IMP_PRICE;
                        l.ImpVatRatio = t.IMP_VAT_RATIO;
                        l.ConvertRatio = HisSupplyOrderUtil.GetConvertRatio(t.IMP_UNIT_CONVERT_RATIO);
                    }
                    else
                    {
                        HIS_MEDICINE_TYPE t = medicineTypes[l.TypeId];
                        l.ImpPrice = t.IMP_PRICE;
                        l.ImpVatRatio = t.IMP_VAT_RATIO;
                        l.ConvertRatio = HisSupplyOrderUtil.GetConvertRatio(t.IMP_UNIT_CONVERT_RATIO);
                    }
                    string key = HisSupplyOrderUtil.Key(l.IsMaterial, l.TypeId);
                    string usedKey = order.MEDI_STOCK_ID + "_" + key;
                    HisSupplyOrderBalanceSDO b = null;
                    decimal remain = balances[order.MEDI_STOCK_ID].TryGetValue(key, out b) ? b.RemainAmount : 0;
                    decimal u = 0;
                    used.TryGetValue(usedKey, out u);
                    l.RemainBefore = remain - u;
                    used[usedKey] = u + d.AMOUNT;
                    lines.Add(l);
                }
            }
            return lines;
        }

        private List<HisSupplyOrderOverWarningSDO> GetOverWarnings(List<LineInfo> lines, Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes, Dictionary<long, HIS_MATERIAL_TYPE> materialTypes)
        {
            List<HisSupplyOrderOverWarningSDO> result = new List<HisSupplyOrderOverWarningSDO>();
            foreach (LineInfo l in lines.Where(o => o.Detail.AMOUNT > o.RemainBefore))
            {
                HisSupplyOrderOverWarningSDO w = new HisSupplyOrderOverWarningSDO();
                w.OrderId = l.Order.ID;
                w.SupplyOrderCode = l.Order.SUPPLY_ORDER_CODE;
                w.TypeId = l.TypeId;
                w.IsMaterial = l.IsMaterial;
                if (l.IsMaterial)
                {
                    w.TypeCode = materialTypes[l.TypeId].MATERIAL_TYPE_CODE;
                    w.TypeName = materialTypes[l.TypeId].MATERIAL_TYPE_NAME;
                }
                else
                {
                    w.TypeCode = medicineTypes[l.TypeId].MEDICINE_TYPE_CODE;
                    w.TypeName = medicineTypes[l.TypeId].MEDICINE_TYPE_NAME;
                }
                w.RemainAmount = l.RemainBefore;
                w.OrderAmount = l.Detail.AMOUNT;
                w.OverAmount = l.Detail.AMOUNT - Math.Max(0, l.RemainBefore);
                result.Add(w);
            }
            return result;
        }

        private void WriteEventLog(List<HIS_SUPPLY_ORDER> orders, List<LineInfo> lines, List<HisSupplyOrderOverWarningSDO> warnings, Dictionary<long, HIS_SUPPLIER> suppliers,
            Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes, Dictionary<long, HIS_MATERIAL_TYPE> materialTypes)
        {
            try
            {
                foreach (HIS_SUPPLY_ORDER order in orders)
                {
                    List<string> items = new List<string>();
                    foreach (LineInfo l in lines.Where(o => o.Order.ID == order.ID))
                    {
                        string code = l.IsMaterial ? materialTypes[l.TypeId].MATERIAL_TYPE_CODE : medicineTypes[l.TypeId].MEDICINE_TYPE_CODE;
                        string item = code + ": " + HisAnticipateSupplyUtil.FormatAmount(l.Detail.AMOUNT);
                        HisSupplyOrderOverWarningSDO w = warnings.FirstOrDefault(o => o.OrderId == order.ID && o.TypeId == l.TypeId && o.IsMaterial == l.IsMaterial);
                        if (w != null)
                        {
                            item += " (vượt " + HisAnticipateSupplyUtil.FormatAmount(w.OverAmount) + ")";
                        }
                        items.Add(item);
                    }
                    HIS_SUPPLIER s = null;
                    suppliers.TryGetValue(order.SUPPLIER_ID, out s);
                    new EventLogGenerator(EventLog.Enum.HisSupplyOrder_XacNhanDat, order.SUPPLY_ORDER_CODE,
                        s != null ? s.SUPPLIER_NAME : order.SUPPLIER_ID.ToString(),
                        HisAnticipateSupplyUtil.GetMediStockName(order.MEDI_STOCK_ID),
                        HisAnticipateSupplyUtil.Cut(String.Join("; ", items), HisAnticipateSupplyUtil.MAX_LENGTH__EVENT_LOG_DETAIL)).Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
