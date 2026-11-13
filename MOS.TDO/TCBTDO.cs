using System;
using System.Collections.Generic;

namespace MOS.TDO
{
    #region Envelope chung

    /// <summary>
    /// Body request gui sang TCB. Luon chi co dung 1 truong data (da ma hoa RSA_AES256).
    /// </summary>
    public class TCBEnvelopeRequestTDO
    {
        public string data { get; set; }
    }

    public class TCBErrorTDO
    {
        public string field { get; set; }
        public string code { get; set; }
        public string description { get; set; }
    }

    public class TCBMetaTDO
    {
        public string request_id { get; set; }
        public int code { get; set; }
        public string message { get; set; }
        public List<TCBErrorTDO> errors { get; set; }
    }

    /// <summary>
    /// Body response tu TCB. data da ma hoa, signature la chu ky cua OM tren truong data.
    /// </summary>
    public class TCBEnvelopeResponseTDO
    {
        public TCBMetaTDO meta { get; set; }
        public string signature { get; set; }
        public string data { get; set; }
    }

    #endregion

    #region Get access token

    public class TCBTokenRequestTDO
    {
        public string client_id { get; set; }
        public string client_secret { get; set; }
        public string grant_type { get; set; }
        public string audience { get; set; }
    }

    public class TCBTokenDataTDO
    {
        public string request_id { get; set; }
        public string access_token { get; set; }
        public string scope { get; set; }
        public long expires_in { get; set; }
        public string token_type { get; set; }

        /// <summary>
        /// HIS tu tinh (DateTime.Now + expires_in). Khong co trong response cua TCB.
        /// </summary>
        public DateTime? expires_at { get; set; }
    }

    #endregion

    #region Init transaction

    public class TCBMerchantInfoTDO
    {
        public string merchant_code { get; set; }
        public string merchant_id { get; set; }
        public string terminal_id { get; set; }
    }

    public class TCBInitOrderInfoTDO
    {
        public string order_id { get; set; }

        /// <summary>
        /// So tien don hang. De kieu long chu KHONG phai decimal:
        /// decimal doc tu Oracle giu nguyen scale (vi du 150000.00) nen Newtonsoft serialize ra
        /// "150000.00", bi TCB tu choi voi ma 4000021 "Amount is invalid".
        /// VND khong co don vi le nen so nguyen la dung.
        /// </summary>
        public long amount { get; set; }
        public string order_description { get; set; }
        public string service_code { get; set; }
        public string order_duration { get; set; }
        public string order_narrative { get; set; }
    }

    public class TCBInitRequestTDO
    {
        public TCBMerchantInfoTDO merchant_information { get; set; }
        public TCBInitOrderInfoTDO order_information { get; set; }
        public string cqr_code { get; set; }
        public string user_id { get; set; }
        public string source { get; set; }
        public string callback_url { get; set; }
    }

    public class TCBInitResultOrderInfoTDO
    {
        public decimal amount { get; set; }
        public string order_description { get; set; }
        public string order_id { get; set; }
        public string merchant_name { get; set; }
        public string tqr_code { get; set; }
        public string tqr_code_base64 { get; set; }
        public string order_duration { get; set; }
        public string order_narrative { get; set; }
    }

    public class TCBBankInfoTDO
    {
        public string code { get; set; }
        public string account_number { get; set; }
        public string account_name { get; set; }
        public string name { get; set; }
    }

    public class TCBReceiverInfoTDO
    {
        public TCBBankInfoTDO bank { get; set; }
    }

    public class TCBInitResultTDO
    {
        public TCBInitResultOrderInfoTDO order_information { get; set; }
        public TCBReceiverInfoTDO receiver_information { get; set; }
        public string transaction_log_id { get; set; }
    }

    #endregion

    #region Callback ket qua thanh toan

    // LUU Y: cac lop duoi day duoc dung theo PAYLOAD THUC TE ma OneMount gui sang,
    // khong phai theo tai lieu QR247 v2.1 (tai lieu thieu/khac ten mot so truong).
    // Khac biet da xac nhan bang du lieu that:
    //   - Body la JSON THUONG, khong boc trong {"data": "<base64>"} va khong ma hoa.
    //   - Co them request_id ngay trong body (header x-request-id khong bat buoc).
    //   - receiver_information.bank: tai lieu ghi "id"/"account_name", thuc te la "code"/"master_account_name".
    //   - payment_information.transaction_amount / accumulative_amount la SO, tai lieu ghi string.

    public class TCBCallbackOrderInfoTDO
    {
        public decimal amount { get; set; }
        public string order_id { get; set; }
        public string merchant_code { get; set; }
    }

    public class TCBCallbackPaymentInfoTDO
    {
        public string fund_transfer_transaction_id { get; set; }

        /// <summary>So tien cua LAN chuyen nay. Kieu decimal vi thuc te TCB gui so, khong phai chuoi.</summary>
        public decimal transaction_amount { get; set; }

        /// <summary>Tong tien cong don da nhan cho don hang. Day la can cu quyet dinh ghi nhan (BR-05).</summary>
        public decimal accumulative_amount { get; set; }

        public string sender_account_number { get; set; }
        public string sender_bank_name { get; set; }
        public string sender_bank_code { get; set; }

        /// <summary>Noi dung chuyen khoan thuc te cua nguoi tra.</summary>
        public string fund_transfer_description { get; set; }
    }

    public class TCBCallbackBankTDO
    {
        /// <summary>Ma dinh danh ngan hang, vi du VTCBVNVX. Tai lieu v2.1 ghi la "id".</summary>
        public string code { get; set; }

        /// <summary>Giu lai de tuong thich neu moi truong nao do van gui theo tai lieu cu.</summary>
        public string id { get; set; }

        public string name { get; set; }
        public string virtual_account_number { get; set; }
        public string master_account_number { get; set; }

        /// <summary>Tai lieu v2.1 ghi la "account_name".</summary>
        public string master_account_name { get; set; }

        public string account_name { get; set; }
    }

    public class TCBCallbackReceiverInfoTDO
    {
        public TCBCallbackBankTDO bank { get; set; }
    }

    public class TCBCallbackTDO
    {
        /// <summary>
        /// Dinh danh request cua OneMount, nam NGAY TRONG BODY.
        /// Dung de chong trung khi header x-request-id khong duoc gui.
        /// </summary>
        public string request_id { get; set; }

        /// <summary>SUCCESS | PARTIAL PAID</summary>
        public string transaction_status { get; set; }

        public TCBCallbackOrderInfoTDO order_information { get; set; }
        public TCBCallbackPaymentInfoTDO payment_information { get; set; }
        public TCBCallbackReceiverInfoTDO receiver_information { get; set; }
        public string transaction_log_id { get; set; }

        /// <summary>URL callback ma OneMount da dung. Huu ich khi do soat cau hinh.</summary>
        public string url_callback_merchant { get; set; }

        public string payment_channel { get; set; }
    }

    public class TCBCallbackResponseTDO
    {
        public TCBMetaTDO meta { get; set; }
    }

    #endregion

    #region Cancel / Inquiry

    public class TCBCancelRequestTDO
    {
        public string transaction_log_id { get; set; }
        public string cancel_reason { get; set; }
    }

    public class TCBCancelResultTDO
    {
        public string id { get; set; }
        public string order_id { get; set; }
        public string merchant_code { get; set; }
        public string transaction_status { get; set; }
        public string display_transaction_id { get; set; }
        public decimal transaction_amount { get; set; }
    }

    public class TCBInquiryRequestTDO
    {
        public string transaction_log_id { get; set; }
    }

    public class TCBInquiryResultTDO
    {
        public string id { get; set; }
        public string tqr_code { get; set; }
        public string merchant_order_id { get; set; }
        public string tcb_transaction_id { get; set; }
        public string ft_id { get; set; }
        public string transaction_status { get; set; }
        public string tcb_transaction_status { get; set; }
        public decimal transaction_amount { get; set; }
        public decimal accounted_amount { get; set; }
        public string merchant_code { get; set; }
        public string merchant_id { get; set; }
        public string terminal_id { get; set; }
        public string sender_account_number { get; set; }
        public string sender_account_name { get; set; }
        public string destination_account_number { get; set; }
        public string master_account_number { get; set; }
        public string service_name { get; set; }
        public string qr_generated_time { get; set; }
        public string processing_date { get; set; }
        public string created_date { get; set; }
        public string updated_date { get; set; }
        public string order_description { get; set; }
        public string payment_description { get; set; }
    }

    #endregion
}
