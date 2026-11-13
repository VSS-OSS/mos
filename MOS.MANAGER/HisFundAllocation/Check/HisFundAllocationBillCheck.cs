using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisBillFund;
using MOS.MANAGER.HisTransaction;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisFundAllocation
{
    /// <summary>
    /// Kiem tra phan bo bao hiem bao lanh khi tao giao dich thanh toan (api/HisTransaction/CreateBill, CreateBillTwoBook)
    /// </summary>
    class HisFundAllocationBillCheck : BusinessBase
    {
        internal HisFundAllocationBillCheck()
            : base()
        {
        }

        internal HisFundAllocationBillCheck(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// - Ho so khong co phan bo hien hanh: khong kiem tra, fundAllocationId = null
        /// - Phan bo chua chot: chan thanh toan
        /// - Phan bo da chot: dong quy chi tra chi duoc la don vi cung chi tra cua phan bo, tong tien quy tren cac giao dich
        ///   chua huy cua ho so khong vuot tien bao hiem da phan bo; fundAllocationId = ID phien ban de ghi vao giao dich
        /// </summary>
        internal bool Run(HIS_TREATMENT treatment, List<HIS_TRANSACTION> bills, ref long? fundAllocationId)
        {
            fundAllocationId = null;
            try
            {
                if (treatment == null)
                {
                    return true;
                }
                V_HIS_FUND_ALLOCATION current = HisFundAllocationUtil.GetCurrent(treatment.ID);
                if (current == null)
                {
                    return true;
                }
                if (current.IS_FINISH != Constant.IS_TRUE)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_DangPhanBoChuaChotKhongChoThanhToan);
                    return false;
                }
                if (current.IS_COST_CHANGED == Constant.IS_TRUE && this.HasChangedFundLine(current.ID, treatment.ID))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_ChiPhiBaoHiemThayDoiSauChot);
                    return false;
                }

                List<HIS_BILL_FUND> billFunds = new List<HIS_BILL_FUND>();
                if (bills != null)
                {
                    foreach (HIS_TRANSACTION b in bills.Where(o => o != null && o.HIS_BILL_FUND != null))
                    {
                        billFunds.AddRange(b.HIS_BILL_FUND);
                    }
                }
                if (billFunds.Any(o => o.FUND_ID != current.FUND_ID))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_QuyChiTraKhacDonViDaPhanBo);
                    return false;
                }

                decimal thisAmount = billFunds.Sum(o => o.AMOUNT);
                if (thisAmount > 0)
                {
                    decimal paidAmount = this.GetPaidFundAmount(treatment.ID, current);
                    decimal remain = current.TOTAL_FUND_PRICE - paidAmount;
                    if (thisAmount - remain > Constant.PRICE_DIFFERENCE)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_TienQuyVuotTienPhanBoConLai, HisFundAllocationUtil.FormatMoney(thisAmount), HisFundAllocationUtil.FormatMoney(remain > 0 ? remain : 0));
                        return false;
                    }
                }
                fundAllocationId = current.ID;
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        /// <summary>
        /// Khoi phuc giao dich thanh toan da huy cua ho so co phan bo (moi giao dich chua huy phai thuoc phien ban hien hanh da chot):
        /// - Phan bo hien hanh chua chot, hoac dich vu da phan bo cho BH doi chi phi sau khi chot: chan nhu thanh toan
        /// - Giao dich khong lap theo phien ban hien hanh: chan
        /// - Giao dich co tien quy lap theo phan bo: chan, vi HIS_BILL_FUND da xoa khi huy va khoi phuc khong tao lai
        /// Ho so khong co phan bo hien hanh va giao dich khong lap theo phan bo thi khong kiem tra
        /// </summary>
        internal bool IsAllowUncancel(HIS_TRANSACTION bill)
        {
            try
            {
                if (bill == null || !bill.TREATMENT_ID.HasValue)
                {
                    return true;
                }
                V_HIS_FUND_ALLOCATION current = HisFundAllocationUtil.GetCurrent(bill.TREATMENT_ID.Value);
                if (current != null)
                {
                    if (current.IS_FINISH != Constant.IS_TRUE)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_DangPhanBoChuaChotKhongChoThanhToan);
                        return false;
                    }
                    if (bill.FUND_ALLOCATION_ID != current.ID)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_GiaoDichKhongThuocPhanBoHienHanh, bill.TRANSACTION_CODE);
                        return false;
                    }
                    if (current.IS_COST_CHANGED == Constant.IS_TRUE && this.HasChangedFundLine(current.ID, bill.TREATMENT_ID.Value))
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_ChiPhiBaoHiemThayDoiSauChot);
                        return false;
                    }
                }
                if (bill.FUND_ALLOCATION_ID.HasValue && (bill.TDL_BILL_FUND_AMOUNT ?? 0) > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_GiaoDichCoQuyKhongChoKhoiPhuc, bill.TRANSACTION_CODE);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        /// <summary>
        /// Tien quy cua phan bo da dung tren cac giao dich thanh toan chua huy cua ho so.
        /// Moi giao dich lay so lon hon giua tong HIS_BILL_FUND cua quy phan bo va TDL_BILL_FUND_AMOUNT (neu giao dich lap theo
        /// phien ban hien hanh), vi dong HIS_BILL_FUND co the khong con (khoi phuc giao dich khong tao lai dong quy)
        /// </summary>
        private decimal GetPaidFundAmount(long treatmentId, V_HIS_FUND_ALLOCATION current)
        {
            HisTransactionFilterQuery billFilter = new HisTransactionFilterQuery();
            billFilter.TREATMENT_ID = treatmentId;
            billFilter.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT;
            billFilter.IS_CANCEL = false;
            billFilter.HAS_SALE_TYPE_ID = false;
            List<HIS_TRANSACTION> liveBills = new HisTransactionGet().Get(billFilter);
            if (liveBills == null || liveBills.Count == 0)
            {
                return 0;
            }

            HisBillFundViewFilterQuery fundFilter = new HisBillFundViewFilterQuery();
            fundFilter.TREATMENT_ID = treatmentId;
            fundFilter.FUND_ID = current.FUND_ID;
            List<V_HIS_BILL_FUND> billFunds = new HisBillFundGet().GetView(fundFilter) ?? new List<V_HIS_BILL_FUND>();
            Dictionary<long, decimal> fundByBill = billFunds.GroupBy(o => o.BILL_ID).ToDictionary(g => g.Key, g => g.Sum(o => o.AMOUNT));

            decimal paid = 0;
            foreach (HIS_TRANSACTION bill in liveBills)
            {
                decimal byRows = fundByBill.ContainsKey(bill.ID) ? fundByBill[bill.ID] : 0;
                decimal byTdl = bill.FUND_ALLOCATION_ID == current.ID ? (bill.TDL_BILL_FUND_AMOUNT ?? 0) : 0;
                paid += Math.Max(byRows, byTdl);
            }
            return paid;
        }

        /// <summary>
        /// Co dong da phan bo cho bao hiem (FUND_TOTAL_PRICE khac 0) khong con la dong chi phi, hoac doi so luong/tien so voi luc luu.
        /// Dong moi phat sinh sau khi chot thi khong tinh (thuoc phan benh nhan tra)
        /// </summary>
        private bool HasChangedFundLine(long fundAllocationId, long treatmentId)
        {
            List<HIS_FUND_ALLOCATION_DT> fundLines = HisFundAllocationUtil.GetDetails(fundAllocationId).Where(o => o.FUND_TOTAL_PRICE != 0).ToList();
            if (fundLines.Count == 0)
            {
                return false;
            }
            Dictionary<long, V_HIS_SERE_SERV_5> costLines = HisFundAllocationUtil.GetSereServs(treatmentId)
                .Where(HisFundAllocationUtil.IsCostLine)
                .ToDictionary(o => o.ID, o => o);
            foreach (HIS_FUND_ALLOCATION_DT line in fundLines)
            {
                V_HIS_SERE_SERV_5 s = null;
                if (!costLines.TryGetValue(line.SERE_SERV_ID, out s)
                    || s.AMOUNT != line.AMOUNT
                    || (s.VIR_TOTAL_PATIENT_PRICE ?? 0) != line.TOTAL_PRICE)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
