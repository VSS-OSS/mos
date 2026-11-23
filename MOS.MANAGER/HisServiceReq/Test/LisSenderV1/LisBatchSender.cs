using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.Config.CFG;
using MOS.MANAGER.HisKskContract;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.Test.LisSenderV1;
using MOS.MANAGER.HisTreatment;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.DateTime;

namespace MOS.MANAGER.HisServiceReq.Test.LisSenderV1
{
    //Phuc vu gui du lieu sang he thong LIS theo tien trinh
    public class LisBatchSender : BusinessBase
    {
        private static bool isSending = false;

        public static void Send()
        {
            try
            {
                if (isSending)
                {
                    LogSystem.Info("Tien trinh Gui du lieu sang LIS truoc chua ket thuc. Khong start tien trinh moi");
                    return;
                }
                isSending = true;
                List<long> executeRoomIds = null;
                if (!CheckIsSend(ref executeRoomIds))
                {
                    isSending = false;
                    return;
                }
                long value = System.Convert.ToInt64(DateTime.Now.AddDays(-HisServiceReqCFG.INTEGRATE_SYSTEM_DAY_NUM_SYNC).ToString("yyyyMMdd") + "000000");
                long valueOrDefault = Get.Now().GetValueOrDefault();
                List<HIS_SERVICE_REQ> list = null;
                if (LisCFG.LIS_INTEGRATE_OPTION == 1)
                {
                    StringBuilder stringBuilder = new StringBuilder().Append("SELECT * FROM HIS_SERVICE_REQ WHERE").Append(" SERVICE_REQ_TYPE_ID = ").Append(2L)
                        .Append(" AND SERVICE_REQ_STT_ID = ")
                        .Append(1L)
                        .Append(" AND ((IS_NO_EXECUTE IS NULL AND LIS_STT_ID IS NULL)")
                        .Append(" OR (LIS_STT_ID = ")
                        .Append(2L)
                        .Append("))")
                        .Append(" AND EXECUTE_ROOM_ID IN (")
                        .Append(string.Join(",", executeRoomIds))
                        .Append(")")
                        .Append(" AND INTRUCTION_DATE >= ")
                        .Append(value);
                    if (IntegratedSystemCFG.INTRUCTION_TIME_MUST_BE_LESS_THAN_SYSTEM_TIME_OPTION)
                    {
                        stringBuilder.Append(" AND INTRUCTION_TIME <= ").Append(valueOrDefault);
                    }
                    string sql = stringBuilder.ToString();
                    list = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ>(sql, new object[0]);
                }
                else
                {
                    HisServiceReqFilterQuery hisServiceReqFilterQuery = new HisServiceReqFilterQuery();
                    hisServiceReqFilterQuery.IS_SEND_LIS = false;
                    hisServiceReqFilterQuery.HAS_EXECUTE = true;
                    hisServiceReqFilterQuery.EXECUTE_ROOM_IDs = executeRoomIds;
                    hisServiceReqFilterQuery.SERVICE_REQ_STT_ID = 1L;
                    hisServiceReqFilterQuery.SERVICE_REQ_TYPE_ID = 2L;
                    hisServiceReqFilterQuery.INTRUCTION_DATE_FROM = value;
                    if (IntegratedSystemCFG.INTRUCTION_TIME_MUST_BE_LESS_THAN_SYSTEM_TIME_OPTION)
                    {
                        hisServiceReqFilterQuery.INTRUCTION_TIME_TO = valueOrDefault;
                    }
                    list = new HisServiceReqGet().Get(hisServiceReqFilterQuery);
                }
                if (list == null || list.Count <= 0)
                {
                    isSending = false;
                    return;
                }
                List<V_HIS_TREATMENT_FEE_1> list2 = null;
                List<HIS_KSK_CONTRACT> list3 = null;
                List<HIS_PATIENT_TYPE_ALTER> patientTypeAlters = null;
                List<long> list4 = list.Select((HIS_SERVICE_REQ o) => o.TREATMENT_ID).Distinct().ToList();
                list2 = new HisTreatmentGet().GetFeeView1ByIds(list4);
                List<long> list5 = list2?.Where((V_HIS_TREATMENT_FEE_1 o) => o.TDL_KSK_CONTRACT_ID.HasValue).Select((V_HIS_TREATMENT_FEE_1 s) => s.TDL_KSK_CONTRACT_ID.Value).Distinct()
                    .ToList();
                if (list5 != null && list5.Count > 0)
                {
                    list3 = new HisKskContractGet().GetByIds(list5);
                }
                if (LisCFG.LIS_FORBID_NOT_ENOUGH_FEE)
                {
                    patientTypeAlters = new HisPatientTypeAlterGet().GetByTreatmentIds(list4);
                }
                HisPatientTypeAlterGet hisPatientTypeAlterGet = new HisPatientTypeAlterGet();
                LisBatchSenderCheck lisBatchSenderCheck = new LisBatchSenderCheck();
                List<HIS_SERVICE_REQ> list6 = new List<HIS_SERVICE_REQ>();
                foreach (HIS_SERVICE_REQ item in list)
                {
                    if (item.IS_NO_EXECUTE.HasValue && item.IS_NO_EXECUTE.Value == 1)
                    {
                        list6.Add(item);
                    }
                    else if (!LisCFG.LIS_FORBID_NOT_ENOUGH_FEE || lisBatchSenderCheck.IsAllowedForStart(item, patientTypeAlters, list2))
                    {
                        list6.Add(item);
                    }
                }
                if (list6.Count == 0)
                {
                    isSending = false;
                    return;
                }
                List<long> list7 = list6.Select((HIS_SERVICE_REQ o) => o.TDL_PATIENT_ID).Distinct().ToList();
                List<long> sERVICE_REQ_IDs = list6.Select((HIS_SERVICE_REQ o) => o.ID).ToList();
                HisSereServFilterQuery hisSereServFilterQuery = new HisSereServFilterQuery();
                hisSereServFilterQuery.SERVICE_REQ_IDs = sERVICE_REQ_IDs;
                hisSereServFilterQuery.HAS_EXECUTE = true;
                List<HIS_SERE_SERV> list8 = new HisSereServGet().Get(hisSereServFilterQuery);
                if (LisCFG.LIS_INTEGRATE_OPTION != 1 && (list8 == null || list8.Count == 0))
                {
                    isSending = false;
                    return;
                }
                List<HIS_SERVICE_REQ> list9 = new List<HIS_SERVICE_REQ>();
                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                foreach (HIS_SERVICE_REQ sr in list6)
                {
                    if (sr.IS_NO_EXECUTE.HasValue && sr.IS_NO_EXECUTE.Value == 1)
                    {
                        if (LisCFG.LIS_INTEGRATE_OPTION == 1)
                        {
                            new LisUtil().SendDeleteOrderToLis(sr, ref sqls, ref sqlParams);
                        }
                        continue;
                    }
                    List<HIS_SERE_SERV> list10 = list8.Where((HIS_SERE_SERV o) => o.SERVICE_REQ_ID == sr.ID).ToList();
                    if (list10 == null || list10.Count <= 0)
                    {
                        continue;
                    }
                    bool flag = false;
                    if (LisCFG.LIS_INTEGRATE_OPTION == 1)
                    {
                        V_HIS_TREATMENT_FEE_1 fee = list2.FirstOrDefault((V_HIS_TREATMENT_FEE_1 o) => o.ID == sr.TREATMENT_ID);
                        HIS_KSK_CONTRACT contract = null;
                        if (fee.TDL_KSK_CONTRACT_ID.HasValue)
                        {
                            contract = list3?.FirstOrDefault((HIS_KSK_CONTRACT o) => o.ID == fee.TDL_KSK_CONTRACT_ID.Value);
                        }
                        new LisUtil().SendOrderToLis(sr, list10, contract, ref sqls, ref sqlParams);
                    }
                    if (flag)
                    {
                        list9.Add(sr);
                    }
                }
                if (list9.Count > 0)
                {
                    list9.ForEach(delegate(HIS_SERVICE_REQ o)
                    {
                        if (o.LIS_STT_ID != 0)
                        {
                            o.LIS_STT_ID = 1L;
                            o.IS_SENT_EXT = 1;
                        }
                    });
                    if (!DAOWorker.HisServiceReqDAO.UpdateList(list9))
                    {
                        LogSystem.Warn("Cap nhat trang thai da gui sang LIS that bai");
                    }
                }
                else if (sqls.Count > 0 && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    LogSystem.Warn("Cap nhat trang thai da gui sang LIS that bai");
                }
                isSending = false;
            }
            catch (Exception ex)
            {
                isSending = false;
                LogSystem.Error(ex);
            }
        }

        private static bool CheckIsSend(ref List<long> executeRoomIds)
        {
            bool valid = true;

            try
            {
                if (LisCFG.LIS_INTEGRATE_OPTION == (int)LisCFG.LisIntegrateOption.LIS
                    || LisCFG.LIS_INTEGRATE_OPTION == (int)LisCFG.LisIntegrateOption.ROCHE_TCP_IP)
                {
                    if (LisCFG.LIS_ADDRESSES == null || LisCFG.LIS_ADDRESSES.Count <= 0)
                    {
                        LogSystem.Warn("Chua cau hinh dia chi server LIS (KeyConfig: MOS.LIS.ADDRESS)");
                        valid = false;
                    }
                    if (valid)
                    {
                        List<string> roomCodes = LisCFG.LIS_ADDRESSES.Select(o => o.RoomCode).ToList();
                        List<long> roomIds = HisExecuteRoomCFG.DATA
                        .Where(o => roomCodes.Contains(o.EXECUTE_ROOM_CODE)).Select(s => s.ROOM_ID).ToList();
                        executeRoomIds = roomIds;
                    }
                }
                else
                {
                    valid = false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }

            return valid;
        }
    }
}
