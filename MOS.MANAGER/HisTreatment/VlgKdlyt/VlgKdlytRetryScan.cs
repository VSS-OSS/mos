using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.VlgKdlyt
{
    /// <summary>
    /// Tien trinh nen quet cac ho so day su kien len Cong tiep nhan KDLYT Vinh Long that bai de day lai.
    /// Cong bao tri / mat mang luc tiep don thi ho so van len duoc o chu ky sau.
    /// </summary>
    public class VlgKdlytRetryScan : BusinessBase
    {
        /// <summary>Chong chay chong tien trinh</summary>
        private static bool IS_SENDING = false;

        /// <summary>So ho so xu ly toi da moi lan quet, tranh don qua nhieu lenh goi len cong trong 1 chu ky</summary>
        private const int MAX_TREATMENT_PER_RUN = 300;

        public static void Run()
        {
            try
            {
                if (IS_SENDING)
                {
                    LogSystem.Warn("Tien trinh tu dong SyncVlgKdlyt dang chay, khong cho phep khoi tao tien trinh moi");
                    return;
                }

                IS_SENDING = true;

                if (!HisVlgKdlytCFG.IS_AUTO_SYNC)
                {
                    IS_SENDING = false;
                    return;
                }

                new VlgKdlytRetryScan().Process();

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
                long inTimeFrom = Convert.ToInt64(DateTime.Now.AddDays(-HisVlgKdlytCFG.RETRY_DAY_NUMBER).ToString("yyyyMMdd") + "000000");
                long inTimeTo = Inventec.Common.DateTime.Get.Now().Value;

                VlgKdlytSyncProcessor processor = new VlgKdlytSyncProcessor();

                //Tach 2 lan quet de biet chinh xac su kien nao dang loi (cot VLG_* khong nam trong EFMODEL)
                this.Retry(VlgKdlytEventType.CHECK_IN, "VLG_CHECKIN_RESULT", inTimeFrom, inTimeTo, processor);
                this.Retry(VlgKdlytEventType.EXAM, "VLG_EXAM_RESULT", inTimeFrom, inTimeTo, processor);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void Retry(VlgKdlytEventType eventType, string column, long inTimeFrom, long inTimeTo, VlgKdlytSyncProcessor processor)
        {
            try
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                //column va MAX_TREATMENT_PER_RUN la hang cua ma nguon, khong phai du lieu dau vao
                string sql = string.Format(@"SELECT * FROM HIS_TREATMENT
                               WHERE IN_TIME >= :{2} AND IN_TIME <= :{3}
                               AND (IS_DELETE IS NULL OR IS_DELETE <> 1)
                               AND {0} = :{4}
                               ORDER BY ID FETCH FIRST {1} ROWS ONLY", column, MAX_TREATMENT_PER_RUN,
                    SqlBind.AddP(sqlParams, inTimeFrom),
                    SqlBind.AddP(sqlParams, inTimeTo),
                    SqlBind.AddP(sqlParams, (short)VlgKdlytResultOption.FAIL));

                List<HIS_TREATMENT> treatments = DAOWorker.SqlDAO.GetSql<HIS_TREATMENT>(sql, sqlParams);

                int count = treatments != null ? treatments.Count : 0;
                LogSystem.Info(string.Format("SyncVlgKdlytJob co {0} ho so can day lai su kien {1}", count, eventType));

                if (count == 0)
                {
                    return;
                }

                if (count >= MAX_TREATMENT_PER_RUN)
                {
                    LogSystem.Warn(string.Format("SyncVlgKdlytJob: so ho so loi su kien {0} vuot nguong {1}, phan con lai se duoc xu ly o chu ky sau",
                        eventType, MAX_TREATMENT_PER_RUN));
                }

                foreach (HIS_TREATMENT treatment in treatments)
                {
                    try
                    {
                        if (eventType == VlgKdlytEventType.CHECK_IN)
                        {
                            processor.SyncCheckIn(treatment);
                        }
                        else
                        {
                            processor.SyncExam(treatment);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("SyncVlgKdlytJob: day lai ho so that bai. TreatmentId: " + treatment.ID, ex);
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
