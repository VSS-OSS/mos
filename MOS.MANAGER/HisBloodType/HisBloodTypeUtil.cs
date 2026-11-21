using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisBloodType
{
    class HisBloodTypeUtil
    {
        private const string PREFIX__BLOOD_TYPE_CODE = "MA";
        private const string FORMAT_BASE = "00000";
        private static string SQL = "SELECT NVL(MAX(TO_NUMBER(SUBSTR(BLOOD_TYPE_CODE,3,length(BLOOD_TYPE_CODE)-2))), 0) FROM HIS_BLOOD_TYPE WHERE BLOOD_TYPE_CODE like 'MA%' and REGEXP_LIKE(SUBSTR(BLOOD_TYPE_CODE,3,length(BLOOD_TYPE_CODE)-2), '^[[:digit:]]+$')";

        internal static bool GenerateBloodTypeCode(HIS_BLOOD_TYPE data)
        {
            if (data != null && String.IsNullOrWhiteSpace(data.BLOOD_TYPE_CODE))
            {
                if (HisServiceCodeCFG.SERVICE_CODE_OPTION == 1)
                {
                    return GenerateBloodTypeCodeByName(data);
                }
                else
                {
                    int max = DAOWorker.SqlDAO.GetSqlSingle<int>(SQL);
                    max++;
                    if (max.ToString().Length >= FORMAT_BASE.Length)
                    {
                        data.BLOOD_TYPE_CODE = String.Format("{0}{1}", PREFIX__BLOOD_TYPE_CODE, max);
                    }
                    else
                    {
                        data.BLOOD_TYPE_CODE = String.Format("{0}{1}", PREFIX__BLOOD_TYPE_CODE, max.ToString(FORMAT_BASE));
                    }
                }
            }
            return true;
        }

        internal static bool GenerateBloodTypeCodeByName(HIS_BLOOD_TYPE data)
        {
            if (data == null || string.IsNullOrWhiteSpace(data.BLOOD_TYPE_NAME))
            {
                return false;
            }
            string text = data.BLOOD_TYPE_NAME.Trim();
            string first3LettersPrefix = GetFirst3LettersPrefix(text);
            string sql = string.Format("SELECT NVL(MAX(TO_NUMBER(SUBSTR(BLOOD_TYPE_CODE,{0},length(BLOOD_TYPE_CODE)-{1}))), 0) FROM HIS_BLOOD_TYPE WHERE BLOOD_TYPE_CODE like :param1 and REGEXP_LIKE(SUBSTR(BLOOD_TYPE_CODE,{0},length(BLOOD_TYPE_CODE)-{1}), '^[[:digit:]]+$')", first3LettersPrefix.Length + 1, first3LettersPrefix.Length);
            string sql2 = string.Format("SELECT NVL(MAX(TO_NUMBER(SUBSTR(SERVICE_CODE,{0},length(SERVICE_CODE)-{1}))), 0) FROM HIS_SERVICE WHERE SERVICE_CODE like :param1 and REGEXP_LIKE(SUBSTR(SERVICE_CODE,{0},length(SERVICE_CODE)-{1}), '^[[:digit:]]+$')", first3LettersPrefix.Length + 1, first3LettersPrefix.Length);
            int sqlSingle = DAOWorker.SqlDAO.GetSqlSingle<int>(sql, new object[1] { first3LettersPrefix + "%" });
            int sqlSingle2 = DAOWorker.SqlDAO.GetSqlSingle<int>(sql2, new object[1] { first3LettersPrefix + "%" });
            int num = Math.Max(sqlSingle, sqlSingle2);
            string arg = (num + 1).ToString("0000");
            data.BLOOD_TYPE_CODE = $"{first3LettersPrefix}{arg}";
            return true;
        }

        // Public method để có thể gọi từ CreateList
        internal static string GetFirst3LettersPrefix(string text)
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
            string[] vietnameseSigns = new string[]
            {
                "aAeEoOuUiIdDyY",
                "áàạảãâấầậẩẫăắằặẳẵ",
                "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
                "éèẹẻẽêếềệểễ",
                "ÉÈẸẺẬÊẾỀỆỂỄ",
                "óòọỏõôốồộổỗơớờợởỡ",
                "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỸ",
                "úùụủũưứừựửữ",
                "ÚÙỤỦŨƯỨỪỰỬỮ",
                "íìịỉĩ",
                "ÍÌỊỈĨ",
                "đ",
                "Đ",
                "ýỳỵỷỹ",
                "ÝỲỴỶỸ"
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
