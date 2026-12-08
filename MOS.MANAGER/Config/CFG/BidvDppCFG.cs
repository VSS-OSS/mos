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
        /// Ma diem thu (xac dinh TK chuyen thu) tra ve o API van tin:
        /// lay TerminalLabel cua cau hinh HIS.Desktop.Plugins.PaymentQrCode.BIDVInfo.
        /// </summary>
        public static string TERMINAL_CODE
        {
            get
            {
                HisTransReqCFG.ConfigBIDVInfo info = HisTransReqCFG.CONFIG_BIDV_INFO;
                return info != null ? info.TerminalLabel : null;
            }
        }
    }
}
