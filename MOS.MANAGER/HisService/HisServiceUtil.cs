using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisService
{
    class HisServiceUtil
    {
        private const string PREFIX__SERVICE_CODE = "DV";
        private const string FORMAT_BASE = "00000";
        private static string SQL = "SELECT NVL(MAX(TO_NUMBER(SUBSTR(SERVICE_CODE,3,length(SERVICE_CODE)-2))), 0) FROM HIS_SERVICE WHERE SERVICE_CODE like 'DV%' and REGEXP_LIKE(SUBSTR(SERVICE_CODE,3,length(SERVICE_CODE)-2), '^[[:digit:]]+$')";

        /// <summary>
        /// TK-609: keep BED_AMOUNT_GROUP only for bed services with a value in 1..3, otherwise null.
        /// </summary>
        internal static void NormalizeBedAmountGroup(HIS_SERVICE data)
        {
            if (data == null)
            {
                return;
            }
            if (data.SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__G
                || !data.BED_AMOUNT_GROUP.HasValue
                || data.BED_AMOUNT_GROUP.Value < HisSereServCFG.BED_AMOUNT_GROUP__MIN
                || data.BED_AMOUNT_GROUP.Value > HisSereServCFG.BED_AMOUNT_GROUP__MAX)
            {
                data.BED_AMOUNT_GROUP = null;
            }
        }

        internal static bool GenerateServiceCode(HIS_SERVICE data)
        {
            if (data != null && String.IsNullOrWhiteSpace(data.SERVICE_CODE))
            {
                if (HisServiceCodeCFG.SERVICE_CODE_OPTION == 1)
                {
                    return GenerateServiceCodeByName(data);
                }
                else
                {
                    int max = DAOWorker.SqlDAO.GetSqlSingle<int>(SQL);
                    max++;
                    if (max.ToString().Length >= FORMAT_BASE.Length)
                    {
                        data.SERVICE_CODE = String.Format("{0}{1}", PREFIX__SERVICE_CODE, max);
                    }
                    else
                    {
                        data.SERVICE_CODE = String.Format("{0}{1}", PREFIX__SERVICE_CODE, max.ToString(FORMAT_BASE));
                    }
                }
            }
            return true;
        }

        internal static bool GenerateServiceCodeByName(HIS_SERVICE data)
        {
            if (data == null || string.IsNullOrWhiteSpace(data.SERVICE_NAME))
            {
                return false;
            }
            string text = data.SERVICE_NAME.Trim();
            string first3LettersPrefix = GetFirst3LettersPrefix(text);
            Dictionary<string, object> dictionary = new Dictionary<string, object>();
            string sql = "SELECT NVL(MAX(TO_NUMBER(SUBSTR(SERVICE_CODE,:" + SqlBind.AddP(dictionary, first3LettersPrefix.Length + 1) + ",length(SERVICE_CODE)-:" + SqlBind.AddP(dictionary, first3LettersPrefix.Length) + "))), 0) FROM HIS_SERVICE WHERE SERVICE_CODE like :" + SqlBind.AddP(dictionary, first3LettersPrefix + "%") + " and REGEXP_LIKE(SUBSTR(SERVICE_CODE,:" + SqlBind.AddP(dictionary, first3LettersPrefix.Length + 1) + ",length(SERVICE_CODE)-:" + SqlBind.AddP(dictionary, first3LettersPrefix.Length) + "), '^[[:digit:]]+$')";
            int sqlSingle = DAOWorker.SqlDAO.GetSqlSingle<int>(sql, dictionary);
            string arg = (sqlSingle + 1).ToString("0000");
            data.SERVICE_CODE = $"{first3LettersPrefix}{arg}";
            return true;
        }

        private static string GetFirst3LettersPrefix(string text)
        {
            if (String.IsNullOrWhiteSpace(text))
            {
                return "XXX";
            }

            string normalized = RemoveVietnameseTone(text.ToUpper().Trim());

            normalized = Regex.Replace(normalized, @"[^A-Z]", "");

            if (normalized.Length == 0)
            {
                return "XXX";
            }

            if (normalized.Length >= 3)
            {
                return normalized.Substring(0, 3);
            }
            else
            {
                return normalized.PadRight(3, 'X');
            }
        }

        private static string RemoveVietnameseTone(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            string[] vietnameseSigns = new string[]
            {
                "aAeEoOuUiIdDyY",

                "áàảãạâấầẩẫậăắằẳẵặ",
                "ÁÀẢÃẠÂẤẦẨẪẬĂẮẰẲẴẶ",

                "éèẻẽẹêếềểễệ",
                "ÉÈẺẼẸÊẾỀỂỄỆ",

                "óòỏõọôốồổỗộơớờởỡợ",
                "ÓÒỎÕỌÔỐỒỔỖỘƠỚỜỞỠỢ",

                "úùủũụưứừửữự",
                "ÚÙỦŨỤƯỨỪỬỮỰ",

                "íìỉĩị",
                "ÍÌỈĨỊ",

                "đ",
                "Đ",

                "ýỳỷỹỵ",
                "ÝỲỶỸỴ"
            };

            for (int i = 1; i < vietnameseSigns.Length; i++)
            {
                for (int j = 0; j < vietnameseSigns[i].Length; j++)
                {
                    text = text.Replace(vietnameseSigns[i][j], vietnameseSigns[0][i - 1]);
                }
            }

            return text;
        }            
    }
}
