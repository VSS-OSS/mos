using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.AcsAuthorize;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisAnticipateMaty;
using MOS.MANAGER.HisAnticipateMety;
using MOS.MANAGER.HisEmployee;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisAnticipate
{
    /// <summary>
    /// Ham dung chung cua quy trinh cung ung hang hoa (phieu du tru cung ung + don dat hang)
    /// </summary>
    static class HisAnticipateSupplyUtil
    {
        internal const short SUPPLY_STT__NHAP = 1;
        internal const short SUPPLY_STT__CHO_DUOC = 2;
        internal const short SUPPLY_STT__CHO_KE_TOAN = 3;
        internal const short SUPPLY_STT__TRA_VE = 4;
        internal const short SUPPLY_STT__DA_DUYET = 5;

        //Do dai theo cot: HIS_ANTICIPATE.DESCRIPTION VARCHAR2(500), RETURN_REASON VARCHAR2(1000), HIS_ANTICIPATE_METY.NOTE VARCHAR2(2000)
        internal const int MAX_BYTE__DESCRIPTION = 500;
        internal const int MAX_BYTE__RETURN_REASON = 1000;
        internal const int MAX_BYTE__NOTE = 2000;
        //Noi dung nhat ky tac dong: danh sach mat hang dai thi cat bot
        internal const int MAX_LENGTH__EVENT_LOG_DETAIL = 3000;

        internal const string SQL__RAISE_IF_NO_ROW_UPDATED = "IF SQL%ROWCOUNT = 0 THEN RAISE_APPLICATION_ERROR(-20001, 'HIS_ANTICIPATE_SUPPLY_DATA_CHANGED'); END IF";

        private static readonly CultureInfo VI = new CultureInfo("vi-VN");

        /// <summary>
        /// Kho cua chung tu phai thuoc khoa MOS.HIS_ANTICIPATE.SUPPLY.MEDI_STOCK_CODES (khoa trong = tat tinh nang)
        /// </summary>
        internal static bool CheckMediStockInScope(CommonParam param, long mediStockId)
        {
            List<long> ids = HisAnticipateSupplyCFG.MEDI_STOCK_IDS;
            if (ids == null || !ids.Contains(mediStockId))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_KhoChuaCauHinhQuyTrinhCungUng);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Tai khoan quan tri hoac duoc gan ma quyen chuc nang (tien le: Huy thuc nhap kiem tra HIS000042 o may chu)
        /// </summary>
        internal static bool HasControl(string controlCode)
        {
            if (HisEmployeeUtil.IsAdmin())
            {
                return true;
            }
            List<ACS.EFMODEL.DataModels.ACS_CONTROL> controls = new AcsAuthorizeGet().GetControlInRoles();
            return controls != null && controls.Exists(o => o.CONTROL_CODE == controlCode);
        }

        internal static bool CheckControl(CommonParam param, string controlCode, LibraryMessage.Message.Enum message)
        {
            if (!HasControl(controlCode))
            {
                MessageUtil.SetMessage(param, message);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Phieu ton tai va thuoc quy trinh cung ung (SUPPLY_STT co gia tri)
        /// </summary>
        internal static bool VerifySupplyAnticipate(CommonParam param, long id, ref HIS_ANTICIPATE raw)
        {
            raw = new HisAnticipateGet().GetById(id);
            if (raw == null || raw.IS_DELETE == Constant.IS_TRUE)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_KhongTimThayPhieu);
                return false;
            }
            if (!raw.SUPPLY_STT.HasValue)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_PhieuKhongThuocQuyTrinhCungUng);
                return false;
            }
            return true;
        }

        /// <summary>
        /// MODIFY_TIME may tram da doc phai trung voi hien tai (bam lap sau khi da thanh cong cung roi vao day)
        /// </summary>
        internal static bool CheckVersion(CommonParam param, HIS_ANTICIPATE raw, long? modifyTime)
        {
            if (!modifyTime.HasValue || (raw.MODIFY_TIME ?? 0) != modifyTime.Value)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_ChungTuDaDuocNguoiKhacXuLy);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Ky du tru = ngay 01 cua thang: yyyyMM01000000
        /// </summary>
        internal static bool IsValidPeriod(long period)
        {
            long yearMonth = period / 100000000;
            long month = yearMonth % 100;
            long year = yearMonth / 100;
            return period % 100000000 == 1000000 && month >= 1 && month <= 12 && year >= 2000 && year <= 9999;
        }

        /// <summary>
        /// Ngay 01 cua thang cach thang cua period "offset" thang (offset am = lui ve truoc)
        /// </summary>
        internal static long AddMonths(long period, int offset)
        {
            DateTime d = new DateTime((int)(period / 10000000000), (int)(period / 100000000 % 100), 1).AddMonths(offset);
            return (long)d.Year * 10000000000 + (long)d.Month * 100000000 + 1000000;
        }

        internal static string FormatPeriod(long? period)
        {
            if (!period.HasValue)
            {
                return "";
            }
            return String.Format("{0:00}/{1}", period.Value / 100000000 % 100, period.Value / 10000000000);
        }

        internal static string FormatAmount(decimal? amount)
        {
            return amount.HasValue ? amount.Value.ToString("#,##0.######", VI) : "";
        }

        internal static bool IsTooLong(string text, int maxByte)
        {
            return text != null && Encoding.UTF8.GetByteCount(text) > maxByte;
        }

        internal static string Cut(string text, int maxLength)
        {
            if (text == null || text.Length <= maxLength)
            {
                return text;
            }
            return text.Substring(0, maxLength - 3) + "...";
        }

        internal static string GetMediStockName(long mediStockId)
        {
            V_HIS_MEDI_STOCK stock = HisMediStockCFG.DATA != null ? HisMediStockCFG.DATA.FirstOrDefault(o => o.ID == mediStockId) : null;
            return stock != null ? stock.MEDI_STOCK_NAME : mediStockId.ToString();
        }

        /// <summary>
        /// Gia nhap va thue suat nhap tren danh muc la dieu kien de gui duyet/xac nhan dat. Thieu thue khong coi la 0%
        /// </summary>
        internal static bool HasPriceAndVat(decimal? impPrice, decimal? impVatRatio)
        {
            return impPrice.HasValue && impVatRatio.HasValue;
        }

        internal static HisAnticipateSupplyResultSDO GetResult(long anticipateId)
        {
            HisAnticipateSupplyResultSDO result = new HisAnticipateSupplyResultSDO();
            HisAnticipateViewFilterQuery filter = new HisAnticipateViewFilterQuery();
            filter.ID = anticipateId;
            List<V_HIS_ANTICIPATE> anticipates = new HisAnticipateGet().GetView(filter);
            result.Anticipate = anticipates != null ? anticipates.FirstOrDefault() : null;

            HisAnticipateMetyViewFilterQuery metyFilter = new HisAnticipateMetyViewFilterQuery();
            metyFilter.ANTICIPATE_ID = anticipateId;
            result.Medicines = new HisAnticipateMetyGet().GetView(metyFilter) ?? new List<V_HIS_ANTICIPATE_METY>();

            HisAnticipateMatyViewFilterQuery matyFilter = new HisAnticipateMatyViewFilterQuery();
            matyFilter.ANTICIPATE_ID = anticipateId;
            result.Materials = new HisAnticipateMatyGet().GetView(matyFilter) ?? new List<V_HIS_ANTICIPATE_MATY>();
            return result;
        }

        /// <summary>
        /// Cau UPDATE co dieu kien khong anh huong dong nao: doc lai de chon thong bao
        /// </summary>
        internal static void SetMessageWhenFail(CommonParam param, HIS_ANTICIPATE old, string action)
        {
            HIS_ANTICIPATE now = new HisAnticipateGet().GetById(old.ID);
            if (now == null || now.SUPPLY_STT != old.SUPPLY_STT || (now.MODIFY_TIME ?? 0) != (old.MODIFY_TIME ?? 0))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_ChungTuDaDuocNguoiKhacXuLy);
            }
            else
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.CapNhatThatBai);
            }
            LogSystem.Warn(String.Format("{0} phieu du tru cung ung that bai. ID: {1}", action, old.ID));
        }

        /// <summary>
        /// Chuoi so nguyen cach nhau dau phay de dua thang vao menh de IN (chi dung voi gia tri so, khong co rui ro chen SQL).
        /// Chia nhom 1000 de tranh ORA-01795
        /// </summary>
        internal static string InClause(string column, IEnumerable<long> values)
        {
            List<long> list = values != null ? values.Distinct().ToList() : new List<long>();
            if (list.Count == 0)
            {
                return "1 = 0";
            }
            List<string> parts = new List<string>();
            for (int i = 0; i < list.Count; i += 1000)
            {
                parts.Add(column + " IN (" + String.Join(",", list.Skip(i).Take(1000)) + ")");
            }
            return parts.Count == 1 ? parts[0] : "(" + String.Join(" OR ", parts) + ")";
        }
    }
}
