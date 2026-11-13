using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.HisTreatment;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MOS.MANAGER.HisFundAllocation
{
    /// <summary>
    /// Ham dung chung cua nghiep vu phan bo chi phi bao hiem bao lanh
    /// </summary>
    static class HisFundAllocationUtil
    {
        internal const short CHANGE_TYPE__KHONG_DOI = 0;
        internal const short CHANGE_TYPE__DONG_MOI = 1;
        internal const short CHANGE_TYPE__DONG_THAY_DOI = 2;
        internal const short CHANGE_TYPE__DONG_KHONG_CON = 3;

        internal const int MAX_BYTE__CANCEL_REASON = 2000;

        internal const string SQL__RAISE_IF_NO_ROW_UPDATED = "IF SQL%ROWCOUNT = 0 THEN RAISE_APPLICATION_ERROR(-20001, 'HIS_FUND_ALLOCATION_DATA_CHANGED'); END IF";

        private static readonly CultureInfo VI = new CultureInfo("vi-VN");

        /// <summary>
        /// Dong chi phi cua ho so: chua xoa, co y lenh, khong "khong thuc hien", khong "khong thanh toan", tien BN phai tra khac 0.
        /// Dieu kien nay phai trung voi dieu kien trong view V_HIS_FUND_ALLOCATION (cot IS_COST_CHANGED)
        /// </summary>
        internal static bool IsCostLine(V_HIS_SERE_SERV_5 s)
        {
            return s != null
                && (s.IS_DELETE ?? 0) == 0
                && s.SERVICE_REQ_ID.HasValue
                && s.IS_NO_EXECUTE != Constant.IS_TRUE
                && s.IS_NO_PAY != Constant.IS_TRUE
                && (s.VIR_TOTAL_PATIENT_PRICE ?? 0) != 0;
        }

        internal static List<V_HIS_SERE_SERV_5> GetSereServs(long treatmentId)
        {
            HisSereServView5FilterQuery filter = new HisSereServView5FilterQuery();
            filter.TDL_TREATMENT_ID = treatmentId;
            return new HisSereServGet().GetView5(filter) ?? new List<V_HIS_SERE_SERV_5>();
        }

        internal static V_HIS_FUND_ALLOCATION GetCurrent(long treatmentId)
        {
            HisFundAllocationViewFilterQuery filter = new HisFundAllocationViewFilterQuery();
            filter.TREATMENT_ID = treatmentId;
            filter.IS_CURRENT = true;
            List<V_HIS_FUND_ALLOCATION> list = new HisFundAllocationGet().GetView(filter);
            return list != null ? list.OrderByDescending(o => o.VERSION_NUMBER).FirstOrDefault() : null;
        }

        /// <summary>
        /// So phien ban cho lan luu moi: lon nhat cua ho so (ke ca phien ban da huy) + 1,
        /// vi phien ban da huy van giu trong bang va UK1 (TREATMENT_ID, VERSION_NUMBER) khong cho trung
        /// </summary>
        internal static long GetNextVersionNumber(long treatmentId)
        {
            HisFundAllocationFilterQuery filter = new HisFundAllocationFilterQuery();
            filter.TREATMENT_ID = treatmentId;
            List<HIS_FUND_ALLOCATION> list = new HisFundAllocationGet().Get(filter);
            return (list != null && list.Count > 0 ? list.Max(o => o.VERSION_NUMBER) : 0) + 1;
        }

        internal static V_HIS_FUND_ALLOCATION GetViewById(long id)
        {
            HisFundAllocationViewFilterQuery filter = new HisFundAllocationViewFilterQuery();
            filter.ID = id;
            List<V_HIS_FUND_ALLOCATION> list = new HisFundAllocationGet().GetView(filter);
            return list != null ? list.FirstOrDefault() : null;
        }

        internal static List<HIS_FUND_ALLOCATION_DT> GetDetails(long fundAllocationId)
        {
            MOS.MANAGER.HisFundAllocationDt.HisFundAllocationDtFilterQuery filter = new MOS.MANAGER.HisFundAllocationDt.HisFundAllocationDtFilterQuery();
            filter.FUND_ALLOCATION_ID = fundAllocationId;
            return new MOS.MANAGER.HisFundAllocationDt.HisFundAllocationDtGet().Get(filter) ?? new List<HIS_FUND_ALLOCATION_DT>();
        }

        /// <summary>
        /// Dong nam trong goi: co PACKAGE_ID, hoac dong cha theo PARENT_ID co PACKAGE_ID va dong khong danh dau ngoai goi
        /// </summary>
        internal static bool IsInPackage(V_HIS_SERE_SERV_5 s, Dictionary<long, V_HIS_SERE_SERV_5> all)
        {
            if (s.PACKAGE_ID.HasValue)
            {
                return true;
            }
            V_HIS_SERE_SERV_5 parent = null;
            if (s.PARENT_ID.HasValue && all.TryGetValue(s.PARENT_ID.Value, out parent))
            {
                return parent.PACKAGE_ID.HasValue && s.IS_OUT_PARENT_FEE != Constant.IS_TRUE;
            }
            return false;
        }

        /// <summary>
        /// Ma cac giao dich thanh toan chua huy cua ho so (khong tinh giao dich ban thuoc)
        /// </summary>
        internal static List<string> GetLiveBillCodes(long treatmentId)
        {
            HisTransactionFilterQuery filter = new HisTransactionFilterQuery();
            filter.TREATMENT_ID = treatmentId;
            filter.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT;
            filter.IS_CANCEL = false;
            filter.HAS_SALE_TYPE_ID = false;
            List<HIS_TRANSACTION> bills = new HisTransactionGet().Get(filter);
            return bills != null ? bills.Select(o => o.TRANSACTION_CODE).ToList() : new List<string>();
        }

        internal static bool CheckNoLiveBill(CommonParam param, long treatmentId)
        {
            List<string> codes = GetLiveBillCodes(treatmentId);
            if (codes.Count > 0)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_HoSoConGiaoDichThanhToanChuaHuy, string.Join(", ", codes));
                return false;
            }
            return true;
        }

        internal static bool CheckTreatmentUnlock(CommonParam param, HIS_TREATMENT treatment)
        {
            HisTreatmentCheck checker = new HisTreatmentCheck(param);
            bool valid = true;
            valid = valid && checker.IsUnLock(treatment);
            valid = valid && checker.IsUnTemporaryLock(treatment);
            return valid;
        }

        /// <summary>
        /// Phien ban phai la phien ban hien hanh va chua bi nguoi khac cap nhat ke tu luc mo man
        /// </summary>
        internal static bool VerifyCurrent(CommonParam param, long fundAllocationId, long? modifyTime, ref V_HIS_FUND_ALLOCATION allocation)
        {
            allocation = GetViewById(fundAllocationId);
            if (allocation == null || allocation.IS_CURRENT != Constant.IS_TRUE || (allocation.MODIFY_TIME ?? 0) != (modifyTime ?? 0))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisFundAllocation_PhanBoDaDuocNguoiKhacCapNhat);
                return false;
            }
            return true;
        }

        internal static string FormatMoney(decimal value)
        {
            return value.ToString("#,##0.####", VI);
        }

        internal static decimal Divide(decimal total, decimal amount)
        {
            return amount != 0 ? total / amount : 0;
        }

        internal static bool IsWholeNumber(decimal value)
        {
            return value == Math.Truncate(value);
        }

        internal static void LogWhenFail(string action, long id)
        {
            LogSystem.Warn(action + " HIS_FUND_ALLOCATION that bai. ID: " + id);
        }
    }
}
