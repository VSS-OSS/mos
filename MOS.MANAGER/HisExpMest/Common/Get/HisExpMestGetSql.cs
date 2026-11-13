using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisExpMest.Common.Get
{
    partial class HisExpMestGet : GetBase
    {
        internal List<D_HIS_EXP_MEST_DETAIL_1> GetExpMestDetail1(DHisExpMestDetail1Filter filter)
        {
            try
            {
                string sql = "SELECT * FROM D_HIS_EXP_MEST_DETAIL_1 WHERE 1 = 1 ";

                StringBuilder sb = new StringBuilder().Append(sql);
                //thu tu AddP/AddIn phai trung thu tu placeholder trong text SQL (DAO bind theo vi tri)
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                if (filter.EXP_MEST_TYPE_ID.HasValue)
                {
                    sb.Append("AND EXP_MEST_TYPE_ID = :").Append(SqlBind.AddP(sqlParams, filter.EXP_MEST_TYPE_ID.Value)).Append(" ");
                }
                if (filter.BILL_ID.HasValue)
                {
                    sb.Append("AND BILL_ID IS NOT NULL AND BILL_ID = :").Append(SqlBind.AddP(sqlParams, filter.BILL_ID.Value)).Append(" ");
                }
                if (!string.IsNullOrWhiteSpace(filter.EXP_MEST_CODE__EXACT))
                {
                    sb.Append("AND EXP_MEST_CODE = :").Append(SqlBind.AddP(sqlParams, filter.EXP_MEST_CODE__EXACT)).Append(" ");
                }
                if (filter.MEDI_STOCK_ID.HasValue)
                {
                    sb.Append("AND MEDI_STOCK_ID = :").Append(SqlBind.AddP(sqlParams, filter.MEDI_STOCK_ID.Value)).Append(" ");
                }
                if (!string.IsNullOrWhiteSpace(filter.TDL_TREATMENT_CODE__EXACT))
                {
                    sb.Append("AND TDL_TREATMENT_CODE = :").Append(SqlBind.AddP(sqlParams, filter.TDL_TREATMENT_CODE__EXACT)).Append(" ");
                }
                if (filter.DEBT_ID.HasValue)
                {
                    sb.Append("AND DEBT_ID IS NOT NULL AND DEBT_ID = :").Append(SqlBind.AddP(sqlParams, filter.DEBT_ID.Value)).Append(" ");
                }
                if (filter.HAS_BILL.HasValue && filter.HAS_BILL.Value)
                {
                    sb.Append("AND BILL_ID IS NOT NULL ");
                }
                if (filter.HAS_BILL.HasValue && !filter.HAS_BILL.Value)
                {
                    sb.Append("AND BILL_ID IS NULL ");
                }
                if (filter.HAS_DEBT.HasValue && filter.HAS_DEBT.Value)
                {
                    sb.Append("AND DEBT_ID IS NOT NULL ");
                }
                if (filter.HAS_DEBT.HasValue && !filter.HAS_DEBT.Value)
                {
                    sb.Append("AND DEBT_ID IS NULL ");
                }
                if (filter.EXP_MEST_IDs != null)
                {
                    //danh sach rong -> AddIn tra "1 = 0" (khong khop ban ghi nao)
                    sb.Append("AND ").Append(SqlBind.AddIn(sqlParams, "EXP_MEST_ID", filter.EXP_MEST_IDs)).Append(" ");
                }

                return DAOWorker.SqlDAO.GetSql<D_HIS_EXP_MEST_DETAIL_1>(sb.ToString(), sqlParams);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<ExpMestTutorialSDO> GetExpMestTutorial(HisExpMestTutorialFilter filter)
        {
            try
            {
                //thu tu AddP/AddIn phai trung thu tu placeholder trong text SQL (DAO bind theo vi tri)
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                StringBuilder sb = new StringBuilder()
                    .Append("SELECT MT.MEDICINE_TYPE_NAME AS ItemName, 1 AS IsMedicine, M.TUTORIAL AS Tutorial ")
                    .Append(" FROM HIS_EXP_MEST_MEDICINE M ")
                    .Append(" JOIN HIS_EXP_MEST EXP ON EXP.ID = M.EXP_MEST_ID ")
                    .Append(" JOIN HIS_MEDICINE_TYPE MT ON MT.ID = M.TDL_MEDICINE_TYPE_ID ")
                    .Append(" WHERE M.TDL_TREATMENT_ID = :").Append(SqlBind.AddP(sqlParams, filter.TREATMENT_ID)).Append(" ");

                if (filter.EXP_MEST_TYPE_IDs != null)
                {
                    sb.Append(" AND ").Append(SqlBind.AddIn(sqlParams, "EXP.EXP_MEST_TYPE_ID", filter.EXP_MEST_TYPE_IDs)).Append(" ");
                }
                if (filter.MEDICINE_USE_FORM_IDs != null)
                {
                    sb.Append(" AND ").Append(SqlBind.AddIn(sqlParams, "MT.MEDICINE_USE_FORM_ID", filter.MEDICINE_USE_FORM_IDs)).Append(" ");
                }
                if (filter.INCLUDE_MATERIAL)
                {
                    sb.Append("UNION all ")
                        .Append(" SELECT MT.MATERIAL_TYPE_NAME AS ItemName, 0 AS IsMedicine, M.TUTORIAL AS Tutorial ")
                        .Append(" FROM HIS_EXP_MEST_MATERIAL M ")
                        .Append(" JOIN HIS_EXP_MEST EXP ON EXP.ID = M.EXP_MEST_ID ")
                        .Append(" JOIN HIS_MATERIAL_TYPE MT ON MT.ID = M.TDL_MATERIAL_TYPE_ID ")
                        .Append(" WHERE M.TDL_TREATMENT_ID = :").Append(SqlBind.AddP(sqlParams, filter.TREATMENT_ID)).Append(" ");

                    if (filter.EXP_MEST_TYPE_IDs != null)
                    {
                        sb.Append(" AND ").Append(SqlBind.AddIn(sqlParams, "EXP.EXP_MEST_TYPE_ID", filter.EXP_MEST_TYPE_IDs)).Append(" ");
                    }
                }

                return DAOWorker.SqlDAO.GetSql<ExpMestTutorialSDO>(sb.ToString(), sqlParams);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HisExpMestBcsMoreInfoSDO GetBcsMoreInfo(HisExpMestBcsMoreInfoFilter filter)
        {
            HisExpMestBcsMoreInfoSDO result = null;
            try
            {
                result = new HisExpMestBcsMoreInfoSDO();
                result.ExpMestId = filter.BCS_EXP_MEST_ID;
                HIS_EXP_MEST exp = DAOWorker.SqlDAO.GetSqlSingle<HIS_EXP_MEST>("SELECT * FROM HIS_EXP_MEST WHERE ID = :param1", filter.BCS_EXP_MEST_ID);

                if (exp == null
                    || !(exp.BCS_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_MEDI_STOCK.CABINET_MANAGE_OPTION__PRES || exp.BCS_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_MEDI_STOCK.CABINET_MANAGE_OPTION__PRES_DETAIL))
                {
                    LogSystem.Warn("ExpMestId khong chinh xac hoac khong phai bu theo don, theo chi tiet don: " + filter.BCS_EXP_MEST_ID);
                    return result;
                }

                if (exp.BCS_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_MEDI_STOCK.CABINET_MANAGE_OPTION__PRES)
                {
                    List<ExpData> datas = DAOWorker.SqlDAO.GetSql<ExpData>("SELECT ID, EXP_MEST_CODE, EXP_MEST_TYPE_ID, TDL_TREATMENT_CODE FROM HIS_EXP_MEST WHERE XBTT_EXP_MEST_ID = :param1", filter.BCS_EXP_MEST_ID);

                    if (IsNotNullOrEmpty(datas))
                    {
                        result.ExpMestCodes = datas.Select(s => s.EXP_MEST_CODE).Distinct().ToList();
                        result.TreatmentCodes = datas.Where(o => !String.IsNullOrWhiteSpace(o.TDL_TREATMENT_CODE)).Select(s => s.TDL_TREATMENT_CODE).Distinct().ToList();
                        result.PrescriptionCount = datas.Where(o => o.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DTT).Select(s => s.EXP_MEST_CODE).Distinct().Count();
                    }
                }
                else if (exp.BCS_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_MEDI_STOCK.CABINET_MANAGE_OPTION__PRES_DETAIL)
                {
                    //cau UNION co 4 placeholder: moi cho mot khoa rieng (DAO bind theo vi tri)
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    StringBuilder sb = new StringBuilder();

                    //HisBcsMatyReqReq
                    sb.Append("SELECT A.ID, B.EXP_MEST_ID, C.EXP_MEST_CODE, C.EXP_MEST_TYPE_ID ")
                        .Append("FROM HIS_BCS_MATY_REQ_REQ A ")
                        .Append("JOIN HIS_EXP_MEST_MATY_REQ B ON A.PRE_EXP_MEST_MATY_REQ_ID = B.ID ")
                        .Append("JOIN HIS_EXP_MEST C ON B.EXP_MEST_ID = C.ID ")
                        .Append("WHERE A.TDL_XBTT_EXP_MEST_ID = :").Append(SqlBind.AddP(sqlParams, filter.BCS_EXP_MEST_ID)).Append(" ");

                    //HisBcsMetyReqReq
                    sb.Append("UNION ")
                        .Append("SELECT A.ID, B.EXP_MEST_ID, C.EXP_MEST_CODE, C.EXP_MEST_TYPE_ID ")
                        .Append("FROM HIS_BCS_METY_REQ_REQ A ")
                        .Append("JOIN HIS_EXP_MEST_METY_REQ B ON A.PRE_EXP_MEST_METY_REQ_ID = B.ID ")
                        .Append("JOIN HIS_EXP_MEST C ON B.EXP_MEST_ID = C.ID ")
                        .Append("WHERE A.TDL_XBTT_EXP_MEST_ID = :").Append(SqlBind.AddP(sqlParams, filter.BCS_EXP_MEST_ID)).Append(" ");

                    //HisBcsMatyReqDt
                    sb.Append("UNION ")
                        .Append("SELECT A.ID, B.EXP_MEST_ID, C.EXP_MEST_CODE, C.EXP_MEST_TYPE_ID ")
                        .Append("FROM HIS_BCS_MATY_REQ_DT A ")
                        .Append("JOIN HIS_EXP_MEST_MATERIAL B ON A.EXP_MEST_MATERIAL_ID = B.ID ")
                        .Append("JOIN HIS_EXP_MEST C ON B.EXP_MEST_ID = C.ID ")
                        .Append("WHERE B.IS_DELETE = 0 AND A.TDL_XBTT_EXP_MEST_ID = :").Append(SqlBind.AddP(sqlParams, filter.BCS_EXP_MEST_ID)).Append(" ");

                    //HisBcsMetyReqDt
                    sb.Append("UNION ")
                        .Append("SELECT A.ID, B.EXP_MEST_ID, C.EXP_MEST_CODE, C.EXP_MEST_TYPE_ID ")
                        .Append("FROM HIS_BCS_METY_REQ_DT A ")
                        .Append("JOIN HIS_EXP_MEST_MEDICINE B ON A.EXP_MEST_MEDICINE_ID = B.ID ")
                        .Append("JOIN HIS_EXP_MEST C ON B.EXP_MEST_ID = C.ID ")
                        .Append("WHERE B.IS_DELETE = 0 AND A.TDL_XBTT_EXP_MEST_ID = :").Append(SqlBind.AddP(sqlParams, filter.BCS_EXP_MEST_ID));

                    string sql = sb.ToString();

                    List<ExpDetailData> datas = DAOWorker.SqlDAO.GetSql<ExpDetailData>(sql, sqlParams);

                    if (IsNotNullOrEmpty(datas))
                    {
                        result.ExpMestCodes = datas.Select(s => s.EXP_MEST_CODE).Distinct().ToList();
                        result.PrescriptionCount = datas.Where(o => o.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DTT).Select(s => s.EXP_MEST_CODE).Distinct().Count();
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
                param.HasException = true;
            }
            return result;
        }

        internal List<HisExpMestGroupByTreatmentSDO> GetExpMestGroupByTreatment(HisExpMestGroupByTreatmentFilter filter)
        {
            try
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string sql = "SELECT TREA.ID AS TREATMENT_ID, TREA.TREATMENT_CODE, TREA.TDL_PATIENT_CODE, "
                            + "     TREA.TDL_PATIENT_NAME, TREA.TDL_PATIENT_DOB, TREA.TDL_PATIENT_IS_HAS_NOT_DAY_DOB, "
                            + "     TREA.TDL_PATIENT_GENDER_NAME,TREA.OUT_TIME, "
                            + "     LISTAGG(EXP.ID, ',') WITHIN GROUP (ORDER BY EXP.ID) AS EXP_MEST_IDS "
                            + "     FROM HIS_EXP_MEST EXP "
                            + "     JOIN HIS_TREATMENT TREA ON TREA.ID = EXP.TDL_TREATMENT_ID "
                            + " WHERE EXP.AGGR_EXP_MEST_ID IS NULL "; //ko lay ra cac phieu xuat da duoc tong hop
                //thu tu AddP/AddIn phai trung thu tu placeholder trong text SQL (DAO bind theo vi tri)
                if (filter.EXP_MEST_TYPE_ID.HasValue)
                {
                    sql += " AND EXP.EXP_MEST_TYPE_ID = :" + SqlBind.AddP(sqlParams, filter.EXP_MEST_TYPE_ID.Value) + " ";
                }
                if (filter.EXP_MEST_TYPE_IDs != null)
                {
                    sql += " AND " + SqlBind.AddIn(sqlParams, "EXP.EXP_MEST_TYPE_ID", filter.EXP_MEST_TYPE_IDs) + " ";
                }
                if (filter.MEDI_STOCK_ID.HasValue)
                {
                    sql += " AND EXP.MEDI_STOCK_ID = :" + SqlBind.AddP(sqlParams, filter.MEDI_STOCK_ID.Value) + " ";
                }
                if (filter.EXP_MEST_STT_ID.HasValue)
                {
                    sql += " AND EXP.EXP_MEST_STT_ID = :" + SqlBind.AddP(sqlParams, filter.EXP_MEST_STT_ID.Value) + " ";
                }
                if (!string.IsNullOrWhiteSpace(filter.EXP_MEST_CODE__EXACT))
                {
                    sql += " AND EXP.EXP_MEST_CODE = :" + SqlBind.AddP(sqlParams, filter.EXP_MEST_CODE__EXACT) + " ";
                }
                if (filter.IS_NOT_TAKEN.HasValue && filter.IS_NOT_TAKEN.Value)
                {
                    sql += string.Format(" AND EXP.IS_NOT_TAKEN = {0} ", Constant.IS_TRUE);
                }
                if (filter.IS_NOT_TAKEN.HasValue && !filter.IS_NOT_TAKEN.Value)
                {
                    sql += string.Format(" AND (EXP.IS_NOT_TAKEN IS NULL OR EXP.IS_NOT_TAKEN <> {0}) ", Constant.IS_TRUE);
                }
                if (filter.OUT_TIME_FROM.HasValue)
                {
                    sql += " AND TREA.OUT_TIME >= :" + SqlBind.AddP(sqlParams, filter.OUT_TIME_FROM.Value) + " ";
                }
                if (!string.IsNullOrWhiteSpace(filter.TREATMENT_CODE__EXACT))
                {
                    sql += " AND TREA.TREATMENT_CODE = :" + SqlBind.AddP(sqlParams, filter.TREATMENT_CODE__EXACT) + " ";
                }
                if (!string.IsNullOrWhiteSpace(filter.PATIENT_CODE__EXACT))
                {
                    sql += " AND TREA.TDL_PATIENT_CODE = :" + SqlBind.AddP(sqlParams, filter.PATIENT_CODE__EXACT) + " ";
                }
                if (filter.OUT_TIME_TO.HasValue)
                {
                    sql += " AND TREA.OUT_TIME <= :" + SqlBind.AddP(sqlParams, filter.OUT_TIME_TO.Value) + " ";
                }
                if (filter.TREATMENT_IS_PAUSE.HasValue && filter.TREATMENT_IS_PAUSE.Value)
                {
                    sql += string.Format(" AND TREA.IS_PAUSE = {0} ", Constant.IS_TRUE);
                }
                if (filter.TREATMENT_IS_PAUSE.HasValue && !filter.TREATMENT_IS_PAUSE.Value)
                {
                    sql += string.Format(" AND (TREA.IS_PAUSE IS NULL OR TREA.IS_PAUSE <> {0}) ", Constant.IS_TRUE);
                }
                if (filter.TREATMENT_IS_ACTIVE.HasValue && filter.TREATMENT_IS_ACTIVE.Value)
                {
                    sql += string.Format(" AND TREA.IS_ACTIVE = {0} ", Constant.IS_TRUE);
                }
                if (filter.TREATMENT_IS_ACTIVE.HasValue && !filter.TREATMENT_IS_ACTIVE.Value)
                {
                    sql += string.Format(" AND (TREA.IS_ACTIVE IS NULL OR TREA.IS_ACTIVE <> {0}) ", Constant.IS_TRUE);
                }
                if (!string.IsNullOrWhiteSpace(filter.KEYWORD))
                {
                    //moi placeholder mot khoa rieng (bind theo vi tri), mau LIKE bind ca chuoi %...%
                    string keyWord = "%" + filter.KEYWORD.ToLower() + "%";
                    sql += " AND (lower(TREA.TREATMENT_CODE) LIKE :" + SqlBind.AddP(sqlParams, keyWord)
                        + " OR lower(TREA.TDL_PATIENT_NAME) LIKE :" + SqlBind.AddP(sqlParams, keyWord)
                        + " OR lower(TREA.TDL_PATIENT_CODE) LIKE :" + SqlBind.AddP(sqlParams, keyWord) + ")";
                }
                sql += " GROUP BY TREA.ID, TREA.TREATMENT_CODE, TREA.TDL_PATIENT_CODE, "
                    + "     TREA.TDL_PATIENT_NAME, TREA.TDL_PATIENT_DOB, TREA.TDL_PATIENT_IS_HAS_NOT_DAY_DOB, "
                    + "     TREA.TDL_PATIENT_GENDER_NAME,TREA.OUT_TIME";

                return DAOWorker.SqlDAO.GetSql<HisExpMestGroupByTreatmentSDO>(sql, sqlParams);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }

    public class ExpData
    {
        public long ID { get; set; }
        public string EXP_MEST_CODE { get; set; }
        public long EXP_MEST_TYPE_ID { get; set; }
        public string TDL_TREATMENT_CODE { get; set; }
    }

    public class ExpDetailData
    {
        public long ID { get; set; }
        public long EXP_MEST_ID { get; set; }
        public string EXP_MEST_CODE { get; set; }
        public long EXP_MEST_TYPE_ID { get; set; }
    }
}
