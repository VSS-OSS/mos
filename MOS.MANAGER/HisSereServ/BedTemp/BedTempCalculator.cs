using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServ.BedTemp
{
    /// <summary>
    /// Cac phep tinh thuan tuy cua bo phan bo ngay giuong theo Bien ban 2885/BB-BM:
    /// buoc 1 (tinh T), buoc 3 (chia quy theo ngay), buoc 4 (chon khoa), buoc 5 (chon loai giuong).
    /// Tach rieng khoi phan doc/ghi du lieu de de kiem thu
    /// </summary>
    class BedTempCalculator
    {
        /// <summary>
        /// Moc 4 gio theo Bien ban 2885. Dung chung cho: dot dieu tri <= 4 gio (buoc 1),
        /// doan cap cuu dau tien < 4 gio (buoc 2), khoa >= 4 gio trong ngay (buoc 4)
        /// </summary>
        internal const double HOURS_THRESHOLD = 4d;

        /// <summary>
        /// So ngay toi da giua 2 cuoc phau thuat de giu hang hien hanh (buoc 6 quy tac 6)
        /// </summary>
        internal const int SURGERY_KEEP_RANK_DAYS = 10;

        /// <summary>
        /// Buoc 1 - Tinh tong so ngay giuong cua dot (T), muc B.3.0.3.
        /// </summary>
        /// <param name="inTime">Gio vao dieu tri noi tru</param>
        /// <param name="outTime">Gio ra vien (thuc te hoac du kien)</param>
        /// <param name="treatmentResultId">Ket qua dieu tri</param>
        /// <param name="treatmentEndTypeId">Hinh thuc ket thuc</param>
        /// <param name="transferOutMediOrgCode">Ma CSKCB chuyen den</param>
        /// <param name="isEmergencyTreatment">Ho so vao vien dien cap cuu</param>
        /// <param name="plusOneDayReason">Ly do cong 1 ngay (tra ra de ghi dien giai)</param>
        internal static decimal CalcTotalBedDays(long inTime, long outTime, long? treatmentResultId,
            long? treatmentEndTypeId, string transferOutMediOrgCode, bool isEmergencyTreatment,
            out string plusOneDayReason)
        {
            plusOneDayReason = null;

            DateTime? inTmp = ToMinute(inTime);
            DateTime? outTmp = ToMinute(outTime);
            if (!inTmp.HasValue || !outTmp.HasValue)
            {
                return 0;
            }

            double totalHours = (outTmp.Value - inTmp.Value).TotalHours;

            //1. Thoi gian dieu tri <= 4 gio -> khong tinh tien giuong
            //LUU Y: dac ta 3.0.3 dung "<= 4 gio", khac code cu (TemporaryBedProcessor) dung "< 4 gio".
            //Dung 4 gio tron: dac ta moi cho T = 0, cach cu cho T = 1
            if (totalHours <= HOURS_THRESHOLD)
            {
                return 0;
            }

            bool sameDate = outTmp.Value.Date == inTmp.Value.Date;

            decimal total;
            if (sameDate)
            {
                //2. > 4 gio, cung mot ngay lich
                total = 1;
            }
            else if (totalHours < 24d)
            {
                //3. > 4 gio, duoi 24 gio nhung vat sang ngay hom sau
                total = 1;
            }
            else
            {
                //4. Con lai: so ngay lich cua gio ra - so ngay lich cua gio vao
                total = (decimal)(outTmp.Value.Date - inTmp.Value.Date).TotalDays;
                if (total <= 0)
                {
                    total = 1;
                }
            }

            //Cong them 1 ngay khi ngay ra KHAC ngay vao va thoa mot trong ba dieu kien.
            //Tu vong / nang xin ve ma trong cung mot ngay thi T = 1, khong cong them
            if (!sameDate)
            {
                if (IsPlusOneDayByResult(treatmentResultId))
                {
                    total += 1;
                    plusOneDayReason = "Cong 1 ngay do ket qua dieu tri (tu vong / nang xin ve / khong thay doi)";
                }
                else if (IsPlusOneDayByTransfer(treatmentEndTypeId, transferOutMediOrgCode))
                {
                    total += 1;
                    plusOneDayReason = string.Format("Cong 1 ngay do chuyen vien den {0}", transferOutMediOrgCode);
                }
                else if (isEmergencyTreatment && IsTransferOut(treatmentEndTypeId))
                {
                    total += 1;
                    plusOneDayReason = "Cong 1 ngay do vao vien cap cuu va ket thuc bang chuyen vien";
                }
            }

            return total;
        }

        /// <summary>
        /// Dieu kien (a): ket qua dieu tri la Tu vong, Nang (nang xin ve)
        /// hoac Khong thay doi (benh chua thuyen giam)
        /// </summary>
        private static bool IsPlusOneDayByResult(long? treatmentResultId)
        {
            return treatmentResultId == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_RESULT.ID__CHET
                || treatmentResultId == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_RESULT.ID__NANG
                || treatmentResultId == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_RESULT.ID__KTD;
        }

        /// <summary>
        /// Dieu kien (b): ket thuc bang Chuyen vien va ma CSKCB chuyen den nam trong danh sach cau hinh.
        /// Bien ban con yeu cau ma benh chan doan chinh thuoc chuyen khoa cua benh vien chuyen den -
        /// giai doan nay CHUA kiem tra ma benh (chua co bang anh xa), chi xet co so chuyen den
        /// </summary>
        private static bool IsPlusOneDayByTransfer(long? treatmentEndTypeId, string transferOutMediOrgCode)
        {
            if (!IsTransferOut(treatmentEndTypeId) || string.IsNullOrWhiteSpace(transferOutMediOrgCode))
            {
                return false;
            }

            List<string> codes = HisSereServCFG.BED_TEMP_PLUS_ONE_DAY_MEDI_ORG_CODES;
            if (codes == null || codes.Count == 0)
            {
                return false;
            }

            return codes.Any(o => string.Equals(o, transferOutMediOrgCode.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        private static bool IsTransferOut(long? treatmentEndTypeId)
        {
            return treatmentEndTypeId == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_END_TYPE.ID__CHUYEN;
        }

        /// <summary>
        /// Buoc 3 - Chia quy ngay cho mot ngay lich (muc B.3.0.5).
        /// Moi ngay truoc ngay ra: Q = 1. Ngay ra: Q = T - tong da phan bo (0 hoac 1, khong am).
        /// Dot gon trong mot ngay: Q = T
        /// </summary>
        internal static decimal CalcDayQuota(bool isLastDay, decimal totalBedDays, decimal allocatedBefore)
        {
            if (!isLastDay)
            {
                return 1;
            }

            decimal remain = totalBedDays - allocatedBefore;
            if (remain < 0)
            {
                remain = 0;
            }
            if (remain > 1)
            {
                remain = 1;
            }
            return remain;
        }

        /// <summary>
        /// Doi so thoi gian (yyyyMMddHHmmss) sang DateTime, bo giay
        /// (thong nhat voi cach co quan bao hiem tinh)
        /// </summary>
        internal static DateTime? ToMinute(long time)
        {
            if (time <= 0)
            {
                return null;
            }
            return Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(time - time % 100);
        }

        /// <summary>
        /// So gio giao nhau giua khoang [fromTime, toTime] va mot ngay lich
        /// </summary>
        internal static decimal CalcHoursInDay(long fromTime, long toTime, DateTime day)
        {
            DateTime? from = ToMinute(fromTime);
            DateTime? to = ToMinute(toTime);
            if (!from.HasValue || !to.HasValue)
            {
                return 0;
            }

            DateTime dayStart = day.Date;
            DateTime dayEnd = day.Date.AddDays(1);

            DateTime start = from.Value > dayStart ? from.Value : dayStart;
            DateTime end = to.Value < dayEnd ? to.Value : dayEnd;

            if (end <= start)
            {
                return 0;
            }

            return (decimal)(end - start).TotalHours;
        }
    }
}
