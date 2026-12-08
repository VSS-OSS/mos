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
        /// <summary>
        /// sqlParams: Dictionary dung chung cua ben goi (ben goi Execute(sqls, sqlParams)); ham nay tu gan khoa bind cho cau no sinh ra
        /// </summary>
        internal static List<string> GenSql(List<long> ids, ServiceReqUpdateExecuteOption option, bool hasExam, long treatmentId, ref Dictionary<string, object> sqlParams)
        {
            List<string> sqls = new List<string>();
            try
            {
                List<HIS_SERVICE_REQ> raws = new List<HIS_SERVICE_REQ>();

                //Cap nhat is_no_execute cua service_req co kiem tra is_no_execute cua sere_serv trong service_req
                if (option == ServiceReqUpdateExecuteOption.CHECK_SERE_SERV)
                {
                    string sql = "UPDATE HIS_SERVICE_REQ REQ "
                    + " SET REQ.IS_NO_EXECUTE = (CASE "
                    + "  WHEN EXISTS (SELECT 1 FROM HIS_SERE_SERV SS WHERE SS.IS_DELETE = 0 AND SS.SERVICE_REQ_ID = REQ.ID AND SS.IS_NO_EXECUTE IS NULL) THEN NULL "
                    + "  ELSE {0} END) "
                    + ", REQ.TDL_SERVICE_IDS = (SELECT LISTAGG(SERVICE_ID,';') WITHIN GROUP (ORDER BY SS.SERVICE_REQ_ID,SS.SERVICE_ID) FROM HIS_SERE_SERV SS WHERE SS.SERVICE_REQ_ID = REQ.ID AND SS.IS_DELETE = 0 AND (SS.IS_NO_EXECUTE IS NULL OR SS.IS_NO_EXECUTE <> 1)) "
                    + " WHERE " + SqlBind.AddIn(sqlParams, "REQ.ID", ids);
                    sql = string.Format(sql, Constant.IS_TRUE);

                    sqls.Add(sql);

                    //Neu co dich vu kham thi cap nhat de bo "kham chinh" doi voi dich vu kham 
                    //dang duoc danh dau la "kham chinh" nhung bi tich la "khong thuc hien"
                    if (hasExam)
                    {
                        string tmp = "UPDATE HIS_SERVICE_REQ SET IS_MAIN_EXAM = NULL "
                        + " WHERE IS_MAIN_EXAM = {0} AND IS_NO_EXECUTE = {1} AND " + SqlBind.AddIn(sqlParams, "ID", ids);
                        string sqlUpdateMainExam = tmp;
                        sqlUpdateMainExam = string.Format(sqlUpdateMainExam, Constant.IS_TRUE, Constant.IS_TRUE);
                        sqls.Add(sqlUpdateMainExam);
                    }
                }
                else if (option == ServiceReqUpdateExecuteOption.EXECUTE)
                {
                    string sql = "UPDATE HIS_SERVICE_REQ REQ SET REQ.IS_NO_EXECUTE = NULL "
                    + ", REQ.TDL_SERVICE_IDS = (SELECT LISTAGG(SERVICE_ID,';') WITHIN GROUP (ORDER BY SS.SERVICE_REQ_ID,SS.SERVICE_ID) FROM HIS_SERE_SERV SS WHERE SS.SERVICE_REQ_ID = REQ.ID AND SS.IS_DELETE = 0 AND (SS.IS_NO_EXECUTE IS NULL OR SS.IS_NO_EXECUTE <> 1)) "
                    + " WHERE " + SqlBind.AddIn(sqlParams, "REQ.ID", ids);
                    sqls.Add(sql);
                }
                else if (option == ServiceReqUpdateExecuteOption.NO_EXECUTE)
                {
                    //Neu ko thuc hien thi bo kham chinh ("is_main_exam")
                    string sql = "UPDATE HIS_SERVICE_REQ REQ SET IS_MAIN_EXAM = NULL, IS_NO_EXECUTE = {0} WHERE " + SqlBind.AddIn(sqlParams, "ID", ids);
                    sql = string.Format(sql, Constant.IS_TRUE);
                    sqls.Add(sql);
                }

                //Neu co dich vu kham thi cap nhat "kham chinh" doi voi dich vu kham con lai trong truong hop
                //co dich vu "kham chinh" bi tich "khong thuc hien"
                if (hasExam)
                {
                    string sqlUpdateMainExam1 = "UPDATE HIS_SERVICE_REQ REQ SET REQ.IS_MAIN_EXAM = " + Constant.IS_TRUE + " "
                                + " WHERE REQ.ID = (SELECT ID FROM HIS_SERVICE_REQ REQ1 "
                                + " WHERE REQ1.SERVICE_REQ_TYPE_ID = " + IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH + " AND REQ1.TREATMENT_ID = :" + SqlBind.AddP(sqlParams, treatmentId) + " "
                                + " AND REQ1.IS_NO_EXECUTE IS NULL"
                                + " ORDER BY REQ1.INTRUCTION_TIME ASC FETCH FIRST ROWS ONLY) "
                                + " AND NOT EXISTS (SELECT 1 FROM HIS_SERVICE_REQ REQ2 WHERE REQ2.IS_MAIN_EXAM = " + Constant.IS_TRUE + " "
                                + " AND REQ2.IS_NO_EXECUTE IS NULL AND REQ2.TREATMENT_ID = :" + SqlBind.AddP(sqlParams, treatmentId) + " ) ";
                    sqls.Add(sqlUpdateMainExam1);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                sqls = null;
            }
            return sqls;
        }
    }
}
