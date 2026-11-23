using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;

namespace MOS.MANAGER.HisTransReq.QrPayment
{
    internal static class TransContentUtil
    {
        internal const int PARAM_COUNT = 10;

        internal static bool IsValidTemplate(string template, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(template))
            {
                return true;
            }
            try
            {
                string.Format(CultureInfo.InvariantCulture, template, null, null, null, null, null, null, null, null, null, null);
                return true;
            }
            catch (FormatException)
            {
                error = $"Mẫu nội dung giao dịch (TransContent) không hợp lệ: \"{template}\". Chỉ được dùng tham số {{0}} đến {{{9}}}, muốn ghi dấu ngoặc nhọn thì viết {{{{ và }}}}.";
                return false;
            }
        }

        internal static string Build(string template, HIS_TRANS_REQ transReq, HIS_BRANCH branch, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(template) || transReq == null)
            {
                return null;
            }
            try
            {
                string src = string.Format(CultureInfo.InvariantCulture, template, BuildArgs(transReq, branch));
                string text = Normalize(src);
                if (maxLength > 0 && text.Length > maxLength)
                {
                    string text2 = text.Substring(0, maxLength).Trim();
                    LogSystem.Warn($"TransContent bi cat do dai toi da {maxLength} ky tu. HIS_TRANS_REQ.ID={transReq.ID}, mau='{template}', day du='{text}', sau khi cat='{text2}'");
                    text = text2;
                }
                return text;
            }
            catch (Exception ex)
            {
                LogSystem.Error($"Loi dung noi dung giao dich tu mau TransContent='{template}', HIS_TRANS_REQ.ID={transReq.ID}");
                LogSystem.Error(ex);
                return null;
            }
        }

        private static object[] BuildArgs(HIS_TRANS_REQ transReq, HIS_BRANCH branch)
        {
            return new object[10]
            {
                transReq.TRANS_REQ_CODE ?? "",
                transReq.TDL_PATIENT_CODE ?? "",
                (Normalize(transReq.TDL_PATIENT_NAME) ?? "").ToUpperInvariant(),
                transReq.TDL_TREATMENT_CODE ?? "",
                decimal.Truncate(transReq.AMOUNT).ToString(CultureInfo.InvariantCulture),
                (transReq.TRANS_REQ_TYPE == 4) ? "TU" : "TT",
                DateTime.Now.ToString("ddMMyyyy", CultureInfo.InvariantCulture),
                transReq.REQUEST_LOGINNAME ?? "",
                (branch != null) ? (branch.BRANCH_CODE ?? "") : "",
                (branch != null) ? (branch.HEIN_MEDI_ORG_CODE ?? "") : ""
            };
        }

        internal static string Normalize(string src)
        {
            if (string.IsNullOrWhiteSpace(src))
            {
                return "";
            }
            string text = src.Normalize(NormalizationForm.FormD);
            StringBuilder stringBuilder = new StringBuilder(text.Length);
            string text2 = text;
            foreach (char c in text2)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    if (c == 'đ')
                    {
                        stringBuilder.Append('d');
                    }
                    else if (c == 'Đ')
                    {
                        stringBuilder.Append('D');
                    }
                    else if (c < '\u0080' && char.IsLetterOrDigit(c))
                    {
                        stringBuilder.Append(c);
                    }
                    else
                    {
                        stringBuilder.Append(' ');
                    }
                }
            }
            return Regex.Replace(stringBuilder.ToString(), "\\s+", " ").Trim();
        }
    }
}
