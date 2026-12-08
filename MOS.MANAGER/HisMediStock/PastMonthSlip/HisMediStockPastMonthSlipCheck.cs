using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisExpMestType;
using MOS.MANAGER.HisImpMestType;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisMediStock.PastMonthSlip
{
    /// <summary>
    /// Thao tac huy phieu ap dung gioi han phieu cua thang da qua (60759)
    /// </summary>
    enum PastMonthSlipAction
    {
        HUY_DUYET = 1,
        HUY_THUC_XUAT = 2,
        HUY_THUC_NHAP = 3
    }

    /// <summary>
    /// Thong tin 1 phieu can kiem tra. Time: ngay can cu (ngay duyet / thuc xuat / thuc nhap), dang yyyyMMddHHmmss
    /// </summary>
    class PastMonthSlipData
    {
        internal string Code { get; set; }
        internal long? TypeId { get; set; }
        internal long MediStockId { get; set; }
        internal long? Time { get; set; }
    }

    /// <summary>
    /// 60759 - Gioi han va phan quyen huy duyet, huy thuc xuat, huy thuc nhap phieu cua thang da qua.
    /// Bat bang cau hinh MOS.HIS_MEDI_STOCK.RESTRICT_CANCEL_PAST_MONTH_SLIP = 1.
    /// Phieu co ngay can cu truoc 00:00 ngay 01 cua thang hien tai (gio may chu) chi tai khoan quan tri hoac co quyen nut
    /// HIS000066 moi duoc huy, bat buoc co ly do. Goi SAU cac kiem tra hien co (trong do co kiem tra ky kiem ke).
    /// </summary>
    class HisMediStockPastMonthSlipCheck : BusinessBase
    {
        internal const int MAX_REASON_LENGTH = 500;

        internal HisMediStockPastMonthSlipCheck()
            : base()
        {
        }

        internal HisMediStockPastMonthSlipCheck(CommonParam paramCheck)
            : base(paramCheck)
        {
        }

        /// <summary>
        /// Kiem tra truoc khi huy.
        /// pastSlips: cac phieu thuoc thang da qua (null neu khong co / cau hinh tat), dung de ghi nhat ky sau khi huy thanh cong.
        /// reason: ly do da chuan hoa (trim, cat toi da 500 ky tu).
        /// </summary>
        internal bool IsAllowCancel(PastMonthSlipAction action, List<PastMonthSlipData> slips, string cancelReason, ref List<PastMonthSlipData> pastSlips, ref string reason)
        {
            pastSlips = null;
            reason = null;
            try
            {
                if (!HisMediStockCFG.IS_RESTRICT_CANCEL_PAST_MONTH_SLIP || slips == null || slips.Count == 0)
                {
                    return true;
                }

                long lockTime = GetLockTime();
                List<PastMonthSlipData> past = slips.Where(o => o != null && o.Time.HasValue && o.Time.Value > 0 && o.Time.Value < lockTime).ToList();
                if (past.Count == 0)
                {
                    return true;
                }

                string codes = string.Join(", ", past.Select(o => o.Code).Distinct());
                string times = string.Join(", ", past.Select(o => FormatTime(o.Time.Value)).Distinct());

                if (!this.HasPermission())
                {
                    if (action == PastMonthSlipAction.HUY_THUC_XUAT)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_PhieuThangDaQua_KhongCoQuyenHuyThucXuat, codes, times);
                    }
                    else if (action == PastMonthSlipAction.HUY_DUYET)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_PhieuThangDaQua_KhongCoQuyenHuyDuyet, codes, times);
                    }
                    else
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisImpMest_PhieuThangDaQua_KhongCoQuyenHuyThucNhap, codes, times);
                    }
                    LogSystem.Warn("60759: tai khoan khong co quyen huy phieu cua thang da qua. Action: " + action + ". Phieu: " + codes);
                    return false;
                }

                string r = cancelReason != null ? cancelReason.Trim() : null;
                if (string.IsNullOrEmpty(r))
                {
                    if (action == PastMonthSlipAction.HUY_THUC_NHAP)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisImpMest_PhieuThangDaQua_CanNhapLyDoHuy, codes, times);
                    }
                    else if (action == PastMonthSlipAction.HUY_THUC_XUAT)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_PhieuThangDaQua_CanNhapLyDoHuy, codes, "thực xuất", times, "hủy thực xuất");
                    }
                    else
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_PhieuThangDaQua_CanNhapLyDoHuy, codes, "duyệt", times, "hủy duyệt");
                    }
                    return false;
                }

                if (r.Length > MAX_REASON_LENGTH)
                {
                    r = r.Substring(0, MAX_REASON_LENGTH);
                }
                pastSlips = past;
                reason = r;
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
        /// Có dòng đã thực xuất (IS_EXPORT = 1) nằm trong kỳ kiểm kê (MEDI_STOCK_PERIOD_ID) hay không.
        /// Dùng ở các chỗ kiểm tra trước (hủy phiếu bán tại quầy, xóa phiếu nhập chuyển kho tự hủy thực xuất):
        /// khi đã chốt kỳ thì bước hủy thực xuất phía sau sẽ bị khóa kỳ chặn (HasNoMediStockPeriod), khóa kỳ được ưu tiên
        /// nên không xét giới hạn tháng đã qua để người dùng nhận đúng thông báo chốt kỳ.
        /// </summary>
        internal static bool HasExportedRowInPeriod(List<HIS_EXP_MEST_MEDICINE> medicines, List<HIS_EXP_MEST_MATERIAL> materials, List<HIS_EXP_MEST_BLOOD> bloods)
        {
            return (medicines != null && medicines.Exists(o => o.IS_EXPORT == MOS.UTILITY.Constant.IS_TRUE && o.MEDI_STOCK_PERIOD_ID.HasValue))
                || (materials != null && materials.Exists(o => o.IS_EXPORT == MOS.UTILITY.Constant.IS_TRUE && o.MEDI_STOCK_PERIOD_ID.HasValue))
                || (bloods != null && bloods.Exists(o => o.IS_EXPORT == MOS.UTILITY.Constant.IS_TRUE && o.MEDI_STOCK_PERIOD_ID.HasValue));
        }

        /// <summary>
        /// Hủy thực xuất: ngày căn cứ = EXP_TIME nhỏ nhất của các dòng đã thực xuất (IS_EXPORT = 1) truyền vào.
        /// Không có dòng nào thì lấy LAST_EXP_TIME của phiếu.
        /// </summary>
        internal static PastMonthSlipData ByExportTime(HIS_EXP_MEST expMest, List<HIS_EXP_MEST_MEDICINE> medicines, List<HIS_EXP_MEST_MATERIAL> materials, List<HIS_EXP_MEST_BLOOD> bloods)
        {
            if (expMest == null) return null;
            List<long> times = new List<long>();
            if (medicines != null) times.AddRange(medicines.Where(o => o.IS_EXPORT == MOS.UTILITY.Constant.IS_TRUE && o.EXP_TIME > 0).Select(o => o.EXP_TIME.Value));
            if (materials != null) times.AddRange(materials.Where(o => o.IS_EXPORT == MOS.UTILITY.Constant.IS_TRUE && o.EXP_TIME > 0).Select(o => o.EXP_TIME.Value));
            if (bloods != null) times.AddRange(bloods.Where(o => o.IS_EXPORT == MOS.UTILITY.Constant.IS_TRUE && o.EXP_TIME > 0).Select(o => o.EXP_TIME.Value));
            return new PastMonthSlipData
            {
                Code = expMest.EXP_MEST_CODE,
                TypeId = expMest.EXP_MEST_TYPE_ID,
                MediStockId = expMest.MEDI_STOCK_ID,
                Time = times.Count > 0 ? times.Min() : expMest.LAST_EXP_TIME
            };
        }

        /// <summary>
        /// Hủy toàn bộ phiếu (hủy thực xuất rồi hủy duyệt trong cùng một thao tác, ví dụ hủy phiếu bán tại quầy):
        /// ngày căn cứ = APPROVAL_TIME nhỏ nhất của MỌI dòng (đã xuất hay chưa), vì sau khi hủy thực xuất mọi dòng đều bị hủy duyệt.
        /// Ngày duyệt luôn không muộn hơn ngày thực xuất nên kiểm tra theo mốc này bao được cả hai bước.
        /// Không dòng nào có APPROVAL_TIME thì lấy LAST_APPROVAL_TIME của phiếu.
        /// </summary>
        internal static PastMonthSlipData ByFirstApprovalTime(HIS_EXP_MEST expMest, List<HIS_EXP_MEST_MEDICINE> medicines, List<HIS_EXP_MEST_MATERIAL> materials, List<HIS_EXP_MEST_BLOOD> bloods)
        {
            if (expMest == null) return null;
            List<long> times = new List<long>();
            if (medicines != null) times.AddRange(medicines.Where(o => o.APPROVAL_TIME > 0).Select(o => o.APPROVAL_TIME.Value));
            if (materials != null) times.AddRange(materials.Where(o => o.APPROVAL_TIME > 0).Select(o => o.APPROVAL_TIME.Value));
            if (bloods != null) times.AddRange(bloods.Where(o => o.APPROVAL_TIME > 0).Select(o => o.APPROVAL_TIME.Value));
            return new PastMonthSlipData
            {
                Code = expMest.EXP_MEST_CODE,
                TypeId = expMest.EXP_MEST_TYPE_ID,
                MediStockId = expMest.MEDI_STOCK_ID,
                Time = times.Count > 0 ? times.Min() : expMest.LAST_APPROVAL_TIME
            };
        }

        /// <summary>
        /// Hủy duyệt: ngày căn cứ = APPROVAL_TIME nhỏ nhất của các dòng sẽ bị hủy duyệt (IS_EXPORT khác 1) truyền vào.
        /// Phiếu duyệt nhiều lần thì lấy lần duyệt sớm nhất. Không dòng nào có APPROVAL_TIME thì lấy LAST_APPROVAL_TIME của phiếu.
        /// </summary>
        internal static PastMonthSlipData ByApprovalTime(HIS_EXP_MEST expMest, List<HIS_EXP_MEST_MEDICINE> medicines, List<HIS_EXP_MEST_MATERIAL> materials, List<HIS_EXP_MEST_BLOOD> bloods)
        {
            if (expMest == null) return null;
            List<long> times = new List<long>();
            if (medicines != null) times.AddRange(medicines.Where(o => o.IS_EXPORT != MOS.UTILITY.Constant.IS_TRUE && o.APPROVAL_TIME > 0).Select(o => o.APPROVAL_TIME.Value));
            if (materials != null) times.AddRange(materials.Where(o => o.IS_EXPORT != MOS.UTILITY.Constant.IS_TRUE && o.APPROVAL_TIME > 0).Select(o => o.APPROVAL_TIME.Value));
            if (bloods != null) times.AddRange(bloods.Where(o => o.IS_EXPORT != MOS.UTILITY.Constant.IS_TRUE && o.APPROVAL_TIME > 0).Select(o => o.APPROVAL_TIME.Value));
            return new PastMonthSlipData
            {
                Code = expMest.EXP_MEST_CODE,
                TypeId = expMest.EXP_MEST_TYPE_ID,
                MediStockId = expMest.MEDI_STOCK_ID,
                Time = times.Count > 0 ? times.Min() : expMest.LAST_APPROVAL_TIME
            };
        }

        /// <summary>
        /// Hủy thực nhập: ngày căn cứ = IMP_TIME của phiếu nhập
        /// </summary>
        internal static PastMonthSlipData ByImportTime(HIS_IMP_MEST impMest)
        {
            if (impMest == null) return null;
            return new PastMonthSlipData
            {
                Code = impMest.IMP_MEST_CODE,
                TypeId = impMest.IMP_MEST_TYPE_ID,
                MediStockId = impMest.MEDI_STOCK_ID,
                Time = impMest.IMP_TIME
            };
        }

        /// <summary>
        /// Moc khoa: 00:00:00 ngay 01 cua thang hien tai theo gio may chu (khong gia han)
        /// </summary>
        internal static long GetLockTime()
        {
            DateTime now = DateTime.Now;
            return long.Parse(new DateTime(now.Year, now.Month, 1).ToString("yyyyMMddHHmmss"));
        }

        private bool HasPermission()
        {
            if (HisEmployeeUtil.IsAdmin())
            {
                return true;
            }
            var controls = new AcsAuthorize.AcsAuthorizeGet().GetControlInRoles();
            return controls != null && controls.Exists(o => o.CONTROL_CODE == HisMediStockCFG.ControlCode_CancelPastMonthSlip);
        }

        private static string FormatTime(long time)
        {
            try
            {
                return Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(time);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return time.ToString();
            }
        }

        /// <summary>
        /// Ghi them nhat ky "Dieu chinh phieu cua thang da qua" sau khi huy thanh cong (ngoai nhat ky huy dang ghi)
        /// </summary>
        internal static void WriteEventLog(PastMonthSlipAction action, List<PastMonthSlipData> pastSlips, string reason)
        {
            if (pastSlips == null || pastSlips.Count == 0)
            {
                return;
            }
            string actionName = action == PastMonthSlipAction.HUY_DUYET ? "Hủy duyệt" : (action == PastMonthSlipAction.HUY_THUC_XUAT ? "Hủy thực xuất" : "Hủy thực nhập");
            string timeName = action == PastMonthSlipAction.HUY_DUYET ? "Ngày duyệt" : (action == PastMonthSlipAction.HUY_THUC_XUAT ? "Ngày thực xuất" : "Ngày thực nhập");
            foreach (PastMonthSlipData s in pastSlips)
            {
                try
                {
                    string typeName = "";
                    if (s.TypeId.HasValue)
                    {
                        if (action == PastMonthSlipAction.HUY_THUC_NHAP)
                        {
                            HIS_IMP_MEST_TYPE t = new HisImpMestTypeGet().GetById(s.TypeId.Value);
                            typeName = t != null ? t.IMP_MEST_TYPE_NAME : "";
                        }
                        else
                        {
                            HIS_EXP_MEST_TYPE t = new HisExpMestTypeGet().GetById(s.TypeId.Value);
                            typeName = t != null ? t.EXP_MEST_TYPE_NAME : "";
                        }
                    }
                    V_HIS_MEDI_STOCK stock = HisMediStockCFG.DATA != null ? HisMediStockCFG.DATA.FirstOrDefault(o => o.ID == s.MediStockId) : null;
                    string stockName = stock != null ? stock.MEDI_STOCK_NAME : "";

                    EventLogGenerator gen = new EventLogGenerator(EventLog.Enum.HisMediStock_DieuChinhPhieuThangDaQua,
                        actionName, s.Code, typeName, stockName, timeName, s.Time.HasValue ? FormatTime(s.Time.Value) : "", reason);
                    if (action == PastMonthSlipAction.HUY_THUC_NHAP)
                    {
                        gen.ImpMestCode(s.Code);
                    }
                    else
                    {
                        gen.ExpMestCode(s.Code);
                    }
                    gen.Run();
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                }
            }
        }
    }
}
