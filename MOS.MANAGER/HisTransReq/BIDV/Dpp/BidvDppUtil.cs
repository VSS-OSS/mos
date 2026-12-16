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

        //Tai khoan dinh danh (VA) = DppPrefix + TRANS_REQ_CODE, tong do dai toi da 19 ky tu (theo BIDV)
        internal const int VA_MAX_LENGTH = 19;
        //BIN BIDV tren he thong NAPAS (tag 38.01.00 VietQR)
        internal const string BIDV_BIN = "970418";
        private const int VIETQR_PURPOSE_MAX_LENGTH = 25;

        /// <summary>So tai khoan dinh danh = ma dau BIDV cap (VD V4DKNA) + ma yeu cau thanh toan</summary>
        internal static string BuildVirtualAccount(string prefix, string transReqCode)
        {
            return (prefix ?? "").Trim() + (transReqCode ?? "").Trim();
        }

        /// <summary>
        /// BIDV co the gui paymentCode la phan sau ma dau hoac ca so TK dinh danh (ma dau + paymentCode):
        /// bo ma dau (cau hinh BIDVInfo.DppPrefix) neu co de lay TRANS_REQ_CODE.
        /// </summary>
        internal static string StripPrefix(string code)
        {
            if (code == null) return null;
            code = code.Trim();
            string prefix = BidvDppCFG.PREFIX;
            if (!String.IsNullOrWhiteSpace(prefix))
            {
                prefix = prefix.Trim();
                if (code.Length > prefix.Length && code.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    code = code.Substring(prefix.Length);
                }
            }
            return code;
        }

        /// <summary>
        /// Chuoi VietQR (chuan NAPAS, tag 38) chuyen khoan vao tai khoan dinh danh tai BIDV:
        /// 38.00 = A000000727, 38.01.00 = BIN BIDV, 38.01.01 = so TK dinh danh, 38.02 = QRIBFTTA;
        /// 54 = so tien (so nguyen), 62.08 = noi dung chuyen khoan (khong dau, toi da 25 ky tu), 63 = CRC16-CCITT.
        /// </summary>
        internal static string BuildVietQrText(string virtualAccount, decimal amount, string purpose)
        {
            string beneficiary = Tlv("00", BIDV_BIN) + Tlv("01", virtualAccount);
            string merchantInfo = Tlv("00", "A000000727") + Tlv("01", beneficiary) + Tlv("02", "QRIBFTTA");
            StringBuilder sb = new StringBuilder();
            sb.Append(Tlv("00", "01"));
            sb.Append(Tlv("01", "12"));
            sb.Append(Tlv("38", merchantInfo));
            sb.Append(Tlv("53", "704"));
            if (amount > 0)
            {
                sb.Append(Tlv("54", FormatAmount(amount)));
            }
            sb.Append(Tlv("58", "VN"));
            string content = NormalizePurpose(purpose);
            if (!String.IsNullOrEmpty(content))
            {
                sb.Append(Tlv("62", Tlv("08", content)));
            }
            sb.Append("6304");
            sb.Append(Crc16Ccitt(sb.ToString()));
            return sb.ToString();
        }

        private static string Tlv(string tag, string value)
        {
            return tag + value.Length.ToString("00", CultureInfo.InvariantCulture) + value;
        }

        /// <summary>Bo dau tieng Viet, chi giu chu, so, dau cach, dau cham, gach ngang; toi da 25 ky tu</summary>
        private static string NormalizePurpose(string purpose)
        {
            if (String.IsNullOrWhiteSpace(purpose)) return null;
            string s = purpose.Replace('đ', 'd').Replace('Đ', 'D').Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in s)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == ' ' || c == '.' || c == '-')
                {
                    sb.Append(c);
                }
            }
            string result = sb.ToString().Trim();
            if (result.Length > VIETQR_PURPOSE_MAX_LENGTH) result = result.Substring(0, VIETQR_PURPOSE_MAX_LENGTH).Trim();
            return result;
        }

        private static string Crc16Ccitt(string data)
        {
            int crc = 0xFFFF;
            foreach (byte b in Encoding.ASCII.GetBytes(data))
            {
                crc ^= b << 8;
                for (int i = 0; i < 8; i++)
                {
                    crc = (crc & 0x8000) != 0 ? ((crc << 1) ^ 0x1021) & 0xFFFF : (crc << 1) & 0xFFFF;
                }
            }
            return crc.ToString("X4", CultureInfo.InvariantCulture);
        }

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
