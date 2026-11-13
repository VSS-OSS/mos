using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisExecuteRole;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisService;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.UTILITY;

using System.Data;
using MOS.OracleUDT;
using MOS.DAO.Sql;
using Oracle.DataAccess.Client;
using System.Data;

namespace MOS.MANAGER.HisServiceReq.CheckSurgSimultaneily
{
    class CheckSurgSimultaneilyProcessor : BusinessBase
    {
        internal CheckSurgSimultaneilyProcessor()
            : base()
        {
            this.Init();
        }

        internal CheckSurgSimultaneilyProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
        }

        public bool Run(HisSurgServiceReqUpdateListSDO data)
        {
            bool result = false;

            try
            {
                bool valid = true;

                HIS_SERVICE_REQ serviceReq = null;
                HIS_TREATMENT treatment = null;
                List<HIS_SERE_SERV> sereServs = new List<HIS_SERE_SERV>();

                CheckSurgSimultaneilyCheck checker = new CheckSurgSimultaneilyCheck(param);
                HisSereServCheck ssChecker = new HisSereServCheck(param);
                HisServiceCheck svChecker = new HisServiceCheck(param);
                HisTreatmentCheck treatChecker = new HisTreatmentCheck(param);

                valid = valid && checker.VerifyRequireField(data);
                valid = valid && ssChecker.VerifyIds(data.SurgUpdateSDOs.Select(o => o.SereServId).Distinct().ToList(), sereServs);
                valid = valid && checker.IsValidServiceReq(sereServs, ref serviceReq);
                valid = valid && treatChecker.VerifyId(serviceReq.TREATMENT_ID, ref treatment);

                if (valid)
                {
                    var sereServIds = data.SurgUpdateSDOs.Select(o => o.SereServId).Distinct().ToList();
                    long currentServiceReqId = serviceReq.ID;

                    var options = new ParallelOptions
                    {
                        MaxDegreeOfParallelism = 10 // 🔒 giới hạn 10 luồng
                    };

                    bool check = true;
                    Parallel.ForEach(data.SurgUpdateSDOs, options, s =>
                    {
                        check = CheckConflig(s, treatment, sereServIds, currentServiceReqId) && check;
                    });

                    result = check;
                    if (IsNotNullOrEmpty(param.Messages))
                    {
                        string message = string.Join("\n", param.Messages);
                        param.Messages = new List<string>() { message };
                    }
                }
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                result = false;
            }

            return result;
        }

        public bool CheckConflig(SurgUpdateSDO surg, HIS_TREATMENT treatment, List<long> ids = null, long? currentServiceReqId = null)
        {
            bool result = true;
            List<CheckDataDto> args = new List<CheckDataDto>();
            if (IsNotNullOrEmpty(surg.EkipUsers))
            {
                foreach (var ek in surg.EkipUsers)
                {
                    CheckDataDto arg = new CheckDataDto { LOGINNAME = ek.LOGINNAME, SERE_SERV_ID = surg.SereServId, TREATMENT_ID = treatment.ID };
                    args.Add(arg);
                }
            }
            if (IsNotNullOrEmpty(ids) && ids.Count > 1)
            {
                foreach (var item in ids)
                {
                    CheckDataDto arg = new CheckDataDto { SERE_SERV_ID = item, TREATMENT_ID = treatment.ID };
                    args.Add(arg);
                }
            }

            ConflictResult conflictResult = CheckByPocedure(surg.SereServExt.BEGIN_TIME, surg.SereServExt.END_TIME, args, currentServiceReqId);
            if (IsNotNull(conflictResult) && (IsNotNullOrEmpty(conflictResult.SsDoctor) || IsNotNullOrEmpty(conflictResult.SsPatient)))
            {
                result = false;
                if (IsNotNullOrEmpty(conflictResult.SsPatient))
                {
                    processMesssPatient(surg.SereServExt.BEGIN_TIME, surg.SereServExt.END_TIME, conflictResult.SsPatient);
                }
                if (IsNotNullOrEmpty(conflictResult.SsDoctor))
                {
                    processMesssDoctor(surg.SereServExt.BEGIN_TIME, surg.SereServExt.END_TIME, conflictResult.SsDoctor);
                }
            }
            return result;
        }

        private ConflictResult CheckByPocedure(long? beginTime, long? endTime, List<CheckDataDto> arg, long? currentServiceReqId = null)
        {
            ConflictResult result = null;
            try
            {
                TReqRow[] tReqRowArray = new TReqRow[arg.Count];
                for (int i = 0; i < arg.Count; i++)
                {
                    tReqRowArray[i] = new TReqRow();
                    tReqRowArray[i].TREATMENT_ID = arg[i].TREATMENT_ID;
                    tReqRowArray[i].SERE_SERV_ID = arg[i].SERE_SERV_ID;
                    tReqRowArray[i].LOGINNAME = arg[i].LOGINNAME;
                }
                TtReqRow tr = new TtReqRow();
                tr.TReqRowArray = tReqRowArray;

                string storedSql = "PKG_CHECK_SIMULTANEITY.PRO_CHECK_CONFLIG_TIME_JSON";
                OracleParameter fromPar = new OracleParameter("P_FROM_TIME", OracleDbType.Int64, ParameterDirection.Input);
                fromPar.Value = (beginTime ?? 0) / 100;
                OracleParameter toPar = new OracleParameter("P_TO_TIME", OracleDbType.Int64, ParameterDirection.Input);
                toPar.Value = (endTime ?? 0) / 100;
                OracleParameter param = SqlExecuteUnmanaged.CreateCustomTypeArrayInputParameter<TtReqRow>("P_REQ_LIST", "HIS_RS.TT_REQ_ROW", tr, ParameterDirection.Input);
                OracleParameter curReqPar = new OracleParameter("P_CUR_SERVICE_REQ_ID", OracleDbType.Int64, ParameterDirection.Input);
                curReqPar.Value = currentServiceReqId.HasValue ? (object)currentServiceReqId.Value : DBNull.Value;
                OracleParameter patientPar = new OracleParameter("P_PATIENT_CONFLICT_CUR", OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter doctorPar = new OracleParameter("P_DOCTOR_CONFLICT_CUR", OracleDbType.RefCursor, ParameterDirection.Output);

                object resultHolder = null;

                if (DAOWorker.SqlDAO.ExecuteStoredUnmanagedNonQuery(OutputHandler, ref resultHolder, storedSql, fromPar, toPar, param, curReqPar, patientPar, doctorPar))
                {
                    result = (ConflictResult)resultHolder;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }

            return result;
        }

        private void OutputHandler(ref object resultHolder, Oracle.DataAccess.Client.OracleDataReader dataReader, params Oracle.DataAccess.Client.OracleParameter[] parameters)
        {
            try
            {
                List<long> ssPatient = new List<long>();
                List<CheckDataDto> ssDoctor = new List<CheckDataDto>();

                // Index 4: P_PATIENT_CONFLICT_CUR (sau khi thêm P_CUR_SERVICE_REQ_ID ở index 3)
                if (parameters[4].Value != null && parameters[4].Value != DBNull.Value)
                {
                    // LƯU Ý: Không dùng 'using' bên ngoài RefCursor nếu hàm Execute của bạn tự Dispose
                    var patientRef = (Oracle.DataAccess.Types.OracleRefCursor)parameters[4].Value;
                    using (var reader = patientRef.GetDataReader())
                    {
                        while (reader.Read())
                        {
                            ssPatient.Add(Convert.ToInt64(reader[0])); // Đọc theo index để an toàn
                        }
                    }
                }

                // Index 5: P_DOCTOR_CONFLICT_CUR
                if (parameters[5].Value != null && parameters[5].Value != DBNull.Value)
                {
                    var doctorRef = (Oracle.DataAccess.Types.OracleRefCursor)parameters[5].Value;
                    using (var reader = doctorRef.GetDataReader())
                    {
                        while (reader.Read())
                        {
                            ssDoctor.Add(new CheckDataDto
                            {
                                SERE_SERV_ID = Convert.ToInt64(reader["CONFLICT_SERE_SERV_ID"]),
                                LOGINNAME = reader["LOGINNAME"].ToString()
                            });
                        }
                    }
                }

                resultHolder = new ConflictResult { SsPatient = ssPatient, SsDoctor = ssDoctor };
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void OutputHandler(ref object resultHolder, params OracleParameter[] parameters)
        {
            try
            {
                List<long> ssPatient = new List<long>();
                List<CheckDataDto> ssDoctor = new List<CheckDataDto>();
                // Index 4: P_PATIENT_CONFLICT_CUR (sau khi thêm P_CUR_SERVICE_REQ_ID ở index 3)
                if (parameters[4] != null && parameters[4].Value != null && parameters[4].Value != DBNull.Value)
                {
                    // Đọc cursor bệnh nhân
                    using (var reader = ((Oracle.ManagedDataAccess.Types.OracleRefCursor)parameters[4].Value).GetDataReader())
                    {
                        while (reader.Read())
                        {
                            long id = Convert.ToInt64(reader["CONFLICT_SERE_SERV_ID"]);
                            ssPatient.Add(id);
                        }
                    }
                }
                // Index 5: P_DOCTOR_CONFLICT_CUR
                if (parameters[5] != null && parameters[5].Value != null && parameters[5].Value != DBNull.Value)
                {
                    // Đọc cursor bác sĩ
                    using (var reader = ((Oracle.ManagedDataAccess.Types.OracleRefCursor)parameters[5].Value).GetDataReader())
                    {
                        while (reader.Read())
                        {
                            CheckDataDto c = new CheckDataDto();
                            c.SERE_SERV_ID = Convert.ToInt64(reader["CONFLICT_SERE_SERV_ID"]);
                            c.LOGINNAME = reader["LOGINNAME"].ToString();
                            ssDoctor.Add(c);
                        }
                    }
                }
                resultHolder = new ConflictResult { SsPatient = ssPatient, SsDoctor = ssDoctor };
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void processMesssDoctor(long? beginTime, long? endTime, List<CheckDataDto> list)
        {
            if (!IsNotNullOrEmpty(list)) return;//không có thì bỏ qua

            List<HIS_SERE_SERV_EXT> totalSsExts = new HisSereServExtGet().GetBySereServIds(list.Select(s => s.SERE_SERV_ID).Distinct().ToList());
            if (!IsNotNullOrEmpty(totalSsExts)) return;//không có thì bỏ qua

            List<HIS_SERE_SERV> totalSs = new HisSereServGet().GetByIds(totalSsExts.Select(o => o.SERE_SERV_ID).Distinct().ToList());
            List<HIS_SERVICE_REQ> totalReqs = new HisServiceReqGet().GetByIds(totalSsExts.Select(o => o.TDL_SERVICE_REQ_ID.Value).Distinct().ToList());

            List<string> messages = new List<string>();
            var group = list.GroupBy(o => o.LOGINNAME).ToList();
            foreach (var item in group)
            {
                List<long> ssIds = item.Select(s => s.SERE_SERV_ID).ToList();
                List<string> serviceNames = new List<string>();
                List<HIS_SERE_SERV_EXT> ssExts = totalSsExts.Where(o => ssIds.Contains(o.SERE_SERV_ID)).ToList();
                List<HIS_SERE_SERV> ss = totalSs.Where(o => ssIds.Contains(o.ID)).ToList();
                List<HIS_SERVICE_REQ> reqs = totalReqs.Where(o => ss.Exists(e => e.SERVICE_REQ_ID == o.ID)).ToList();
                string beginTimeConvert = beginTime.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(beginTime.Value) : "";
                string endTimeConvert = endTime.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(endTime.Value) : "";
                string mess = string.Format(MOS.MANAGER.Base.MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.HisServiceReq_TrongKhoangTG, param.LanguageCode), item.Key, beginTimeConvert, endTimeConvert);
                messages.Add(mess);
                foreach (var req in reqs)
                {
                    List<HIS_SERE_SERV> lstSSServiceReq = IsNotNullOrEmpty(ss) ? ss.Where(o => o.SERVICE_REQ_ID == req.ID).ToList() : null;
                    // Lọc và sắp xếp các cặp BEGIN_TIME - END_TIME
                    var sortedTimeRanges = ssExts
                        .Where(o => lstSSServiceReq.Any(s => o.SERE_SERV_ID == s.ID))
                        .Select(ext => new
                        {
                            BEGIN_TIME = ext.BEGIN_TIME.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(ext.BEGIN_TIME.Value) : null,
                            END_TIME = ext.END_TIME.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(ext.END_TIME.Value) : null
                        }).Distinct()
                        .OrderBy(ext => ext.BEGIN_TIME)
                        .ThenBy(ext => ext.END_TIME)
                        .Select(ext => string.Format("{0}-{1}", ext.BEGIN_TIME, ext.END_TIME))
                        .ToList();
                    string serviceReqCodePatiName = string.Format("{0}({1})", req.SERVICE_REQ_CODE, req.TDL_PATIENT_NAME);
                    string time = IsNotNullOrEmpty(sortedTimeRanges) ? string.Join(",", sortedTimeRanges.Distinct()) : "";
                    serviceNames = lstSSServiceReq.Select(o => o.TDL_SERVICE_NAME).Distinct().ToList();

                    string reqInfo = string.Format("- Y lệnh {0} dịch vụ {1} [{2}] ", serviceReqCodePatiName, string.Join(",", serviceNames.Distinct()), time);
                    messages.Add(reqInfo);
                }
            }
            if (IsNotNullOrEmpty(messages))
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_TaiKhoanCoChiDinhYLenhTrongKhoangThoiGianGiaoVoiKhoangThoiGianThucHienDvuKhac, String.Join(" \n ", messages));
            }
        }

        private void processMesssPatient(long? beginTime, long? endTime, List<long> list)
        {
            if (!IsNotNullOrEmpty(list)) return;//không có thì bỏ qua

            List<string> serviceNames = new List<string>();
            List<string> reqCodes = new List<string>();
            List<string> timeRanges = new List<string>();
            List<HIS_SERE_SERV_EXT> ssExts = new HisSereServExtGet().GetBySereServIds(list.Distinct().ToList());
            List<HIS_SERE_SERV> ss = new HisSereServGet().GetByIds(ssExts.Select(o => o.SERE_SERV_ID).Distinct().ToList());
            List<HIS_SERVICE_REQ> reqs = new HisServiceReqGet().GetByIds(ss.Select(o => o.SERVICE_REQ_ID.Value).Distinct().ToList());
            foreach (var s in ss)
            {
                serviceNames.Add(s.TDL_SERVICE_NAME);
                var req = reqs.FirstOrDefault(o => o.ID == s.SERVICE_REQ_ID.Value);
                if (req != null)
                    reqCodes.Add(req.SERVICE_REQ_CODE);
            }
            // Lọc và sắp xếp các cặp BEGIN_TIME - END_TIME
            var sortedTimeRanges = ssExts
                .Select(ext => new
                {
                    BEGIN_TIME = ext.BEGIN_TIME.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(ext.BEGIN_TIME.Value) : null,
                    END_TIME = ext.END_TIME.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(ext.END_TIME.Value) : null
                }).Distinct()
                .OrderBy(ext => ext.BEGIN_TIME)
                .ThenBy(ext => ext.END_TIME)
                .Select(ext => string.Format("{0}-{1}", ext.BEGIN_TIME, ext.END_TIME))
                .ToList();

            string time = IsNotNullOrEmpty(sortedTimeRanges) ? string.Join(",", sortedTimeRanges.Distinct()) : "";

            string reqInfo = string.Format("{0} ({1}: {2})[{3}]", string.Join(",", serviceNames.Distinct()), MessageUtil.GetMessage(LibraryMessage.Message.Enum.Common_MaYLenh, param.LanguageCode), string.Join(",", reqCodes.Distinct()), time);

            string beginTimeConvert = beginTime.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(beginTime.Value) : "";
            string endTimeConvert = endTime.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(endTime.Value) : "";

            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_BenhNhanCoThucHienDVTrongThoiGian, reqInfo, beginTimeConvert, endTimeConvert);
        }

        public class CheckDataDto
        {
            public long TREATMENT_ID { get; set; }
            public long SERE_SERV_ID { get; set; }
            public string LOGINNAME { get; set; }
        }

        public class ConflictResult
        {
            public List<long> SsPatient { get; set; }
            public List<CheckDataDto> SsDoctor { get; set; }
        }

        private void Rollback()
        {
        }
    }
}
