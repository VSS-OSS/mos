using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using MOS.BankHub.Models;

namespace MOS.BankHub.Helpers
{
    /// <summary>
    /// Helper xử lý JSON sử dụng Newtonsoft.Json.
    /// Đăng ký FlexibleDataConverter toàn cục để tự động xử lý
    /// các response không nhất quán từ BankHub API (data = "", null, object...).
    /// </summary>
    internal static class JsonHelper
    {
        /// <summary>Settings dùng để Serialize request — KHÔNG có FlexibleDataConverter</summary>
        private static readonly JsonSerializerSettings _serializeSettings;

        /// <summary>Settings dùng để Deserialize response — CÓ FlexibleDataConverter</summary>
        private static readonly JsonSerializerSettings _deserializeSettings;

        static JsonHelper()
        {
            _serializeSettings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            };

            _deserializeSettings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore,
                MissingMemberHandling = MissingMemberHandling.Ignore,
                Converters = { new FlexibleDataConverter() }
            };
        }

        /// <summary>Serialize object thành JSON string (bỏ qua field null)</summary>
        public static string Serialize(object obj)
        {
            if (obj == null) return "null";
            return JsonConvert.SerializeObject(obj, _serializeSettings);
        }

        /// <summary>
        /// Deserialize JSON string thành object.
        /// Trả về default(T) nếu json rỗng.
        /// Throw BankHubException nếu JSON sai cấu trúc nghiêm trọng.
        /// </summary>
        public static T Deserialize<T>(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return default(T);

            try
            {
                return JsonConvert.DeserializeObject<T>(json, _deserializeSettings);
            }
            catch (JsonException ex)
            {
                throw new BankHubException(
                    "Không thể parse response JSON từ BankHub API. Response: " + json, ex);
            }
        }

        /// <summary>Deserialize JSON string thành Dictionary</summary>
        public static Dictionary<string, object> DeserializeToDictionary(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) return new Dictionary<string, object>();

            try
            {
                return JsonConvert.DeserializeObject<Dictionary<string, object>>(json, _deserializeSettings);
            }
            catch (JsonException ex)
            {
                throw new BankHubException(
                    "Không thể parse response JSON thành Dictionary. Response: " + json, ex);
            }
        }
    }
}
