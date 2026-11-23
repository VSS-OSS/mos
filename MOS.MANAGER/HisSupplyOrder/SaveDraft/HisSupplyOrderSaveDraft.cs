using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisAnticipate;
using MOS.MANAGER.HisSupplier;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using Inventec.Common.DateTime;
using Inventec.Token.ResourceSystem;
using MOS.LibraryBug;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisSupplyOrder
{
    /// <summary>
    /// Luu nhap / tach don (api/HisSupplyOrder/SaveDraft): gom dong theo nha cung cap, moi NCC 1 don Nhap cua kho.
    /// Don nhap dang sua cung NCC duoc dung lai (giu so don); don nhap dang sua khong con dong bi xoa. Khong tru so con lai (BR10).
    /// </summary>
    class HisSupplyOrderSaveDraft : BusinessBase
    {
        internal HisSupplyOrderSaveDraft()
            : base()
        {
        }

        internal HisSupplyOrderSaveDraft(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisSupplyOrderSaveDraftSDO data, ref List<HisSupplyOrderResultSDO> resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string groupCode = Inventec.Token.ResourceSystem.ResourceTokenManager.GetGroupCode();
                Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes = null;
                Dictionary<long, HIS_MATERIAL_TYPE> materialTypes = null;
                List<HIS_SUPPLY_ORDER> drafts = null;

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, data.MediStockId);
                valid = valid && this.CheckLines(data, ref medicineTypes, ref materialTypes);
                valid = valid && this.CheckSuppliers(data);
                valid = valid && this.CheckDrafts(data, ref drafts);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    List<long> resultIds = new List<long>();
                    List<HIS_SUPPLY_ORDER> reused = new List<HIS_SUPPLY_ORDER>();

                    foreach (IGrouping<long, HisSupplyOrderLineSDO> group in data.Lines.GroupBy(o => o.SupplierId).OrderBy(g => g.Key))
                    {
                        HIS_SUPPLY_ORDER draft = drafts.FirstOrDefault(o => o.SUPPLIER_ID == group.Key && !reused.Contains(o));
                        long orderId = 0;
                        if (draft != null)
                        {
                            reused.Add(draft);
                            orderId = draft.ID;
                            //Chi sua don con o trang thai Nhap cua dung kho (nguoi khac vua xac nhan dat thi that bai)
                            sqls.Add("UPDATE HIS_SUPPLY_ORDER SET MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                                + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                                + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                                + " WHERE ID = :" + SqlBind.AddP(ps, draft.ID)
                                + " AND MEDI_STOCK_ID = :" + SqlBind.AddP(ps, data.MediStockId)
                                + " AND SUPPLY_ORDER_STT = " + HisSupplyOrderUtil.STT__NHAP);
                            sqls.Add(HisSupplyOrderUtil.SQL__RAISE_IF_NO_ROW_UPDATED);
                            sqls.Add("DELETE FROM HIS_SUPPLY_ORDER_DETAIL WHERE SUPPLY_ORDER_ID = :" + SqlBind.AddP(ps, draft.ID));
                        }
                        else
                        {
                            orderId = (long)DAOWorker.SqlDAO.GetSqlSingle<decimal>("SELECT HIS_SUPPLY_ORDER_SEQ.NEXTVAL FROM DUAL");
                            if (orderId <= 0)
                            {
                                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisSupplyOrder_ThemMoiThatBai);
                                throw new Exception("Khong lay duoc HIS_SUPPLY_ORDER_SEQ.NEXTVAL");
                            }
                            //SUPPLY_ORDER_CODE do trigger HIS_SUPPLY_ORDER_3 sinh
                            sqls.Add("INSERT INTO HIS_SUPPLY_ORDER (ID, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, IS_ACTIVE, IS_DELETE, GROUP_CODE,"
                                + " MEDI_STOCK_ID, SUPPLIER_ID, SUPPLY_ORDER_STT)"
                                + " VALUES (:" + SqlBind.AddP(ps, orderId)
                                + ", :" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, loginname)
                                + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", 1, 0"
                                + ", :" + SqlBind.AddP(ps, groupCode)
                                + ", :" + SqlBind.AddP(ps, data.MediStockId)
                                + ", :" + SqlBind.AddP(ps, group.Key)
                                + ", " + HisSupplyOrderUtil.STT__NHAP + ")");
                        }
                        resultIds.Add(orderId);

                        foreach (HisSupplyOrderLineSDO line in group)
                        {
                            decimal? impPrice = null;
                            decimal? impVatRatio = null;
                            decimal? convertRatio = null;
                            if (line.IsMaterial)
                            {
                                HIS_MATERIAL_TYPE t = materialTypes[line.TypeId];
                                impPrice = t.IMP_PRICE;
                                impVatRatio = t.IMP_VAT_RATIO;
                                convertRatio = t.IMP_UNIT_CONVERT_RATIO;
                            }
                            else
                            {
                                HIS_MEDICINE_TYPE t = medicineTypes[line.TypeId];
                                impPrice = t.IMP_PRICE;
                                impVatRatio = t.IMP_VAT_RATIO;
                                convertRatio = t.IMP_UNIT_CONVERT_RATIO;
                            }
                            //He so quy doi lay tu danh muc; may chu tinh lai SL quy cach = SL le / he so, khong lam tron
                            decimal ratio = HisSupplyOrderUtil.GetConvertRatio(convertRatio);
                            sqls.Add(InsertDetailSql(ps, loginname, groupCode, orderId, line, line.Amount / ratio, ratio, impPrice, impVatRatio));
                        }
                    }

                    //Don nhap dang sua khong con dong nao: xoa
                    foreach (HIS_SUPPLY_ORDER draft in drafts.Where(o => !reused.Contains(o)))
                    {
                        sqls.Add("DELETE FROM HIS_SUPPLY_ORDER_DETAIL WHERE SUPPLY_ORDER_ID = :" + SqlBind.AddP(ps, draft.ID));
                        sqls.Add("DELETE FROM HIS_SUPPLY_ORDER WHERE ID = :" + SqlBind.AddP(ps, draft.ID)
                            + " AND SUPPLY_ORDER_STT = " + HisSupplyOrderUtil.STT__NHAP);
                        sqls.Add(HisSupplyOrderUtil.SQL__RAISE_IF_NO_ROW_UPDATED);
                    }

                    if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                    {
                        if (drafts.Count > 0)
                        {
                            HisSupplyOrderUtil.SetMessageWhenFail(param, drafts, "Luu nhap");
                        }
                        else
                        {
                            BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisSupplyOrder_ThemMoiThatBai);
                            LogSystem.Warn("Luu nhap don dat hang that bai." + LogUtil.TraceData("data", data));
                        }
                        return false;
                    }
                    resultData = HisSupplyOrderUtil.GetResults(resultIds);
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

        internal static string InsertDetailSql(Dictionary<string, object> ps, string loginname, string groupCode, long orderId, HisSupplyOrderLineSDO line,
            decimal impUnitAmount, decimal convertRatio, decimal? impPrice, decimal? impVatRatio)
        {
            return "INSERT INTO HIS_SUPPLY_ORDER_DETAIL (CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, IS_ACTIVE, IS_DELETE, GROUP_CODE,"
                + " SUPPLY_ORDER_ID, MEDICINE_TYPE_ID, MATERIAL_TYPE_ID, AMOUNT, IMP_UNIT_AMOUNT, IMP_UNIT_CONVERT_RATIO, IMP_PRICE, IMP_VAT_RATIO)"
                + " VALUES (:" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, loginname)
                + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", 1, 0"
                + ", :" + SqlBind.AddP(ps, groupCode)
                + ", :" + SqlBind.AddP(ps, orderId)
                + ", :" + SqlBind.AddP(ps, line.IsMaterial ? (long?)null : line.TypeId)
                + ", :" + SqlBind.AddP(ps, line.IsMaterial ? line.TypeId : (long?)null)
                + ", :" + SqlBind.AddP(ps, line.Amount)
                + ", :" + SqlBind.AddP(ps, impUnitAmount)
                + ", :" + SqlBind.AddP(ps, convertRatio)
                + ", :" + SqlBind.AddP(ps, impPrice)
                + ", :" + SqlBind.AddP(ps, impVatRatio) + ")";
        }

        /// <summary>
        /// Co dong; SL dat > 0; mat hang ton tai va dang hoat dong; moi mat hang chi 1 dong (1 NCC)
        /// </summary>
        private bool CheckLines(HisSupplyOrderSaveDraftSDO data, ref Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes, ref Dictionary<long, HIS_MATERIAL_TYPE> materialTypes)
        {
            if (data.Lines == null || data.Lines.Count == 0)
            {
                MessageUtil.SetMessage(base.param, Message.Enum.HisSupplyOrder_ChuaCoMatHang);
                return false;
            }
            if (data.Lines.Exists((HisSupplyOrderLineSDO o) => o == null))
            {
                BugUtil.SetBugCode(base.param, Bug.Enum.DuLieuDauVaoKhongHopLe);
                return false;
            }
            HisSupplyOrderUtil.LoadTypes((from o in data.Lines
                where !o.IsMaterial
                select o.TypeId).ToList(), (from o in data.Lines
                where o.IsMaterial
                select o.TypeId).ToList(), ref medicineTypes, ref materialTypes);
            foreach (HisSupplyOrderLineSDO line in data.Lines)
            {
                string typeName = GetTypeName(line.IsMaterial, line.TypeId, medicineTypes, materialTypes);
                bool num;
                if (!line.IsMaterial)
                {
                    if (medicineTypes.ContainsKey(line.TypeId))
                    {
                        num = medicineTypes[line.TypeId].IS_ACTIVE == 1;
                        goto IL_023b;
                    }
                }
                else if (materialTypes.ContainsKey(line.TypeId))
                {
                    num = materialTypes[line.TypeId].IS_ACTIVE == 1;
                    goto IL_023b;
                }
                goto IL_0248;
                IL_023b:
                if (num)
                {
                    if (line.Amount <= 0m)
                    {
                        MessageUtil.SetMessage(base.param, Message.Enum.HisSupplyOrder_SoLuongDatPhaiLonHon0, typeName);
                        return false;
                    }
                    continue;
                }
                goto IL_0248;
                IL_0248:
                MessageUtil.SetMessage(base.param, Message.Enum.HisAnticipateSupply_MatHangKhongHopLe, typeName);
                return false;
            }
            HisSupplyOrderLineSDO hisSupplyOrderLineSDO = (from o in data.Lines
                group o by HisSupplyOrderUtil.Key(o.IsMaterial, o.TypeId) into g
                where g.Count() > 1
                select g.First()).FirstOrDefault();
            if (hisSupplyOrderLineSDO != null)
            {
                MessageUtil.SetMessage(base.param, Message.Enum.HisSupplyOrder_MatHangChonNhieuNhaCungCap, GetTypeName(hisSupplyOrderLineSDO.IsMaterial, hisSupplyOrderLineSDO.TypeId, medicineTypes, materialTypes));
                return false;
            }
            return true;
        }

        private bool CheckSuppliers(HisSupplyOrderSaveDraftSDO data)
        {
            List<long> supplierIds = data.Lines.Select(o => o.SupplierId).Distinct().ToList();
            HisSupplierFilterQuery filter = new HisSupplierFilterQuery();
            filter.IDs = supplierIds;
            List<HIS_SUPPLIER> suppliers = new HisSupplierGet().Get(filter) ?? new List<HIS_SUPPLIER>();
            long missing = supplierIds.FirstOrDefault(id => !suppliers.Exists(o => o.ID == id));
            if (supplierIds.Exists(id => !suppliers.Exists(o => o.ID == id)))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_NhaCungCapKhongHopLe, missing.ToString());
                return false;
            }
            return true;
        }

        /// <summary>
        /// Don nhap dang sua phai ton tai, o trang thai Nhap va thuoc kho dang lap
        /// </summary>
        private bool CheckDrafts(HisSupplyOrderSaveDraftSDO data, ref List<HIS_SUPPLY_ORDER> drafts)
        {
            drafts = new List<HIS_SUPPLY_ORDER>();
            if (data.DraftOrderIds == null || data.DraftOrderIds.Count == 0)
            {
                return true;
            }
            List<long> ids = data.DraftOrderIds.Distinct().ToList();
            HisSupplyOrderFilterQuery filter = new HisSupplyOrderFilterQuery();
            filter.IDs = ids;
            List<HIS_SUPPLY_ORDER> found = new HisSupplyOrderGet().Get(filter) ?? new List<HIS_SUPPLY_ORDER>();
            drafts = found;
            HIS_SUPPLY_ORDER invalid = found.FirstOrDefault(o => o.SUPPLY_ORDER_STT != HisSupplyOrderUtil.STT__NHAP || o.MEDI_STOCK_ID != data.MediStockId);
            if (found.Count != ids.Count || invalid != null)
            {
                string code = invalid != null ? invalid.SUPPLY_ORDER_CODE : String.Join(", ", ids.Where(id => !found.Exists(o => o.ID == id)));
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_DonNhapKhongHopLe, code);
                return false;
            }
            return true;
        }

        internal static string GetTypeName(bool isMaterial, long typeId, Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes, Dictionary<long, HIS_MATERIAL_TYPE> materialTypes)
        {
            if (isMaterial)
            {
                HIS_MATERIAL_TYPE t = null;
                return materialTypes != null && materialTypes.TryGetValue(typeId, out t) ? t.MATERIAL_TYPE_CODE + " - " + t.MATERIAL_TYPE_NAME : typeId.ToString();
            }
            HIS_MEDICINE_TYPE m = null;
            return medicineTypes != null && medicineTypes.TryGetValue(typeId, out m) ? m.MEDICINE_TYPE_CODE + " - " + m.MEDICINE_TYPE_NAME : typeId.ToString();
        }
    }
}
