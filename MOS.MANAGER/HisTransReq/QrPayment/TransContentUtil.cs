using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace MOS.MANAGER.HisTransReq.QrPayment
{
    /// <summary>
    /// Dung noi dung giao dich (noi dung chuyen khoan) gui sang ngan hang tu mau cau hinh (TransContent).
    /// Tham so co dinh, chi duoc THEM o cuoi, khong doi nghia tham so cu:
    ///  {0} TRANS_REQ_CODE        {1} TDL_PATIENT_CODE      {2} TDL_PATIENT_NAME (bo dau, viet hoa)
    ///  {3} TDL_TREATMENT_CODE    {4} AMOUNT (so nguyen)    {5} TU (tam ung) / TT (thanh toan)
    ///  {6} ngay sinh QR ddMMyyyy {7} REQUEST_LOGINNAME     {8} BRANCH_CODE   {9} HEIN_MEDI_ORG_CODE
    /// VD: "VPB {0} {1} thanh toan bv {2}"
    /// </summary>
    internal static class TransContentUtil
    {
        internal const int PARAM_COUNT = 10;

        /// <summary>
        /// Kiem tra mau hop le (index trong khoang {0}..{9}, dong mo ngoac dung).
        /// </summary>
        internal static bool IsValidTemplate(string template, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(template))
            {
                return true;
            }
            try
            {
                string.Format(CultureInfo.InvariantCulture, template, new object[PARAM_COUNT]);
                return true;
            }
            catch (FormatException)
            {
                error = string.Format("Mẫu nội dung giao dịch (TransContent) không hợp lệ: \"{0}\". Chỉ được dùng tham số {{0}} đến {{{1}}}, muốn ghi dấu ngoặc nhọn thì viết {{{{ và }}}}.", template, PARAM_COUNT - 1);
                return false;
            }
        }

        /// <summary>
        /// Thay tham so -> bo dau -> chi giu chu cai/so ASCII va khoang trang -> gop khoang trang -> cat maxLength.
        /// Mau khong hop le hoac loi thi tra ve null (ben goi tu quyet dinh gia tri thay the).
        /// </summary>
        internal static string Build(string template, HIS_TRANS_REQ transReq, HIS_BRANCH branch, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(template) || transReq == null)
            {
                return null;
            }
            try
            {
                string raw = string.Format(CultureInfo.InvariantCulture, template, BuildArgs(transReq, branch));
                string normalized = Normalize(raw);
                if (maxLength > 0 && normalized.Length > maxLength)
                {
                    string truncated = normalized.Substring(0, maxLength).Trim();
                    LogSystem.Warn(string.Format("TransContent bi cat do dai toi da {0} ky tu. HIS_TRANS_REQ.ID={1}, mau='{2}', day du='{3}', sau khi cat='{4}'",
                        maxLength, transReq.ID, template, normalized, truncated));
                    normalized = truncated;
                }
                return normalized;
            }
            catch (Exception ex)
            {
                LogSystem.Error(string.Format("Loi dung noi dung giao dich tu mau TransContent='{0}', HIS_TRANS_REQ.ID={1}", template, transReq.ID));
                LogSystem.Error(ex);
                return null;
            }
        }

        private static object[] BuildArgs(HIS_TRANS_REQ transReq, HIS_BRANCH branch)
        {
            object[] args = new object[PARAM_COUNT];
            args[0] = transReq.TRANS_REQ_CODE ?? "";
            args[1] = transReq.TDL_PATIENT_CODE ?? "";
            args[2] = (Normalize(transReq.TDL_PATIENT_NAME) ?? "").ToUpperInvariant();
            args[3] = transReq.TDL_TREATMENT_CODE ?? "";
            args[4] = decimal.Truncate(transReq.AMOUNT).ToString(CultureInfo.InvariantCulture);
            args[5] = transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT ? "TU" : "TT";
            args[6] = DateTime.Now.ToString("ddMMyyyy", CultureInfo.InvariantCulture);
            args[7] = transReq.REQUEST_LOGINNAME ?? "";
            args[8] = branch != null ? (branch.BRANCH_CODE ?? "") : "";
            args[9] = branch != null ? (branch.HEIN_MEDI_ORG_CODE ?? "") : "";
            return args;
        }

        /// <summary>
        /// Bo dau tieng Viet, chi giu chu cai/so ASCII va khoang trang, gop khoang trang.
        /// </summary>
        internal static string Normalize(string src)
        {
            if (string.IsNullOrWhiteSpace(src))
            {
                return "";
            }
            string decomposed = src.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder(decomposed.Length);
            foreach (char c in decomposed)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                if (c == 'đ') { sb.Append('d'); continue; }
                if (c == 'Đ') { sb.Append('D'); continue; }
                if (c < 128 && char.IsLetterOrDigit(c)) { sb.Append(c); continue; }
                //ky tu dac biet doi thanh khoang trang de khong dinh lien 2 tu
                sb.Append(' ');
            }
            return Regex.Replace(sb.ToString(), @"\s+", " ").Trim();
        }
    }
}
