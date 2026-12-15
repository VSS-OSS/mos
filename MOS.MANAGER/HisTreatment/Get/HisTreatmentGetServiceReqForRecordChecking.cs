using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Get
{
    /// <summary>
    /// Tra soat ho so benh an theo bac si chi dinh (viec 53180 - Cach 2).
    ///
    /// Lam y het HisTreatmentGetInfoForRecordChecking: mot cau SELECT tho cho tung bang,
    /// tra ve TOAN BO du lieu cua ca 7 nguon y lenh, khong quy doi loai van ban o server.
    /// Khac biet la dieu kien loc - theo nguoi tao y lenh va khoang thoi gian tren nhieu
    /// ho so, thay vi theo mot TREATMENT_ID.
    /// </summary>
    class HisTreatmentGetServiceReqForRecordChecking : GetBase
    {
        /// <summary>
        /// Nguong canh bao so dong tra ve. Vuot nguong thi ghi log Warn de con dau vet khi
        /// client bao API cham hoac tra ve qua nang.
        /// </summary>
        private const int ROW_COUNT_WARN_THRESHOLD = 20000;

        internal HisTreatmentGetServiceReqForRecordChecking()
            : base()
        {

        }

        internal HisTreatmentGetServiceReqForRecordChecking(CommonParam param)
            : base(param)
        {

        }

        internal HisServiceReqForRecordCheckingSDO Run(HisServiceReqForRecordCheckingFilter filter)
        {
            HisServiceReqForRecordCheckingSDO result = null;
            try
            {
                if (filter == null
                    || String.IsNullOrWhiteSpace(filter.REQUEST_LOGINNAME)
                    || !filter.FROM_TIME.HasValue
                    || !filter.TO_TIME.HasValue)
                {
                    LogSystem.Warn("REQUEST_LOGINNAME, FROM_TIME, TO_TIME la bat buoc:\n" + LogUtil.TraceData("Filter", filter));
                    return null;
                }

                LogSystem.Debug(LogUtil.TraceData("HisTreatmentGetServiceReqForRecordChecking.Filter", filter));

                string loginName = filter.REQUEST_LOGINNAME;
                long fromTime = filter.FROM_TIME.Value;
                long toTime = filter.TO_TIME.Value;

                // Chi join sang HIS_TREATMENT khi that su phai loc theo trang thai ho so.
                // Khong loc thi bo han join - voi 3 nguon qua _SUM la bo duoc 2 join moi cau.
                bool joinTreatment = filter.IS_END_TREATMENT.HasValue;
                string treatmentCond = !joinTreatment
                    ? ""
                    : (filter.IS_END_TREATMENT.Value
                        ? " AND TRE.OUT_TIME IS NOT NULL"
                        : " AND TRE.OUT_TIME IS NULL");

                result = new HisServiceReqForRecordCheckingSDO();

                // ===== 7 nguon y lenh =====

                // Lay moi trang thai y lenh, giong GetInfoForRecordChecking - man tra soat
                // can thay ca y lenh da hoan thanh de biet van ban da ky du hay chua.
                result.ServiceReqs = GetSqlWithLog<HIS_SERVICE_REQ>("ServiceReqs",
                    "SELECT SRE.* FROM HIS_SERVICE_REQ SRE"
                    + (joinTreatment ? " JOIN HIS_TREATMENT TRE ON TRE.ID = SRE.TREATMENT_ID" : "")
                    + " WHERE (SRE.IS_DELETE IS NULL OR SRE.IS_DELETE <> 1)"
                    + " AND (SRE.IS_NO_EXECUTE IS NULL OR SRE.IS_NO_EXECUTE <> 1)"
                    + " AND SRE.REQUEST_LOGINNAME = :param1"
                    + " AND SRE.INTRUCTION_TIME >= :param2"
                    + " AND SRE.INTRUCTION_TIME <= :param3"
                    + treatmentCond,
                    loginName, fromTime, toTime);

                result.Cares = GetSqlWithLog<HIS_CARE>("Cares",
                    "SELECT CAR.* FROM HIS_CARE CAR"
                    + (joinTreatment ? " JOIN HIS_TREATMENT TRE ON TRE.ID = CAR.TREATMENT_ID" : "")
                    + " WHERE (CAR.IS_DELETE IS NULL OR CAR.IS_DELETE <> 1)"
                    + " AND CAR.CREATOR = :param1"
                    + " AND CAR.CREATE_TIME >= :param2"
                    + " AND CAR.CREATE_TIME <= :param3"
                    + treatmentCond,
                    loginName, fromTime, toTime);

                result.Debates = GetSqlWithLog<HIS_DEBATE>("Debates",
                    "SELECT DEB.* FROM HIS_DEBATE DEB"
                    + (joinTreatment ? " JOIN HIS_TREATMENT TRE ON TRE.ID = DEB.TREATMENT_ID" : "")
                    + " WHERE (DEB.IS_DELETE IS NULL OR DEB.IS_DELETE <> 1)"
                    + " AND DEB.CREATOR = :param1"
                    + " AND DEB.CREATE_TIME >= :param2"
                    + " AND DEB.CREATE_TIME <= :param3"
                    + treatmentCond,
                    loginName, fromTime, toTime);

                result.Trackings = GetSqlWithLog<HIS_TRACKING>("Trackings",
                    "SELECT TRA.* FROM HIS_TRACKING TRA"
                    + (joinTreatment ? " JOIN HIS_TREATMENT TRE ON TRE.ID = TRA.TREATMENT_ID" : "")
                    + " WHERE (TRA.IS_DELETE IS NULL OR TRA.IS_DELETE <> 1)"
                    + " AND TRA.CREATOR = :param1"
                    + " AND TRA.CREATE_TIME >= :param2"
                    + " AND TRA.CREATE_TIME <= :param3"
                    + treatmentCond,
                    loginName, fromTime, toTime);

                // 3 nguon duoi khong co TREATMENT_ID. Khi khong loc theo trang thai ho so
                // thi khong can join _SUM o day - anh xa ve ho so lam o buoc _SUM ben duoi.
                result.Infusions = GetSqlWithLog<HIS_INFUSION>("Infusions",
                    "SELECT INF.* FROM HIS_INFUSION INF"
                    + (joinTreatment
                        ? " JOIN HIS_INFUSION_SUM INS ON INS.ID = INF.INFUSION_SUM_ID"
                          + " JOIN HIS_TREATMENT TRE ON TRE.ID = INS.TREATMENT_ID"
                        : "")
                    + " WHERE (INF.IS_DELETE IS NULL OR INF.IS_DELETE <> 1)"
                    + " AND INF.CREATOR = :param1"
                    + " AND INF.CREATE_TIME >= :param2"
                    + " AND INF.CREATE_TIME <= :param3"
                    + treatmentCond,
                    loginName, fromTime, toTime);

                result.MediReacts = GetSqlWithLog<HIS_MEDI_REACT>("MediReacts",
                    "SELECT MRE.* FROM HIS_MEDI_REACT MRE"
                    + (joinTreatment
                        ? " JOIN HIS_MEDI_REACT_SUM MRS ON MRS.ID = MRE.MEDI_REACT_SUM_ID"
                          + " JOIN HIS_TREATMENT TRE ON TRE.ID = MRS.TREATMENT_ID"
                        : "")
                    + " WHERE (MRE.IS_DELETE IS NULL OR MRE.IS_DELETE <> 1)"
                    + " AND MRE.CREATOR = :param1"
                    + " AND MRE.CREATE_TIME >= :param2"
                    + " AND MRE.CREATE_TIME <= :param3"
                    + treatmentCond,
                    loginName, fromTime, toTime);

                result.Transfusions = GetSqlWithLog<HIS_TRANSFUSION>("Transfusions",
                    "SELECT TRF.* FROM HIS_TRANSFUSION TRF"
                    + (joinTreatment
                        ? " JOIN HIS_TRANSFUSION_SUM TFS ON TFS.ID = TRF.TRANSFUSION_SUM_ID"
                          + " JOIN HIS_TREATMENT TRE ON TRE.ID = TFS.TREATMENT_ID"
                        : "")
                    + " WHERE (TRF.IS_DELETE IS NULL OR TRF.IS_DELETE <> 1)"
                    + " AND TRF.CREATOR = :param1"
                    + " AND TRF.CREATE_TIME >= :param2"
                    + " AND TRF.CREATE_TIME <= :param3"
                    + treatmentCond,
                    loginName, fromTime, toTime);

                // ===== 3 bang _SUM: duong noi tu 3 nguon tren ve HIS_TREATMENT =====

                result.InfusionSums = GetSums<HIS_INFUSION_SUM>("InfusionSums", "HIS_INFUSION_SUM",
                    GetDistinctIds(result.Infusions, o => o.INFUSION_SUM_ID));

                result.MediReactSums = GetSums<HIS_MEDI_REACT_SUM>("MediReactSums", "HIS_MEDI_REACT_SUM",
                    GetDistinctIds(result.MediReacts, o => o.MEDI_REACT_SUM_ID));

                result.TransfusionSums = GetSums<HIS_TRANSFUSION_SUM>("TransfusionSums", "HIS_TRANSFUSION_SUM",
                    GetDistinctIds(result.Transfusions, o => o.TRANSFUSION_SUM_ID));

                // ===== Ho so cua toan bo y lenh tim duoc =====

                result.Treatments = GetTreatments(result);

                LogTotal(result);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = null;
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Nap ho so cua toan bo y lenh tim duoc. TREATMENT_ID lay tu HIS_SERVICE_REQ,
        /// HIS_CARE, HIS_DEBATE, HIS_TRACKING va tu 3 danh sach _SUM.
        /// </summary>
        private List<HIS_TREATMENT> GetTreatments(HisServiceReqForRecordCheckingSDO data)
        {
            List<long> treatmentIds = new List<long>();

            AddIds(treatmentIds, data.ServiceReqs, o => o.TREATMENT_ID);
            AddIds(treatmentIds, data.Cares, o => o.TREATMENT_ID);
            AddIds(treatmentIds, data.Debates, o => o.TREATMENT_ID);
            AddIds(treatmentIds, data.Trackings, o => o.TREATMENT_ID);
            AddIds(treatmentIds, data.InfusionSums, o => o.TREATMENT_ID);
            AddIds(treatmentIds, data.MediReactSums, o => o.TREATMENT_ID);
            AddIds(treatmentIds, data.TransfusionSums, o => o.TREATMENT_ID);

            treatmentIds = treatmentIds.Distinct().ToList();

            if (treatmentIds.Count == 0)
            {
                return new List<HIS_TREATMENT>();
            }

            // SqlBind.AddIn tu tach thanh nhieu menh de IN khi vuot 1000 phan tu.
            Dictionary<string, object> ps = new Dictionary<string, object>();
            string sql = "SELECT TRE.* FROM HIS_TREATMENT TRE WHERE " + SqlBind.AddIn(ps, "TRE.ID", treatmentIds);

            return GetSqlWithLog<HIS_TREATMENT>("Treatments", sql, ps);
        }

        /// <summary>
        /// Nap cac dong _SUM theo danh sach ID da thu thap tu bang chi tiet.
        /// Client dung TREATMENT_ID cua chung de biet y lenh thuoc ho so nao.
        /// </summary>
        private List<T> GetSums<T>(string name, string tableName, List<long> ids)
        {
            if (ids.Count == 0)
            {
                return new List<T>();
            }

            Dictionary<string, object> ps = new Dictionary<string, object>();
            string sql = String.Format("SELECT SUMT.* FROM {0} SUMT WHERE ", tableName) + SqlBind.AddIn(ps, "SUMT.ID", ids);

            return GetSqlWithLog<T>(name, sql, ps);
        }

        /// <summary>
        /// Ghi log cau SQL da gen kem tham so roi goi GetSql.
        /// Moi cau chi dung :param1..:paramN mot lan nen khong phu thuoc BindByName.
        /// </summary>
        private List<T> GetSqlWithLog<T>(string name, string sql, params object[] sqlParams)
        {
            LogSystem.Debug(LogUtil.TraceData(
                "HisTreatmentGetServiceReqForRecordChecking.sql." + name, sql));

            if (sqlParams != null && sqlParams.Length > 0)
            {
                LogSystem.Debug(LogUtil.TraceData(
                    "HisTreatmentGetServiceReqForRecordChecking.sqlParams." + name,
                    BuildParamLog(sqlParams)));
            }

            List<T> result = DAOWorker.SqlDAO.GetSql<T>(sql, sqlParams);
            if (result == null)
            {
                result = new List<T>();
            }

            LogSystem.Debug(String.Format(
                "HisTreatmentGetServiceReqForRecordChecking.rows.{0} = {1}", name, result.Count));

            return result;
        }

        /// <summary>
        /// Ban Dictionary (bind IN-list qua SqlBind.AddIn): ghi log cau SQL + tham so roi goi GetSql(sql, ps).
        /// </summary>
        private List<T> GetSqlWithLog<T>(string name, string sql, Dictionary<string, object> ps)
        {
            LogSystem.Debug(LogUtil.TraceData(
                "HisTreatmentGetServiceReqForRecordChecking.sql." + name, sql));
            if (ps != null && ps.Count > 0)
            {
                LogSystem.Debug(LogUtil.TraceData(
                    "HisTreatmentGetServiceReqForRecordChecking.sqlParams." + name, ps.Count + " bind"));
            }

            List<T> result = DAOWorker.SqlDAO.GetSql<T>(sql, ps);
            if (result == null)
            {
                result = new List<T>();
            }

            LogSystem.Debug(String.Format(
                "HisTreatmentGetServiceReqForRecordChecking.rows.{0} = {1}", name, result.Count));

            return result;
        }

        /// <summary>
        /// Ghep tham so thanh chuoi doc duoc de doi chieu voi :paramN trong cau SQL da log.
        /// Chi dung cho muc dich ghi log.
        /// </summary>
        private string BuildParamLog(object[] sqlParams)
        {
            StringBuilder result = new StringBuilder();
            try
            {
                for (int i = 0; i < sqlParams.Length; i++)
                {
                    if (i > 0)
                    {
                        result.Append(" | ");
                    }
                    result.Append(":param").Append(i + 1).Append(" = ")
                          .Append(sqlParams[i] == null ? "NULL" : sqlParams[i].ToString());
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
            return result.ToString();
        }

        private void LogTotal(HisServiceReqForRecordCheckingSDO data)
        {
            int total = Count(data.ServiceReqs) + Count(data.Cares) + Count(data.Debates)
                + Count(data.Trackings) + Count(data.Infusions) + Count(data.MediReacts)
                + Count(data.Transfusions);

            string summary = String.Format("HisTreatmentGetServiceReqForRecordChecking: "
                + "tong {0} y lenh. Treatments={1}, ServiceReqs={2}, Cares={3}, Debates={4}, "
                + "Trackings={5}, Infusions={6}, MediReacts={7}, Transfusions={8}",
                total, Count(data.Treatments), Count(data.ServiceReqs), Count(data.Cares),
                Count(data.Debates), Count(data.Trackings), Count(data.Infusions),
                Count(data.MediReacts), Count(data.Transfusions));

            if (total > ROW_COUNT_WARN_THRESHOLD)
            {
                LogSystem.Warn(summary + ". Vuot nguong " + ROW_COUNT_WARN_THRESHOLD
                    + " - can thu hep khoang thoi gian tra soat.");
            }
            else
            {
                LogSystem.Debug(summary);
            }
        }

        private List<long> GetDistinctIds<T>(List<T> source, Func<T, long> selector)
        {
            if (source == null || source.Count == 0)
            {
                return new List<long>();
            }
            return source.Select(selector).Distinct().ToList();
        }

        private void AddIds<T>(List<long> target, List<T> source, Func<T, long> selector)
        {
            if (source == null || source.Count == 0)
            {
                return;
            }
            target.AddRange(source.Select(selector));
        }

        private int Count<T>(List<T> source)
        {
            return source == null ? 0 : source.Count;
        }
    }
}
