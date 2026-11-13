using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.TDO
{
    public class MBBCreateOrderTDO
    {
        public string amount { get; set; }
        public string currency { get; set; }
        public string access_code { get; set; }
        public string merchant_id { get; set; }
        public string order_info { get; set; }
        public string order_reference { get; set; }
        public string device { get; set; }
        public string return_url { get; set; }
        public string cancel_url { get; set; }
        public string ipn_url { get; set; }
        public string pay_type { get; set; }
        public string merchant_user_reference { get; set; }
        public string token_issuer_code { get; set; }
        public string token { get; set; }
        public string ip_address { get; set; }
        public string payment_method { get; set; }
        public string mac_type { get; set; }
        public string mac { get; set; }
    }

    public class MBBCreateOrderResultTDO
    {
        public string session_id { get; set; }
        public string payment_url { get; set; }
        public string qr_url { get; set; }
        public string qr_info { get; set; }
        public string expire_time { get; set; }
        public string order_reference { get; set; }
        public string error_code { get; set; }
        public string message { get; set; }
        public string merchant_id { get; set; }
        public string amount { get; set; }
        public string currency { get; set; }
        public string mac_type { get; set; }
        public string mac { get; set; }
    }

    public class MBBQueryOrderTDO
    {
        public string merchant_id { get; set; }
        public string order_reference { get; set; }
        public string pg_transaction_reference { get; set; }
        public string pay_date { get; set; }
        public string mac_type { get; set; }
        public string mac { get; set; }
    }

    public class MBBQueryOrderResultTDO
    {
        public string error_code { get; set; }
        public string message { get; set; }
        public string amount { get; set; }
        public string currency { get; set; }
        public string merchant_id { get; set; }
        public string order_info { get; set; }
        public string order_reference { get; set; }
        public string transaction_number { get; set; }
        public string issuer { get; set; }
        public string resp_code { get; set; }
        public string pg_payment_method { get; set; }
        public string trans_time { get; set; }
        public string mac_type { get; set; }
        public string mac { get; set; }
    }

    /// <summary>
    /// MB VietQR (MMS) - ket qua API lay token (dac ta muc 1.3)
    /// </summary>
    public class MBBVietQrTokenResultTDO
    {
        public string access_token { get; set; }
        public string token_type { get; set; }
        public string expires_in { get; set; }
        public string scope { get; set; }
        public string issued_at { get; set; }
    }

    /// <summary>
    /// MB VietQR (MMS) - input API huy ma QR DeleteQR (dac ta muc 1.16.1).
    /// Bat buoc 1 trong 3 truong. Khi serialize phai bo qua truong null.
    /// </summary>
    public class MBBDeleteQrRequestTDO
    {
        public string qrCode { get; set; }
        public string accountQR { get; set; }
        public string referenceLabelCode { get; set; }
    }

    /// <summary>
    /// MB VietQR (MMS) - output API huy ma QR DeleteQR (dac ta muc 1.16.2)
    /// </summary>
    public class MBBDeleteQrResultTDO
    {
        public string clientMessageId { get; set; }
        public string errorCode { get; set; }
        //Dac ta ghi String nhung vi du thuc te tra ve mang [] nen de object
        public object errorDesc { get; set; }
        public MBBDeleteQrDataTDO data { get; set; }
    }

    public class MBBDeleteQrDataTDO
    {
        //Dac ta ghi String "True" nhung vi du thuc te tra ve bool true nen de object
        public object isSuccess { get; set; }
    }

}
