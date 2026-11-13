using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.EmrToolkit
{
    /// <summary>
    /// Ghi nhat ky du lieu day len cong EMRToolkit.
    ///
    /// Muc dich: doi soat khi cong bao sai du lieu — nhin lai duoc dung ban tin da gui
    /// cua tung phieu, tung dich vu ky thuat ma khong phai bat lai tien trinh.
    ///
    /// Cac truong dinh danh (so CCCD, so dinh danh benh nhan) duoc CHE bot truoc khi ghi.
    /// Ban ma (DuLieu), khoa giai ma (KeyGiaiMa), token va mat khau KHONG BAO GIO duoc ghi —
    /// chi ghi do dai de biet cong da tra ve hay chua.
    /// </summary>
    internal class EmrToolkitLogUtil
    {
        /// <summary>Cac truong bi che bot khi ghi nhat ky — giu dau/cuoi de van doi soat duoc</summary>
        private static readonly HashSet<string> MASK_FIELDS = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "SoCCCD",
            "SoCMND",
            "SoDinhDanhBenhNhan",
            "SoDienThoai",
            "SoTheBHYT",
            "MaSoBHXH"
        };

        /// <summary>Cac truong chi ghi do dai, tuyet doi khong ghi noi dung</summary>
        private static readonly HashSet<string> HIDE_FIELDS = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "DuLieu",
            "KeyGiaiMa",
            "Token",
            "TokenCode",
            "MatKhau",
            "Password"
        };

        /// <summary>Gioi han do dai mot dong nhat ky — mot phieu nhieu chi so van du doc, khong lam phinh file log</summary>
        private const int MAX_LENGTH = 8000;

        /// <summary>
        /// Mo ta du lieu gui len cong duoi dang JSON mot dong, da che truong dinh danh.
        /// Tra ve chuoi rong khi khong mo ta duoc — KHONG nem exception ra luong day.
        /// </summary>
        internal static string Describe(object data)
        {
            try
            {
                if (data == null) return "null";

                JToken token = JToken.FromObject(data);
                Sanitize(token);

                string result = token.ToString(Formatting.None);
                if (result.Length > MAX_LENGTH)
                {
                    result = result.Substring(0, MAX_LENGTH) + "...<cat bot, tong do dai " + result.Length + ">";
                }
                return result;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return "";
            }
        }

        /// <summary>
        /// Mo ta phan hoi tho cua cong: van la JSON thi che truong nhay cam nhu Describe,
        /// khong phai JSON (trang loi HTML cua IIS chang han) thi chi cat bot cho vua mot dong log.
        /// </summary>
        internal static string DescribeRaw(string raw)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(raw)) return "";

                string trimmed = raw.Trim();
                if (trimmed.StartsWith("{") || trimmed.StartsWith("["))
                {
                    try
                    {
                        JToken token = JToken.Parse(trimmed);
                        Sanitize(token);
                        trimmed = token.ToString(Formatting.None);
                    }
                    catch (JsonReaderException)
                    {
                        //Cong tra ve chuoi gan giong JSON nhung hong -> giu nguyen de con doi soat
                    }
                }

                if (trimmed.Length > MAX_LENGTH)
                {
                    trimmed = trimmed.Substring(0, MAX_LENGTH) + "...<cat bot, tong do dai " + trimmed.Length + ">";
                }
                return trimmed;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return "";
            }
        }

        /// <summary>Che bot mot chuoi dinh danh: giu 3 ky tu dau va 2 ky tu cuoi</summary>
        internal static string Mask(string value)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value)) return value;
                if (value.Length <= 5) return new string('*', value.Length);

                return value.Substring(0, 3)
                    + new string('*', value.Length - 5)
                    + value.Substring(value.Length - 2);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return "";
            }
        }

        /// <summary>Duyet cay JSON, che hoac an cac truong nhay cam</summary>
        private static void Sanitize(JToken token)
        {
            try
            {
                if (token == null) return;

                JObject obj = token as JObject;
                if (obj != null)
                {
                    //ToList: doi gia tri property trong khi duyet nen phai tach khoi ban goc
                    foreach (JProperty property in obj.Properties().ToList())
                    {
                        if (HIDE_FIELDS.Contains(property.Name))
                        {
                            string raw = property.Value != null ? property.Value.ToString() : "";
                            property.Value = new JValue("<da an, do dai " + raw.Length + ">");
                            continue;
                        }

                        if (MASK_FIELDS.Contains(property.Name) && property.Value != null
                            && property.Value.Type == JTokenType.String)
                        {
                            property.Value = new JValue(Mask(property.Value.ToString()));
                            continue;
                        }

                        Sanitize(property.Value);
                    }
                    return;
                }

                JArray array = token as JArray;
                if (array != null)
                {
                    foreach (JToken item in array)
                    {
                        Sanitize(item);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Warn(ex);
            }
        }
    }
}
