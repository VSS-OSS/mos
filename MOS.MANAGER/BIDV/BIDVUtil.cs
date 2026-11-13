using System;
using System.Configuration;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace MOS.MANAGER.BIDV
{
    class BIDVUtil
    {
        internal const string PaymentCode__Success = "00";
        internal const string PaymentCode__ProductsNotEnough = "01";
        internal const string PaymentCode__ProductsOutOfStock = "02";
        internal const string PaymentCode__AlreadyPaid = "03";
        internal const string PaymentCode__PaymentExeption = "04";
        internal const string PaymentCode__PaymentProcessing = "05";
        internal const string PaymentCode__AuthenticationFailed = "06";
        internal const string PaymentCode__IncorrectAmount = "07";
        internal const string PaymentCode__TimeOut = "08";
        internal const string PaymentCode__QRTimeOut = "09";
        internal const string PaymentCode__InvalidInput = "11";
        internal const string PaymentCode__IPisLocked = "14";
        internal const string PaymentCode__DontPostToMerchant = "88";
        internal const string PaymentCode__SystemIsMaintaining = "96";
        internal static string BIDV_ErrorCode__Success = "000";
        internal static string BIDV_HASH_ALG = "SHA256";

        internal static string BIDVSecretKey = ConfigurationManager.AppSettings["MOS.MANAGER.BIDV.SECRET_KEY"];


        internal static string BIDV_ClientId = ConfigurationManager.AppSettings["MOS.MANAGER.BIDV.ClientId"];
        internal static string BIDV_ClientSecret = ConfigurationManager.AppSettings["MOS.MANAGER.BIDV.ClientSecret"];
        internal static string BIDV_JWEEncryptKey = ConfigurationManager.AppSettings["MOS.MANAGER.BIDV.JWEEncryptKey"];
        internal static string BIDV_PrivateCertPath = ConfigurationManager.AppSettings["MOS.MANAGER.BIDV.PrivateCertPath"];
        internal static string BIDV_PrivateCertPass = ConfigurationManager.AppSettings["MOS.MANAGER.BIDV.PrivateCertPass"];
        internal static string BIDV_PublicCertPath = ConfigurationManager.AppSettings["MOS.MANAGER.BIDV.PublicCertPath"];
        private static string BIDV_CertificatePath = ConfigurationManager.AppSettings["MOS.MANAGER.BIDV.CertificatePath"];
        internal static string BIDV_GetTokenUrl = ConfigurationManager.AppSettings["MOS.MANAGER.BIDV.UrlGetToken"];
        internal static string BIDV_GenQRUrl = ConfigurationManager.AppSettings["MOS.MANAGER.BIDV.UrlGenQR"];


        internal static string BIDV_IBANK_AuthorizeUrl = ConfigurationManager.AppSettings["MOS.MANAGER.BIDV.IBank.URLAuthorize"];

        internal static string BIDV_URLH2hAccountInq = ConfigurationManager.AppSettings["MOS.MANAGER.BIDV.URLH2hAccountInq"];
        internal static string BIDV_DomesticPayment = ConfigurationManager.AppSettings["MOS.MANAGER.BIDV.UrlDomesticPayment"];

        //internal static string BIDV_GenQRUrl = ConfigurationManager.AppSettings["MOS.MANAGER.BIDV.UrlGenQR"];
        //internal static string BIDV_GenQRUrl = ConfigurationManager.AppSettings["MOS.MANAGER.BIDV.UrlGenQR"];
        internal static string BIDV_IsPaymentIBFT_N = "N";
        internal static string BIDV_IsPaymentIBFT_Y = "Y";

        private static string _certificate;
        internal static string BIDV_CERTIFICATE
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_certificate) && !string.IsNullOrWhiteSpace(BIDV_CertificatePath))
                {
                    string text = File.ReadAllText(BIDV_CertificatePath);
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        text = text.Replace("-----BEGIN CERTIFICATE-----\n", "");
                        text = text.Replace("\n-----END CERTIFICATE-----", "");
                        text = text.Replace("\n", "");
                    }
                    _certificate = text;
                }
                return _certificate;
            }
        }

        public static class BIDVCustomerStateCodes
        {
            public const string TaoMoi = "0";                        // Kế toán viên Tạo mới
            public const string ChoKeToanTruongXacNhan = "1";        // Chờ Kế toán trưởng xác nhận
            public const string KTT_XacNhanCap1 = "11";              // KTT xác nhận cấp 1
            public const string KTT_XacNhanCap2 = "12";              // KTT xác nhận cấp 2
            public const string KTT_XacNhanCap3 = "13";              // KTT xác nhận cấp 3
            public const string KTT_XacNhanCapX = "1x";              // KTT xác nhận cấp x
            public const string ChoCTK_PheDuyet = "2";              // Chờ Chủ tài khoản phê duyệt
            public const string CTK_PheDuyetCap1 = "21";             // CTK phê duyệt cấp 1
            public const string CTK_PheDuyetCap2 = "22";             // CTK phê duyệt cấp 2
            public const string CTK_PheDuyetCapX = "2x";             // CTK phê duyệt cấp x
            public const string GuiSangNganHangXuLy = "3";           // Gửi sang ngân hàng xử lý
            public const string CTK_DaPheDuyetChuaGui = "8";         // CTK đã phê duyệt nhưng chưa gửi
            public const string BIDV_DaDuyetHachToan = "6";          // Kiểm soát viên BIDV đã duyệt hạch toán
            public const string BIDV_DaDuyetChuyenTra = "9";         // Kiểm soát viên BIDV đã duyệt chuyển trả
        }
    }

}
