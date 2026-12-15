using System;
using System.Configuration;

namespace MOS.MANAGER.Config
{
    /// <summary>
    /// Cau hinh BIDV Thu ho qua tai khoan dinh danh (Outbound): BIDV goi vao HIS
    /// bidv/dpp/get-payment (van tin) va bidv/dpp/notify-payment (bao co).
    /// Doc truc tiep Web.config moi lan goi (khong cache).
    /// API mo [AllowAnonymous]; API bao co bat buoc secret-key (checksum HmacSHA256).
    /// </summary>
    public class BidvDppCFG
    {
        //Dung chung secret-key BIDV san co cua luong QR (khong them khoa Web.config moi)
        private const string SECRET_KEY_APP = "MOS.MANAGER.BIDV.SECRET_KEY";

        /// <summary>Secret-key BIDV (MOS.MANAGER.BIDV.SECRET_KEY) de tinh checksum HmacSHA256 API bao co</summary>
        public static string SECRET_KEY
        {
            get { return ConfigurationManager.AppSettings[SECRET_KEY_APP]; }
        }

        /// <summary>
        /// Ma diem thu thu ho dinh danh (xac dinh TK chuyen thu) tra ve o API van tin, lay tu cau hinh
        /// HIS.Desktop.Plugins.PaymentQrCode.BIDVInfo: DppTerminalCode (VD 06D3001001), trong thi lay TerminalLabel.
        /// </summary>
        public static string TERMINAL_CODE
        {
            get
            {
                HisTransReqCFG.ConfigBIDVInfo info = HisTransReqCFG.CONFIG_BIDV_INFO;
                if (info == null) return null;
                return !String.IsNullOrWhiteSpace(info.DppTerminalCode) ? info.DppTerminalCode.Trim() : info.TerminalLabel;
            }
        }

        /// <summary>Ma dau tai khoan dinh danh BIDV cap (BIDVInfo.DppPrefix, VD V4DKNA)</summary>
        public static string PREFIX
        {
            get
            {
                HisTransReqCFG.ConfigBIDVInfo info = HisTransReqCFG.CONFIG_BIDV_INFO;
                return info != null ? info.DppPrefix : null;
            }
        }
    }
}
