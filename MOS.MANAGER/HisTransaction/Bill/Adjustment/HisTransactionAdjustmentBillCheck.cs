using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisSeseBillRepay;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransaction.Bill.Adjustment
{
    class HisTransactionAdjustmentBillCheck : BusinessBase
    {
        internal HisTransactionAdjustmentBillCheck()
            : base()
        {

        }

        internal HisTransactionAdjustmentBillCheck(CommonParam param)
            : base(param)
        {

        }

        internal bool VerifyRequireField(HisAdjustmentBillSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (!IsNotNull(data.Transaction)) throw new ArgumentNullException("data.Transaction");
                if (!IsGreaterThanZero(data.RequestRoomId)) throw new ArgumentNullException("data.RequestRoomId");
                if (!IsNotNull(data.SereServBills)) throw new ArgumentNullException("data.SereServBills");
                if (!IsGreaterThanZero(data.OriginalTransactionId)) throw new ArgumentNullException("data.OriginalTransactionId");

                if (string.IsNullOrWhiteSpace(data.Transaction.ADJUSTMENT_REASON)) throw new ArgumentNullException("data.Transaction.ADJUSTMENT_REASON ");
            }
            catch (ArgumentNullException ex)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool IsValidAmount(HisAdjustmentBillSDO data, ref List<V_HIS_SERE_SERV_BILL_1> sereServBillOriginals, ref List<HIS_SERE_SERV> lstSereServ)
        {
            if (data.Transaction.AMOUNT != data.SereServBills.Sum(o => o.PRICE))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_SoTienHoaDonDieuChinhKhacTongTienDichVuDieuChinh);
                return false;
            }
            // lay tat ca dich vu tu thanh toan goc
            sereServBillOriginals = new HisSereServBillGet().GetView1ByBillId(data.OriginalTransactionId).ToList();
            if (!IsNotNull(sereServBillOriginals))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServBill_KhongCoDichVuTrongThanhToanGoc);
                return false;
            }
            
            foreach (var item in sereServBillOriginals)
            {
                HIS_SERE_SERV_BILL bill = data.SereServBills.FirstOrDefault(o => o.SERE_SERV_ID == item.SERE_SERV_ID);
                if (bill == null)
                    continue;

                decimal TOTAL_BILL_AMOUNT = item.TOTAL_BILL_AMOUNT.HasValue ? item.TOTAL_BILL_AMOUNT.Value : 0;
                if (TOTAL_BILL_AMOUNT + bill.PRICE < 0 || TOTAL_BILL_AMOUNT + bill.PRICE > item.PRICE)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServBill_DichVuCoSoTIenDieuChinhKhongHopLe, item.TDL_SERVICE_NAME);
                    return false;
                }
            }
            

            lstSereServ = new HisSereServGet().GetByIds(data.SereServBills.Select(o => o.SERE_SERV_ID).ToList()).ToList();

            return true;
        }

        /// <summary>
        /// Dich vu da duoc hoan ung theo dich vu thanh toan (HIS_SESE_BILL_REPAY chua huy) thi khong cho dieu chinh
        /// </summary>
        internal bool HasNoSeseBillRepay(HisAdjustmentBillSDO data, List<HIS_SERE_SERV> sereServs)
        {
            bool valid = true;
            try
            {
                List<long> sereServIds = IsNotNullOrEmpty(data.SereServBills) ? data.SereServBills.Select(o => o.SERE_SERV_ID).Distinct().ToList() : null;
                if (!IsNotNullOrEmpty(sereServIds))
                {
                    return true;
                }
                List<HIS_SESE_BILL_REPAY> seseBillRepays = new HisSeseBillRepayGet().GetNoCancelBySereServIds(sereServIds);
                if (IsNotNullOrEmpty(seseBillRepays))
                {
                    List<long> refundedIds = seseBillRepays.Select(o => o.TDL_SERE_SERV_ID).Distinct().ToList();
                    List<string> serviceNames = IsNotNullOrEmpty(sereServs) ? sereServs.Where(o => refundedIds.Contains(o.ID)).Select(o => o.TDL_SERVICE_NAME).Distinct().ToList() : new List<string>();
                    List<long> repayIds = seseBillRepays.Select(o => o.REPAY_ID).Distinct().ToList();
                    List<HIS_TRANSACTION> repays = new HisTransactionGet().GetByIds(repayIds);
                    string repayCodes = IsNotNullOrEmpty(repays) ? String.Join(",", repays.Select(o => o.TRANSACTION_CODE).Distinct().ToList()) : "";
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_DichVuDaDuocHoanUngTaiGiaoDich, String.Join(",", serviceNames), repayCodes);
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

    }
}
