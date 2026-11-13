using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.Text;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace MOS.UTILITY
{
    public class CommonUtil
    {
        public static decimal NVL(decimal? value)
        {
            return NVL(value, 0);
        }

        public static decimal NVL(decimal? value, decimal val)
        {
            return value.HasValue ? value.Value : val;
        }

        public static string NVL(string input, string separator)
        {
            return !string.IsNullOrWhiteSpace(input) ? string.Format("{0}{1}", input, separator) : "";
        }

        public static string NVL(string input)
        {
            return !string.IsNullOrWhiteSpace(input) ? input : "";
        }

        /// <summary>
        /// Kiem tra xem 2 danh sach co khac nhau khong
        /// </summary>
        /// <param name="lst1"></param>
        /// <param name="lst2"></param>
        /// <returns></returns>
        public static bool IsDiff<T>(List<T> lst1, List<T> lst2)
        {
            if (lst1 != null && lst1.Count > 0 && (lst2 == null || lst2.Count == 0))
            {
                return true;
            }
            if (lst2 != null && lst2.Count > 0 && (lst1 == null || lst1.Count == 0))
            {
                return true;
            }
            return lst1.Exists(t => !lst2.Contains(t)) || lst2.Exists(t => !lst1.Contains(t));
        }

        /// <summary>
        /// Kiem tra xem d/s sources co chua d/s destinations hay ko
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sources"></param>
        /// <param name="destinations"></param>
        /// <returns></returns>
        public static bool Contains<T>(List<T> sources, List<T> destinations)
        {
            if (sources == null || destinations == null)
            {
                return false;
            }
            if (sources.Count < destinations.Count)
            {
                return false;
            }
            foreach(T t in destinations)
            {
                if (!sources.Contains(t))
                {
                    return false;
                }
            }
            return true;
        }

        public static string ToString(decimal number)
        {
            return number.ToString(CultureInfo.CreateSpecificCulture("en-US"));
        }

        public static string ToUpper(string input)
        {
            return input != null ? input.ToUpper() : null;
        }

        public static void AddProperty(ExpandoObject expando, string propertyName, object propertyValue)
        {
            var expandoDict = expando as IDictionary<string, object>;
            if (expandoDict.ContainsKey(propertyName))
                expandoDict[propertyName] = propertyValue;
            else
                expandoDict.Add(propertyName, propertyValue);
        }

        public static string SubString(string input, int maxLength)
        {
            string rs = input;
            if (!String.IsNullOrWhiteSpace(input) && Encoding.UTF8.GetByteCount(input) > maxLength)
            {
                for (int i = input.Length - 1; i >= 0; i--)
                {
                    if (Encoding.UTF8.GetByteCount(input.Substring(0, i + 1)) <= maxLength)
                    {
                        rs = String.Format("{0}", input.Substring(0, i + 1));
                        break;
                    }
                }
            }
            return rs;
        }

        public static void AddParamInfo(CommonParam source, CommonParam dest)
        {
            if (source != null && dest != null)
            {
                if (source.BugCodes != null && source.BugCodes.Count > 0)
                {
                    dest.BugCodes.AddRange(source.BugCodes);
                }
                if (source.Messages != null && source.Messages.Count > 0)
                {
                    dest.Messages.AddRange(source.Messages);
                }
            }
        }

        public static bool HasChar(string p)
        {
            if (!String.IsNullOrWhiteSpace(p))
            {
                p = p.Trim();
                foreach (char c in p)
                {
                    if (!char.IsNumber(c))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public static bool IsListIdsContainsId(string ids, long id)
        {
            bool valid = false;
            try
            {
                if (String.IsNullOrWhiteSpace(ids))
                {
                    valid = false;
                }
                else
                {
                    var listIds = ids.Split(',');
                    if (listIds != null && listIds.Contains(id.ToString()))
                        valid = true;
                }
            }
            catch (Exception ex)
            {
                valid = false;
            }
            return valid;
        }

        public static string CreateMD5(string input)
        {
            // Use input string to calculate MD5 hash
            using (System.Security.Cryptography.MD5 md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                StringBuilder sb = new System.Text.StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString();
            }
        }

        public static string CreateSHA256(string input)
        {
            using (System.Security.Cryptography.SHA256 sha256 = System.Security.Cryptography.SHA256.Create())
            {
                byte[] inputBytes = System.Text.Encoding.UTF8.GetBytes(input); // nên dùng UTF8 thay vì ASCII
                byte[] hashBytes = sha256.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2")); // X2 = viết hoa, x2 = viết thường
                }
                return sb.ToString();
            }
        }

        public static bool VerifySHA256(string input, string hash)
        {
            string hashOfInput = CreateSHA256(input);

            // So sánh không phân biệt hoa/thường
            return StringComparer.OrdinalIgnoreCase.Compare(hashOfInput, hash) == 0;
        }

        /// <summary>
        /// This function is used to sign string data.
        /// </summary>
        /// <param name="data">String for signing</param>
        /// <param name="privatekey">Full filename to Private key</param>
        /// <param name="passpharse">Passpharse to access private key</param>
        /// <param name="hashAlg">SHA1-SHA256-SHA512</param>
        /// <returns>String base64</returns>
        public static string Sign(string data, string privatekey, string passpharse, string hashAlg)
        {
            UTF8Encoding encoding = new UTF8Encoding();
            RSACryptoServiceProvider rsaCSP = new RSACryptoServiceProvider();
            X509Certificate2 cert = new X509Certificate2(privatekey, passpharse, X509KeyStorageFlags.Exportable | X509KeyStorageFlags.MachineKeySet | X509KeyStorageFlags.PersistKeySet);
            rsaCSP.FromXmlString(cert.PrivateKey.ToXmlString(true));

            return Convert.ToBase64String(rsaCSP.SignData(encoding.GetBytes(data), CryptoConfig.MapNameToOID(hashAlg)));
        }

        /// <summary>
        /// This function is used to verify string data.
        /// </summary>
        /// <param name="signedData">Signature value (string base64)</param>
        /// <param name="data">String for signing</param>
        /// <param name="publickey">Full filename to Public key</param>
        /// <param name="hashAlg">SHA1 or SHA256</param>
        /// <returns>true: verify successful; false: verify fail</returns>
        public static bool Verify(string signedData, string data, string publickey, string hashAlg)
        {
            UTF8Encoding encoding = new UTF8Encoding();
            RSACryptoServiceProvider rsaCSP = new RSACryptoServiceProvider();

            byte[] bufData = encoding.GetBytes(data);

            byte[] bufSigned = Convert.FromBase64String(signedData);

            X509Certificate2 cert = new X509Certificate2(publickey);
            rsaCSP = (RSACryptoServiceProvider)cert.PublicKey.Key;

            return rsaCSP.VerifyData(bufData, CryptoConfig.MapNameToOID(hashAlg), bufSigned);
        }

        public static double ParseNumericExpression(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return 0;

            // 1. Chuẩn hóa: Thay dấu phẩy thành dấu chấm, xóa khoảng trắng
            // .NET 4.5 hỗ trợ Replace và Trim rất tốt
            string sanitized = input.Replace(',', '.').Trim();

            // 2. Xử lý phân số (ví dụ: "1/2", "1/4")
            if (sanitized.Contains("/"))
            {
                string[] parts = sanitized.Split('/');
                if (parts.Length == 2)
                {
                    double numerator, denominator;
                    // Sử dụng CultureInfo.InvariantCulture để ép kiểu dấu chấm là phần thập phân
                    if (double.TryParse(parts[0], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out numerator) &&
                        double.TryParse(parts[1], System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out denominator))
                    {
                        return denominator != 0 ? numerator / denominator : 0;
                    }
                }
            }

            // 3. Xử lý số thập phân bình thường hoặc số nguyên
            double result;
            if (double.TryParse(sanitized, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out result))
            {
                return result;
            }

            return 0; // Trả về 0 nếu không thể định dạng được, tránh văng lỗi FormatException
        }
    }
}
