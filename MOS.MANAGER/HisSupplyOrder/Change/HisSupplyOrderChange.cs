using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisAnticipate;
using MOS.MANAGER.HisSupplyOrderDetail;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSupplyOrder
{
    /// <summary>
    /// Thay doi don da xac nhan dat (api/HisSupplyOrder/Change), chi chay khi bat khoa quy trinh.
    /// Luu ban cu vao HIS_SUPPLY_ORDER_VER / HIS_SUPPLY_ORDER_VER_DT roi ghi de don, tang ORDER_VERSION,
    /// xoa trang thong tin thu de nguoi dung gui lai. Tra HisSupplyOrderConfirmResultSDO de may tram
    /// dung lai cua so canh bao dat vuot.
    /// </summary>
    class HisSupplyOrderChange : BusinessBase
    {
        private class ChangeLine
        {
            public HisSupplyOrderLineSDO Line;
            public HIS_SUPPLY_ORDER_DETAIL Old;
            public decimal? ImpPrice;
            public decimal? ImpVatRatio;
            public decimal ConvertRatio;
            public decimal RemainBefore;
        }

        private HIS_SUPPLY_ORDER raw;
        private List<HisSupplyOrderDetailSDO> oldDetails;
        private List<HIS_SUPPLY_ORDER_DETAIL> oldRaws;
        private Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes;
        private Dictionary<long, HIS_MATERIAL_TYPE> materialTypes;
        private List<ChangeLine> lines;
        private List<HisSupplyOrderOverWarningSDO> warnings;
        private List<HisSupplyOrderDetailSDO> removed;

        internal HisSupplyOrderChange()
            : base()
        {
        }

        internal HisSupplyOrderChange(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisSupplyOrderChangeSDO data, ref HisSupplyOrderConfirmResultSDO resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                string groupCode = Inventec.Token.ResourceSystem.ResourceTokenManager.GetGroupCode();

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && this.CheckProcess();
                valid = valid && this.VerifyOrder(data);
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, this.raw.MEDI_STOCK_ID);
                valid = valid && HisAnticipateSupplyUtil.CheckControl(param, HisAnticipateSupplyCFG.CONTROL_CODE__ORDER, LibraryMessage.Message.Enum.HisSupplyOrder_KhongCoQuyenDatHang);
                valid = valid && this.CheckLines(data);
                valid = valid && this.CheckSupplier(data);
                valid = valid && this.BuildLines(data);
                valid = valid && this.CheckArrived();
                valid = valid && this.CheckRemoved();
                if (!valid)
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

                long verId = (long)DAOWorker.SqlDAO.GetSqlSingle<decimal>("SELECT HIS_SUPPLY_ORDER_VER_SEQ.NEXTVAL FROM DUAL");
                if (verId <= 0)
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisSupplyOrder_CapNhatThatBai);
                    throw new Exception("Khong lay duoc HIS_SUPPLY_ORDER_VER_SEQ.NEXTVAL");
                }

                long now = Inventec.Common.DateTime.Get.Now().Value;
                short newVersion = (short)((this.raw.ORDER_VERSION ?? 1) + 1);
                string description = data.Description != null ? data.Description.Trim() : null;
                Dictionary<string, object> ps = new Dictionary<string, object>();
                List<string> sqls = new List<string>();

                //1, 2: luu ban cu truoc, vi cau 3 xoa trang thong tin thu
                sqls.Add(this.InsertVerSql(ps, verId, loginname, groupCode));
                sqls.Add(this.InsertVerDetailSql(ps, verId, loginname, groupCode));
                //3: ghi de don
                sqls.Add(HisSupplyOrderUtil.WithRaise(this.UpdateOrderSql(ps, data, newVersion, description, now, loginname)));
                //4: xoa dong cu, chen dong moi
                sqls.Add("DELETE FROM HIS_SUPPLY_ORDER_DETAIL WHERE SUPPLY_ORDER_ID = :" + SqlBind.AddP(ps, this.raw.ID));
                foreach (ChangeLine l in this.lines)
                {
                    sqls.Add(HisSupplyOrderSaveDraft.InsertDetailSql(ps, loginname, groupCode, this.raw.ID, l.Line,
                        l.Line.Amount / l.ConvertRatio, l.ConvertRatio, l.ImpPrice, l.ImpVatRatio, l.RemainBefore));
                }

                if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                {
                    HisSupplyOrderUtil.SetMessageWhenFail(param, new List<HIS_SUPPLY_ORDER> { this.raw }, "Thay doi don");
                    return false;
                }

                this.WriteEventLog(newVersion);
                resultData = new HisSupplyOrderConfirmResultSDO();
                resultData.OverWarnings = this.warnings;
                resultData.Orders = HisSupplyOrderUtil.GetResults(new List<long> { this.raw.ID });
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool CheckProcess()
        {
            if (!HisAnticipateSupplyCFG.IS_NEW_PROCESS)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                LogSystem.Warn("Goi Change khi khoa MOS.HIS_SUPPLY_ORDER.PROCESS_OPTION dang tat.");
                return false;
            }
            return true;
        }

        /// <summary>
        /// Don ton tai, da xac nhan dat, dung phien ban may tram dang giu, khong dang gui mail
        /// </summary>
        private bool VerifyOrder(HisSupplyOrderChangeSDO data)
        {
            this.raw = new HisSupplyOrderGet().GetById(data.OrderId);
            if (this.raw == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_KhongTimThayDon);
                return false;
            }
            if (this.raw.SUPPLY_ORDER_STT != HisSupplyOrderUtil.STT__DA_DAT)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_KhongODaXacNhanDat, this.raw.SUPPLY_ORDER_CODE);
                return false;
            }
            if ((this.raw.MODIFY_TIME ?? 0) != data.ModifyTime)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_DonDaDuocXuLy, this.raw.SUPPLY_ORDER_CODE);
                return false;
            }
            if (!HisSupplyOrderUtil.CheckNotSending(param, this.raw))
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// Dong hop le. Mat hang da co san trong don thi khong kiem IS_ACTIVE: don co mat hang vua bi khoa van sua duoc
        /// </summary>
        private bool CheckLines(HisSupplyOrderChangeSDO data)
        {
            HisSupplyOrderDetailFilterQuery filter = new HisSupplyOrderDetailFilterQuery();
            filter.SUPPLY_ORDER_IDs = new List<long> { this.raw.ID };
            this.oldRaws = new HisSupplyOrderDetailGet().Get(filter) ?? new List<HIS_SUPPLY_ORDER_DETAIL>();
            this.oldDetails = HisSupplyOrderDetailUtil.GetDetailSDOs(new List<long> { this.raw.ID });
            List<string> existingKeys = this.oldRaws
                .Select(o => HisSupplyOrderUtil.Key(o.MATERIAL_TYPE_ID.HasValue, o.MATERIAL_TYPE_ID ?? o.MEDICINE_TYPE_ID ?? 0)).ToList();
            if (!HisSupplyOrderUtil.CheckLines(param, data.Lines, ref this.medicineTypes, ref this.materialTypes, existingKeys))
            {
                return false;
            }
            if (HisAnticipateSupplyUtil.IsTooLong(data.Description, HisSupplyOrderUtil.MAX_BYTE__DESCRIPTION))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_DienGiaiQuaDai, HisSupplyOrderUtil.MAX_BYTE__DESCRIPTION.ToString());
                return false;
            }
            return true;
        }

        /// <summary>
        /// Moi dong phai cung NCC cua don: don da dat khong duoc doi nha cung cap
        /// </summary>
        private bool CheckSupplier(HisSupplyOrderChangeSDO data)
        {
            if (data.Lines.Exists(o => o.SupplierId != this.raw.SUPPLIER_ID))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_KhongDuocDoiNhaCungCap);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Dong da co giu gia, thue, he so cu; dong moi lay tu danh muc va phai co du gia, thue.
        /// So con duoc dat cua dong = R hien tai + SL le cu cua dong, vi R da tru chinh don nay.
        /// </summary>
        private bool BuildLines(HisSupplyOrderChangeSDO data)
        {
            Dictionary<string, HisSupplyOrderBalanceSDO> balance = HisSupplyOrderUtil.GetBalance(this.raw.MEDI_STOCK_ID,
                data.Lines.Where(o => !o.IsMaterial).Select(o => o.TypeId).ToList(),
                data.Lines.Where(o => o.IsMaterial).Select(o => o.TypeId).ToList());
            List<string> missing = new List<string>();
            this.lines = new List<ChangeLine>();
            Dictionary<string, decimal> used = new Dictionary<string, decimal>();
            foreach (HisSupplyOrderLineSDO line in data.Lines)
            {
                string key = HisSupplyOrderUtil.Key(line.IsMaterial, line.TypeId);
                ChangeLine l = new ChangeLine();
                l.Line = line;
                l.Old = this.oldRaws.FirstOrDefault(o => HisSupplyOrderUtil.Key(o.MATERIAL_TYPE_ID.HasValue, o.MATERIAL_TYPE_ID ?? o.MEDICINE_TYPE_ID ?? 0) == key);
                if (l.Old != null)
                {
                    l.ImpPrice = l.Old.IMP_PRICE;
                    l.ImpVatRatio = l.Old.IMP_VAT_RATIO;
                    l.ConvertRatio = HisSupplyOrderUtil.GetConvertRatio(l.Old.IMP_UNIT_CONVERT_RATIO);
                }
                else if (line.IsMaterial)
                {
                    HIS_MATERIAL_TYPE t = this.materialTypes[line.TypeId];
                    l.ImpPrice = t.IMP_PRICE;
                    l.ImpVatRatio = t.IMP_VAT_RATIO;
                    l.ConvertRatio = HisSupplyOrderUtil.GetConvertRatio(t.IMP_UNIT_CONVERT_RATIO);
                }
                else
                {
                    HIS_MEDICINE_TYPE t = this.medicineTypes[line.TypeId];
                    l.ImpPrice = t.IMP_PRICE;
                    l.ImpVatRatio = t.IMP_VAT_RATIO;
                    l.ConvertRatio = HisSupplyOrderUtil.GetConvertRatio(t.IMP_UNIT_CONVERT_RATIO);
                }
                if (!HisAnticipateSupplyUtil.HasPriceAndVat(l.ImpPrice, l.ImpVatRatio))
                {
                    missing.Add(line.IsMaterial ? this.materialTypes[line.TypeId].MATERIAL_TYPE_CODE : this.medicineTypes[line.TypeId].MEDICINE_TYPE_CODE);
                }
                HisSupplyOrderBalanceSDO b = null;
                decimal remain = balance.TryGetValue(key, out b) ? b.RemainAmount : 0;
                decimal u = 0;
                used.TryGetValue(key, out u);
                //R da tru SL cu cua chinh don nay nen cong lai
                l.RemainBefore = remain + (l.Old != null ? l.Old.AMOUNT : 0) - u;
                used[key] = u + line.Amount;
                this.lines.Add(l);
            }
            if (missing.Count > 0)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_MatHangChuaCoGiaThue, String.Join(", ", missing.Distinct()));
                return false;
            }
            return true;
        }

        /// <summary>
        /// SL le moi khong duoc thap hon luong da ve cong luong da nhap cua dong (hai so khong chong nhau)
        /// </summary>
        private bool CheckArrived()
        {
            foreach (ChangeLine l in this.lines.Where(o => o.Old != null))
            {
                HisSupplyOrderDetailSDO d = this.oldDetails.FirstOrDefault(o => o.ID == l.Old.ID);
                decimal taken = d != null ? d.ARRIVED_AMOUNT + d.IMPORTED_AMOUNT : 0;
                if (l.Line.Amount < taken)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_SoLuongThapHonDaNhan,
                        HisSupplyOrderUtil.GetTypeName(l.Line.IsMaterial, l.Line.TypeId, this.medicineTypes, this.materialTypes));
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Dong bi bo: khong con phieu nhap chua xoa nao cua don chua mat hang do.
        /// Bo thi lan sua phieu nhap sau bi chan "Mat hang ... khong co trong don ..."
        /// </summary>
        private bool CheckRemoved()
        {
            List<string> newKeys = this.lines.Select(o => HisSupplyOrderUtil.Key(o.Line.IsMaterial, o.Line.TypeId)).ToList();
            this.removed = new List<HisSupplyOrderDetailSDO>();
            foreach (HisSupplyOrderDetailSDO d in this.oldDetails)
            {
                if (!newKeys.Contains(HisSupplyOrderUtil.Key(d.IS_MATERIAL, d.TYPE_ID)))
                {
                    this.removed.Add(d);
                }
            }
            foreach (HisSupplyOrderDetailSDO d in this.removed)
            {
                if (DAOWorker.SqlDAO.GetSqlSingle<decimal>(ImpMestExistsSql(d.IS_MATERIAL), this.raw.ID, d.TYPE_ID) > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_KhongDuocBoMatHangDaCoPhieuNhap,
                        (d.TYPE_CODE ?? "") + " - " + (d.TYPE_NAME ?? ""));
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Dem phieu nhap chua xoa cua don co chua mat hang. Dung ca de dem truoc va de dat dieu kien NOT EXISTS vao cau UPDATE
        /// </summary>
        private static string ImpMestExistsSql(bool isMaterial)
        {
            return isMaterial
                ? "SELECT COUNT(1) FROM HIS_IMP_MEST IMME JOIN HIS_IMP_MEST_MATERIAL IMMA ON IMMA.IMP_MEST_ID = IMME.ID"
                    + " JOIN HIS_MATERIAL MATE ON MATE.ID = IMMA.MATERIAL_ID"
                    + " WHERE IMME.SUPPLY_ORDER_ID = :param1 AND NVL(IMME.IS_DELETE, 0) = 0 AND NVL(IMMA.IS_DELETE, 0) = 0"
                    + " AND MATE.MATERIAL_TYPE_ID = :param2"
                : "SELECT COUNT(1) FROM HIS_IMP_MEST IMME JOIN HIS_IMP_MEST_MEDICINE IMMM ON IMMM.IMP_MEST_ID = IMME.ID"
                    + " JOIN HIS_MEDICINE MEDI ON MEDI.ID = IMMM.MEDICINE_ID"
                    + " WHERE IMME.SUPPLY_ORDER_ID = :param1 AND NVL(IMME.IS_DELETE, 0) = 0 AND NVL(IMMM.IS_DELETE, 0) = 0"
                    + " AND MEDI.MEDICINE_TYPE_ID = :param2";
        }

        private List<HisSupplyOrderOverWarningSDO> GetOverWarnings()
        {
            List<HisSupplyOrderOverWarningSDO> result = new List<HisSupplyOrderOverWarningSDO>();
            foreach (ChangeLine l in this.lines.Where(o => o.Line.Amount > o.RemainBefore))
            {
                HisSupplyOrderOverWarningSDO w = new HisSupplyOrderOverWarningSDO();
                w.OrderId = this.raw.ID;
                w.SupplyOrderCode = this.raw.SUPPLY_ORDER_CODE;
                w.TypeId = l.Line.TypeId;
                w.IsMaterial = l.Line.IsMaterial;
                if (l.Line.IsMaterial)
                {
                    w.TypeCode = this.materialTypes[l.Line.TypeId].MATERIAL_TYPE_CODE;
                    w.TypeName = this.materialTypes[l.Line.TypeId].MATERIAL_TYPE_NAME;
                }
                else
                {
                    w.TypeCode = this.medicineTypes[l.Line.TypeId].MEDICINE_TYPE_CODE;
                    w.TypeName = this.medicineTypes[l.Line.TypeId].MEDICINE_TYPE_NAME;
                }
                w.RemainAmount = l.RemainBefore;
                w.OrderAmount = l.Line.Amount;
                w.OverAmount = l.Line.Amount - Math.Max(0, l.RemainBefore);
                result.Add(w);
            }
            return result;
        }

        /// <summary>
        /// CREATOR, APP_CREATOR, GROUP_CODE cua dong phien ban la dau nguoi thay doi don
        /// </summary>
        private string InsertVerSql(Dictionary<string, object> ps, long verId, string loginname, string groupCode)
        {
            return "INSERT INTO HIS_SUPPLY_ORDER_VER (ID, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, IS_ACTIVE, IS_DELETE, GROUP_CODE,"
                + " SUPPLY_ORDER_ID, ORDER_VERSION, ORDER_TIME, ORDER_LOGINNAME, ORDER_USERNAME, DESCRIPTION, MAIL_STT, LAST_MAIL_TIME, LAST_MAIL_TO)"
                + " SELECT :" + SqlBind.AddP(ps, verId)
                + ", :" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, loginname)
                + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", 1, 0"
                + ", :" + SqlBind.AddP(ps, groupCode)
                + ", SPOR.ID, NVL(SPOR.ORDER_VERSION, 1), SPOR.ORDER_TIME, SPOR.ORDER_LOGINNAME, SPOR.ORDER_USERNAME,"
                + " SPOR.DESCRIPTION, SPOR.MAIL_STT, SPOR.LAST_MAIL_TIME, SPOR.LAST_MAIL_TO"
                + " FROM HIS_SUPPLY_ORDER SPOR WHERE SPOR.ID = :" + SqlBind.AddP(ps, this.raw.ID);
        }

        /// <summary>
        /// Khong ghi cot ID de trigger tu sinh
        /// </summary>
        private string InsertVerDetailSql(Dictionary<string, object> ps, long verId, string loginname, string groupCode)
        {
            return "INSERT INTO HIS_SUPPLY_ORDER_VER_DT (CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, IS_ACTIVE, IS_DELETE, GROUP_CODE,"
                + " SUPPLY_ORDER_VER_ID, MEDICINE_TYPE_ID, MATERIAL_TYPE_ID, AMOUNT, IMP_UNIT_AMOUNT, IMP_UNIT_CONVERT_RATIO,"
                + " IMP_PRICE, IMP_VAT_RATIO, REMAIN_AMOUNT_BEFORE, IS_URGENT, IS_BID, NOTE)"
                + " SELECT :" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, loginname)
                + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", 1, 0"
                + ", :" + SqlBind.AddP(ps, groupCode)
                + ", :" + SqlBind.AddP(ps, verId)
                + ", SODE.MEDICINE_TYPE_ID, SODE.MATERIAL_TYPE_ID, SODE.AMOUNT, SODE.IMP_UNIT_AMOUNT, SODE.IMP_UNIT_CONVERT_RATIO,"
                + " SODE.IMP_PRICE, SODE.IMP_VAT_RATIO, SODE.REMAIN_AMOUNT_BEFORE, SODE.IS_URGENT, SODE.IS_BID, SODE.NOTE"
                + " FROM HIS_SUPPLY_ORDER_DETAIL SODE WHERE SODE.SUPPLY_ORDER_ID = :" + SqlBind.AddP(ps, this.raw.ID);
        }

        private string UpdateOrderSql(Dictionary<string, object> ps, HisSupplyOrderChangeSDO data, short newVersion, string description, long now, string loginname)
        {
            bool hasOver = this.warnings.Count > 0;
            string sql = "UPDATE HIS_SUPPLY_ORDER SET ORDER_VERSION = :" + SqlBind.AddP(ps, newVersion);
            //Ngay dat de trong thi giu ngay cu
            if (data.OrderTime.HasValue && data.OrderTime.Value > 0)
            {
                sql += ", ORDER_TIME = :" + SqlBind.AddP(ps, data.OrderTime.Value);
            }
            sql += ", DESCRIPTION = :" + SqlBind.AddP(ps, description)
                + ", IS_OVER_WARNING_CONFIRMED = " + (hasOver ? "1" : "NULL")
                + ", MAIL_STT = " + HisSupplyOrderUtil.MAIL_STT__CHUA_GUI
                + ", LAST_MAIL_TIME = NULL, LAST_MAIL_TO = NULL, LAST_MAIL_ERROR = NULL"
                + ", MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                + " WHERE ID = :" + SqlBind.AddP(ps, this.raw.ID)
                + " AND NVL(MODIFY_TIME, 0) = :" + SqlBind.AddP(ps, this.raw.MODIFY_TIME ?? 0)
                + " AND SUPPLY_ORDER_STT = " + HisSupplyOrderUtil.STT__DA_DAT
                + HisSupplyOrderUtil.SqlNotSending(ps);
            //Phong phieu nhap vua lap cung luc cho mat hang bi bo
            foreach (HisSupplyOrderDetailSDO d in this.removed)
            {
                sql += " AND NOT EXISTS (SELECT 1 FROM HIS_IMP_MEST IMME";
                if (d.IS_MATERIAL)
                {
                    sql += " JOIN HIS_IMP_MEST_MATERIAL IMMA ON IMMA.IMP_MEST_ID = IMME.ID"
                        + " JOIN HIS_MATERIAL MATE ON MATE.ID = IMMA.MATERIAL_ID"
                        + " WHERE IMME.SUPPLY_ORDER_ID = HIS_SUPPLY_ORDER.ID AND NVL(IMME.IS_DELETE, 0) = 0 AND NVL(IMMA.IS_DELETE, 0) = 0"
                        + " AND MATE.MATERIAL_TYPE_ID = :" + SqlBind.AddP(ps, d.TYPE_ID) + ")";
                }
                else
                {
                    sql += " JOIN HIS_IMP_MEST_MEDICINE IMMM ON IMMM.IMP_MEST_ID = IMME.ID"
                        + " JOIN HIS_MEDICINE MEDI ON MEDI.ID = IMMM.MEDICINE_ID"
                        + " WHERE IMME.SUPPLY_ORDER_ID = HIS_SUPPLY_ORDER.ID AND NVL(IMME.IS_DELETE, 0) = 0 AND NVL(IMMM.IS_DELETE, 0) = 0"
                        + " AND MEDI.MEDICINE_TYPE_ID = :" + SqlBind.AddP(ps, d.TYPE_ID) + ")";
                }
            }
            return sql;
        }

        private void WriteEventLog(short newVersion)
        {
            try
            {
                List<string> items = new List<string>();
                foreach (ChangeLine l in this.lines)
                {
                    string code = l.Line.IsMaterial ? this.materialTypes[l.Line.TypeId].MATERIAL_TYPE_CODE : this.medicineTypes[l.Line.TypeId].MEDICINE_TYPE_CODE;
                    string item = code + ": " + HisAnticipateSupplyUtil.FormatAmount(l.Line.Amount);
                    HisSupplyOrderOverWarningSDO w = this.warnings.FirstOrDefault(o => o.TypeId == l.Line.TypeId && o.IsMaterial == l.Line.IsMaterial);
                    if (w != null)
                    {
                        item += " (vượt " + HisAnticipateSupplyUtil.FormatAmount(w.OverAmount) + ")";
                    }
                    items.Add(item);
                }
                new EventLogGenerator(EventLog.Enum.HisSupplyOrder_ThayDoiDon, this.raw.SUPPLY_ORDER_CODE, newVersion.ToString(),
                    HisAnticipateSupplyUtil.Cut(String.Join("; ", items), HisAnticipateSupplyUtil.MAX_LENGTH__EVENT_LOG_DETAIL)).Run();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
