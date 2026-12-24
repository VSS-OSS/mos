using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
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
    /// Khoa MOS.HIS_SUPPLY_ORDER.PROCESS_OPTION bat: ghi them ngay dat, nguoi dat, ghi chu chung va cap ma don theo tien to kho.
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
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                string groupCode = Inventec.Token.ResourceSystem.ResourceTokenManager.GetGroupCode();
                Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes = null;
                Dictionary<long, HIS_MATERIAL_TYPE> materialTypes = null;
                List<HIS_SUPPLY_ORDER> drafts = null;
                bool isNewProcess = HisAnticipateSupplyCFG.IS_NEW_PROCESS;

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, data.MediStockId);
                valid = valid && HisSupplyOrderUtil.CheckLines(param, data.Lines, ref medicineTypes, ref materialTypes);
                valid = valid && this.CheckDescription(data, isNewProcess);
                valid = valid && this.CheckSuppliers(data);
                valid = valid && this.CheckDrafts(data, isNewProcess, ref drafts);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    long orderTime = isNewProcess && data.OrderTime.HasValue && data.OrderTime.Value > 0 ? data.OrderTime.Value : now;
                    string description = isNewProcess && data.Description != null ? data.Description.Trim() : null;
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    List<long> resultIds = new List<long>();
                    List<HIS_SUPPLY_ORDER> reused = new List<HIS_SUPPLY_ORDER>();
                    //Cap ma don truoc khi dung cau SQL: moi don moi mot ma, khong lay duoc thi dung han, khong luu gi
                    List<IGrouping<long, HisSupplyOrderLineSDO>> groups = data.Lines.GroupBy(o => o.SupplierId).OrderBy(g => g.Key).ToList();
                    Dictionary<long, string> newCodes = null;
                    if (isNewProcess && !this.GetNewCodes(data, groups, drafts, now, ref newCodes))
                    {
                        return false;
                    }
                    int newIndex = 0;

                    foreach (IGrouping<long, HisSupplyOrderLineSDO> group in groups)
                    {
                        HIS_SUPPLY_ORDER draft = drafts.FirstOrDefault(o => o.SUPPLIER_ID == group.Key && !reused.Contains(o));
                        long orderId = 0;
                        if (draft != null)
                        {
                            reused.Add(draft);
                            orderId = draft.ID;
                            //Chi sua don con o trang thai Nhap cua dung kho (nguoi khac vua xac nhan dat thi that bai)
                            string updateSql = "UPDATE HIS_SUPPLY_ORDER SET MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                                + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                                + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE);
                            if (isNewProcess)
                            {
                                //Ngay dat de trong thi giu ngay cu; nguoi dat chi ghi khi dang trong
                                updateSql += data.OrderTime.HasValue && data.OrderTime.Value > 0
                                    ? ", ORDER_TIME = :" + SqlBind.AddP(ps, data.OrderTime.Value)
                                    : ", ORDER_TIME = NVL(ORDER_TIME, :" + SqlBind.AddP(ps, now) + ")";
                                updateSql += ", ORDER_LOGINNAME = NVL(ORDER_LOGINNAME, :" + SqlBind.AddP(ps, loginname) + ")"
                                    + ", ORDER_USERNAME = NVL(ORDER_USERNAME, :" + SqlBind.AddP(ps, username) + ")"
                                    + ", DESCRIPTION = :" + SqlBind.AddP(ps, description);
                            }
                            updateSql += " WHERE ID = :" + SqlBind.AddP(ps, draft.ID)
                                + " AND MEDI_STOCK_ID = :" + SqlBind.AddP(ps, data.MediStockId)
                                + " AND SUPPLY_ORDER_STT = " + HisSupplyOrderUtil.STT__NHAP;
                            if (isNewProcess)
                            {
                                updateSql += HisSupplyOrderUtil.SqlNotSending(ps);
                            }
                            sqls.Add(HisSupplyOrderUtil.WithRaise(updateSql));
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
                            string newCode = null;
                            if (newCodes != null)
                            {
                                newCodes.TryGetValue(newIndex, out newCode);
                            }
                            newIndex++;
                            //SUPPLY_ORDER_CODE: co tien to kho thi cap san o day, khong thi de trigger HIS_SUPPLY_ORDER_3 sinh
                            string columns = "INSERT INTO HIS_SUPPLY_ORDER (ID, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, IS_ACTIVE, IS_DELETE, GROUP_CODE,"
                                + " MEDI_STOCK_ID, SUPPLIER_ID, SUPPLY_ORDER_STT";
                            string values = " VALUES (:" + SqlBind.AddP(ps, orderId)
                                + ", :" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, loginname)
                                + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", 1, 0"
                                + ", :" + SqlBind.AddP(ps, groupCode)
                                + ", :" + SqlBind.AddP(ps, data.MediStockId)
                                + ", :" + SqlBind.AddP(ps, group.Key)
                                + ", " + HisSupplyOrderUtil.STT__NHAP;
                            if (isNewProcess)
                            {
                                columns += ", ORDER_TIME, ORDER_LOGINNAME, ORDER_USERNAME, DESCRIPTION";
                                values += ", :" + SqlBind.AddP(ps, orderTime)
                                    + ", :" + SqlBind.AddP(ps, loginname)
                                    + ", :" + SqlBind.AddP(ps, username)
                                    + ", :" + SqlBind.AddP(ps, description);
                            }
                            if (!String.IsNullOrWhiteSpace(newCode))
                            {
                                columns += ", SUPPLY_ORDER_CODE";
                                values += ", :" + SqlBind.AddP(ps, newCode);
                            }
                            sqls.Add(columns + ")" + values + ")");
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
                            //Luu nhap chua chot so con lai truoc dat
                            sqls.Add(InsertDetailSql(ps, loginname, groupCode, orderId, line, line.Amount / ratio, ratio, impPrice, impVatRatio, null));
                        }
                    }

                    //Don nhap dang sua khong con dong nao: xoa
                    foreach (HIS_SUPPLY_ORDER draft in drafts.Where(o => !reused.Contains(o)))
                    {
                        sqls.Add("DELETE FROM HIS_SUPPLY_ORDER_DETAIL WHERE SUPPLY_ORDER_ID = :" + SqlBind.AddP(ps, draft.ID));
                        string deleteSql = "DELETE FROM HIS_SUPPLY_ORDER WHERE ID = :" + SqlBind.AddP(ps, draft.ID)
                            + " AND SUPPLY_ORDER_STT = " + HisSupplyOrderUtil.STT__NHAP;
                        if (isNewProcess)
                        {
                            deleteSql += HisSupplyOrderUtil.SqlNotSending(ps);
                        }
                        sqls.Add(HisSupplyOrderUtil.WithRaise(deleteSql));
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
            decimal impUnitAmount, decimal convertRatio, decimal? impPrice, decimal? impVatRatio, decimal? remainAmountBefore)
        {
            string note = line.Note != null ? line.Note.Trim() : null;
            return "INSERT INTO HIS_SUPPLY_ORDER_DETAIL (CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, IS_ACTIVE, IS_DELETE, GROUP_CODE,"
                + " SUPPLY_ORDER_ID, MEDICINE_TYPE_ID, MATERIAL_TYPE_ID, AMOUNT, IMP_UNIT_AMOUNT, IMP_UNIT_CONVERT_RATIO, IMP_PRICE, IMP_VAT_RATIO,"
                + " REMAIN_AMOUNT_BEFORE, IS_URGENT, IS_BID, NOTE)"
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
                + ", :" + SqlBind.AddP(ps, impVatRatio)
                + ", :" + SqlBind.AddP(ps, remainAmountBefore)
                + ", :" + SqlBind.AddP(ps, line.IsUrgent ? (short?)1 : null)
                + ", :" + SqlBind.AddP(ps, line.IsBid ? (short?)1 : null)
                + ", :" + SqlBind.AddP(ps, String.IsNullOrEmpty(note) ? null : note) + ")";
        }

        /// <summary>
        /// Ghi chu chung cua don toi da 1000 byte (theo cot DESCRIPTION)
        /// </summary>
        private bool CheckDescription(HisSupplyOrderSaveDraftSDO data, bool isNewProcess)
        {
            if (isNewProcess && HisAnticipateSupplyUtil.IsTooLong(data.Description, HisSupplyOrderUtil.MAX_BYTE__DESCRIPTION))
            {
                MessageUtil.SetMessage(base.param, Message.Enum.HisAnticipateSupply_DienGiaiQuaDai, HisSupplyOrderUtil.MAX_BYTE__DESCRIPTION.ToString());
                return false;
            }
            return true;
        }

        /// <summary>
        /// Cap ma don cho tung don moi theo tien to cua kho. Kho khong khai tien to thi de trigger sinh ma nhu cu.
        /// Khoa so thu tu la ma don -> chi goi sau khi da kiem het du lieu, ngay truoc khi Execute.
        /// </summary>
        private bool GetNewCodes(HisSupplyOrderSaveDraftSDO data, List<IGrouping<long, HisSupplyOrderLineSDO>> groups, List<HIS_SUPPLY_ORDER> drafts, long now, ref Dictionary<long, string> newCodes)
        {
            string stockCode = HisSupplyOrderUtil.GetMediStockCode(data.MediStockId);
            string prefix = HisAnticipateSupplyCFG.GetCodePrefix(stockCode);
            if (String.IsNullOrWhiteSpace(prefix))
            {
                return true;
            }
            //Dem so don moi: nhom NCC chua co don nhap dung lai duoc
            List<HIS_SUPPLY_ORDER> reused = new List<HIS_SUPPLY_ORDER>();
            int newCount = 0;
            foreach (IGrouping<long, HisSupplyOrderLineSDO> group in groups)
            {
                HIS_SUPPLY_ORDER draft = drafts.FirstOrDefault(o => o.SUPPLIER_ID == group.Key && !reused.Contains(o));
                if (draft != null)
                {
                    reused.Add(draft);
                }
                else
                {
                    newCount++;
                }
            }
            newCodes = new Dictionary<long, string>();
            for (int i = 0; i < newCount; i++)
            {
                string code = HisSupplyOrderUtil.GetNextCode(prefix, now);
                if (String.IsNullOrWhiteSpace(code))
                {
                    MessageUtil.SetMessage(base.param, Message.Enum.HisSupplyOrder_KhongCapDuocMaDon, stockCode ?? data.MediStockId.ToString());
                    return false;
                }
                newCodes[i] = code;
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
        /// Don nhap dang sua phai ton tai, o trang thai Nhap va thuoc kho dang lap; khong dang gui mail;
        /// khong phai don da gui thu thanh cong ma chua ghi nhan dat (chi duoc Xac nhan dat)
        /// </summary>
        private bool CheckDrafts(HisSupplyOrderSaveDraftSDO data, bool isNewProcess, ref List<HIS_SUPPLY_ORDER> drafts)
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
            if (isNewProcess)
            {
                foreach (HIS_SUPPLY_ORDER order in found)
                {
                    if (!HisSupplyOrderUtil.CheckNotSending(param, order))
                    {
                        return false;
                    }
                    if ((order.MAIL_STT ?? 0) == HisSupplyOrderUtil.MAIL_STT__THANH_CONG)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSupplyOrder_DonDaGuiThuChuaGhiNhanDat, order.SUPPLY_ORDER_CODE);
                        return false;
                    }
                }
            }
            return true;
        }

        internal static string GetTypeName(bool isMaterial, long typeId, Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes, Dictionary<long, HIS_MATERIAL_TYPE> materialTypes)
        {
            return HisSupplyOrderUtil.GetTypeName(isMaterial, typeId, medicineTypes, materialTypes);
        }
    }
}
