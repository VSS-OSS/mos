using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisAnticipateMaty;
using MOS.MANAGER.HisAnticipateMety;
using MOS.MANAGER.HisMaterialType;
using MOS.MANAGER.HisMedicineType;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisAnticipate
{
    /// <summary>
    /// Gui duyet phieu du tru cung ung (api/HisAnticipate/SupplySubmit): Nhap / Tra ve -> Cho Duoc (kho can Duoc xac nhan) hoac Cho ke toan.
    /// Chot don gia nhap, thue suat nhap theo danh muc vao tung dong.
    /// </summary>
    class HisAnticipateSupplySubmit : BusinessBase
    {
        internal HisAnticipateSupplySubmit()
            : base()
        {
        }

        internal HisAnticipateSupplySubmit(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisAnticipateSupplyActionSDO data, ref HisAnticipateSupplyResultSDO resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                HIS_ANTICIPATE raw = null;
                List<HIS_ANTICIPATE_METY> meties = null;
                List<HIS_ANTICIPATE_MATY> maties = null;
                Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes = null;
                Dictionary<long, HIS_MATERIAL_TYPE> materialTypes = null;

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && HisAnticipateSupplyUtil.VerifySupplyAnticipate(param, data.Id, ref raw);
                valid = valid && HisAnticipateSupplyUtil.CheckVersion(param, raw, data.ModifyTime);
                valid = valid && this.CheckStt(raw);
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, raw.RECEIVE_MEDI_STOCK_ID ?? 0);
                valid = valid && this.CheckLines(raw, ref meties, ref maties, ref medicineTypes, ref materialTypes);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    bool isNeedPharmacyConfirm = HisAnticipateSupplyCFG.PHARMACY_CONFIRM_MEDI_STOCK_IDS.Contains(raw.RECEIVE_MEDI_STOCK_ID.Value);
                    short newStt = isNeedPharmacyConfirm ? HisAnticipateSupplyUtil.SUPPLY_STT__CHO_DUOC : HisAnticipateSupplyUtil.SUPPLY_STT__CHO_KE_TOAN;

                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    //Gui lai sau khi tra ve: tinh lai buoc Duoc xac nhan theo kho, xoa thong tin Duoc xac nhan cu
                    sqls.Add("UPDATE HIS_ANTICIPATE SET SUPPLY_STT = " + newStt
                        + ", IS_NEED_PHARMACY_CONFIRM = " + (isNeedPharmacyConfirm ? "1" : "NULL")
                        + ", SUBMIT_TIME = :" + SqlBind.AddP(ps, now)
                        + ", SUBMIT_LOGINNAME = :" + SqlBind.AddP(ps, loginname)
                        + ", SUBMIT_USERNAME = :" + SqlBind.AddP(ps, username)
                        + ", PHARMACY_CONFIRM_TIME = NULL, PHARMACY_CONFIRM_LOGINNAME = NULL, PHARMACY_CONFIRM_USERNAME = NULL"
                        + ", MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                        + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                        + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                        + " WHERE ID = :" + SqlBind.AddP(ps, raw.ID)
                        + " AND NVL(MODIFY_TIME, 0) = :" + SqlBind.AddP(ps, raw.MODIFY_TIME ?? 0)
                        + " AND SUPPLY_STT IN (" + HisAnticipateSupplyUtil.SUPPLY_STT__NHAP + ", " + HisAnticipateSupplyUtil.SUPPLY_STT__TRA_VE + ")");
                    sqls.Add(HisAnticipateSupplyUtil.SQL__RAISE_IF_NO_ROW_UPDATED);
                    foreach (HIS_ANTICIPATE_METY m in meties)
                    {
                        HIS_MEDICINE_TYPE t = medicineTypes[m.MEDICINE_TYPE_ID];
                        sqls.Add("UPDATE HIS_ANTICIPATE_METY SET IMP_PRICE = :" + SqlBind.AddP(ps, t.IMP_PRICE)
                            + ", IMP_VAT_RATIO = :" + SqlBind.AddP(ps, t.IMP_VAT_RATIO)
                            + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                            + " WHERE ID = :" + SqlBind.AddP(ps, m.ID));
                    }
                    foreach (HIS_ANTICIPATE_MATY m in maties)
                    {
                        HIS_MATERIAL_TYPE t = materialTypes[m.MATERIAL_TYPE_ID];
                        sqls.Add("UPDATE HIS_ANTICIPATE_MATY SET IMP_PRICE = :" + SqlBind.AddP(ps, t.IMP_PRICE)
                            + ", IMP_VAT_RATIO = :" + SqlBind.AddP(ps, t.IMP_VAT_RATIO)
                            + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                            + " WHERE ID = :" + SqlBind.AddP(ps, m.ID));
                    }

                    if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                    {
                        HisAnticipateSupplyUtil.SetMessageWhenFail(param, raw, "Gui duyet");
                        return false;
                    }

                    this.WriteEventLog(raw, meties, maties, medicineTypes, materialTypes);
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

        private bool CheckStt(HIS_ANTICIPATE raw)
        {
            if (raw.SUPPLY_STT != HisAnticipateSupplyUtil.SUPPLY_STT__NHAP && raw.SUPPLY_STT != HisAnticipateSupplyUtil.SUPPLY_STT__TRA_VE)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_KhongOTrangThaiDuocGuiDuyet);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Phieu phai co dong; moi mat hang phai co gia nhap va thue suat nhap tren danh muc (thieu thue khong coi la 0%, cho Q03)
        /// </summary>
        private bool CheckLines(HIS_ANTICIPATE raw, ref List<HIS_ANTICIPATE_METY> meties, ref List<HIS_ANTICIPATE_MATY> maties, ref Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes, ref Dictionary<long, HIS_MATERIAL_TYPE> materialTypes)
        {
            meties = new HisAnticipateMetyGet().GetByAnticipateId(raw.ID) ?? new List<HIS_ANTICIPATE_METY>();
            maties = new HisAnticipateMatyGet().GetByAnticipateId(raw.ID) ?? new List<HIS_ANTICIPATE_MATY>();
            if (meties.Count == 0 && maties.Count == 0)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_ChuaCoMatHang);
                return false;
            }
            List<long> metyIds = meties.Select(o => o.MEDICINE_TYPE_ID).Distinct().ToList();
            List<long> matyIds = maties.Select(o => o.MATERIAL_TYPE_ID).Distinct().ToList();
            medicineTypes = ((metyIds.Count > 0 ? new HisMedicineTypeGet().GetByIds(metyIds) : null) ?? new List<HIS_MEDICINE_TYPE>()).ToDictionary(o => o.ID);
            materialTypes = ((matyIds.Count > 0 ? new HisMaterialTypeGet().GetByIds(matyIds) : null) ?? new List<HIS_MATERIAL_TYPE>()).ToDictionary(o => o.ID);

            List<string> missing = new List<string>();
            foreach (HIS_ANTICIPATE_METY m in meties)
            {
                HIS_MEDICINE_TYPE t = null;
                if (!medicineTypes.TryGetValue(m.MEDICINE_TYPE_ID, out t) || !HisAnticipateSupplyUtil.HasPriceAndVat(t.IMP_PRICE, t.IMP_VAT_RATIO))
                {
                    missing.Add(t != null ? t.MEDICINE_TYPE_CODE : m.MEDICINE_TYPE_ID.ToString());
                }
            }
            foreach (HIS_ANTICIPATE_MATY m in maties)
            {
                HIS_MATERIAL_TYPE t = null;
                if (!materialTypes.TryGetValue(m.MATERIAL_TYPE_ID, out t) || !HisAnticipateSupplyUtil.HasPriceAndVat(t.IMP_PRICE, t.IMP_VAT_RATIO))
                {
                    missing.Add(t != null ? t.MATERIAL_TYPE_CODE : m.MATERIAL_TYPE_ID.ToString());
                }
            }
            if (missing.Count > 0)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_MatHangChuaCoGiaThue, String.Join(", ", missing.Distinct()));
                return false;
            }
            return true;
        }

        private void WriteEventLog(HIS_ANTICIPATE raw, List<HIS_ANTICIPATE_METY> meties, List<HIS_ANTICIPATE_MATY> maties, Dictionary<long, HIS_MEDICINE_TYPE> medicineTypes, Dictionary<long, HIS_MATERIAL_TYPE> materialTypes)
        {
            try
            {
                List<string> items = new List<string>();
                items.AddRange(meties.Select(o => medicineTypes[o.MEDICINE_TYPE_ID].MEDICINE_TYPE_CODE + ": " + HisAnticipateSupplyUtil.FormatAmount(o.AMOUNT)));
                items.AddRange(maties.Select(o => materialTypes[o.MATERIAL_TYPE_ID].MATERIAL_TYPE_CODE + ": " + HisAnticipateSupplyUtil.FormatAmount(o.AMOUNT)));
                new EventLogGenerator(EventLog.Enum.HisAnticipate_GuiDuyetDuTruCungUng,
                    raw.ANTICIPATE_CODE,
                    HisAnticipateSupplyUtil.GetMediStockName(raw.RECEIVE_MEDI_STOCK_ID.Value),
                    HisAnticipateSupplyUtil.FormatPeriod(raw.SUPPLY_PERIOD),
                    HisAnticipateSupplyUtil.Cut(String.Join("; ", items), HisAnticipateSupplyUtil.MAX_LENGTH__EVENT_LOG_DETAIL)).Run();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
