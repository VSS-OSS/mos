using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.BloodStock
{
    /// <summary>
    /// Lenh doi trang thai y lenh ma kho mau ngoai (Minh Tam) goi tren y lenh tui
    /// </summary>
    enum BloodStockCommand
    {
        START,
        FINISH,
        UNFINISH,
        UNSTART
    }

    enum BloodStockTransition
    {
        /// <summary>Khong cho chuyen</summary>
        INVALID,
        /// <summary>Dang o dung trang thai dich (goi lap) - tra thanh cong, khong doi gi</summary>
        SAME,
        /// <summary>Chuyen sang trang thai dich</summary>
        CHANGE
    }

    /// <summary>
    /// BVNTP - chi dinh che pham mau theo tui gui kho mau ngoai (Minh Tam):
    /// trang thai tui o kho mau luu o HIS_SERVICE_REQ.BLOOD_STOCK_STT cua y lenh tui, doc lap voi trang thai y lenh.
    /// Cau hinh MOS.HIS_SERVICE_REQ.BLOOD_BAG_EXTERNAL_STOCK_LOGINNAME trong => tat toan bo.
    /// </summary>
    static class HisServiceReqBloodStockUtil
    {
        //Cot NUMBER(2,0) => EF sinh Nullable<short>
        internal const short STT__DA_GUI_KHO = 1;
        internal const short STT__KHO_DANG_CHUAN_BI = 2;
        internal const short STT__DA_XUAT = 3;
        internal const short STT__HOAN_TRA = 4;
        internal const short STT__KHO_HUY = 5;

        /// <summary>
        /// Co khai tai khoan kho mau ngoai. Chi doc cau hinh (da cache), khong truy van DB
        /// </summary>
        internal static bool IsEnabled
        {
            get
            {
                List<string> loginnames = HisServiceReqCFG.BLOOD_BAG_EXTERNAL_STOCK_LOGINNAMES;
                return loginnames != null && loginnames.Count > 0;
            }
        }

        internal static bool IsExternalStockUser(string loginname)
        {
            if (String.IsNullOrWhiteSpace(loginname) || !IsEnabled)
            {
                return false;
            }
            return HisServiceReqCFG.BLOOD_BAG_EXTERNAL_STOCK_LOGINNAMES.Exists(o => String.Equals(o, loginname.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Tai khoan dang goi API (theo token) la tai khoan kho mau ngoai
        /// </summary>
        internal static bool IsExternalStockUser()
        {
            return IsEnabled && IsExternalStockUser(Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName());
        }

        /// <summary>
        /// Dong che pham mau (chua xoa): dich vu loai xet nghiem, nhom BHYT Mau hoac Che pham mau
        /// </summary>
        internal static bool IsBloodProduct(HIS_SERE_SERV ss)
        {
            return ss != null
                && ss.IS_DELETE != Constant.IS_TRUE
                && ss.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__XN
                && (ss.TDL_HEIN_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__MAU
                    || ss.TDL_HEIN_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_HEIN_SERVICE_TYPE.ID__CPM);
        }

        /// <summary>
        /// Bang chuyen trang thai kho theo lenh cua kho mau (PTTK muc 5.4)
        /// </summary>
        internal static BloodStockTransition Transit(short current, BloodStockCommand command, out short target)
        {
            List<short> allowFroms = null;
            switch (command)
            {
                case BloodStockCommand.START:
                    target = STT__KHO_DANG_CHUAN_BI;
                    allowFroms = new List<short>() { STT__DA_GUI_KHO, STT__KHO_DANG_CHUAN_BI };
                    break;
                case BloodStockCommand.FINISH:
                    target = STT__DA_XUAT;
                    //Hoan tra roi xuat lai (khoa chua xoa dong mau) van duoc
                    allowFroms = new List<short>() { STT__DA_GUI_KHO, STT__KHO_DANG_CHUAN_BI, STT__DA_XUAT, STT__HOAN_TRA };
                    break;
                case BloodStockCommand.UNFINISH:
                    target = STT__HOAN_TRA;
                    allowFroms = new List<short>() { STT__DA_XUAT, STT__HOAN_TRA };
                    break;
                case BloodStockCommand.UNSTART:
                    target = STT__KHO_HUY;
                    allowFroms = new List<short>() { STT__DA_GUI_KHO, STT__KHO_DANG_CHUAN_BI, STT__KHO_HUY };
                    break;
                default:
                    target = current;
                    return BloodStockTransition.INVALID;
            }
            if (!allowFroms.Contains(current))
            {
                return BloodStockTransition.INVALID;
            }
            return current == target ? BloodStockTransition.SAME : BloodStockTransition.CHANGE;
        }

        internal static string GetSttName(short? stt)
        {
            if (!stt.HasValue) return "Không gửi kho";
            switch (stt.Value)
            {
                case STT__DA_GUI_KHO: return "Đã gửi kho";
                case STT__KHO_DANG_CHUAN_BI: return "Kho đang chuẩn bị";
                case STT__DA_XUAT: return "Đã xuất";
                case STT__HOAN_TRA: return "Hoàn trả";
                case STT__KHO_HUY: return "Kho hủy";
                default: return stt.Value.ToString();
            }
        }

        internal static string GetCommandName(BloodStockCommand command)
        {
            switch (command)
            {
                case BloodStockCommand.START: return "nhận phiếu (bắt đầu)";
                case BloodStockCommand.FINISH: return "xuất túi (kết thúc)";
                case BloodStockCommand.UNFINISH: return "hoàn trả túi (hủy kết thúc)";
                case BloodStockCommand.UNSTART: return "hủy phiếu (hủy bắt đầu)";
                default: return command.ToString();
            }
        }

        /// <summary>
        /// Chuan hoa ma y lenh ve 12 so nhu Bat dau/Ket thuc theo ma. Khong phai so => null
        /// </summary>
        internal static string NormalizeServiceReqCode(string code)
        {
            long number;
            if (String.IsNullOrWhiteSpace(code) || !long.TryParse(code.Trim(), out number) || number < 0)
            {
                return null;
            }
            return String.Format("{0:000000000000}", number);
        }

        /// <summary>
        /// Ghi trang thai kho + thoi diem. Chi cap nhat 2 cot nay, khong dong vao trang thai y lenh
        /// </summary>
        internal static bool UpdateStt(List<long> serviceReqIds, short stt, long time)
        {
            if (serviceReqIds == null || serviceReqIds.Count == 0)
            {
                return true;
            }
            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            string sql = "UPDATE HIS_SERVICE_REQ SET BLOOD_STOCK_STT = :" + SqlBind.AddP(sqlParams, stt)
                + ", BLOOD_STOCK_TIME = :" + SqlBind.AddP(sqlParams, time)
                + " WHERE " + SqlBind.AddIn(sqlParams, "ID", serviceReqIds);
            return DAOWorker.SqlDAO.Execute(sql, sqlParams);
        }
    }
}
