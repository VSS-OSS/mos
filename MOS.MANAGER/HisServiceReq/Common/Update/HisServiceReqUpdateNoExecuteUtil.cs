using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisSereServ;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.UTILITY;

namespace MOS.MANAGER.HisServiceReq
{
    enum ServiceReqUpdateExecuteOption
    {
        EXECUTE, //cap nhat ve is_no_execute = null
        NO_EXECUTE, //cap nhat ve is_no_execute = 1
        CHECK_SERE_SERV //cap nhat phu thuoc is_no_execute trong sere_serv
    }

    class HisServiceReqUpdateNoExecuteUtil : BusinessBase
    {
        internal static List<string> GenSql(List<long> ids, ServiceReqUpdateExecuteOption option, bool hasExam, long treatmentId, ref Dictionary<string, object> sqlParams)
        {
            List<string> list = new List<string>();
            try
            {
                List<HIS_SERVICE_REQ> list2 = new List<HIS_SERVICE_REQ>();
                switch (option)
                {
                case ServiceReqUpdateExecuteOption.CHECK_SERE_SERV:
                {
                    string query3 = "UPDATE HIS_SERVICE_REQ REQ  SET REQ.IS_NO_EXECUTE = (CASE   WHEN EXISTS (SELECT 1 FROM HIS_SERE_SERV SS WHERE SS.IS_DELETE = 0 AND SS.SERVICE_REQ_ID = REQ.ID AND SS.IS_NO_EXECUTE IS NULL) THEN NULL   ELSE {0} END) , REQ.TDL_SERVICE_IDS = (SELECT LISTAGG(SERVICE_ID,';') WITHIN GROUP (ORDER BY SS.SERVICE_REQ_ID,SS.SERVICE_ID) FROM HIS_SERE_SERV SS WHERE SS.SERVICE_REQ_ID = REQ.ID AND SS.IS_DELETE = 0 AND (SS.IS_NO_EXECUTE IS NULL OR SS.IS_NO_EXECUTE <> 1))  WHERE %IN_CLAUSE%";
                    query3 = DAOWorker.SqlDAO.AddInClause(ids, query3, "REQ.ID");
                    query3 = string.Format(query3, (short)1);
                    list.Add(query3);
                    if (hasExam)
                    {
                        string query4 = "UPDATE HIS_SERVICE_REQ SET IS_MAIN_EXAM = NULL  WHERE IS_MAIN_EXAM = {0} AND IS_NO_EXECUTE = {1} AND %IN_CLAUSE% ";
                        string format = DAOWorker.SqlDAO.AddInClause(ids, query4, "ID");
                        format = string.Format(format, (short)1, (short)1);
                        list.Add(format);
                    }
                    break;
                }
                case ServiceReqUpdateExecuteOption.EXECUTE:
                {
                    string query2 = "UPDATE HIS_SERVICE_REQ REQ SET REQ.IS_NO_EXECUTE = NULL , REQ.TDL_SERVICE_IDS = (SELECT LISTAGG(SERVICE_ID,';') WITHIN GROUP (ORDER BY SS.SERVICE_REQ_ID,SS.SERVICE_ID) FROM HIS_SERE_SERV SS WHERE SS.SERVICE_REQ_ID = REQ.ID AND SS.IS_DELETE = 0 AND (SS.IS_NO_EXECUTE IS NULL OR SS.IS_NO_EXECUTE <> 1))  WHERE %IN_CLAUSE%";
                    query2 = DAOWorker.SqlDAO.AddInClause(ids, query2, "REQ.ID");
                    list.Add(query2);
                    break;
                }
                case ServiceReqUpdateExecuteOption.NO_EXECUTE:
                {
                    string query = "UPDATE HIS_SERVICE_REQ REQ SET IS_MAIN_EXAM = NULL, IS_NO_EXECUTE = {0} WHERE %IN_CLAUSE%";
                    query = DAOWorker.SqlDAO.AddInClause(ids, query, "ID");
                    query = string.Format(query, (short)1);
                    list.Add(query);
                    break;
                }
                }
                if (hasExam)
                {
                    string item = "UPDATE HIS_SERVICE_REQ REQ SET REQ.IS_MAIN_EXAM = " + (short)1 + "  WHERE REQ.ID = (SELECT ID FROM HIS_SERVICE_REQ REQ1  WHERE REQ1.SERVICE_REQ_TYPE_ID = " + 1L + " AND REQ1.TREATMENT_ID = :" + SqlBind.AddP(sqlParams, treatmentId) + "  AND REQ1.IS_NO_EXECUTE IS NULL ORDER BY REQ1.INTRUCTION_TIME ASC FETCH FIRST ROWS ONLY)  AND NOT EXISTS (SELECT 1 FROM HIS_SERVICE_REQ REQ2 WHERE REQ2.IS_MAIN_EXAM = " + (short)1 + "  AND REQ2.IS_NO_EXECUTE IS NULL AND REQ2.TREATMENT_ID = :" + SqlBind.AddP(sqlParams, treatmentId) + " ) ";
                    list.Add(item);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                list = null;
            }
            return list;
        }
    }
}
