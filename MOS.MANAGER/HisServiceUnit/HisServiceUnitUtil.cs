using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceUnit
{
    class HisServiceUnitUtil
    {
        // Ma DVT trong DB la SO THUAN, zero-pad 2 chu so (VD: 06, 09, 16, 34...), KHONG co tien to chu.
        // Khi so vuot 99 -> tu nong sang 3 chu so (toi da 999).
        private const string CODE_COUNTER_KEY = "SERVICE_UNIT_CODE";
        private const string FORMAT_BASE = "00"; // 2 chu so
        private static string SQL = "SELECT NVL(MAX(TO_NUMBER(SERVICE_UNIT_CODE)), 0) FROM HIS_SERVICE_UNIT WHERE REGEXP_LIKE(SERVICE_UNIT_CODE, '^[[:digit:]]+$')";

        private static Object thisLock = new Object();
        private static Dictionary<string, int> CODE_COUNTERS = new Dictionary<string, int>();

        /// <summary>
        /// Sinh ma DVT khi ma de trong. Ma da co gia tri -> giu nguyen.
        /// </summary>
        internal static bool GenerateServiceUnitCode(HIS_SERVICE_UNIT data)
        {
            if (data != null && String.IsNullOrWhiteSpace(data.SERVICE_UNIT_CODE))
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
                        if (!DAOWorker.HisServiceUnitDAO.ExistsCode(newCode, null))
                        {
                            data.SERVICE_UNIT_CODE = newCode;
                            break;
                        }

                        // Nếu trùng, reset counter và thử lại
                        CODE_COUNTERS.Remove(CODE_COUNTER_KEY);

                    } while (retryCount < maxRetries);

                    if (retryCount >= maxRetries)
                    {
                        throw new Exception("Khong the sinh ma don vi tinh sau " + maxRetries + " lan thu");
                    }
                }
            }
            return true;
        }
    }
}
