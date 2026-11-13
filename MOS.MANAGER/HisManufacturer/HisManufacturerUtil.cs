using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisManufacturer
{
    class HisManufacturerUtil
    {
        // Ma hang SX trong DB la SO THUAN, zero-pad 6 chu so (VD: 000111, 000112...), KHONG co tien to chu.
        // Vi vay khac cac util khac (VT/TH/MA) o cho: khong prefix, khong dung che do sinh-theo-ten.
        private const string CODE_COUNTER_KEY = "MANUFACTURER_CODE";
        private const string FORMAT_BASE = "000000"; // 6 chu so
        private static string SQL = "SELECT NVL(MAX(TO_NUMBER(MANUFACTURER_CODE)), 0) FROM HIS_MANUFACTURER WHERE REGEXP_LIKE(MANUFACTURER_CODE, '^[[:digit:]]+$')";

        private static Object thisLock = new Object();
        private static Dictionary<string, int> CODE_COUNTERS = new Dictionary<string, int>();

        /// <summary>
        /// Sinh ma hang SX khi ma de trong. Ma da co gia tri -> giu nguyen (backward-compatible cho client cu).
        /// </summary>
        internal static bool GenerateManufacturerCode(HIS_MANUFACTURER data)
        {
            if (data != null && String.IsNullOrWhiteSpace(data.MANUFACTURER_CODE))
            {
                lock (thisLock)
                {
                    int max;
                    string newCode;
                    int retryCount = 0;
                    const int maxRetries = 10;

                    do
                    {
                        if (CODE_COUNTERS.ContainsKey(CODE_COUNTER_KEY))
                        {
                            max = CODE_COUNTERS[CODE_COUNTER_KEY] + 1;
                        }
                        else
                        {
                            max = DAOWorker.SqlDAO.GetSqlSingle<int>(SQL);
                            max++;
                        }

                        CODE_COUNTERS[CODE_COUNTER_KEY] = max;

                        if (max.ToString().Length >= FORMAT_BASE.Length)
                        {
                            newCode = max.ToString();
                        }
                        else
                        {
                            newCode = max.ToString(FORMAT_BASE);
                        }

                        retryCount++;

                        // Kiểm tra xem mã đã tồn tại trong DB chưa
                        if (!DAOWorker.HisManufacturerDAO.ExistsCode(newCode, null))
                        {
                            data.MANUFACTURER_CODE = newCode;
                            break;
                        }

                        // Nếu trùng, reset counter và thử lại
                        CODE_COUNTERS.Remove(CODE_COUNTER_KEY);

                    } while (retryCount < maxRetries);

                    if (retryCount >= maxRetries)
                    {
                        throw new Exception("Khong the sinh ma hang san xuat sau " + maxRetries + " lan thu");
                    }
                }
            }
            return true;
        }
    }
}
