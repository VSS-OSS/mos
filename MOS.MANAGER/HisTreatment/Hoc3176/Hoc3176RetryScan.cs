using Inventec.Common.Logging;
using MOS.DAO;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatment.Hoc3176
{
    /// <summary>
    /// Tien trinh nen quet lai cac ho so day check-in len Trung tam dieu hanh y te that bai
    /// (mang chap mot nhip luc tiep don thi ban tin roi, khong co gi bu lai).
    ///
    /// Quet ho so co HOC_CHECKIN_RESULT = FAIL. Ban tin de gui lai: uu tien tep tren FSS (dung ban
    /// tin goc), vien khong luu tep thi dung lai — xem Hoc3176SyncProcessor.SyncCheckInForRetry.
    /// </summary>
    public class Hoc3176RetryScan : BusinessBase
    {
        private static bool IS_SENDING = false;

        /// <summary>So ho so xu ly toi da moi lan quet, tranh don qua nhieu lenh goi len cong trong 1 chu ky</summary>
        private const int MAX_TREATMENT_PER_RUN = 300;

        public static void Run()
        {
            try
            {
                if (IS_SENDING)
                {
                    LogSystem.Warn("Tien trinh tu dong SyncHoc3176 dang chay, khong cho phep khoi tao tien trinh moi");
                    return;
                }

                IS_SENDING = true;
                new Hoc3176RetryScan().Process();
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
                long inTimeFrom = Convert.ToInt64(DateTime.Now.AddDays(-HisHoc3176CFG.RETRY_DAY_NUMBER).ToString("yyyyMMdd") + "000000");
                long inTimeTo = Inventec.Common.DateTime.Get.Now().Value;

                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                //MAX_TREATMENT_PER_RUN la hang cua ma nguon, khong phai du lieu dau vao
                string sql = string.Format(@"SELECT * FROM HIS_TREATMENT
                               WHERE IN_TIME >= :{1} AND IN_TIME <= :{2}
                               AND (IS_DELETE IS NULL OR IS_DELETE <> 1)
                               AND HOC_CHECKIN_RESULT = :{3}
                               ORDER BY ID FETCH FIRST {0} ROWS ONLY", MAX_TREATMENT_PER_RUN,
                    SqlBind.AddP(sqlParams, inTimeFrom),
                    SqlBind.AddP(sqlParams, inTimeTo),
                    SqlBind.AddP(sqlParams, (short)Hoc3176ResultOption.FAIL));

                List<HIS_TREATMENT> treatments = DAOWorker.SqlDAO.GetSql<HIS_TREATMENT>(sql, sqlParams);

                int count = treatments != null ? treatments.Count : 0;
                LogSystem.Info(string.Format("SyncHoc3176Job co {0} ho so can day lai check-in", count));

                if (count == 0)
                {
                    return;
                }

                if (count >= MAX_TREATMENT_PER_RUN)
                {
                    LogSystem.Warn(string.Format("SyncHoc3176Job: so ho so loi vuot nguong {0}, phan con lai se duoc xu ly o chu ky sau", MAX_TREATMENT_PER_RUN));
                }

                Hoc3176SyncProcessor processor = new Hoc3176SyncProcessor();
                foreach (HIS_TREATMENT treatment in treatments)
                {
                    try
                    {
                        processor.SyncCheckInForRetry(treatment);
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("SyncHoc3176Job: day lai ho so that bai. TreatmentId: " + treatment.ID, ex);
                    }
                }
            }
            catch (Exception ex)
            {
                //ORA-00904 khi CSDL chua bo sung cot HOC_CHECKIN_RESULT -> chi ghi nhat ky, khong nem ra
                LogSystem.Error("SyncHoc3176Job: quet ho so that bai. Kiem tra CSDL da bo sung 3 cot HOC_CHECKIN_* cho bang HIS_TREATMENT chua.", ex);
            }
        }
    }
}
