using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisFund;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisFundAllocation
{
    /// <summary>
    /// Luu phan bo khi chua chot (api/HisFundAllocation/Save).
    /// Dau phieu, chi tiet va han muc cua ho so ghi trong mot khoi PL/SQL nen thanh cong hoac khong ghi gi
    /// </summary>
    class HisFundAllocationSave : BusinessBase
    {
        private class LineValue
        {
            public HisFundAllocationSaveLineSDO Input;
            public string ServiceName;
            public decimal Price;
            public decimal FundPrice;
            public decimal PatientAmount;
            public decimal PatientPrice;
            public decimal PatientTotalPrice;
        }

        internal HisFundAllocationSave()
            : base()
        {
        }

        internal HisFundAllocationSave(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisFundAllocationSaveSDO data, ref V_HIS_FUND_ALLOCATION resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                HIS_TREATMENT treatment = null;
                V_HIS_FUND_ALLOCATION current = null;
                List<LineValue> values = null;

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && IsNotNull(data.Lines);
                valid = valid && new HisTreatmentCheck(param).VerifyId(data.TreatmentId, ref treatment);
                valid = valid && this.CheckFundInfo(treatment);
                valid = valid && HisFundAllocationUtil.CheckTreatmentUnlock(param, treatment);
                valid = valid && this.CheckBudgetAndRatio(data);
                valid = valid && this.CheckVersion(data, ref current);
                valid = valid && this.CheckSource(data, ref values);
                valid = valid && this.CheckLines(values);
                valid = valid && this.CheckTotal(data, values);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    decimal totalPrice = values.Sum(o => o.Input.TotalPrice);
                    decimal totalFund = values.Sum(o => o.Input.FundTotalPrice);
                    decimal totalPatient = values.Sum(o => o.PatientTotalPrice);
                    decimal? ratio = data.SurchargeRatio;
                    decimal surcharge = Math.Round(totalFund * (ratio ?? 0) / 100, 4);
                    decimal totalFundPay = totalFund + surcharge;
                    long version = current != null ? current.VERSION_NUMBER : HisFundAllocationUtil.GetNextVersionNumber(treatment.ID);

                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    if (current == null)
                    {
                        sqls.Add("INSERT INTO HIS_FUND_ALLOCATION (ID, CREATE_TIME, MODIFY_TIME, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, IS_ACTIVE, IS_DELETE,"
                            + " TREATMENT_ID, FUND_ID, FUND_NUMBER, FUND_BUDGET, SURCHARGE_RATIO, VERSION_NUMBER, TOTAL_PRICE, TOTAL_FUND_PRICE, TOTAL_PATIENT_PRICE,"
                            + " SURCHARGE_AMOUNT, TOTAL_FUND_PAY, SAVE_LOGINNAME, SAVE_USERNAME, SAVE_TIME)"
                            + " VALUES (HIS_FUND_ALLOCATION_SEQ.NEXTVAL, :" + SqlBind.AddP(ps, now) + ", :" + SqlBind.AddP(ps, now)
                            + ", :" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, loginname)
                            + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", 1, 0"
                            + ", :" + SqlBind.AddP(ps, treatment.ID) + ", :" + SqlBind.AddP(ps, treatment.FUND_ID.Value)
                            + ", :" + SqlBind.AddP(ps, treatment.FUND_NUMBER) + ", :" + SqlBind.AddP(ps, data.FundBudget.Value)
                            + ", :" + SqlBind.AddP(ps, ratio) + ", :" + SqlBind.AddP(ps, version)
                            + ", :" + SqlBind.AddP(ps, totalPrice) + ", :" + SqlBind.AddP(ps, totalFund) + ", :" + SqlBind.AddP(ps, totalPatient)
                            + ", :" + SqlBind.AddP(ps, surcharge) + ", :" + SqlBind.AddP(ps, totalFundPay)
                            + ", :" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, username) + ", :" + SqlBind.AddP(ps, now) + ")");
                    }
                    else
                    {
                        sqls.Add("UPDATE HIS_FUND_ALLOCATION SET FUND_ID = :" + SqlBind.AddP(ps, treatment.FUND_ID.Value)
                            + ", FUND_NUMBER = :" + SqlBind.AddP(ps, treatment.FUND_NUMBER)
                            + ", FUND_BUDGET = :" + SqlBind.AddP(ps, data.FundBudget.Value)
                            + ", SURCHARGE_RATIO = :" + SqlBind.AddP(ps, ratio)
                            + ", TOTAL_PRICE = :" + SqlBind.AddP(ps, totalPrice)
                            + ", TOTAL_FUND_PRICE = :" + SqlBind.AddP(ps, totalFund)
                            + ", TOTAL_PATIENT_PRICE = :" + SqlBind.AddP(ps, totalPatient)
                            + ", SURCHARGE_AMOUNT = :" + SqlBind.AddP(ps, surcharge)
                            + ", TOTAL_FUND_PAY = :" + SqlBind.AddP(ps, totalFundPay)
                            + ", SAVE_LOGINNAME = :" + SqlBind.AddP(ps, loginname)
                            + ", SAVE_USERNAME = :" + SqlBind.AddP(ps, username)
                            + ", SAVE_TIME = :" + SqlBind.AddP(ps, now)
                            + ", MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                            + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                            + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                            + " WHERE ID = :" + SqlBind.AddP(ps, current.ID)
                            + " AND NVL(MODIFY_TIME, 0) = :" + SqlBind.AddP(ps, current.MODIFY_TIME ?? 0)
                            + " AND IS_FINISH IS NULL AND NVL(IS_CANCEL, 0) <> 1");
                        sqls.Add(HisFundAllocationUtil.SQL__RAISE_IF_NO_ROW_UPDATED);
                        sqls.Add("DELETE FROM HIS_FUND_ALLOCATION_DT WHERE FUND_ALLOCATION_ID = :" + SqlBind.AddP(ps, current.ID));
                    }

                    foreach (LineValue v in values)
                    {
                        sqls.Add("INSERT INTO HIS_FUND_ALLOCATION_DT (ID, CREATE_TIME, MODIFY_TIME, CREATOR, MODIFIER, APP_CREATOR, APP_MODIFIER, IS_ACTIVE, IS_DELETE,"
                            + " FUND_ALLOCATION_ID, SERE_SERV_ID, AMOUNT, PRICE, TOTAL_PRICE, FUND_AMOUNT, FUND_PRICE, FUND_TOTAL_PRICE,"
                            + " PATIENT_AMOUNT, PATIENT_PRICE, PATIENT_TOTAL_PRICE)"
                            + " VALUES (HIS_FUND_ALLOCATION_DT_SEQ.NEXTVAL, :" + SqlBind.AddP(ps, now) + ", :" + SqlBind.AddP(ps, now)
                            + ", :" + SqlBind.AddP(ps, loginname) + ", :" + SqlBind.AddP(ps, loginname)
                            + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE) + ", 1, 0"
                            + ", (SELECT ID FROM HIS_FUND_ALLOCATION WHERE TREATMENT_ID = :" + SqlBind.AddP(ps, treatment.ID)
                            + " AND VERSION_NUMBER = :" + SqlBind.AddP(ps, version) + ")"
                            + ", :" + SqlBind.AddP(ps, v.Input.SereServId)
                            + ", :" + SqlBind.AddP(ps, v.Input.Amount)
                            + ", :" + SqlBind.AddP(ps, this.Round10(v.Price))
                            + ", :" + SqlBind.AddP(ps, v.Input.TotalPrice)
                            + ", :" + SqlBind.AddP(ps, v.Input.FundAmount)
                            + ", :" + SqlBind.AddP(ps, this.Round10(v.FundPrice))
                            + ", :" + SqlBind.AddP(ps, v.Input.FundTotalPrice)
                            + ", :" + SqlBind.AddP(ps, v.PatientAmount)
                            + ", :" + SqlBind.AddP(ps, this.Round10(v.PatientPrice))
                            + ", :" + SqlBind.AddP(ps, v.PatientTotalPrice) + ")");
                    }

                    if (treatment.FUND_BUDGET != data.FundBudget)
                    {
                        sqls.Add("UPDATE HIS_TREATMENT SET FUND_BUDGET = :" + SqlBind.AddP(ps, data.FundBudget.Value)
                            + " WHERE ID = :" + SqlBind.AddP(ps, treatment.ID));
                    }

                    if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                    {
                        this.SetMessageWhenFail(data, current);
                        return false;
                    }
                    resultData = HisFundAllocationUtil.GetCurrent(treatment.ID);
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

        private bool CheckFundInfo(HIS_TREATMENT treatment)
        {
            if (!treatment.FUND_ID.HasValue)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_HoSoChuaCoThongTinDonViCungChiTra);
                return false;
            }
            return true;
        }

        private bool CheckBudgetAndRatio(HisFundAllocationSaveSDO data)
        {
            if (!data.FundBudget.HasValue || data.FundBudget.Value <= 0)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_HoSoChuaCoHanMuc);
                return false;
            }
            if (data.SurchargeRatio.HasValue && (data.SurchargeRatio.Value < 0 || data.SurchargeRatio.Value > 100))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_TyLePhuThuKhongHopLe);
                return false;
            }
            return true;
        }

        private bool CheckVersion(HisFundAllocationSaveSDO data, ref V_HIS_FUND_ALLOCATION current)
        {
            current = HisFundAllocationUtil.GetCurrent(data.TreatmentId);
            bool changed = data.FundAllocationId.HasValue
                ? (current == null || current.ID != data.FundAllocationId.Value || (current.MODIFY_TIME ?? 0) != (data.ModifyTime ?? 0))
                : current != null;
            if (changed)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_PhanBoDaDuocNguoiKhacCapNhat);
                return false;
            }
            if (current != null && current.IS_FINISH == Constant.IS_TRUE)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_PhanBoDaChot);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Danh sach dong gui len phai dung bang cac dong chi phi hien tai, so luong va tien BN phai tra khong doi
        /// </summary>
        private bool CheckSource(HisFundAllocationSaveSDO data, ref List<LineValue> values)
        {
            List<V_HIS_SERE_SERV_5> costLines = HisFundAllocationUtil.GetSereServs(data.TreatmentId).Where(HisFundAllocationUtil.IsCostLine).ToList();
            Dictionary<long, V_HIS_SERE_SERV_5> dic = costLines.ToDictionary(o => o.ID, o => o);
            bool same = data.Lines.Count == costLines.Count
                && data.Lines.Select(o => o.SereServId).Distinct().Count() == data.Lines.Count
                && data.Lines.All(o => dic.ContainsKey(o.SereServId)
                    && dic[o.SereServId].AMOUNT == o.Amount
                    && (dic[o.SereServId].VIR_TOTAL_PATIENT_PRICE ?? 0) == o.TotalPrice);
            if (!same)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_ChiPhiThayDoiSoVoiLucMoMan);
                return false;
            }
            values = data.Lines.Select(o => new LineValue { Input = o, ServiceName = dic[o.SereServId].TDL_SERVICE_NAME }).ToList();
            return true;
        }

        private bool CheckLines(List<LineValue> values)
        {
            foreach (LineValue v in values)
            {
                decimal q0 = v.Input.Amount;
                decimal t0 = v.Input.TotalPrice;
                decimal qb = v.Input.FundAmount;
                decimal tb = v.Input.FundTotalPrice;
                bool ok = qb >= 0 && qb <= q0;
                ok = ok && (qb == 0 || qb == q0 || HisFundAllocationUtil.IsWholeNumber(qb));
                ok = ok && (qb != 0 || tb == 0);
                ok = ok && (qb != q0 || tb == t0);
                if (ok && qb > 0 && qb < q0)
                {
                    ok = t0 > 0 && tb > 0 && tb < t0;
                }
                if (!ok)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_DichVuCoSoLuongHoacSoTienPhanBoKhongHopLe, v.ServiceName);
                    return false;
                }
                v.PatientAmount = q0 - qb;
                v.PatientTotalPrice = t0 - tb;
                v.Price = HisFundAllocationUtil.Divide(t0, q0);
                v.FundPrice = HisFundAllocationUtil.Divide(tb, qb);
                v.PatientPrice = HisFundAllocationUtil.Divide(v.PatientTotalPrice, v.PatientAmount);
            }
            return true;
        }

        private bool CheckTotal(HisFundAllocationSaveSDO data, List<LineValue> values)
        {
            decimal totalFund = values.Sum(o => o.Input.FundTotalPrice);
            if (totalFund > data.FundBudget.Value)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_TongTienBaoHiemVuotHanMuc, HisFundAllocationUtil.FormatMoney(totalFund), HisFundAllocationUtil.FormatMoney(data.FundBudget.Value));
                return false;
            }
            return true;
        }

        private decimal Round10(decimal value)
        {
            return Math.Round(value, 10);
        }

        private void SetMessageWhenFail(HisFundAllocationSaveSDO data, V_HIS_FUND_ALLOCATION old)
        {
            V_HIS_FUND_ALLOCATION now = HisFundAllocationUtil.GetCurrent(data.TreatmentId);
            bool changed = (old == null && now != null)
                || (old != null && (now == null || now.ID != old.ID || (now.MODIFY_TIME ?? 0) != (old.MODIFY_TIME ?? 0) || now.IS_FINISH == Constant.IS_TRUE));
            if (changed)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_PhanBoDaDuocNguoiKhacCapNhat);
            }
            else
            {
                BugUtil.SetBugCode(param, old == null ? LibraryBug.Bug.Enum.HisFundAllocation_ThemMoiThatBai : LibraryBug.Bug.Enum.HisFundAllocation_CapNhatThatBai);
            }
            HisFundAllocationUtil.LogWhenFail("Luu", old != null ? old.ID : data.TreatmentId);
        }
    }
}
