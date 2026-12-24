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
    /// Tach lam 3 buoc Check / AddSaveSql / WriteLog de man Gui mail dung lai cho don nhap.
    /// </summary>
    class HisSupplyOrderConfirm : BusinessBase
    {
        internal class LineInfo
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

        //Du lieu doc o Check, dung lai o AddSaveSql va WriteLog
        private List<HIS_SUPPLY_ORDER> orders;
        private List<HIS_SUPPLY_ORDER_DETAIL> details;
        private Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes;
        private Dictionary<long, HIS_MATERIAL_TYPE> materialTypes;
        private Dictionary<long, HIS_SUPPLIER> suppliers;
        private List<LineInfo> lines;
        private List<HisSupplyOrderOverWarningSDO> warnings;

        internal List<HIS_SUPPLY_ORDER> Orders { get { return this.orders; } }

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
                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && this.Check(data, false, ref resultData);
                if (valid)
                {
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    this.AddSaveSql(sqls, ps, false);

                    if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                    {
                        HisSupplyOrderUtil.SetMessageWhenFail(param, this.orders, "Xac nhan dat");
                        return false;
                    }

                    this.WriteLog();
                    resultData = new HisSupplyOrderConfirmResultSDO();
                    resultData.OverWarnings = this.warnings;
                    resultData.Orders = HisSupplyOrderUtil.GetResults(this.orders.Select(o => o.ID).ToList());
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
        /// Kiem quyen, don, gia, thue, NCC va canh bao dat vuot. Co canh bao ma chua xac nhan thi tra OverWarnings va false.
        /// isFromMail: goi tu man Gui mail cho don nhap, kiem them gia/thue/he so da luu o dong con khop danh muc khong.
        /// </summary>
        internal bool Check(HisSupplyOrderConfirmSDO data, bool isFromMail, ref HisSupplyOrderConfirmResultSDO resultData)
        {
            bool valid = true;
            valid = valid && HisAnticipateSupplyUtil.CheckControl(param, HisAnticipateSupplyCFG.CONTROL_CODE__ORDER, LibraryMessage.Message.Enum.HisSupplyOrder_KhongCoQuyenDatHang);
            valid = valid && this.CheckOrders(data, isFromMail);
            valid = valid && this.CheckDetails();
            valid = valid && this.CheckSuppliers();
            if (!valid)
            {
                return false;
            }
            this.lines = this.BuildLines();
            if (isFromMail && !this.CheckSavedPrice())
            {
                return false;
            }
            this.warnings = this.GetOverWarnings();
            if (this.warnings.Count > 0 && !data.IsOverWarningConfirmed)
            {
                resultData = new HisSupplyOrderConfirmResultSDO();
                resultData.OverWarnings = this.warnings;
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_CoMatHangDatVuot);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Them cau UPDATE don va cac cau UPDATE dong vao mot lan Execute chung.
        /// isFromMail = false: don con dung phien ban da doc va khong dang gui mail.
        /// isFromMail = true: trigger da doi MODIFY_TIME o buoc danh dau Dang gui, nen chi so trang thai va MAIL_STT.
        /// </summary>
        internal void AddSaveSql(List<string> sqls, Dictionary<string, object> ps, bool isFromMail)
        {
            string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
            string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
            long now = Inventec.Common.DateTime.Get.Now().Value;
            bool isNewProcess = HisAnticipateSupplyCFG.IS_NEW_PROCESS;
            foreach (HIS_SUPPLY_ORDER order in this.orders)
            {
                bool hasOver = this.warnings.Exists(o => o.OrderId == order.ID);
                //Ngay dat / nguoi dat da ghi luc lap don thi giu nguyen; khoa tat thi 3 cot dang trong nen ket qua nhu cu
                string sql = "UPDATE HIS_SUPPLY_ORDER SET SUPPLY_ORDER_STT = " + HisSupplyOrderUtil.STT__DA_DAT
                    + ", ORDER_TIME = NVL(ORDER_TIME, :" + SqlBind.AddP(ps, now) + ")"
                    + ", ORDER_LOGINNAME = NVL(ORDER_LOGINNAME, :" + SqlBind.AddP(ps, loginname) + ")"
                    + ", ORDER_USERNAME = NVL(ORDER_USERNAME, :" + SqlBind.AddP(ps, username) + ")"
                    + ", IS_OVER_WARNING_CONFIRMED = " + (hasOver ? "1" : "NULL")
                    + ", MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                    + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                    + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                    + " WHERE ID = :" + SqlBind.AddP(ps, order.ID)
                    + " AND SUPPLY_ORDER_STT = " + HisSupplyOrderUtil.STT__NHAP;
                if (isFromMail)
                {
                    sql += " AND NVL(MAIL_STT, 0) = " + HisSupplyOrderUtil.MAIL_STT__DANG_GUI;
                }
                else
                {
                    sql += " AND NVL(MODIFY_TIME, 0) = :" + SqlBind.AddP(ps, order.MODIFY_TIME ?? 0);
                    if (isNewProcess)
                    {
                        sql += HisSupplyOrderUtil.SqlNotSending(ps);
                    }
                }
                sqls.Add(HisSupplyOrderUtil.WithRaise(sql));
            }
            foreach (LineInfo l in this.lines)
            {
                sqls.Add(HisSupplyOrderUtil.WithRaise("UPDATE HIS_SUPPLY_ORDER_DETAIL SET IMP_PRICE = :" + SqlBind.AddP(ps, l.ImpPrice)
                    + ", IMP_VAT_RATIO = :" + SqlBind.AddP(ps, l.ImpVatRatio)
                    + ", IMP_UNIT_CONVERT_RATIO = :" + SqlBind.AddP(ps, l.ConvertRatio)
                    + ", IMP_UNIT_AMOUNT = :" + SqlBind.AddP(ps, l.Detail.AMOUNT / l.ConvertRatio)
                    + ", REMAIN_AMOUNT_BEFORE = :" + SqlBind.AddP(ps, l.RemainBefore)
                    + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                    + " WHERE ID = :" + SqlBind.AddP(ps, l.Detail.ID)
                    + " AND SUPPLY_ORDER_ID = :" + SqlBind.AddP(ps, l.Order.ID)));
            }
        }

        internal void WriteLog()
        {
            this.WriteEventLog();
        }

        /// <summary>
        /// Don ton tai, o trang thai Nhap, dung phien ban da doc, kho trong pham vi, khong dang gui mail
        /// </summary>
        private bool CheckOrders(HisSupplyOrderConfirmSDO data, bool isFromMail)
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
            this.orders = new HisSupplyOrderGet().Get(filter) ?? new List<HIS_SUPPLY_ORDER>();
            if (this.orders.Count != ids.Count)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_KhongTimThayDon);
                return false;
            }
            bool isNewProcess = HisAnticipateSupplyCFG.IS_NEW_PROCESS;
            foreach (HIS_SUPPLY_ORDER order in this.orders)
            {
                HisSupplyOrderVersionSDO v = data.Orders.First(o => o.OrderId == order.ID);
                if (order.SUPPLY_ORDER_STT != HisSupplyOrderUtil.STT__NHAP || (order.MODIFY_TIME ?? 0) != v.ModifyTime)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_DonDaDuocXuLy, order.SUPPLY_ORDER_CODE);
                    return false;
                }
                //Goi tu man gui mail thi chinh lan gui nay dang giu don, khong tu chan minh
                if (isNewProcess && !isFromMail && !HisSupplyOrderUtil.CheckNotSending(param, order))
                {
                    return false;
                }
                if (!HisAnticipateSupplyUtil.CheckMediStockInScope(param, order.MEDI_STOCK_ID))
                {
                    return false;
                }
            }
            //Thu tu xu ly theo thu tu may tram gui (R truoc dat cua dong sau tru dong truoc cung mat hang)
            List<HIS_SUPPLY_ORDER> found = this.orders;
            this.orders = ids.Select(id => found.First(o => o.ID == id)).ToList();
            return true;
        }

        /// <summary>
        /// Moi don phai co dong; moi mat hang con hoat dong va co gia nhap, thue suat nhap tren danh muc (thieu -> tu choi, Q03)
        /// </summary>
        private bool CheckDetails()
        {
            HisSupplyOrderDetailFilterQuery filter = new HisSupplyOrderDetailFilterQuery();
            filter.SUPPLY_ORDER_IDs = this.orders.Select(o => o.ID).ToList();
            List<HIS_SUPPLY_ORDER_DETAIL> list = new HisSupplyOrderDetailGet().Get(filter) ?? new List<HIS_SUPPLY_ORDER_DETAIL>();
            this.details = list;
            HIS_SUPPLY_ORDER empty = this.orders.FirstOrDefault(o => !list.Exists(d => d.SUPPLY_ORDER_ID == o.ID));
            if (empty != null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_ChuaCoMatHang);
                return false;
            }
            HisSupplyOrderUtil.LoadTypes(this.details.Where(o => o.MEDICINE_TYPE_ID.HasValue).Select(o => o.MEDICINE_TYPE_ID.Value).ToList(),
                this.details.Where(o => o.MATERIAL_TYPE_ID.HasValue).Select(o => o.MATERIAL_TYPE_ID.Value).ToList(), ref this.medicineTypes, ref this.materialTypes);
            List<string> missing = new List<string>();
            foreach (HIS_SUPPLY_ORDER_DETAIL d in this.details)
            {
                if (d.MEDICINE_TYPE_ID.HasValue)
                {
                    HIS_MEDICINE_TYPE t = null;
                    if (!this.medicineTypes.TryGetValue(d.MEDICINE_TYPE_ID.Value, out t) || t.IS_ACTIVE != Constant.IS_TRUE)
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
                    if (!d.MATERIAL_TYPE_ID.HasValue || !this.materialTypes.TryGetValue(d.MATERIAL_TYPE_ID.Value, out t) || t.IS_ACTIVE != Constant.IS_TRUE)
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
        private bool CheckSuppliers()
        {
            HisSupplierFilterQuery filter = new HisSupplierFilterQuery();
            filter.IDs = this.orders.Select(o => o.SUPPLIER_ID).Distinct().ToList();
            this.suppliers = (new HisSupplierGet().Get(filter) ?? new List<HIS_SUPPLIER>()).ToDictionary(o => o.ID);
            foreach (HIS_SUPPLY_ORDER order in this.orders)
            {
                HIS_SUPPLIER s = null;
                if (!this.suppliers.TryGetValue(order.SUPPLIER_ID, out s) || s.IS_ACTIVE != Constant.IS_TRUE)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_NhaCungCapKhongHopLe, s != null ? s.SUPPLIER_NAME : order.SUPPLIER_ID.ToString());
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Goi tu man gui mail: tep dinh kem dung so da luu o dong, con xac nhan dat ghi so cua danh muc.
        /// Khac nhau thi tu choi, de NCC khong nhan gia khac gia luu trong don.
        /// </summary>
        private bool CheckSavedPrice()
        {
            List<string> changed = new List<string>();
            foreach (LineInfo l in this.lines)
            {
                bool same = l.Detail.IMP_PRICE == l.ImpPrice
                    && l.Detail.IMP_VAT_RATIO == l.ImpVatRatio
                    && l.Detail.IMP_UNIT_CONVERT_RATIO == l.ConvertRatio;
                if (!same)
                {
                    changed.Add(l.IsMaterial ? this.materialTypes[l.TypeId].MATERIAL_TYPE_CODE : this.medicineTypes[l.TypeId].MEDICINE_TYPE_CODE);
                }
            }
            if (changed.Count > 0)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_GiaThueHeSoDaDoi, String.Join(", ", changed.Distinct()));
                return false;
            }
            return true;
        }

        /// <summary>
        /// Gia/thue/he so lay tu danh muc tai thoi diem xac nhan; R truoc dat = R hien tai tru cac dong cung mat hang, cung kho dat truoc trong lan goi nay
        /// </summary>
        private List<LineInfo> BuildLines()
        {
            List<LineInfo> result = new List<LineInfo>();
            Dictionary<long, Dictionary<string, HisSupplyOrderBalanceSDO>> balances = new Dictionary<long, Dictionary<string, HisSupplyOrderBalanceSDO>>();
            foreach (long stockId in this.orders.Select(o => o.MEDI_STOCK_ID).Distinct())
            {
                List<long> orderIds = this.orders.Where(o => o.MEDI_STOCK_ID == stockId).Select(o => o.ID).ToList();
                List<HIS_SUPPLY_ORDER_DETAIL> ds = this.details.Where(o => orderIds.Contains(o.SUPPLY_ORDER_ID)).ToList();
                balances[stockId] = HisSupplyOrderUtil.GetBalance(stockId,
                    ds.Where(o => o.MEDICINE_TYPE_ID.HasValue).Select(o => o.MEDICINE_TYPE_ID.Value).ToList(),
                    ds.Where(o => o.MATERIAL_TYPE_ID.HasValue).Select(o => o.MATERIAL_TYPE_ID.Value).ToList());
            }
            Dictionary<string, decimal> used = new Dictionary<string, decimal>();
            foreach (HIS_SUPPLY_ORDER order in this.orders)
            {
                foreach (HIS_SUPPLY_ORDER_DETAIL d in this.details.Where(o => o.SUPPLY_ORDER_ID == order.ID).OrderBy(o => o.ID))
                {
                    LineInfo l = new LineInfo();
                    l.Order = order;
                    l.Detail = d;
                    l.IsMaterial = d.MATERIAL_TYPE_ID.HasValue;
                    l.TypeId = d.MATERIAL_TYPE_ID ?? d.MEDICINE_TYPE_ID.Value;
                    if (l.IsMaterial)
                    {
                        HIS_MATERIAL_TYPE t = this.materialTypes[l.TypeId];
                        l.ImpPrice = t.IMP_PRICE;
                        l.ImpVatRatio = t.IMP_VAT_RATIO;
                        l.ConvertRatio = HisSupplyOrderUtil.GetConvertRatio(t.IMP_UNIT_CONVERT_RATIO);
                    }
                    else
                    {
                        HIS_MEDICINE_TYPE t = this.medicineTypes[l.TypeId];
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
                    result.Add(l);
                }
            }
            return result;
        }

        private List<HisSupplyOrderOverWarningSDO> GetOverWarnings()
        {
            List<HisSupplyOrderOverWarningSDO> result = new List<HisSupplyOrderOverWarningSDO>();
            foreach (LineInfo l in this.lines.Where(o => o.Detail.AMOUNT > o.RemainBefore))
            {
                HisSupplyOrderOverWarningSDO w = new HisSupplyOrderOverWarningSDO();
                w.OrderId = l.Order.ID;
                w.SupplyOrderCode = l.Order.SUPPLY_ORDER_CODE;
                w.TypeId = l.TypeId;
                w.IsMaterial = l.IsMaterial;
                if (l.IsMaterial)
                {
                    w.TypeCode = this.materialTypes[l.TypeId].MATERIAL_TYPE_CODE;
                    w.TypeName = this.materialTypes[l.TypeId].MATERIAL_TYPE_NAME;
                }
                else
                {
                    w.TypeCode = this.medicineTypes[l.TypeId].MEDICINE_TYPE_CODE;
                    w.TypeName = this.medicineTypes[l.TypeId].MEDICINE_TYPE_NAME;
                }
                w.RemainAmount = l.RemainBefore;
                w.OrderAmount = l.Detail.AMOUNT;
                w.OverAmount = l.Detail.AMOUNT - Math.Max(0, l.RemainBefore);
                result.Add(w);
            }
            return result;
        }

        private void WriteEventLog()
        {
            try
            {
                foreach (HIS_SUPPLY_ORDER order in this.orders)
                {
                    List<string> items = new List<string>();
                    foreach (LineInfo l in this.lines.Where(o => o.Order.ID == order.ID))
                    {
                        string code = l.IsMaterial ? this.materialTypes[l.TypeId].MATERIAL_TYPE_CODE : this.medicineTypes[l.TypeId].MEDICINE_TYPE_CODE;
                        string item = code + ": " + HisAnticipateSupplyUtil.FormatAmount(l.Detail.AMOUNT);
                        HisSupplyOrderOverWarningSDO w = this.warnings.FirstOrDefault(o => o.OrderId == order.ID && o.TypeId == l.TypeId && o.IsMaterial == l.IsMaterial);
                        if (w != null)
                        {
                            item += " (vượt " + HisAnticipateSupplyUtil.FormatAmount(w.OverAmount) + ")";
                        }
                        items.Add(item);
                    }
                    HIS_SUPPLIER s = null;
                    this.suppliers.TryGetValue(order.SUPPLIER_ID, out s);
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
