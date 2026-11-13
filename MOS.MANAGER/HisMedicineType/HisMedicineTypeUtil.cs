using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisMedicineType
{
    class HisMedicineTypeUtil
    {
        private const string PREFIX__MEDICINE_TYPE_CODE = "TH";
        private const string FORMAT_BASE = "00000";
        private static string SQL = "SELECT NVL(MAX(TO_NUMBER(SUBSTR(MEDICINE_TYPE_CODE,3,length(MEDICINE_TYPE_CODE)-2))), 0) FROM HIS_MEDICINE_TYPE WHERE  MEDICINE_TYPE_CODE like 'TH%' and REGEXP_LIKE(SUBSTR(MEDICINE_TYPE_CODE,3,length(MEDICINE_TYPE_CODE)-2), '^[[:digit:]]+$')";

        private static Object thisLock = new Object();
        private static Dictionary<string, int> CODE_COUNTERS = new Dictionary<string, int>();

        internal static bool GenerateMedicineTypeCode(HIS_MEDICINE_TYPE data)
        {
            if (data != null && String.IsNullOrWhiteSpace(data.MEDICINE_TYPE_CODE))
            {
                if (HisServiceCodeCFG.SERVICE_CODE_OPTION == 1)
                {
                    return GenerateMedicineTypeCodeByName(data);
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
                            if (CODE_COUNTERS.ContainsKey(PREFIX__MEDICINE_TYPE_CODE))
                            {
                                max = CODE_COUNTERS[PREFIX__MEDICINE_TYPE_CODE] + 1;
                            }
                            else
                            {
                                max = DAOWorker.SqlDAO.GetSqlSingle<int>(SQL);
                                max++;
                            }
                            
                            CODE_COUNTERS[PREFIX__MEDICINE_TYPE_CODE] = max;
                            
                            if (max.ToString().Length >= FORMAT_BASE.Length)
                            {
                                newCode = String.Format("{0}{1}", PREFIX__MEDICINE_TYPE_CODE, max);
                            }
                            else
                            {
                                newCode = String.Format("{0}{1}", PREFIX__MEDICINE_TYPE_CODE, max.ToString(FORMAT_BASE));
                            }
                            
                            retryCount++;
                            
                            // Kiểm tra xem mã đã tồn tại trong DB chưa
                            if (!DAOWorker.HisMedicineTypeDAO.ExistsCode(newCode, null))
                            {
                                data.MEDICINE_TYPE_CODE = newCode;
                                break;
                            }
                            
                            // Nếu trùng, reset counter và thử lại
                            CODE_COUNTERS.Remove(PREFIX__MEDICINE_TYPE_CODE);
                            
                        } while (retryCount < maxRetries);
                        
                        if (retryCount >= maxRetries)
                        {
                            throw new Exception("Khong the sinh ma thuoc sau " + maxRetries + " lan thu");
                        }
                    }
                }
            }
            return true;
        }

        internal static bool GenerateMedicineTypeCodeByName(HIS_MEDICINE_TYPE data)
        {
            if (data == null || String.IsNullOrWhiteSpace(data.MEDICINE_TYPE_NAME))
            {
                return false;
            }

            lock (thisLock)
            {
                string medicineName = data.MEDICINE_TYPE_NAME.Trim();
                string prefix = GetFirst3LettersPrefix(medicineName);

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
                        // Tìm MAX từ cả HIS_MEDICINE_TYPE và HIS_SERVICE để tránh trùng lặp
                        string sqlMedicineType = String.Format(
                            "SELECT NVL(MAX(TO_NUMBER(SUBSTR(MEDICINE_TYPE_CODE,{0},length(MEDICINE_TYPE_CODE)-{1}))), 0) FROM HIS_MEDICINE_TYPE WHERE MEDICINE_TYPE_CODE like :param1 and REGEXP_LIKE(SUBSTR(MEDICINE_TYPE_CODE,{0},length(MEDICINE_TYPE_CODE)-{1}), '^[[:digit:]]+$')",
                            prefix.Length + 1, prefix.Length);

                        string sqlService = String.Format(
                            "SELECT NVL(MAX(TO_NUMBER(SUBSTR(SERVICE_CODE,{0},length(SERVICE_CODE)-{1}))), 0) FROM HIS_SERVICE WHERE SERVICE_CODE like :param1 and REGEXP_LIKE(SUBSTR(SERVICE_CODE,{0},length(SERVICE_CODE)-{1}), '^[[:digit:]]+$')",
                            prefix.Length + 1, prefix.Length);

                        int maxMedicineType = DAOWorker.SqlDAO.GetSqlSingle<int>(sqlMedicineType, prefix + "%");
                        int maxService = DAOWorker.SqlDAO.GetSqlSingle<int>(sqlService, prefix + "%");
                        
                        max = Math.Max(maxMedicineType, maxService) + 1;
                    }
                    
                    CODE_COUNTERS[prefix] = max;

                    string numberPart = max.ToString("0000");
                    newCode = String.Format("{0}{1}", prefix, numberPart);
                    
                    retryCount++;
                    
                    // Kiểm tra xem mã đã tồn tại trong DB chưa (cả MEDICINE_TYPE và SERVICE)
                    if (!DAOWorker.HisMedicineTypeDAO.ExistsCode(newCode, null) && 
                        !DAOWorker.HisServiceDAO.ExistsCode(newCode, null))
                    {
                        data.MEDICINE_TYPE_CODE = newCode;
                        break;
                    }
                    
                    // Nếu trùng, reset counter và thử lại
                    CODE_COUNTERS.Remove(prefix);
                    
                } while (retryCount < maxRetries);
                
                if (retryCount >= maxRetries)
                {
                    throw new Exception("Khong the sinh ma thuoc sau " + maxRetries + " lan thu");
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
                "áàạảãâấầậ̉ẫăắằặẳẵ",
                "ÁÀẠẢÃÂẤẦẬẨẪĂẮẰẶẲẴ",
                "éèẹẻẽêếềệểễ",
                "ÉÈẸẺẼÊẾỀỆỂỄ",
                "óòọỏõôốộ̀̉ỗơớờợởỡ",
                "ÓÒỌỎÕÔỐÒỘ̉ỔỖƠỚỜỢỞỠ",
                "úùụủũưứừự̉ửữ",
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
