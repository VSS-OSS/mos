using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Text;

namespace MOS.MANAGER.HisServiceReq
{
    partial class HisServiceReqGet : GetBase
    {
        internal List<D_HIS_SERVICE_REQ_2> GetDHisServiceReq2(DHisServiceReq2Filter filter)
        {
            try
            {
                StringBuilder query = new StringBuilder("SELECT * FROM D_HIS_SERVICE_REQ_2 WHERE 1 = 1 ");
                List<object> listParam = new List<object>();
                if (filter.TREATMENT_ID.HasValue)
                {
                    query.Append(" AND TREATMENT_ID = :param1");
                    listParam.Add(filter.TREATMENT_ID.Value);
                }
                if (filter.REQUEST_DEPARTMENT_ID.HasValue)
                {
                    query.Append(" AND REQUEST_DEPARTMENT_ID = :param2");
                    listParam.Add(filter.REQUEST_DEPARTMENT_ID.Value);
                }

                return DAOWorker.SqlDAO.GetSql<D_HIS_SERVICE_REQ_2>(query.ToString(), listParam.ToArray());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HisServiceReqGroupByDateSDO> GetGroupByDate(long treatmentId)
        {
            try
            {
                string query =
                    "SELECT INTRUCTION_DATE AS InstructionDate, TREATMENT_ID as TreatmentId, count(id) as Total "
                    + " FROM HIS_SERVICE_REQ "
                    + " WHERE TREATMENT_ID = :param1 AND IS_DELETE = 0 "
                    + " GROUP by INTRUCTION_DATE, TREATMENT_ID";
                return DAOWorker.SqlDAO.GetSql<HisServiceReqGroupByDateSDO>(query, treatmentId);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal long GetCount(HisServiceReqCountFilter filter)
        {
            try
            {
                StringBuilder query = new StringBuilder("SELECT COUNT(1) FROM HIS_SERVICE_REQ WHERE 1 = 1 ");
                List<object> listParam = new List<object>();
                if (!string.IsNullOrWhiteSpace(filter.EXECUTE_LOGINNAME))
                {
                    query.Append(" AND EXECUTE_LOGINNAME = :param1");
                    listParam.Add(filter.EXECUTE_LOGINNAME);
                }
                if (filter.EXECUTE_ROOM_ID.HasValue)
                {
                    query.Append(" AND EXECUTE_ROOM_ID = :param2");
                    listParam.Add(filter.EXECUTE_ROOM_ID.Value);
                }
                if (filter.INTRUCTION_DATE.HasValue)
                {
                    query.Append(" AND INTRUCTION_DATE = :param3");
                    listParam.Add(filter.INTRUCTION_DATE.Value);
                }
                if (filter.EXE_DESK_ID.HasValue)
                {
                    query.Append(" AND EXE_DESK_ID = :param4");
                    listParam.Add(filter.EXE_DESK_ID.Value);
                }
                if (filter.IS_BHYT.HasValue && filter.IS_BHYT.Value)
                {
                    query.Append(" AND TDL_HEIN_CARD_NUMBER IS NOT NULL");
                }
                if (filter.IS_BHYT.HasValue && !filter.IS_BHYT.Value)
                {
                    query.Append(" AND TDL_HEIN_CARD_NUMBER IS NULL");
                }
                if (filter.SERVICE_REQ_STT_IDs != null)
                {
                    query.AppendFormat(" AND SERVICE_REQ_STT_ID IN ({0})", string.Join(",", filter.SERVICE_REQ_STT_IDs));
                }
                if (filter.SERVICE_REQ_TYPE_IDs != null)
                {
                    query.AppendFormat(" AND SERVICE_REQ_TYPE_ID IN ({0})", string.Join(",", filter.SERVICE_REQ_TYPE_IDs));
                }
                
                return DAOWorker.SqlDAO.GetSqlSingle<long>(query.ToString(), listParam.ToArray());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return 0;
            }
        }

        internal List<HisServiceReqMaxNumOrderSDO> GetMaxNumOrder(HisServiceReqMaxNumOrderFilter filter)
        {
            try
            {
                StringBuilder query = new StringBuilder("SELECT MAX(NUM_ORDER) AS MAX_NUM_ORDER, EXECUTE_ROOM_ID FROM HIS_SERVICE_REQ WHERE ");
                List<object> listParam = new List<object>();

                query.Append(" INTRUCTION_DATE = :param1");
                listParam.Add(filter.INSTRUCTION_DATE);

                if (filter.EXECUTE_ROOM_IDs != null)
                {
                    query.AppendFormat(" AND EXECUTE_ROOM_ID IN ({0})", string.Join(",", filter.EXECUTE_ROOM_IDs));
                }
                if (filter.SERVICE_REQ_STT_IDs != null)
                {
                    query.AppendFormat(" AND SERVICE_REQ_STT_ID IN ({0})", string.Join(",", filter.SERVICE_REQ_STT_IDs));
                }
				if (filter.IS_PRIORITY.HasValue && filter.IS_PRIORITY.Value)
                {
                    query.Append(" AND PRIORITY IS NOT NULL AND PRIORITY <> 0");
                }
				if (filter.IS_PRIORITY.HasValue && !filter.IS_PRIORITY.Value)
                {
                    query.Append(" AND (PRIORITY IS NULL OR PRIORITY = 0)");
                }

                query.Append(" GROUP BY EXECUTE_ROOM_ID");

                return DAOWorker.SqlDAO.GetSql<HisServiceReqMaxNumOrderSDO>(query.ToString(), listParam.ToArray());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>
        /// Thoi gian du kien den luot kham (phut) = A x B
        ///     A = HIS_SERVICE.ESTIMATE_DURATION cua dich vu kham tren chinh y lenh do
        ///         (uu tien dich vu kham chinh TDL_IS_MAIN_EXAM = 1)
        ///     B = So y lenh kham CHUA XU LY dung truoc benh nhan
        ///         (cung loai y lenh kham + cung phong + cung ngay + trang thai CXL + NUM_ORDER nho hon)
        /// Tra ve B va A theo tung y lenh, viec nhan/lam tron do manager xu ly.
        /// </summary>
        internal List<HisServiceReqEstimateWaitingSDO> GetEstimateWaiting(HisServiceReqEstimateWaitingFilter filter)
        {
            try
            {
                if (filter == null || filter.SERVICE_REQ_IDs == null || filter.SERVICE_REQ_IDs.Count <= 0)
                {
                    return new List<HisServiceReqEstimateWaitingSDO>();
                }

                //Neu vien co cau hinh sinh STT rieng cho cac chi dinh "uu tien" thi chi dem trong cung mot luong (uu tien/thuong),
                //vi luc do STT cua 2 luong nam tren 2 day so khac nhau (xem trigger HIS_SERVICE_REQ_4)
                string priorityCondition = MOS.MANAGER.Config.HisServiceReqCFG.IS_USING_OTHER_NUM_ORDER_FOR_PRIORITIZED
                    ? " AND NVL(P.PRIORITY, 0) = NVL(R.PRIORITY, 0) "
                    : "";

                //bind ca cau theo Dictionary (thu tu AddP/AddIn = thu tu placeholder): SERVICE_REQ_IDs tu request
                Dictionary<string, object> ps = new Dictionary<string, object>();
                StringBuilder query = new StringBuilder();
                query.Append(" SELECT R.ID AS SERVICE_REQ_ID, ");
                query.Append("        R.EXECUTE_ROOM_ID AS EXECUTE_ROOM_ID, ");
                query.Append("        R.NUM_ORDER AS NUM_ORDER, ");
                query.Append("        (SELECT CAST(COUNT(1) AS NUMBER(19)) FROM HIS_SERVICE_REQ P ");
                query.Append("          WHERE P.SERVICE_REQ_TYPE_ID = R.SERVICE_REQ_TYPE_ID ");
                query.Append("            AND P.EXECUTE_ROOM_ID = R.EXECUTE_ROOM_ID ");
                query.Append("            AND P.INTRUCTION_DATE = R.INTRUCTION_DATE ");
                query.Append("            AND P.SERVICE_REQ_STT_ID = :" + SqlBind.AddP(ps, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL) + " ");
                query.Append("            AND NVL(P.IS_DELETE, 0) = 0 ");
                query.Append("            AND P.NUM_ORDER IS NOT NULL ");
                query.Append("            AND P.NUM_ORDER < R.NUM_ORDER ");
                query.Append(priorityCondition);
                query.Append("        ) AS WAITING_NUM, ");
                query.Append("        (SELECT S.ESTIMATE_DURATION FROM HIS_SERE_SERV SS ");
                query.Append("           JOIN HIS_SERVICE S ON S.ID = SS.SERVICE_ID ");
                query.Append("          WHERE SS.SERVICE_REQ_ID = R.ID ");
                query.Append("            AND NVL(SS.IS_DELETE, 0) = 0 ");
                query.Append("            AND S.ESTIMATE_DURATION > 0 ");
                query.Append("          ORDER BY NVL(SS.TDL_IS_MAIN_EXAM, 0) DESC, S.ESTIMATE_DURATION DESC ");
                query.Append("          FETCH FIRST 1 ROW ONLY ");
                query.Append("        ) AS ESTIMATE_DURATION ");
                query.Append("   FROM HIS_SERVICE_REQ R ");
                query.Append("  WHERE R.SERVICE_REQ_TYPE_ID = :" + SqlBind.AddP(ps, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH) + " ");
                query.Append("    AND NVL(R.IS_DELETE, 0) = 0 ");
                query.Append("    AND R.NUM_ORDER IS NOT NULL ");
                query.Append("    AND " + SqlBind.AddIn(ps, "R.ID", filter.SERVICE_REQ_IDs) + " ");

                return DAOWorker.SqlDAO.GetSql<HisServiceReqEstimateWaitingSDO>(query.ToString(), ps);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
