using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Csdl4750
{
    /// <summary>
    /// Tien trinh nen quet cac ho so con su kien dong bo CSDL 4750 dang loi (hoac chua gui) de day lai
    /// </summary>
    public class Csdl4750RetryScan : BusinessBase
    {
        /// <summary>
        /// Chong chay chong tien trinh
        /// </summary>
        private static bool IS_SENDING = false;

        /// <summary>
        /// So ho so xu ly toi da moi lan quet, tranh dồn qua nhieu lenh goi len cong trong 1 chu ky
        /// </summary>
        private const int MAX_TREATMENT_PER_RUN = 500;

        public static void Run()
        {
            try
            {
                if (IS_SENDING)
                {
                    LogSystem.Warn("Tien trinh tu dong SyncCsdl4750 dang chay, khong cho phep khoi tao tien trinh moi");
                    return;
                }

                IS_SENDING = true;

                if (!HisCsdl4750CFG.IS_AUTO_SYNC)
                {
                    IS_SENDING = false;
                    return;
                }

                new Csdl4750RetryScan().Process();

                IS_SENDING = false;
            }
            catch (Exception ex)
            {
                IS_SENDING = false;
                LogSystem.Error(ex);
            }
        }

        private void Process()
        {
            try
            {
                long inTimeFrom = Convert.ToInt64(DateTime.Now.AddDays(-HisCsdl4750CFG.RETRY_DAY_NUMBER).ToString("yyyyMMdd") + "000000");
                long inTimeTo = Inventec.Common.DateTime.Get.Now().Value;

                //Trang thai can day lai:
                //- CHECKIN/EXAM: 2 (gui that bai)
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                //MAX_TREATMENT_PER_RUN la hang cua ma nguon, khong phai du lieu dau vao
                string sql = string.Format(@"SELECT * FROM HIS_TREATMENT
                               WHERE IN_TIME >= :{1} AND IN_TIME <= :{2}
                               AND (IS_DELETE IS NULL OR IS_DELETE <> 1)
                               AND (CSDL4750_CHECKIN_RESULT = :{3}
                                    OR CSDL4750_EXAM_RESULT = :{3})
                               ORDER BY ID FETCH FIRST {0} ROWS ONLY", MAX_TREATMENT_PER_RUN,
                    SqlBind.AddP(sqlParams, inTimeFrom),
                    SqlBind.AddP(sqlParams, inTimeTo),
                    SqlBind.AddP(sqlParams, (short)Csdl4750ResultOption.FAIL));

                List<HIS_TREATMENT> treatments = DAOWorker.SqlDAO.GetSql<HIS_TREATMENT>(sql, sqlParams);

                int count = treatments != null ? treatments.Count : 0;
                LogSystem.Info(string.Format("SyncCsdl4750Job co {0} ho so can day lai", count));

                if (count == 0)
                {
                    return;
                }

                if (count >= MAX_TREATMENT_PER_RUN)
                {
                    LogSystem.Warn(string.Format("SyncCsdl4750Job: so ho so loi vuot nguong {0}, phan con lai se duoc xu ly o chu ky sau", MAX_TREATMENT_PER_RUN));
                }

                Csdl4750SyncProcessor processor = new Csdl4750SyncProcessor();
                foreach (HIS_TREATMENT treatment in treatments)
                {
                    try
                    {
                        if (treatment.CSDL4750_CHECKIN_RESULT == (short)Csdl4750ResultOption.FAIL)
                        {
                            processor.SyncCheckIn(treatment, true);
                        }

                        if (treatment.CSDL4750_EXAM_RESULT == (short)Csdl4750ResultOption.FAIL)
                        {
                            processor.SyncExam(treatment, true);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("SyncCsdl4750Job: day lai ho so that bai. TreatmentId: " + treatment.ID, ex);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
