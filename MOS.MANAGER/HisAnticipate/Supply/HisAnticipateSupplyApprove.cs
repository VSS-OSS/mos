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
    /// Ke toan duyet phieu du tru cung ung (api/HisAnticipate/SupplyApprove): Cho ke toan -> Da duyet, chot SL duyet tung dong.
    /// So da duyet (F) cong tu dong cua phieu Da duyet nen khong co buoc "cong" rieng, khong the cong lap.
    /// </summary>
    class HisAnticipateSupplyApprove : BusinessBase
    {
        internal HisAnticipateSupplyApprove()
            : base()
        {
        }

        internal HisAnticipateSupplyApprove(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisAnticipateSupplyApproveSDO data, ref HisAnticipateSupplyResultSDO resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                HIS_ANTICIPATE raw = null;
                List<HIS_ANTICIPATE_METY> meties = null;
                List<HIS_ANTICIPATE_MATY> maties = null;

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && HisAnticipateSupplyUtil.VerifySupplyAnticipate(param, data.Id, ref raw);
                valid = valid && this.CheckSttAndVersion(raw, data.ModifyTime);
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, raw.RECEIVE_MEDI_STOCK_ID ?? 0);
                valid = valid && HisAnticipateSupplyUtil.CheckControl(param, HisAnticipateSupplyCFG.CONTROL_CODE__APPROVE, LibraryMessage.Message.Enum.HisAnticipateSupply_KhongCoQuyenDuyet);
                valid = valid && this.CheckLines(raw, data.Lines, ref meties, ref maties);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    sqls.Add("UPDATE HIS_ANTICIPATE SET SUPPLY_STT = " + HisAnticipateSupplyUtil.SUPPLY_STT__DA_DUYET
                        + ", SUPPLY_APPROVE_TIME = :" + SqlBind.AddP(ps, now)
                        + ", SUPPLY_APPROVE_LOGINNAME = :" + SqlBind.AddP(ps, loginname)
                        + ", SUPPLY_APPROVE_USERNAME = :" + SqlBind.AddP(ps, username)
                        + ", MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                        + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                        + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                        + " WHERE ID = :" + SqlBind.AddP(ps, raw.ID)
                        + " AND NVL(MODIFY_TIME, 0) = :" + SqlBind.AddP(ps, raw.MODIFY_TIME ?? 0)
                        + " AND SUPPLY_STT = " + HisAnticipateSupplyUtil.SUPPLY_STT__CHO_KE_TOAN);
                    sqls.Add(HisAnticipateSupplyUtil.SQL__RAISE_IF_NO_ROW_UPDATED);
                    foreach (HisAnticipateSupplyApproveLineSDO line in data.Lines)
                    {
                        sqls.Add("UPDATE " + (line.IsMaterial ? "HIS_ANTICIPATE_MATY" : "HIS_ANTICIPATE_METY")
                            + " SET APPROVAL_AMOUNT = :" + SqlBind.AddP(ps, line.ApprovalAmount.Value)
                            + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                            + " WHERE ID = :" + SqlBind.AddP(ps, line.Id)
                            + " AND ANTICIPATE_ID = :" + SqlBind.AddP(ps, raw.ID));
                        sqls.Add(HisAnticipateSupplyUtil.SQL__RAISE_IF_NO_ROW_UPDATED);
                    }

                    if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                    {
                        HisAnticipateSupplyUtil.SetMessageWhenFail(param, raw, "Duyet");
                        return false;
                    }

                    this.WriteEventLog(raw, data.Lines, meties, maties);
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
        /// Danh sach dong duyet phai du va dung moi dong cua phieu, khong trung, SL duyet co gia tri va khong am (duoc bang 0)
        /// </summary>
        private bool CheckLines(HIS_ANTICIPATE raw, List<HisAnticipateSupplyApproveLineSDO> lines, ref List<HIS_ANTICIPATE_METY> meties, ref List<HIS_ANTICIPATE_MATY> maties)
        {
            meties = new HisAnticipateMetyGet().GetByAnticipateId(raw.ID) ?? new List<HIS_ANTICIPATE_METY>();
            maties = new HisAnticipateMatyGet().GetByAnticipateId(raw.ID) ?? new List<HIS_ANTICIPATE_MATY>();
            if (lines == null || lines.Exists(o => o == null))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_DanhSachDongDuyetKhongKhop);
                return false;
            }
            HashSet<long> metyIds = new HashSet<long>(meties.Select(o => o.ID));
            HashSet<long> matyIds = new HashSet<long>(maties.Select(o => o.ID));
            List<long> inMety = lines.Where(o => !o.IsMaterial).Select(o => o.Id).ToList();
            List<long> inMaty = lines.Where(o => o.IsMaterial).Select(o => o.Id).ToList();
            if (inMety.Count != metyIds.Count || inMaty.Count != matyIds.Count
                || inMety.Distinct().Count() != inMety.Count || inMaty.Distinct().Count() != inMaty.Count
                || !inMety.All(o => metyIds.Contains(o)) || !inMaty.All(o => matyIds.Contains(o)))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_DanhSachDongDuyetKhongKhop);
                return false;
            }
            if (lines.Exists(o => !o.ApprovalAmount.HasValue))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_ChuaNhapSoLuongDuyet);
                return false;
            }
            if (lines.Exists(o => o.ApprovalAmount.Value < 0))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_SoLuongDuyetKhongDuocAm);
                return false;
            }
            return true;
        }

        private void WriteEventLog(HIS_ANTICIPATE raw, List<HisAnticipateSupplyApproveLineSDO> lines, List<HIS_ANTICIPATE_METY> meties, List<HIS_ANTICIPATE_MATY> maties)
        {
            try
            {
                new EventLogGenerator(EventLog.Enum.HisAnticipate_DuyetDuTruCungUng, raw.ANTICIPATE_CODE,
                    HisAnticipateSupplyUtil.Cut(BuildLineDetail(lines, meties, maties), HisAnticipateSupplyUtil.MAX_LENGTH__EVENT_LOG_DETAIL)).Run();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// "Ma: SL xin / SL duyet" cua tung dong, dung chung cho nhat ky duyet va khong duyet
        /// </summary>
        internal static string BuildLineDetail(List<HisAnticipateSupplyApproveLineSDO> lines, List<HIS_ANTICIPATE_METY> meties, List<HIS_ANTICIPATE_MATY> maties)
        {
            if (lines == null || lines.Count == 0)
            {
                return "";
            }
            List<long> metyTypeIds = meties.Select(o => o.MEDICINE_TYPE_ID).Distinct().ToList();
            List<long> matyTypeIds = maties.Select(o => o.MATERIAL_TYPE_ID).Distinct().ToList();
            Dictionary<long, string> metyCodes = ((metyTypeIds.Count > 0 ? new HisMedicineTypeGet().GetByIds(metyTypeIds) : null) ?? new List<HIS_MEDICINE_TYPE>()).ToDictionary(o => o.ID, o => o.MEDICINE_TYPE_CODE);
            Dictionary<long, string> matyCodes = ((matyTypeIds.Count > 0 ? new HisMaterialTypeGet().GetByIds(matyTypeIds) : null) ?? new List<HIS_MATERIAL_TYPE>()).ToDictionary(o => o.ID, o => o.MATERIAL_TYPE_CODE);
            List<string> items = new List<string>();
            foreach (HisAnticipateSupplyApproveLineSDO line in lines.Where(o => o != null))
            {
                string code = null;
                decimal? amount = null;
                if (line.IsMaterial)
                {
                    HIS_ANTICIPATE_MATY m = maties.FirstOrDefault(o => o.ID == line.Id);
                    if (m == null) continue;
                    matyCodes.TryGetValue(m.MATERIAL_TYPE_ID, out code);
                    amount = m.AMOUNT;
                }
                else
                {
                    HIS_ANTICIPATE_METY m = meties.FirstOrDefault(o => o.ID == line.Id);
                    if (m == null) continue;
                    metyCodes.TryGetValue(m.MEDICINE_TYPE_ID, out code);
                    amount = m.AMOUNT;
                }
                items.Add(code + ": " + HisAnticipateSupplyUtil.FormatAmount(amount) + " / " + HisAnticipateSupplyUtil.FormatAmount(line.ApprovalAmount));
            }
            return String.Join("; ", items);
        }
    }
}
