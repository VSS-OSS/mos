using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Vietinbank
{
    class BankUtil
    {
        public const int TRANS_REQ_STT_ID_REQUEST = 1;
        public const int TRANS_REQ_STT_ID_SUCCESS = 2;
        public const int TRANS_REQ_STT_ID_FAIL = 3;
        public const int TRANS_REQ_STT_ID_CANCLE = 4;

        public const string BANK_BIDV_STR = "BIDV";
        public const string BANK_VCB_STR = "VCB";
        public const string BANK_MBB_STR = "MBB";
        public const string BANK_Vietinbank_STR = "Vietinbank";
        public const string BANK_LPBank_STR = "LPBank";
        public const string BANK_PVCB_STR = "PVCB";
        public const string BANK_CTG_STR = "CTG";

        public const string CURRENCY = "VND";
        public const string MBB_ORDER_INFO = "TT Benh vien";
        public const string CTG_ORDER_INFO = "TT Benh vien";
        public const string CTG_HASH_ALG = "SHA256";
        public const string CTG_STATUS_CODE = "0";
        public const string MESSAGE_TYPE_1110 = "1110"; //Trả lời yêu cầu vấn tin hóa đơn

        


        public const string VCB_BILL_INFO = "TT Benh vien";
        public const string VCB_PAY_TYPE = "QR";
        public const string PAY_STT_ID_4 = "4";
        public const string PAY_STT_ID_5 = "5";

        public const string LANGUAGE = "vi";


        //EncodeMD5(requestId+ "|" + mid + "|" + tid + "|" +billNumber + "|" + billInfo + "|" +amount + "|" + expDate + "|" +secretKey)
        public const string VCB_CHECK_SUM_GENERATE_REQUEST_STR = "{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}";

        //checkSum = EncodeMD5(code+ "|" + message+ "|" + qrPayload+ "|" +requestId + "|" + paymentRef + "|" +secretKey)
        public const string VCB_CHECK_SUM_GENERATE_RESULT_STR = "{0}|{1}|{2}|{3}|{4}|{5}";
        //EncodeMD5(requestId+ "|" + mid + "|" + tid + "|" +billNumber + "|" + amount + "|" + secretKey)
        public const string VCB_CHECK_SUM_CANCLE_ORDER_REQUEST_STR = "{0}|{1}|{2}|{3}|{4}|{5}";
        //EncodeMD5(code+ "|" + message+ "|" +requestId + "|" + success+ "|" + idQrCode + “|” +secretKey)
        public const string VCB_CHECK_SUM_CANCLE_ORDER_RESULT_STR = "{0}|{1}|{2}|{3}|{4}|{5}";

        //EncodeMD5(requestId+ "|" + mid + "|" + tid + "|" +billNumber + "|" + payRef + "|" +amount + "|" + payStatus + "|" +partnerCode + "|" + secretKey)
        public const string VCB_CHECK_SUM_QR_PAYMENT_STR = "{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}";

        internal const string Success = "00";//thành công
        internal const string Fail = "99";//thành công

        internal const string Generate__Success = "00";//thành công

        internal static string CTGClientId = ConfigurationManager.AppSettings["MOS.MANAGER.Vietinbank.VietQR.ClientId"];
        internal static string CTGClientSecret = ConfigurationManager.AppSettings["MOS.MANAGER.Vietinbank.VietQR.ClientSecret"];
        internal static string CTGPublicCertPath = ConfigurationManager.AppSettings["MOS.MANAGER.Vietinbank.VietQR.PublicCertPath"];
        internal static string CTGPrivateCertPath = ConfigurationManager.AppSettings["MOS.MANAGER.Vietinbank.VietQR.PrivateCertPath"];
        internal static string CTGPrivateCertPass = ConfigurationManager.AppSettings["MOS.MANAGER.Vietinbank.VietQR.PrivateCertPass"];
        internal static string CTGUrlGenerateQR = ConfigurationManager.AppSettings["MOS.MANAGER.Vietinbank.VietQR.UrlGenerateQR"];

        
        //internal static string InventecPass = ConfigurationManager.AppSettings["MOS.MANAGER.Inventec.CertificatePass"];

        //internal static string CheckSignature = ConfigurationManager.AppSettings["MOS.MANAGER.PVcombank.NotCheckSignature"];

        internal const string CTG_Signature__Fail = "01";
        internal const string CTG_TransReq__Fail = "02";
        internal const string CTG_Treatment__IsLockFee_Fail = "99";
        internal const string CTG_Result__Success = "00";
        internal const string CTG_CheckRequired__Fail = "99";


        internal const string MBB_PaymentCode__Failed = "FAILED";
        internal const string MBB_ErrorCode__OrderInvalid = "01";
        internal const string MBB_ErrorCode__ChecksumInvalid = "02";

        internal const string VCB_PaymentCode__Success = "00";
        internal const string VCB_PaymentCode__FAIL = "03";
        internal const string VCB_PaymentCode__INVALID_CONFIG = "02";
        internal const string VCB_PaymentCode__CHECKSUM_FAIL = "06";
        internal const string VCB_PaymentCode__NOT_FOUND = "404";
        internal const string VCB_PaymentCode__TRANSREQ_ERROR = "01";

        
    }
}
