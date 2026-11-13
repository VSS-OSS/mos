using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisSereServBill;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisSeseBillRepay
{
    class HisSeseBillRepayUtil
    {
        internal static void SetTdl(HIS_SESE_BILL_REPAY seseBillRepay, HIS_SERE_SERV_BILL sereServBill)
        {
            if (sereServBill != null && seseBillRepay != null)
            {
                seseBillRepay.TDL_BILL_ID = sereServBill.BILL_ID;
                seseBillRepay.TDL_SERE_SERV_ID = sereServBill.SERE_SERV_ID;
                seseBillRepay.TDL_TREATMENT_ID = sereServBill.TDL_TREATMENT_ID;
                seseBillRepay.TDL_SERVICE_REQ_ID = sereServBill.TDL_SERVICE_REQ_ID;
                seseBillRepay.TDL_SERVICE_TYPE_ID = sereServBill.TDL_SERVICE_TYPE_ID;
            }
        }

        /// <summary>
        /// Lay danh sach dich vu (SERE_SERV_ID) da duoc hoan ung theo dich vu thanh toan:
        /// tat ca cac dong HIS_SERE_SERV_BILL chua huy cua dich vu deu co HIS_SESE_BILL_REPAY chua huy
        /// </summary>
        /// <param name="noCancelBills">Cac dong HIS_SERE_SERV_BILL chua huy</param>
        /// <param name="noCancelRepays">Cac dong HIS_SESE_BILL_REPAY chua huy</param>
        /// <returns>Danh sach SERE_SERV_ID (khong bao gio null)</returns>
        internal static List<long> GetRefundedSereServIds(List<HIS_SERE_SERV_BILL> noCancelBills, List<HIS_SESE_BILL_REPAY> noCancelRepays)
        {
            List<long> result = new List<long>();
            try
            {
                if (noCancelBills == null || noCancelBills.Count == 0 || noCancelRepays == null || noCancelRepays.Count == 0)
                {
                    return result;
                }

                HashSet<long> repaySereServBillIds = new HashSet<long>(noCancelRepays
                    .Where(o => o != null && (!o.IS_CANCEL.HasValue || o.IS_CANCEL.Value != MOS.UTILITY.Constant.IS_TRUE))
                    .Select(o => o.SERE_SERV_BILL_ID));
                if (repaySereServBillIds.Count == 0)
                {
                    return result;
                }

                var groups = noCancelBills
                    .Where(o => o != null && (!o.IS_CANCEL.HasValue || o.IS_CANCEL.Value != MOS.UTILITY.Constant.IS_TRUE))
                    .GroupBy(o => o.SERE_SERV_ID);
                foreach (var g in groups)
                {
                    //Dich vu chi duoc coi la da hoan khi tat ca cac dong thanh toan chua huy deu da duoc hoan
                    if (g.All(o => repaySereServBillIds.Contains(o.ID)))
                    {
                        result.Add(g.Key);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = new List<long>();
            }
            return result;
        }

        /// <summary>
        /// Lay danh sach dich vu da duoc hoan ung theo dich vu thanh toan trong so cac dich vu truyen vao (truy van DB)
        /// </summary>
        /// <param name="sereServIds">Danh sach SERE_SERV_ID can kiem tra</param>
        /// <returns>Danh sach SERE_SERV_ID da hoan (khong bao gio null)</returns>
        internal static List<long> GetRefundedSereServIds(List<long> sereServIds)
        {
            List<long> result = new List<long>();
            try
            {
                if (sereServIds == null || sereServIds.Count == 0)
                {
                    return result;
                }

                List<long> ids = sereServIds.Distinct().ToList();
                List<HIS_SERE_SERV_BILL> noCancelBills = new HisSereServBillGet().GetNoCancelBySereServIds(ids);
                if (noCancelBills == null || noCancelBills.Count == 0)
                {
                    return result;
                }

                List<long> sereServBillIds = noCancelBills.Select(o => o.ID).Distinct().ToList();
                List<HIS_SESE_BILL_REPAY> noCancelRepays = new HisSeseBillRepayGet().GetNoCancelBySereServBillIds(sereServBillIds);
                if (noCancelRepays == null || noCancelRepays.Count == 0)
                {
                    return result;
                }

                result = GetRefundedSereServIds(noCancelBills, noCancelRepays);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = new List<long>();
            }
            return result ?? new List<long>();
        }
    }
}
