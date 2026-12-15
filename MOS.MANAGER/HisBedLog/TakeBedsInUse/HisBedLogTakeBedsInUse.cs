using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisBedLog.TakeBedsInUse
{
    class HisBedLogTakeBedsInUse: BusinessBase
    {
        internal HisBedLogTakeBedsInUse()
            : base()
        {
        }

        internal HisBedLogTakeBedsInUse(CommonParam paramUpdate)
            : base(paramUpdate)
        {
        }

        internal bool Run(TakeBedsInUseSDO data, ref List<HIS_BED_LOG> resultData)
        {
            bool result = true;
            try
            {
                List<HIS_BED_LOG> bedLogs = new List<HIS_BED_LOG>();
                if (!IsNotNullOrEmpty(data.BedIds))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Error("data.BedIds null");
                    resultData = new List<HIS_BED_LOG>();
                    return false;
                }
                List<object> listParam = new List<object>();
                StringBuilder sbSql = new StringBuilder("SELECT * FROM HIS_BED_LOG ");
                sbSql.Append("WHERE %IN_CLAUSE% ");
                sbSql.Append("AND ((START_TIME <= :param1 ");
                listParam.Add(data.StartTime);
                sbSql.Append("AND :param2 < FINISH_TIME)");
                listParam.Add(data.StartTime);
                if (!data.FinishTime.HasValue)
                {
                    sbSql.Append("OR (FINISH_TIME IS NULL ");
                    sbSql.Append("OR (FINISH_TIME IS NOT NULL");
                    sbSql.Append(" AND :param3 <= FINISH_TIME))");
                    listParam.Add(data.StartTime);
                }
                else
                {
                    sbSql.Append("OR ((START_TIME < :param4 ");
                    listParam.Add(data.FinishTime.Value);
                    sbSql.Append("AND :param5 <= FINISH_TIME)");
                    listParam.Add(data.FinishTime.Value);
                    sbSql.Append(" OR (:param6 <= START_TIME ");
                    listParam.Add(data.StartTime);
                    sbSql.Append("AND FINISH_TIME <= :param7)");
                    listParam.Add(data.FinishTime.Value);
                    sbSql.Append(" OR (FINISH_TIME IS NULL ");
                    sbSql.Append("AND START_TIME <= :param8))");
                    listParam.Add(data.FinishTime.Value);
                }
                sbSql.Append(")");
                LogSystem.Debug("HisBedLogTakeBedsInUse: " + sbSql.ToString());
                //%IN_CLAUSE% dung truoc :param1 trong cau, DAO bind theo vi tri => AddIn truoc roi moi den cac gia tri listParam
                Dictionary<string, object> ps = new Dictionary<string, object>();
                string sql = sbSql.ToString().Replace("%IN_CLAUSE%", SqlBind.AddIn(ps, "BED_ID", data.BedIds));
                foreach (object v in listParam) SqlBind.AddP(ps, v);
                bedLogs = DAOWorker.SqlDAO.GetSql<HIS_BED_LOG>(sql, ps);
                resultData = bedLogs;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
