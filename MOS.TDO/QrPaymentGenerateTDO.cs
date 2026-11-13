
using System;
using System.Collections.Generic;
namespace MOS.TDO
{
    public class QrPaymentGenerateTDO
    {
        public string Bank { get; set; }
        public string BankConfig { get; set; }
        public long? TransReqId { get; set; }
    }


    public class QrPaymentMBbankTDO
    {
        public string pg_amount { get; set; }
        public string pg_currency { get; set; }
        public string pg_merchant_id { get; set; }
        public string pg_order_info { get; set; }
        public string pg_order_reference { get; set; }
        public string pg_payment_method { get; set; }
        public string pg_card_number { get; set; }
        public string pg_card_holder_name { get; set; }
        public string pg_payment_channel { get; set; }
        public string pg_transaction_number { get; set; }
        public string pg_issuer_txn_reference { get; set; }
        public string pg_issuer_code { get; set; }
        public string error_code { get; set; }
        public string pg_issuer_response_code { get; set; }
        public string pg_paytime { get; set; }
        public string session_id { get; set; }
        public string mac_type { get; set; }
        public string mac { get; set; }
    }

    public class QrPaymentMBbankResultTDO
    {
        public string status { get; set; }
        public string error_code { get; set; }
        public string message { get; set; }
    }

    /// <summary>
    /// VCB ACQHUB muc 3.4 - Cap nhat tinh trang giao dich cho merchant (VCB -> HIS)
    /// </summary>
    public class QrPaymentVietcombankTDO
    {
        public string payStatus { get; set; }
        public string payDesc { get; set; }
        public string paymentSource { get; set; }
        public string requestId { get; set; }
        public string debitBankCode { get; set; }
        public string creditBankCode { get; set; }
        public string payType { get; set; }
        public string debitAccountNo { get; set; }
        public string debitAccountCurrency { get; set; }
        public string debitAccountName { get; set; }
        public string creditAccountNo { get; set; }
        public string creditAccountCurrency { get; set; }
        public string creditAccountName { get; set; }
        public string payRef { get; set; }
        public string txnDate { get; set; }
        public string remark { get; set; }
        public decimal? amount { get; set; }
        public string mid { get; set; }
        public string tid { get; set; }
        public string billNumber { get; set; }
        public string partnerRefId { get; set; }
        public string teller { get; set; }
        public string sequence { get; set; }
        public string postingDate { get; set; }
        public string costCenter { get; set; }
        public string pcTime { get; set; }
        public object addData { get; set; }
        public string checksum { get; set; }
    }

    /// <summary>
    /// VCB ACQHUB muc 3.4.2 - phan hoi cho VCB: { code, message, data }
    /// </summary>
    public class QrPaymentVietcombankResultTDO
    {
        public string code { get; set; }
        public string message { get; set; }
        public QrPaymentVietcombankResultDataTDO data { get; set; }
    }

    public class QrPaymentVietcombankResultDataTDO
    {
        public string txnId { get; set; }
    }

    public class QrPaymentCreateOrderCTGTDO
    {
        public string requestId { get; set; }
        public string merchantId { get; set; }
        public string providerId { get; set; }
        public string channel { get; set; }
        public string version { get; set; }
        public string clientIP { get; set; }
        public string language { get; set; }
        public string clientDt { get; set; }
        public string signature { get; set; }
        public QrPaymentCreateOrderCTGDataTDO data { get; set; }
    }

    public class QrPaymentCreateOrderCTGDataTDO
    {
        public string accountNumber { get; set; }
        public string amount { get; set; }
        public string storeLabel { get; set; }
        public string referenceLabel { get; set; }
        public string customerLabel { get; set; }
        public string terminalId { get; set; }
        public string purposeOfTrans { get; set; }
    }

    public class QrPaymentCreateOrderCTGResultTDO
    {
        public string requestId { get; set; }
        public string providerId { get; set; }
        public string merchantId { get; set; }
        public string channel { get; set; }
        public string version { get; set; }
        public string language { get; set; }
        public string clientIP { get; set; }
        public string signature { get; set; }
        public string clientDt { get; set; }
        public QrPaymentCreateOrderCTGResultDataTDO data { get; set; }
        public QrPaymentCreateOrderCTGResultStatusTDO status { get; set; }

    }
    public class QrPaymentCreateOrderCTGResultDataTDO
    {
        public string base64QRCode { get; set; }
    }
    public class QrPaymentCreateOrderCTGResultStatusTDO
    {
        public string statusCode { get; set; }
        public string statusDesc { get; set; }
        public object errorInfo { get; set; }
    }
    public class QrPaymentCreateOrderCTGResultStatusErrorInfoTDO
    {
        public string errorCode { get; set; }
        public string errorDesc { get; set; }
    }

    public class QrPaymentSHBDataTDO
    {
        public string msgId { get; set; }
        public string clientId { get; set; }
        public string clientSecret { get; set; }
        public string taxNo { get; set; }
        public string accountNo { get; set; }
        public string aliasAccountNo { get; set; }
        public string aliasAccountName { get; set; }
        public long debtAmount { get; set; }
        public string billCode { get; set; }
        public string debtDescription { get; set; }
        public string isValidateAmount { get; set; }
        public string provinceCd { get; set; }
        public string saleTypeCd { get; set; }
        public string districtCd { get; set; }
        public string wardCd { get; set; }
        public string addressDetail { get; set; }
        public string emailInternetBanking { get; set; }
        public long duration { get; set; }
    }

    public class QrPaymentSHBTDO
    {
        public QrPaymentSHBHeaderTDO header { get; set; }
        public string data { get; set; } //Thông dữ liệu được mã hóa bằng AES key QrPaymentCreateDataSHBTDO
    }

    public class QrPaymentSHBHeaderTDO
    {
        public string key { get; set; }
    }

    public class QrPaymentSHBResultTDO
    {
        public QrPaymentSHBHeaderResultTDO responseHeader { get; set; }
        public string data { get; set; } //Thông dữ liệu được mã hóa bằng AES key QrPaymentCreateDataSHBTDO
    }


    public class QrPaymentSHBHeaderResultTDO
    {
        public string key { get; set; } //AES key (đã được mã hóa bằng RSA public key cấp bởi đối tác) dùng để giải mã data 
        public string code { get; set; } //Mã trạng thái xử lý request (mặc định 000000 đồng nghĩa với xử lý thành công)
        public string msg { get; set; }//Miêu tả trạng thái xử lý request(mặc định success đồng nghĩa với xử lý thành công)
    }

    public class QrPaymentSHBDataResultTDO
    {
        public string aliasAccountNo { get; set; }
        public string debtQrCode { get; set; }
        public string status { get; set; }
        public string message { get; set; }
        public string qrContent { get; set; }
    }

    public class QrPaymentCancelSHBDataTDO
    {
        public string msgId { get; set; }
        public string clientId { get; set; }
        public string clientSecret { get; set; }
        public string taxNo { get; set; }
        public string accountNo { get; set; }
        public string aliasAccountNo { get; set; }
        public string aliasAccountName { get; set; }
    }


    public class QrPaymentCancelSHBDataResultTDO
    {
        public string aliasAccountNo { get; set; }
        public string status { get; set; }
        public string message { get; set; }
    }

    public class QrPaymentVPBankGetTokenResultTDO
    {
        public string token_type { get; set; }
        public string access_token { get; set; }
        public string scope { get; set; }
        public long expires_in { get; set; }
        public long consented_on { get; set; }
    }

    public class QrPaymentVPBankDataTDO
    {
        /// <summary>
        /// Loại QR
        /// 11: Static
        /// 12: Dynamic
        /// </summary>
        public string type { get; set; }              // M, length = 2

        /// <summary>
        /// Mã thiết bị đầu cuối
        /// </summary>
        public string terminalId { get; set; }         // M, length = 8

        /// <summary>
        /// Số tiền giao dịch
        /// - Bắt buộc với QR động (Type = 12)
        /// - > 0
        /// - Dùng "." cho phần thập phân
        /// </summary>
        public string amount { get; set; }             // CM, length = 13

        /// <summary>
        /// Tip và phí giao dịch
        /// 01: KH nhập tip
        /// 02: Thu phí cố định
        /// 03: Thu phí %
        /// </summary>
        public string tip { get; set; }                // O, length = 2

        /// <summary>
        /// Giá trị phí cố định
        /// - Bắt buộc khi Tip = 02
        /// </summary>
        public string valueOfFeeFix { get; set; }      // CM, length = 13

        /// <summary>
        /// Giá trị phí phần trăm
        /// - Bắt buộc khi Tip = 03
        /// - Từ 00.01 đến 99.99
        /// </summary>
        public string valueOfFeePercentage { get; set; } // CM, length = 5

        /// <summary>
        /// Chuẩn QR
        /// VISA, UNIONPAY, VIETQR, JCB, MASTERCARD
        /// </summary>
        public List<string> standard { get; set; }     // M

        /// <summary>
        /// Mã bưu chính
        /// </summary>
        public string postalCode { get; set; }         // O, length = 10

        /// <summary>
        /// dd/MM/yyyy HH:mm:ss
        /// </summary>
        public string effectiveDatetime { get; set; }  // O, length = 20
        public QrPaymentVPBankAdditionalData additionalData { get; set; } // O
        public QrPaymentVPBankLanguageTemplate languageTemplate { get; set; } // O
    }

    public class QrPaymentVPBankAdditionalData
    {
        /// <summary>
        /// Bắt buộc với QR động
        /// Duy nhất, phân biệt hoa thường
        /// </summary>
        public string billNumber { get; set; }         // CM, length = 9

        public string channel { get; set; }            // O
        public string consumerData { get; set; }       // O
        public string customerLabel { get; set; }      // O, length = 25
        public string loyaltyNumber { get; set; }      // O, length = 25
        public string mobileNumber { get; set; }       // O, length = 25
        public string purpose { get; set; }            // O, length = 25
        public string referenceLabel { get; set; }     // O, length = 25
        public string storeLabel { get; set; }         // O, length = 25
        public string taxCode { get; set; }             // O
        public QrPaymentVPBankAdditionalData() { }
        public QrPaymentVPBankAdditionalData(string _billNumber, string _channel, string _consumerData, string _customerLabel, string _loyaltyNumber, string _mobileNumber, string _purpose, string _referenceLabel, string _storeLabel, string _taxCode)
        {
            this.billNumber = _billNumber;
            this.channel = _channel;
            this.consumerData = _consumerData;
            this.customerLabel = _customerLabel;
            this.loyaltyNumber = _loyaltyNumber;
            this.mobileNumber = _mobileNumber;
            this.purpose = _purpose;
            this.referenceLabel = _referenceLabel;
            this.storeLabel = _storeLabel;
            this.taxCode = _taxCode;

        }
    }

    public class QrPaymentVPBankLanguageTemplate
    {
        /// <summary>
        /// VN / EN
        /// </summary>
        public string languagePreference { get; set; } // CM, length = 2

        /// <summary>
        /// Thành phố
        /// </summary>
        public string merchantCity { get; set; }       // O, length = 15

        /// <summary>
        /// Tên đơn vị chấp nhận thanh toán
        /// </summary>
        public string merchantName { get; set; }       // CM, length = 25
        public QrPaymentVPBankLanguageTemplate() { }

        public QrPaymentVPBankLanguageTemplate(string _languagePreference, string _merchantCity, string _merchantName)
        {
            this.languagePreference = _languagePreference;
            this.merchantCity = _merchantCity;
            this.merchantName = _merchantName;

        }
    }

    public class QrPaymentVPBankResultDataTDO
    {
        public int status { get; set; }
        public string message { get; set; }
        //Bang dac ta v1.7 ghi resultCode/resultMessage, vi du lai tra status/message -> nhan ca hai
        public string resultCode { get; set; }
        public string resultMessage { get; set; }
        public string qrData { get; set; }
    }

    public class QrPaymentVPBankTDO
    {
        public string dateTime { get; set; }
        public string type { get; set; }
        public string ourReference { get; set; }
        public string result { get; set; }
        public string merchantName { get; set; }
        public string mid { get; set; }
        public string tid { get; set; }
        public string amount { get; set; }
        public string billNumber { get; set; }
        public string cardholderName { get; set; }
        public string version { get; set; }
        public string paymentType { get; set; }
        public QrPaymentVPBankNotiAdditional additional { get; set; }
    }

    public class QrPaymentVPBankNotiAdditional
    {
        //DOMESTIC hoac GLOBAL
        public string acqType { get; set; }
        //50: thanh toan, 91: chuyen tien
        public string transType { get; set; }
    }

    /// <summary>
    /// Ket qua tra ve cho VPBank o api nhan ket qua thanh toan: HTTP status, body (da ma hoa neu 2xx) va chu ky x-jws-signature
    /// </summary>
    public class QrPaymentVPBankNotiHttpResultTDO
    {
        public int HttpStatus { get; set; }
        public string Body { get; set; }
        public string Signature { get; set; }
    }

    public class QrPaymentVPBankResultTDO
    {
        public string status { get; set; }
        public string message { get; set; }
        public string transactionId { get; set; }
        public QrPaymentVPBankResultTDO() { }
        public QrPaymentVPBankResultTDO(string _status, string _message, string _transactionId)
        {
            this.status = _status;
            this.message = _message;
            this.transactionId = _transactionId;
        }
    }

    public class QrPaymentVPBankCheckTransactionTDO
    {
        public string terminalId { get; set; }
        public string billNumber { get; set; }
    }

    public class QrPaymentVPBankCheckTransactionResultTDO
    {
        public string status { get; set; }
        public string message { get; set; }
        public string tid { get; set; }
        public string mid { get; set; }
        public string billNumber { get; set; }
        public string amount { get; set; }
        public string time { get; set; }
    }

    public class QrPaymentVPBankUpdateTransactionTDO
    {
        public string type { get; set; }
        public string tid { get; set; }
        public string billNumber { get; set; }
        public string action { get; set; }
    }

    public class QrPaymentVPBankUpdateTransactionResultTDO
    {
        public int status { get; set; }
        public string message { get; set; }
        public string timestamp { get; set; }
        public string errorCode { get; set; }
        public string errorMessage { get; set; }
        public string path { get; set; }
    }

    public class PVComBankLoginRequestTDO
    {
        public string client_id { get; set; }
        public string client_secret { get; set; }
    }

    public class PVComBankLoginResponseTDO
    {
        public string token { get; set; }
        public string token_exp { get; set; }
        public string type { get; set; }
        public string client_id { get; set; }
    }

    public class PVComBankInvoiceRequestTDO
    {
        public string amount { get; set; } // So tien
        public string currency { get; set; } // don vi tien te, mac dinh VND
        public string invoice_code { get; set; } // ma hoa don cua don vi(bao gom format) - 10 - 25
        public string description { get; set; } // noi dung thanh toan, khong duoc chua ky tu dac biet - 95
        public string payment_method { get; set; } // phuong thuc thanh toan, mac dinh la bank_transfer
        public string payment_method_type { get; set; } // Loai hinh thanh toan, mac dinh la viet_qr
        public long? invoice_expiry_seconds { get; set; } // thoi gian hieu luc cua hoa don, don vi giay, max 2,592,000s
        public PVComBankInvoiceRequestCustomerInfoTDO customer { get; set; } // thong tin khach hang
        public PVComBankInvoiceRequestMerchantInfoTDO merchant { get; set; } // thong tin dinh danh merchant
        public PVComBankInvoiceRequestTDO() { }
        public PVComBankInvoiceRequestTDO(string amount, string currency, string invoice_code, string description, string payment_method, string payment_method_type, long? invoice_expiry_seconds, PVComBankInvoiceRequestCustomerInfoTDO customer, PVComBankInvoiceRequestMerchantInfoTDO merchant)
        {
            this.amount = amount;
            this.currency = currency;
            this.invoice_code = invoice_code;
            this.description = description;
            this.payment_method = payment_method;
            this.payment_method_type = payment_method_type;
            this.invoice_expiry_seconds = invoice_expiry_seconds;
            this.customer = customer;
            this.merchant = merchant;
        }
    }

    // Thông tin khách hàng
    public class PVComBankInvoiceRequestCustomerInfoTDO
    {
        public string name { get; set; }
        public string email { get; set; }
        public PVComBankInvoiceRequestCustomerInfoTDO() { }
        public PVComBankInvoiceRequestCustomerInfoTDO(string name, string email)
        {
            this.name = name;
            this.email = email;
        }
    }

    // Thông tin định danh Merchant
    public class PVComBankInvoiceRequestMerchantInfoTDO
    {
        public string client_id { get; set; }
        public string name { get; set; }
        public string account_no { get; set; }
        public PVComBankInvoiceRequestMerchantInfoTDO() { }
        public PVComBankInvoiceRequestMerchantInfoTDO(string client_id, string name, string account_no)
        {
            this.client_id = client_id;
            this.name = name;
            this.account_no = account_no;
        }

    }

    public class PVComBankInvoiceResponseTDO
    {
        public PVComBankInvoiceInvoiceResponseTDO invoice { get; set; } // So tien
        public string statusCode { get; set; }
        public string message { get; set; }
    }

    public class PVComBankInvoiceInvoiceResponseTDO
    {
        public string invoice_code { get; set; }
        public string status { get; set; }
        public string amount { get; set; }
        public string currency { get; set; }
        public string alias { get; set; }
        public string invoice_expiry_time { get; set; }
        public string payment_method { get; set; }
        public PVComBankInvoiceInvoiceNextActionResponseTDO next_action { get; set; }

    }

    public class PVComBankInvoiceInvoiceNextActionResponseTDO
    {
        public string next_action_type { get; set; }
        public string qr_code { get; set; }
    }

    public class PVComBankUpdateRequestTDO
    {
        public string alias { get; set; } // Lấy ở response API tạo hóa đơn
        public string invoice_code { get; set; } // Mã hóa đơn của đơn vị (bao gồm format)
        public bool force_expire_now { get; set; } // True nếu hết hạn ngay lập tức
        public PVComBankUpdateMerchantInfoTDO merchant { get; set; } // thong tin dinh danh merchant
        public PVComBankUpdateRequestTDO() { }
        public PVComBankUpdateRequestTDO(string alias, string invoice_code, bool force_expire_now, PVComBankUpdateMerchantInfoTDO merchant)
        {
            this.alias = alias;
            this.merchant = merchant;
            this.invoice_code = invoice_code;
            this.force_expire_now = force_expire_now;
        }
    }

    // Thông tin định danh Merchant cho API update/cancel (endpoint yêu cầu camelCase accountNo)
    public class PVComBankUpdateMerchantInfoTDO
    {
        public string client_id { get; set; }
        public string name { get; set; }
        public string account_no { get; set; }
        public PVComBankUpdateMerchantInfoTDO() { }
        public PVComBankUpdateMerchantInfoTDO(string client_id, string name, string account_no)
        {
            this.client_id = client_id;
            this.name = name;
            this.account_no = account_no;
        }
    }

    public class PVComBankUpdateResponseTDO
    {
        public PVComBankUpdateInvoiceResponseTDO invoice { get; set; } //Thông tin hóa đơn do PVcomBank trả về
        public string statusCode { get; set; }
        public string message { get; set; }
    }

    public class PVComBankUpdateInvoiceResponseTDO
    {
        public string invoice_code { get; set; } //Mã hóa đơn của đơn vị
        public string status { get; set; } //Trạng thái hóa đơn, mặc định là PENDING
        public string alias { get; set; } //Do hệ thống PVcomBank sinh, được sử dụng trong API update

    }

    public class PVComBankCheckTransactionRequestTDO
    {
        public string account { get; set; } // Số tài khoản
        public string orderId { get; set; } // Mã hóa đơn, bao gồm format
        public string clientId { get; set; } // Client ID PVcombank cấp
        public PVComBankCheckTransactionRequestTDO() { }
        public PVComBankCheckTransactionRequestTDO(string account, string orderId, string clientId)
        {
            this.account = account;
            this.orderId = orderId;
            this.clientId = clientId;
        }
    }

    public class PVComBankCheckTransactionResponseTDO
    {
        public PVComBankTransactionResponseTDO data { get; set; } //Thông tin hóa đơn do PVcomBank trả về
        public string statusCode { get; set; }
        public string message { get; set; }
    }

    public class PVComBankTransactionResponseTDO
    {
        public string account { get; set; } //Số tài khoản của đơn vị
        public string currency { get; set; } //Đơn vị tiền tệ, mặc định là VND
        public string amount { get; set; } //Số tiền thanh toán
        public string tranDate { get; set; } //Thời gian giao dịch
        public string tranId { get; set; } //ID giao dịch (duy nhất)
        public string description { get; set; } //Mã hóa đơn (bao gồm format)
    }

    public class VietinbankCheckRequestTDO
    {
        public string requestId { get; set; }
        public string clientDt { get; set; }
        public string providerId { get; set; }
        public string merchantId { get; set; }
        public string channel { get; set; }
        public string version { get; set; }
        public string language { get; set; }
        public string clientIP { get; set; }
        public string signature { get; set; }

        public VietinbankCheckRequestDataTDO data { get; set; }
    }

    public class VietinbankCheckRequestDataTDO
    {
        public string virAcct { get; set; }
        public string tranDate { get; set; }
        public double? amount { get; set; }
        public int pageIndex { get; set; }
        public int pageSize { get; set; }
    }

    public class VietinbankCheckResponseTDO
    {
        public VietinbankCheckDataResponseTDO data { get; set; }
        public string merchantId { get; set; }
        public string signature { get; set; }
        public string requestId { get; set; }
        public string providerId { get; set; }
        public string clientIP { get; set; }
        public string channel { get; set; }
        public string language { get; set; }
        public string version { get; set; }
        public string clientDt { get; set; }

        public VietinbankCheckStatusResponseTDO status { get; set; }


    }

    public class VietinbankCheckStatusResponseTDO
    {
        public string statusCode { get; set; }
        public string statusDesc { get; set; }
    }

    public class VietinbankCheckDataResponseTDO
    {
        public VietinbankCheckDataInfoResponseTDO info { get; set; }
    }

    public class VietinbankCheckDataInfoResponseTDO
    {
        public List<VietinbankCheckTransactionDataResponseTDO> transactionData { get; set; }
    }

    public class VietinbankCheckTransactionDataResponseTDO
    {
        public string transId { get; set; }
        public string transTime { get; set; }
        public string transType { get; set; }
        public string sendBankId { get; set; }
        public string sendBranchId { get; set; }
        public string sendAcctId { get; set; }
        public string sendAcctName { get; set; }
        public string recvBankId { get; set; }
        public string recvBranchId { get; set; }
        public string recvAcctId { get; set; }
        public string recvAcctName { get; set; }
        public string recvVirtualAcctId { get; set; }
        public string recvVirtualAcctName { get; set; }
        public string billId { get; set; }
        public string amount { get; set; }
        public string bankTransId { get; set; }
        public string remark { get; set; }
        public string currencyCode { get; set; }
    }

    public class DLTWLoginResponseTDO
    {
        public string accessToken { get; set; }
        public string encryptedAccessToken { get; set; }
        public long expireInSeconds { get; set; }
        public bool shouldResetPassword { get; set; }
        public long userId { get; set; }
        public bool requiresTwoFactorVerification { get; set; }
        public string refreshToken { get; set; }
        public long refreshTokenExpireInSeconds { get; set; }
    }

    public class DLTWCreateQRPaymentRequestTDO
    {
        public long orderId { get; set; } //Mã đơn hàng (int64)
        public int orderType { get; set; } //Loại đơn hàng
        public int paymentGateway { get; set; } //Cổng thanh toán
        public long? idBankAccount { get; set; } // ID tài khoản ngân hàng nhận (Tùy chọn)  
        public decimal amount { get; set; } //Số tiền cần thanh toán (int32)  
        public string orderInfo { get; set; } //Thông tin mô tả (Max: 256 ký tự)    
        public string ipAddress { get; set; } //IP thiết bị tạo giao dịch (Max: 64\)  
        public string returnUrl { get; set; } //URL redirect sau khi thanh toán xong (Max: 2048\)
        public string locale { get; set; } //Ngôn ngữ (Max: 10\)  
        public string cashierRoomCode { get; set; } //Mã phòng tạo yc
        public bool genQRCode { get; set; } //True: Yêu cầu sinh mã QR  
    }

    public class DLTWBaseResponseTDO {
        public string targetUrl { get; set; }
        public bool success { get; set; }
        public string error { get; set; }
        public bool unAuthorizedRequest { get; set; }
        public bool __abp { get; set; }
    }

    public class DLTWCreateQRPaymentResponseTDO : DLTWBaseResponseTDO
    {
        public DLTWCreateQRPaymentDataResponseTDO result { get; set; } 
        
    }

    public class DLTWCreateQRPaymentDataResponseTDO
    {
        public long id { get; set; }
        public string paymentUrl { get; set; }
        public string tmnCode { get; set; }
        public bool isSandbox { get; set; }
        public string paymentPayload { get; set; }
        public DateTime? expirationDate { get; set; } // Tự động nhận dạng chuỗi ISO-8601 từ JSON
        public string message { get; set; }
    }

    public class QrPaymentDLTWRequestTDO
    {
        public long orderId { get; set; }
        public int status { get; set; }
        public decimal amount { get; set; }
        public DateTime? collectionTime { get; set; } // Tự động nhận dạng chuỗi ISO-8601 từ JSON
    }

    public class QrPaymentDLTWResponseTDO
    {
        public string message { get; set; }
        public string paymentStatus { get; set; }//Mã lỗi
    }

    public class QrPaymentDLTWCheckStatusResponseTDO : DLTWBaseResponseTDO
    {
        public QrPaymentDLTWCheckStatusDataResponseTDO result { get; set; }
    }

    public class QrPaymentDLTWCheckStatusDataResponseTDO
    {
        public int status { get; set; }
        public string statusName { get; set; }//Mã lỗi
    }

    public class DLTWGetTransReqSttResponseTDO
    {
        public string OrderId { get; set; }
        public string OrderSTT { get; set; }//1- Yeu cau; 2: Hoan thanh; 3: That bai va ket thuc; 4: Huy
        public string PatientCode { get; set; }//Ma bn
        public string PatientName { get; set; }// Ten bn
        public string TreatmentCode { get; set; }//Ma ho so
        //public DLTWGetTransReqSttResponseTDO(string OrderId, string OrderSTT, string PatientCode, string PatientName, string TreatmentCode) 
        //{
        //    this.OrderId = OrderId;
        //    this.OrderSTT = OrderSTT;
        //    this.PatientCode = PatientCode;
        //    this.PatientName = PatientName;
        //    this.TreatmentCode = TreatmentCode;
        //}

    }
}


