using MOS.MANAGER.Config;
using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace MOS.MANAGER.HisTransReq.BIDV.Dpp
{
    /// <summary>
    /// Tien ich BIDV Thu ho qua tai khoan dinh danh (Outbound) - ma loi, checksum, dinh dang so tien/thoi gian.
    /// </summary>
    class BidvDppUtil
    {
        internal const string BANK_CODE = "BIDV";

        //Ma loi theo muc "Quy dinh tra lai response" cua dac ta
        internal const string Status__Success = "000";
        internal const string Status__AlreadyPaid = "001";
        internal const string Status__Expired = "002";
        internal const string Status__NotFound = "003";
        internal const string Status__InvalidChecksum = "007";
        internal const string Status__SystemError = "096";
        internal const string Status__Processing = "100";

        internal static string GetDescription(string statusCode)
        {
            switch (statusCode)
            {
                case Status__Success: return "Thành công";
                case Status__AlreadyPaid: return "Hóa đơn đã được thanh toán trước đó";
                case Status__Expired: return "Hóa đơn hết hạn thanh toán";
                case Status__NotFound: return "Không tìm thấy thông tin khách hàng";
                case Status__InvalidChecksum: return "Sai chữ ký/Sai checksum";
                case Status__Processing: return "Giao dịch đang chờ xử lý";
                default: return "Lỗi hệ thống nhà cung cấp dịch vụ (gạch nợ không thành công)";
            }
        }

        /// <summary>
        /// checksum = HmacSHA256(amount|coreRefNo|paymentIdentifier) theo secret-key.
        /// Dac ta khong ghi ro ma hoa dau ra nen chap nhan ca hex (khong phan biet hoa thuong) va base64.
        /// </summary>
        internal static bool VerifyChecksum(string amount, string coreRefNo, string paymentIdentifier, string checksum)
        {
            string secretKey = BidvDppCFG.SECRET_KEY;
            if (String.IsNullOrEmpty(secretKey) || String.IsNullOrWhiteSpace(checksum))
            {
                return false;
            }
            string data = String.Join("|", amount, coreRefNo, paymentIdentifier);
            byte[] hash;
            using (HMACSHA256 hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secretKey)))
            {
                hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
            }
            string input = checksum.Trim();
            string hex = BitConverter.ToString(hash).Replace("-", "");
            string base64 = Convert.ToBase64String(hash);
            return FixedTimeEquals(hex, input.ToUpperInvariant()) || FixedTimeEquals(base64, input);
        }

        /// <summary>So sanh khong lo thoi gian theo vi tri ky tu sai.</summary>
        internal static bool FixedTimeEquals(string a, string b)
        {
            if (a == null || b == null) return false;
            byte[] x = Encoding.UTF8.GetBytes(a);
            byte[] y = Encoding.UTF8.GetBytes(b);
            int diff = x.Length ^ y.Length;
            for (int i = 0; i < x.Length && i < y.Length; i++)
            {
                diff |= x[i] ^ y[i];
            }
            return diff == 0;
        }

        /// <summary>So tien VND dang chuoi so nguyen (bo phan thap phan .00)</summary>
        internal static string FormatAmount(decimal amount)
        {
            return Math.Round(amount, 0, MidpointRounding.AwayFromZero).ToString("0", CultureInfo.InvariantCulture);
        }

        internal static bool TryParseAmount(string amount, out decimal value)
        {
            return decimal.TryParse(amount, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        /// <summary>Thoi gian dang so HIS (yyyyMMddHHmmss) -> yyyy-MM-dd'T'HH:mm:ss</summary>
        internal static string FormatExpiredAt(long? timeNumber)
        {
            if (!timeNumber.HasValue || timeNumber.Value <= 0) return null;
            DateTime? dt = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(timeNumber.Value);
            return dt.HasValue ? dt.Value.ToString("yyyy-MM-dd'T'HH:mm:ss", CultureInfo.InvariantCulture) : null;
        }

        /// <summary>
        /// Thoi gian giao dich ngan hang luu vao HIS_TRANSACTION.BANK_TRANSACTION_TIME (dang so yyyyMMddHHmmss):
        /// lay tu header x-dpp-request-time cua BIDV, khong doc duoc thi lay gio may chu.
        /// </summary>
        internal static string ToBankTransactionTime(string requestTime)
        {
            DateTimeOffset dto;
            DateTime time = !String.IsNullOrWhiteSpace(requestTime) && DateTimeOffset.TryParse(requestTime, CultureInfo.InvariantCulture, DateTimeStyles.None, out dto)
                ? dto.LocalDateTime
                : DateTime.Now;
            return time.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
        }
    }
}
