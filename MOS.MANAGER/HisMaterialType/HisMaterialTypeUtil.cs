using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisMaterialType
{
    class HisMaterialTypeUtil
    {
        private const string PREFIX__MATERIAL_TYPE_CODE = "VT";
        private const string FORMAT_BASE = "00000";
        private static string SQL = "SELECT NVL(MAX(TO_NUMBER(SUBSTR(MATERIAL_TYPE_CODE,3,length(MATERIAL_TYPE_CODE)-2))), 0) FROM HIS_MATERIAL_TYPE WHERE MATERIAL_TYPE_CODE like 'VT%' and REGEXP_LIKE(SUBSTR(MATERIAL_TYPE_CODE,3,length(MATERIAL_TYPE_CODE)-2), '^[[:digit:]]+$')";

        private static Object thisLock = new Object();
        private static Dictionary<string, int> CODE_COUNTERS = new Dictionary<string, int>();

        internal static bool GenerateMaterialTypeCode(HIS_MATERIAL_TYPE data)
        {
            if (data != null && String.IsNullOrWhiteSpace(data.MATERIAL_TYPE_CODE))
            {
                if (HisServiceCodeCFG.SERVICE_CODE_OPTION == 1)
                {
                    return GenerateMaterialTypeCodeByName(data);
                }
                else
                {
                    lock (thisLock)
                    {
                        int max;
                        string newCode;
                        int retryCount = 0;
                        const int maxRetries = 10;
                        
                        do
                        {
                            if (CODE_COUNTERS.ContainsKey(PREFIX__MATERIAL_TYPE_CODE))
                            {
                                max = CODE_COUNTERS[PREFIX__MATERIAL_TYPE_CODE] + 1;
                            }
                            else
                            {
                                max = DAOWorker.SqlDAO.GetSqlSingle<int>(SQL);
                                max++;
                            }
                            
                            CODE_COUNTERS[PREFIX__MATERIAL_TYPE_CODE] = max;
                            
                            if (max.ToString().Length >= FORMAT_BASE.Length)
                            {
                                newCode = String.Format("{0}{1}", PREFIX__MATERIAL_TYPE_CODE, max);
                            }
                            else
                            {
                                newCode = String.Format("{0}{1}", PREFIX__MATERIAL_TYPE_CODE, max.ToString(FORMAT_BASE));
                            }
                            
                            retryCount++;
                            
                            // Kiểm tra xem mã đã tồn tại trong DB chưa
                            if (!DAOWorker.HisMaterialTypeDAO.ExistsCode(newCode, null))
                            {
                                data.MATERIAL_TYPE_CODE = newCode;
                                break;
                            }
                            
                            // Nếu trùng, reset counter và thử lại
                            CODE_COUNTERS.Remove(PREFIX__MATERIAL_TYPE_CODE);
                            
                        } while (retryCount < maxRetries);
                        
                        if (retryCount >= maxRetries)
                        {
                            throw new Exception("Khong the sinh ma vat tu sau " + maxRetries + " lan thu");
                        }
                    }
                }
            }
            return true;
        }

        internal static bool GenerateMaterialTypeCodeByName(HIS_MATERIAL_TYPE data)
        {
            if (data == null || String.IsNullOrWhiteSpace(data.MATERIAL_TYPE_NAME))
            {
                return false;
            }

            lock (thisLock)
            {
                string materialName = data.MATERIAL_TYPE_NAME.Trim();
                string prefix = GetFirst3LettersPrefix(materialName);

                int max;
                string newCode;
                int retryCount = 0;
                const int maxRetries = 10;
                
                do
                {
                    if (CODE_COUNTERS.ContainsKey(prefix))
                    {
                        max = CODE_COUNTERS[prefix] + 1;
                    }
                    else
                    {
                        // Tìm MAX từ cả HIS_MATERIAL_TYPE và HIS_SERVICE để tránh trùng lặp
                        string sqlMaterialType = String.Format(
                            "SELECT NVL(MAX(TO_NUMBER(SUBSTR(MATERIAL_TYPE_CODE,{0},length(MATERIAL_TYPE_CODE)-{1}))), 0) FROM HIS_MATERIAL_TYPE WHERE MATERIAL_TYPE_CODE like :param1 and REGEXP_LIKE(SUBSTR(MATERIAL_TYPE_CODE,{0},length(MATERIAL_TYPE_CODE)-{1}), '^[[:digit:]]+$')",
                            prefix.Length + 1, prefix.Length);

                        string sqlService = String.Format(
                            "SELECT NVL(MAX(TO_NUMBER(SUBSTR(SERVICE_CODE,{0},length(SERVICE_CODE)-{1}))), 0) FROM HIS_SERVICE WHERE SERVICE_CODE like :param1 and REGEXP_LIKE(SUBSTR(SERVICE_CODE,{0},length(SERVICE_CODE)-{1}), '^[[:digit:]]+$')",
                            prefix.Length + 1, prefix.Length);

                        int maxMaterialType = DAOWorker.SqlDAO.GetSqlSingle<int>(sqlMaterialType, prefix + "%");
                        int maxService = DAOWorker.SqlDAO.GetSqlSingle<int>(sqlService, prefix + "%");
                        
                        max = Math.Max(maxMaterialType, maxService) + 1;
                    }
                    
                    CODE_COUNTERS[prefix] = max;

                    string numberPart = max.ToString("0000");
                    newCode = String.Format("{0}{1}", prefix, numberPart);
                    
                    retryCount++;
                    
                    // Kiểm tra xem mã đã tồn tại trong DB chưa (cả MATERIAL_TYPE và SERVICE)
                    if (!DAOWorker.HisMaterialTypeDAO.ExistsCode(newCode, null) && 
                        !DAOWorker.HisServiceDAO.ExistsCode(newCode, null))
                    {
                        data.MATERIAL_TYPE_CODE = newCode;
                        break;
                    }
                    
                    // Nếu trùng, reset counter và thử lại
                    CODE_COUNTERS.Remove(prefix);
                    
                } while (retryCount < maxRetries);
                
                if (retryCount >= maxRetries)
                {
                    throw new Exception("Khong the sinh ma vat tu sau " + maxRetries + " lan thu");
                }

                return true;
            }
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
            string[] vietnameseSigns = new string[]
            {
                "aAeEoOuUiIdDyY",
                "ásàẠảãâấầậẨẫăắằặẳẵ",
                "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
                "éèẹẻẽêếềệểễ",
                "ÉÈẸẺẼÊẾỀỆỬỄ",
                "óòọỏõôốồệổỗơớờợởỡ",
                "ÓÒỌỎÕÔỐỒỘỔỖƠỚỜỢỞỠ",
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
