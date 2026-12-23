using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.QrPayment
{
    public class BankUtil
    {
        public const int TRANS_REQ_STT_ID_REQUEST = 1;
        public const int TRANS_REQ_STT_ID_SUCCESS = 2;
        public const int TRANS_REQ_STT_ID_FAIL = 3;
        public const int TRANS_REQ_STT_ID_CANCLE = 4;

        public const string BANK_OPENT_API_STR = "OPEN_API";
        public const string BANK_LOCAL_STR = "LOCAL";




        public const string BANK_BIDV_STR = "BIDV";
        //purpose (API) / tag 62.08 (sinh cuc bo) dung tu mau TransContent: toi da 25 ky tu (chuan VietQR tag 62.08)
        internal const int BIDV_PURPOSE_MAX_LENGTH = 25;
        public const string BANK_VCB_STR = "VCB";
        public const string BANK_MBB_STR = "MBB";
        public const string BANK_Vietinbank_STR = "Vietinbank";
        public const string BANK_LPBank_STR = "LPBank";
        public const string BANK_PVCB_STR = "PVCB";
        public const string BANK_CTG_STR = "CTG";
        //purposeOfTrans dung tu mau TransContent: tam gioi han 25 ky tu (chuan VietQR tag 62.08), cho VietinBank xac nhan
        internal const int CTG_PURPOSE_MAX_LENGTH = 25;
        public const string BANK_NAPAS_STR = "NAPAS";
        public const string BANK_SHB_STR = "SHB";
        public const string BANK_SHB_HASH_ALG = "SHA256";
        public const string BANK_VPBank_STR = "VPB";
        //additionalData.purpose toi da 25 ky tu (dac ta VPBank QR Payment v1.7)
        internal const int VPBANK_PURPOSE_MAX_LENGTH = 25;
        //additionalData.referenceLabel toi da 25 ky tu (dac ta VPBank QR Payment v1.7)
        internal const int VPBANK_REFERENCE_LABEL_MAX_LENGTH = 25;
        internal const string VPBank__Grant_Type = "client_credentials";
        internal const string VPBank__Scope = "OAuth2-Partner";

        public const string BANK_DLTW_STR = "DLTW";
        public const string BANK_TCB_STR = "TCB";

        public const string CURRENCY = "VND";
        public const string MBB_ORDER_INFO = "TT Benh vien";
        //order_info dung tu mau TransContent: tam gioi han 25 ky tu (chuan VietQR tag 62.08), cho MB xac nhan
        internal const int MBB_ORDER_INFO_MAX_LENGTH = 25;
        //purpose (luong VCB cu) dung tu mau TransContent: tam gioi han 25 ky tu, cho VCB xac nhan
        internal const int VCB_PURPOSE_MAX_LENGTH = 25;
        public const string NAPAS_ORDER_INFO = "TT Benh vien";

        public const string CTG_ORDER_INFO = "TT Benh vien";
        public const string CTG_HASH_ALG = "SHA256";
        public const string CTG_STATUS_CODE = "0";
        public const string CTG_CHECK_STATUS_CODE = "00";

        public const string SHB_STATUS_CODE = "000000";
        public const string SHB_DATA_STATUS_CODE = "00";
        public const string VPBANK_STATUS_CODE = "200";
        //API check-transaction: status 1 = Thành công, 2 = Chưa ghi nhận giao dịch, 3 = Giao dịch cần đối soát
        public const string VPBANK_CHECK_STATUS_SUCCESS = "1";
        //Loai QR: 11 = tinh, 12 = dong
        public const string VPBANK_QR_TYPE_DYNAMIC = "12";


        //Channel (trong BankConfig)+ QR + TRANS_REQ_CODE trong HIS_TRANS_REQ
        public const string MBB_ORDER_REFERENCE = "{0}QR{1}";
        public const string MBB_PAY_TYPE = "pay";
        public const string MBB_PAYMENT_METHOD = "QR";
        public const string MBB_MAC_TYPE = "MD5";
        public const string MBB_MAC_TYPE_SHA256 = "SHA256";

        public const string VCB_BILL_INFO = "TT Benh vien";
        public const string VCB_PAY_TYPE = "QR";
        public const string PAY_STT_ID_4 = "4";
        public const string PAY_STT_ID_5 = "5";

        public const string LANGUAGE = "vi";

        public const string VCB_ORDER_REFERENCE = "{0}{1}";

        //EncodeMD5([appId][messageId][refMessageId][messageTime]|[SecretKey])
        public const string VCB_CHECK_SUM_GENERATE_REQUEST_STR = "{0}{1}{2}{3}";

        //checkSum = EncodeMD5(code+ "|" + message+ "|" + qrPayload+ "|" +requestId + "|" + paymentRef + "|" +secretKey)
        public const string VCB_CHECK_SUM_GENERATE_RESULT_STR = "{0}{1}{2}{3}";
        //EncodeMD5(requestId+ "|" + mid + "|" + tid + "|" +billNumber + "|" + amount + "|" + secretKey)
        public const string VCB_CHECK_SUM_CANCLE_ORDER_REQUEST_STR = "{0}|{1}|{2}|{3}|{4}|{5}";
        //EncodeMD5(code+ "|" + message+ "|" +requestId + "|" + success+ "|" + idQrCode + “|” +secretKey)
        public const string VCB_CHECK_SUM_CANCLE_ORDER_RESULT_STR = "{0}|{1}|{2}|{3}|{4}|{5}";

        //EncodeMD5(requestId+ "|" + mid + "|" + tid + "|" +billNumber + "|" + payRef + "|" +amount + "|" + payStatus + "|" +partnerCode + "|" + secretKey)
        public const string VCB_CHECK_SUM_QR_PAYMENT_STR = "{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}";

        internal const string Success = "00";//thành công
        internal const string Fail = "99";//thành công       
        internal const string VCB__Success = "SUCCESS";//thành công
        internal const string VCB__ERRORCODE_Success = "0";//thành công
        internal const string SHB__Grant_Type = "password";//thành công

        internal const string Generate__Success = "00";//thành công

        internal static string MBBAccessCode = ConfigurationManager.AppSettings["MOS.MANAGER.MBbank.AccessCode"];
        internal static string MBBSecretKey = ConfigurationManager.AppSettings["MOS.MANAGER.MBbank.SecretKey"];
        internal static string MBBUrlCreateOrder = ConfigurationManager.AppSettings["MOS.MANAGER.MBbank.UrlCreateOrder"];
        internal static string MBBBaseURI = ConfigurationManager.AppSettings["MOS.MANAGER.MBbank.BaseURI"];
        internal static string MBBLinkIPN = ConfigurationManager.AppSettings["MOS.MANAGER.MBbank.LinkIPN"];
        internal static string MBBUrlQueryOrder = ConfigurationManager.AppSettings["MOS.MANAGER.MBbank.UrlQueryOrder"];

        #region MB VietQR (MMS) - huy ma QR
        //BaseURI dung chung MOS.MANAGER.MBbank.BaseURI

        internal static string MBBUrlToken = ConfigurationManager.AppSettings["MOS.MANAGER.MBbank.UrlToken"];
        internal static string MBBUrlDeleteQr = ConfigurationManager.AppSettings["MOS.MANAGER.MBbank.UrlDeleteQr"];
        internal static string MBBTokenUser = ConfigurationManager.AppSettings["MOS.MANAGER.MBbank.TokenUser"];//Basic auth lay token
        internal static string MBBTokenPass = ConfigurationManager.AppSettings["MOS.MANAGER.MBbank.TokenPass"];//Basic auth lay token
        internal static string MBBApiUsername = ConfigurationManager.AppSettings["MOS.MANAGER.MBbank.ApiUsername"];//header username
        internal static string MBBApiSecretKey = ConfigurationManager.AppSettings["MOS.MANAGER.MBbank.ApiSecretKey"];//header secretKey (khac MBbank.SecretKey cua Paygate)

        internal const string MBB_URL_TOKEN_DEFAULT = "oauth2/v1/token";
        internal const string MBB_URL_DELETE_QR_DEFAULT = "ms/offus/public/payment-service/payment/v1.0/vietQrCode/delete";
        internal const string MBB_VIETQR_GRANT_TYPE = "client_credentials";
        internal const string MBB_DELETE_QR__SUCCESS = "000";
        internal const string MBB_DELETE_QR__NOT_FOUND = "4319";
        internal const string MBB_DELETE_QR__PAID = "4320";

        #endregion

        internal static string VCBSecretKey = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.SecretKey"];
        internal static string VCBMOSSecretKey = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.MOSSecretKey"];
        internal static string VCBClientSecret = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.ClientSecret"];
        internal static string VCBClientId = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.ClientId"];
        internal static string VCBUrlCreateOrder = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.UrlCreateOrder"];
        internal static string VCBUrlToken = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.UrlToken"];
        internal static string VCBBaseURI = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.BaseURI"];
        internal static string VCBHashAlg = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.HashAlg"];

        public const string VCB_Payment__Success = "SUCCESS";
        internal const string VCB_PaymentCode__Failed = "FAILURE";

        #region VCB Acquirer Hub (ACQHUB)

        //Token (muc 3.2) dung chung cac key BaseURI, UrlToken, ClientId, ClientSecret o tren.
        //Duong dan API co the chua {0} de thay bang partnerCode, vi du: api/acqhub/payment/partner/v1/{0}/initialize
        internal static string VCBAcqUrlInitialize = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.AcqHub.UrlInitialize"];
        internal static string VCBAcqUrlCancelInvoice = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.AcqHub.UrlCancelInvoice"];
        internal static string VCBAcqUrlInquiry = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.AcqHub.UrlInquiry"];
        //checksumKey chieu HIS -> VCB
        internal static string VCBAcqChecksumKey = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.AcqHub.ChecksumKey"];
        //checksumKey chieu VCB -> HIS (api nhan bao co muc 3.4)
        internal static string VCBAcqAdviceChecksumKey = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.AcqHub.AdviceChecksumKey"];
        //Basic authentication cho api nhan bao co (tuy chon, bo trong thi khong kiem tra)
        internal static string VCBAcqAdviceUser = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.AcqHub.AdviceUser"];
        internal static string VCBAcqAdvicePassword = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.AcqHub.AdvicePassword"];
        internal static string VCBAcqTimeoutSecond = ConfigurationManager.AppSettings["MOS.MANAGER.Vietcombank.AcqHub.TimeoutSecond"];

        internal const string VCB_ACQ_PAY_TYPE_QR = "QR";
        internal const string VCB_ACQ_GRANT_TYPE = "client_credentials";
        internal const int VCB_ACQ_BILL_INFO_MAX_LENGTH = 19;

        //Ma loi chung (muc 6)
        public const string VCB_ACQ_CODE_SUCCESS = "00";
        public const string VCB_ACQ_CODE_FAILED = "01";
        public const string VCB_ACQ_CODE_INVALID_CONFIG = "02";
        public const string VCB_ACQ_CODE_INVALID_INPUT = "03";
        public const string VCB_ACQ_CODE_DUPLICATE = "05";
        public const string VCB_ACQ_CODE_INVALID_CHECKSUM = "06";
        public const string VCB_ACQ_CODE_NOT_FOUND = "404";
        public const string VCB_ACQ_CODE_INTERNAL_ERROR = "9999";

        //Trang thai thanh toan thanh cong (muc 3.8 / 4.1): 4, 5, 55
        internal static readonly string[] VCB_ACQ_PAY_STATUS_SUCCESS = new string[] { "4", "5", "55" };

        #endregion

        internal static string CTGClientId = ConfigurationManager.AppSettings["MOS.MANAGER.Vietinbank.VietQR.ClientId"];
        internal static string CTGClientSecret = ConfigurationManager.AppSettings["MOS.MANAGER.Vietinbank.VietQR.ClientSecret"];
        internal static string CTGPublicCertPath = ConfigurationManager.AppSettings["MOS.MANAGER.Vietinbank.VietQR.PublicCertPath"];
        internal static string CTGGenQRPublicCertPath = ConfigurationManager.AppSettings["MOS.MANAGER.Vietinbank.VietQR.GenQRPublicCertPath"];
        internal static string CTGPrivateCertPath = ConfigurationManager.AppSettings["MOS.MANAGER.Vietinbank.VietQR.PrivateCertPath"];
        internal static string CTGPrivateCertPass = ConfigurationManager.AppSettings["MOS.MANAGER.Vietinbank.VietQR.PrivateCertPass"];
        internal static string CTGUrlGenerateQR = ConfigurationManager.AppSettings["MOS.MANAGER.Vietinbank.VietQR.UrlGenerateQR"];
        internal static string CTGUrlCheckTransStatus = ConfigurationManager.AppSettings["MOS.MANAGER.Vietinbank.VietQR.UrlCheckTransStatus"];



        internal static string SHBClientId = ConfigurationManager.AppSettings["MOS.MANAGER.SHB.ClientId"];
        internal static string SHBClientSecret = ConfigurationManager.AppSettings["MOS.MANAGER.SHB.ClientSecret"];

        internal static string SHBConsumerKey = ConfigurationManager.AppSettings["MOS.MANAGER.SHB.ConsumerKey"];
        internal static string SHBConsumerSecret = ConfigurationManager.AppSettings["MOS.MANAGER.SHB.ConsumerSecret"];

        internal static string SHBUser = ConfigurationManager.AppSettings["MOS.MANAGER.SHB.User"];
        internal static string SHBPass = ConfigurationManager.AppSettings["MOS.MANAGER.SHB.Pass"];
        internal static string SHBDomain = ConfigurationManager.AppSettings["MOS.MANAGER.SHB.Domain"];
        internal static string SHBPrivateKey = ConfigurationManager.AppSettings["MOS.MANAGER.SHB.PrivateKeyPath"];
        internal static string SHBPublicKey = ConfigurationManager.AppSettings["MOS.MANAGER.SHB.PublicKeyPath"];
        internal static string SHBUrlGetToken = ConfigurationManager.AppSettings["MOS.MANAGER.SHB.UrlGetToken"];
        internal static string SHBUrlGenQR = ConfigurationManager.AppSettings["MOS.MANAGER.SHB.UrlGenQR"];
        internal static string SHBUrlCancelQR = ConfigurationManager.AppSettings["MOS.MANAGER.SHB.UrlCancelQR"];

        //internal static string VPBankBaseUri = ConfigurationManager.AppSettings["MOS.MANAGER.VPBank.BaseURI"];
        internal static string VPBankUrlGetToken = ConfigurationManager.AppSettings["MOS.MANAGER.VPBank.UrlGetToken"];
        internal static string VPBankUrlGenQR = ConfigurationManager.AppSettings["MOS.MANAGER.VPBank.UrlGenQR"];
        internal static string VPBankAuthorizationBasic = ConfigurationManager.AppSettings["MOS.MANAGER.VPBank.AuthorizationBasic"];
        internal static string VPBankUrlCheckTransaction = ConfigurationManager.AppSettings["MOS.MANAGER.VPBank.UrlCheckTransaction"];
        internal static string VPBankUrlUpdateTransaction = ConfigurationManager.AppSettings["MOS.MANAGER.VPBank.UrlUpdateTransaction"];
        //PEM private key cua benh vien: ky request/response gui VPBank, giai ma du lieu VPBank gui sang
        internal static string VPBankPartnerPrivateKeyPath = ConfigurationManager.AppSettings["MOS.MANAGER.VPBank.PartnerPrivateKeyPath"];
        //PEM public key/certificate cua VPBank: ma hoa du lieu gui VPBank, verify chu ky VPBank
        internal static string VPBankPublicKeyPath = ConfigurationManager.AppSettings["MOS.MANAGER.VPBank.PublicKeyPath"];
        //API key VPBank gui kem header X-API-Key khi goi api nhan ket qua thanh toan (QrPaymentVPBank). De trong thi khong kiem tra
        internal static string VPBankNotiApiKey = ConfigurationManager.AppSettings["MOS.MANAGER.VPBank.NotiApiKey"];

        internal static bool IsVPBankCryptoConfigured()
        {
            return !string.IsNullOrWhiteSpace(VPBankPartnerPrivateKeyPath) && !string.IsNullOrWhiteSpace(VPBankPublicKeyPath);
        }



        internal static string PVCBankClientId = ConfigurationManager.AppSettings["MOS.MANAGER.PVcombank.ClientId"];
        internal static string PVCBankClientSecret = ConfigurationManager.AppSettings["MOS.MANAGER.PVcombank.ClientSecret"];
        internal static string PVCBankAccountNo = ConfigurationManager.AppSettings["MOS.MANAGER.PVcombank.AccountNo"];
        internal static string PVCBankMerchantName = ConfigurationManager.AppSettings["MOS.MANAGER.PVcombank.MerchantName"];
        internal static string PVCBankUrlLogin = ConfigurationManager.AppSettings["MOS.MANAGER.PVcombank.UrlLogin"];
        internal static string PVCBankUrlCreateInvoice = ConfigurationManager.AppSettings["MOS.MANAGER.PVcombank.UrlCreateInvoice"];
        internal static string PVCBankUrlUpdateInvoice = ConfigurationManager.AppSettings["MOS.MANAGER.PVcombank.UrlUpdateInvoice"];
        internal static string PVCBankUrlQueryTransaction = ConfigurationManager.AppSettings["MOS.MANAGER.PVcombank.UrlQueryTransaction"];
        internal static string PVCBankInvoiceExpirySeconds = ConfigurationManager.AppSettings["MOS.MANAGER.PVcombank.InvoiceExpirySeconds"];


        internal static string DLTWUrlDomain = ConfigurationManager.AppSettings["MOS.MANAGER.DLTW.Domain"];
        internal static string DLTWUrlGetToken = ConfigurationManager.AppSettings["MOS.MANAGER.DLTW.UrlGetToken"];
        internal static string DLTWUrlGenQR = ConfigurationManager.AppSettings["MOS.MANAGER.DLTW.UrlGenQR"];
        internal static string DLTWUrlCheckTransaction = ConfigurationManager.AppSettings["MOS.MANAGER.DLTW.CheckTransaction"];

        #region Techcombank QR247 (OneMount TPay)

        internal static string TCBBaseURI = ConfigurationManager.AppSettings["MOS.MANAGER.TCB.BaseURI"];
        internal static string TCBUrlGetToken = ConfigurationManager.AppSettings["MOS.MANAGER.TCB.UrlGetToken"];
        internal static string TCBUrlInit = ConfigurationManager.AppSettings["MOS.MANAGER.TCB.UrlInit"];
        internal static string TCBUrlCancel = ConfigurationManager.AppSettings["MOS.MANAGER.TCB.UrlCancel"];
        internal static string TCBUrlInquiry = ConfigurationManager.AppSettings["MOS.MANAGER.TCB.UrlInquiry"];
        internal static string TCBClientId = ConfigurationManager.AppSettings["MOS.MANAGER.TCB.ClientId"];
        internal static string TCBClientSecret = ConfigurationManager.AppSettings["MOS.MANAGER.TCB.ClientSecret"];
        internal static string TCBAudience = ConfigurationManager.AppSettings["MOS.MANAGER.TCB.Audience"];
        internal static string TCBPrivateKeyPath = ConfigurationManager.AppSettings["MOS.MANAGER.TCB.PrivateKeyPath"];
        internal static string TCBPublicKeyPath = ConfigurationManager.AppSettings["MOS.MANAGER.TCB.PublicKeyPath"];
        internal static string TCBCallbackUrl = ConfigurationManager.AppSettings["MOS.MANAGER.TCB.CallbackUrl"];
        internal static string TCBTimeoutSecond = ConfigurationManager.AppSettings["MOS.MANAGER.TCB.TimeoutSecond"];

        internal const string TCB_GRANT_TYPE = "client_credentials";
        internal const string TCB_SERVICE_CODE_TQR = "TQR";
        internal const string TCB_STATUS_SUCCESS = "SUCCESS";
        internal const string TCB_STATUS_PARTIAL_PAID = "PARTIAL PAID";

        /// <summary>Han muc toi da 1 don hang theo dac ta TCB (loi 4000022 neu vuot).</summary>
        internal const decimal TCB_MAX_AMOUNT = 500000000m;

        /// <summary>Do dai toi da cua order_id gui sang TCB.</summary>
        internal const int TCB_ORDER_ID_MAX_LENGTH = 25;

        /// <summary>Do dai toi da cua order_narrative (hien thi khi quet QR).</summary>
        internal const int TCB_ORDER_NARRATIVE_MAX_LENGTH = 25;

        /// <summary>Do dai toi da cua order_description.</summary>
        internal const int TCB_ORDER_DESCRIPTION_MAX_LENGTH = 200;

        /// <summary>Do dai toi da cua cancel_reason.</summary>
        internal const int TCB_CANCEL_REASON_MAX_LENGTH = 200;

        //Hai ma duoi de public vi tang MOS.API can dung khi dung meta tra ve cho TCB
        public const int TCB_CODE_SUCCESS = 200000;
        public const int TCB_CODE_INTERNAL_ERROR = 5001001;

        internal const int TCB_CODE_INVALID_PARAM = 4000001;
        internal const int TCB_CODE_SIGNATURE_INVALID = 4000005;
        internal const int TCB_CODE_NOT_ALLOW_CANCEL = 4000010;

        /// <summary>
        /// Merchant khong duoc bat tinh nang huy QR o phia TCB.
        /// KHAC voi 4000010: 4000010 la giao dich da phat sinh tien nen khong duoc huy,
        /// con ma nay la ca merchant khong ho tro chuc nang huy.
        /// </summary>
        internal const int TCB_CODE_MERCHANT_NOT_SUPPORT_CANCEL = 4002104;
        internal const int TCB_CODE_AMOUNT_OVER_LIMIT = 4000022;
        internal const int TCB_CODE_ORDER_EXISTS = 4000024;
        internal const int TCB_CODE_TRANS_DUPLICATED = 4000026;
        internal const int TCB_CODE_UNAUTHORIZED = 4010001;
        internal const int TCB_CODE_TOKEN_INVALID = 4010002;
        internal const int TCB_CODE_TOKEN_REQUIRED = 4010003;
        internal const int TCB_CODE_TOKEN_EXPIRED = 4010004;
        internal const int TCB_CODE_TRANS_NOT_FOUND = 4040002;
        internal const int TCB_CODE_DECRYPT_FAILED = 5001002;
        internal const int TCB_CODE_VERIFY_SIGN_FAILED = 5001003;

        #endregion

        

        internal static string PVCBankCurrency = "VND";
        internal static string PVCBankPaymentMethod = "bank_transfer";
        internal static string PVCBankDescriptionHD = "HD";
        internal static string PVCBankDescriptionTTBV = "TTBV";
        internal static string PVCBankDescriptionTUVP = "TUVP";
        internal static string PVCBankDescriptionTTVP = "TTVP";
        internal static string PVCBankDescriptionTNB = "TNB";
        //Tien to dat truoc noi dung giao dich PVCB (description/orderId khi goi API, tag 62.08 khi sinh cuc bo).
        //Khong chua "HD"/"TTBV" nen khong anh huong viec tach ma YCTT khi PVCB bao co.
        internal static string PVCBankDescriptionPrefix = "PVCB ";

        internal static string PVCBankPaymentMethodType = "viet_qr";
        internal static string PVCBankStatusCodeSuccess = "00";


        //VPBank
        internal static string VPBankActionActive = "ACTIVE";
        internal static string VPBankActionInActive = "INACTIVE";


        //internal static string InventecPass = ConfigurationManager.AppSettings["MOS.MANAGER.Inventec.CertificatePass"];

        //internal static string CheckSignature = ConfigurationManager.AppSettings["MOS.MANAGER.PVcombank.NotCheckSignature"];

        public const string MBB_PaymentCode__Success = "SUCCESS";
        internal const string MBB_PaymentCode__Failed = "FAILED";
        internal const string MBB_ErrorCode__OrderInvalid = "01";
        internal const string MBB_ErrorCode__ChecksumInvalid = "02";

        internal const string VCB_PaymentCode__Success = "0";
        internal const string VCB_PaymentCode__FAIL = "03";
        internal const string VCB_PaymentCode__INVALID_CONFIG = "02";
        internal const string VCB_PaymentCode__CHECKSUM_FAIL = "06";
        internal const string VCB_PaymentCode__NOT_FOUND = "404";
        internal const string VCB_PaymentCode__TRANSREQ_ERROR = "01";


        internal const int NAPAS_MerchantCode_Length = 12;

        public static string VCBDoSigningMessageMD5(string secretKey, string msgPart)
        {
            using (var md5 = MD5.Create())
            {
                string input = msgPart + "|" + secretKey;
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); // format as two lowercase hex characters
                }

                return sb.ToString();
            }
        }

        public static bool VCBVerifyMessageMD5(string secretKey, string msgPart, string signature)
        {
            using (var md5 = MD5.Create())
            {
                string input = msgPart + "|" + secretKey;
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); // lowercase hex format
                }

                Inventec.Common.Logging.LogSystem.Info("VCBVerifyMessageMD5: " + sb.ToString());

                return string.Equals(signature, sb.ToString(), StringComparison.OrdinalIgnoreCase);
            }
        }

        public static string VCBDoSigningMessageSHA256(string secretKey, string msgPart)
        {
            string data = msgPart + "|" + secretKey;
            Inventec.Common.Logging.LogSystem.Info("VCBDoSigningMessageSHA256 data: " + data.ToString());
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(data));

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2")); // Hex uppercase
                }
                Inventec.Common.Logging.LogSystem.Info("VCBDoSigningMessageSHA256: " + sb.ToString());

                return sb.ToString();
            }
        }

        public static bool VCBVerifyMessageSHA256(string secretKey, string msgPart, string signature)
        {
            string expectedSignature = VCBDoSigningMessageSHA256(secretKey, msgPart);

            // So sánh không phân biệt hoa thường
            return string.Equals(expectedSignature, signature, StringComparison.OrdinalIgnoreCase);
        }

        // Bộ ký tự Base62
        private const string Alphabet = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private static readonly int Base = Alphabet.Length;
        /// <summary>
        /// Chuyển đổi chuỗi 12 số thành mã 9 ký tự
        /// </summary>
        public static string Base62Encode(string numberStr)
        {
            if (string.IsNullOrEmpty(numberStr) || numberStr.Length > 12)
                throw new ArgumentException("Đầu vào phải là chuỗi số có tối đa 12 ký tự.");

            long number = long.Parse(numberStr);

            if (number == 0) return new string(Alphabet[0], 9);

            StringBuilder sb = new StringBuilder();
            while (number > 0)
            {
                sb.Insert(0, Alphabet[(int)(number % Base)]);
                number /= Base;
            }

            // PadLeft để đảm bảo luôn đủ 9 ký tự
            return sb.ToString().PadLeft(9, Alphabet[0]);
        }

        /// <summary>
        /// Giải mã từ 9 ký tự về chuỗi 12 số
        /// </summary>
        public static string Base62Decode(string code)
        {
            if (string.IsNullOrEmpty(code) || code.Length != 9)
                throw new ArgumentException("Mã giải mã phải có đúng 9 ký tự.");

            long result = 0;
            foreach (char c in code)
            {
                int index = Alphabet.IndexOf(c);
                if (index == -1) throw new ArgumentException("Mã chứa ký tự không hợp lệ.");

                result = result * Base + index;
            }

            // PadLeft để trả về đúng định dạng 12 chữ số
            return result.ToString().PadLeft(12, '0');
        }

        // Bộ ký tự Base36: chỉ gồm số và chữ HOA (billNumber VPBank)
        private const string Base36Alphabet = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        /// <summary>
        /// Độ dài mã Base36. 36^8 > 999.999.999.999 nên 8 ký tự đủ cho mã 12 số.
        /// Khác độ dài mã Base62 cũ (9 ký tự) để khi nhận callback phân biệt được QR sinh trước/sau khi đổi.
        /// </summary>
        public const int BASE36_CODE_LENGTH = 8;

        /// <summary>
        /// Chuyển đổi chuỗi tối đa 12 số thành mã 8 ký tự chỉ gồm số và chữ HOA
        /// </summary>
        public static string Base36Encode(string numberStr)
        {
            if (string.IsNullOrEmpty(numberStr) || numberStr.Length > 12)
                throw new ArgumentException("Đầu vào phải là chuỗi số có tối đa 12 ký tự.");

            long number = long.Parse(numberStr);
            int b = Base36Alphabet.Length;

            StringBuilder sb = new StringBuilder();
            while (number > 0)
            {
                sb.Insert(0, Base36Alphabet[(int)(number % b)]);
                number /= b;
            }
            return sb.ToString().PadLeft(BASE36_CODE_LENGTH, Base36Alphabet[0]);
        }

        /// <summary>
        /// Giải mã từ 8 ký tự Base36 về chuỗi 12 số (không phân biệt hoa thường)
        /// </summary>
        public static string Base36Decode(string code)
        {
            if (string.IsNullOrEmpty(code) || code.Length != BASE36_CODE_LENGTH)
                throw new ArgumentException("Mã giải mã phải có đúng " + BASE36_CODE_LENGTH + " ký tự.");

            int b = Base36Alphabet.Length;
            long result = 0;
            foreach (char c in code.ToUpperInvariant())
            {
                int index = Base36Alphabet.IndexOf(c);
                if (index == -1) throw new ArgumentException("Mã chứa ký tự không hợp lệ.");
                result = result * b + index;
            }
            return result.ToString().PadLeft(12, '0');
        }

        /// <summary>
        /// Giải mã billNumber VPBank: 8 ký tự = Base36 (mới, chữ HOA), 9 ký tự = Base62 (QR sinh trước khi đổi)
        /// </summary>
        public static string VPBankBillNumberDecode(string code)
        {
            if (!string.IsNullOrEmpty(code) && code.Length == BASE36_CODE_LENGTH)
                return Base36Decode(code);
            return Base62Decode(code);
        }
    }

    public class CTGConfigInfo
    {
        public string MerchantCode { get; set; }
        public string ProviderId { get; set; }
        public string Channel { get; set; }
        public string Version { get; set; }
        public string VACCode { get; set; }
        public string TeriminalId { get; set; }
        public string StoreId { get; set; }
        //Mẫu nội dung giao dịch động -> data.purposeOfTrans (tối đa 25 ký tự). Rỗng thì giữ như cũ (mã điều trị).
        //Tham số: xem MOS.MANAGER.HisTransReq.QrPayment.TransContentUtil. VD: "CTG {0} {3}"
        public string TransContent { get; set; }
    }

    public enum VCBTransactionStatus
    {
        [Description("Truy vấn, thanh toán thành công")]
        SUCCESSFUL = 0,

        [Description("Khách hàng/Hóa đơn tồn tại nhưng đã hết nợ")]
        PAID = 1,

        [Description("Kết nối hết hạn, hạn chế truy cập về IP")]
        EXPIRED = 2,

        [Description("Số tiền gạch nợ không hợp lệ")]
        INVALID_AMOUNT = 3,

        [Description("Trùng giao dịch")]
        DUPLICATE_TRANSACTION = 4,

        [Description("Sai cấu trúc Message truyền/nhận")]
        MISSING_FIELD = 10,

        [Description("Số lần truy vấn/gạch nợ vượt quá ngưỡng quy định")]
        OVER_LIMIT = 11,

        [Description("Chữ ký đối tác không hợp lệ")]
        INVALID_SIGNATURE_PARTNER = 15,

        [Description("Mã token không hợp lệ")]
        INVALID_TOKEN = 16,

        [Description("Mã Khách hàng/Hóa đơn không hợp lệ")]
        INVALID_USER = 17,

        [Description("Chữ ký không hợp lệ")]
        INVALID_SIGNATURE = 18,

        [Description("Mã token hết hạn")]
        TOKEN_EXPIRED = 19,

        [Description("Định dạng các trường thông tin không hợp lệ")]
        FIELD_FORMAT_ERROR = 20,

        [Description("Giá trị các trường thông tin không hợp lệ")]
        FIELD_VALUE_ERROR = 21,

        [Description("Trường không có trên Specs")]
        UNKNOWN_NODE_ERROR = 22,

        [Description("IP không hợp lệ")]
        INVALID_IP = 23,

        [Description("Truy vấn dư nợ không thành công")]
        ACCOUNT_BALANCE_ERROR = 68,

        [Description("Lỗi validate message")]
        VALIDATION_ERROR = 90,

        [Description("Lỗi không tường minh (Unhandled Exception)")]
        EXCEPTION = 99,

        [Description("Giao dịch thất bại có thể xác định rõ nguyên nhân")]
        BAD_REQUEST = 400,

        [Description("Lỗi timeout kết nối hệ thống")]
        TIMEOUT = 999
    }

    public enum VPBTransactionStatus
    {
        [Description("Truy vấn, thanh toán thành công")]
        SUCCESSFUL = 0,

        //Theo tai lieu VPBank v1.7: 01 = Sai thông tin Terminal
        [Description("Sai thông tin Terminal")]
        INVALID_TERMINAL = 1,

        [Description("Khách hàng/Hóa đơn tồn tại nhưng đã hết nợ")]
        PAID = 5,

        [Description("Kết nối hết hạn, hạn chế truy cập về IP")]
        EXPIRED = 2,

        [Description("Số tiền gạch nợ không hợp lệ")]
        INVALID_AMOUNT = 3,

        [Description("Trùng giao dịch")]
        DUPLICATE_TRANSACTION = 4,

        [Description("Sai cấu trúc Message truyền/nhận")]
        MISSING_FIELD = 10,

        [Description("Số lần truy vấn/gạch nợ vượt quá ngưỡng quy định")]
        OVER_LIMIT = 11,

        [Description("Chữ ký đối tác không hợp lệ")]
        INVALID_SIGNATURE_PARTNER = 15,

        [Description("Mã token không hợp lệ")]
        INVALID_TOKEN = 16,

        [Description("Mã Khách hàng/Hóa đơn không hợp lệ")]
        INVALID_USER = 17,

        [Description("Chữ ký không hợp lệ")]
        INVALID_SIGNATURE = 18,

        [Description("Mã token hết hạn")]
        TOKEN_EXPIRED = 19,

        [Description("Định dạng các trường thông tin không hợp lệ")]
        FIELD_FORMAT_ERROR = 20,

        [Description("Giá trị các trường thông tin không hợp lệ")]
        FIELD_VALUE_ERROR = 21,

        [Description("Trường không có trên Specs")]
        UNKNOWN_NODE_ERROR = 22,

        [Description("IP không hợp lệ")]
        INVALID_IP = 23,

        [Description("Truy vấn dư nợ không thành công")]
        ACCOUNT_BALANCE_ERROR = 68,

        [Description("Lỗi validate message")]
        VALIDATION_ERROR = 90,

        [Description("Lỗi không tường minh (Unhandled Exception)")]
        EXCEPTION = 99,

        [Description("Giao dịch thất bại có thể xác định rõ nguyên nhân")]
        BAD_REQUEST = 400,

        [Description("Lỗi timeout kết nối hệ thống")]
        TIMEOUT = 999
    }

    public static class VPBEnumExtensions
    {
        /// <summary>
        /// Trả về chuỗi số định dạng 2 chữ số (ví dụ: 00, 01, 10, 11)
        /// Riêng các mã lớn như 400, 999 vẫn giữ nguyên độ dài
        /// </summary>
        public static string ToCodeString(this VPBTransactionStatus val)
        {
            int numericValue = (int)val;
            // "D2" đảm bảo ít nhất 2 chữ số, ví dụ: 0 -> "00", 1 -> "01"
            return numericValue.ToString("D2");
        }

        /// <summary>
        /// Lấy chuỗi Description tiếng Việt
        /// </summary>
        public static string ToDescriptionString(this VPBTransactionStatus val)
        {
            var field = val.GetType().GetField(val.ToString());
            if (field == null) return val.ToString();

            var attributes = (DescriptionAttribute[])field.GetCustomAttributes(typeof(DescriptionAttribute), false);
            return attributes.Length > 0 ? attributes[0].Description : val.ToString();
        }
    }
}
