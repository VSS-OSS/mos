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

namespace MOS.MANAGER.HisServiceReq.CheckAssignSimultaneity
{
    class CheckAssignSimultaneityProcessor : BusinessBase
    {
        internal CheckAssignSimultaneityProcessor()
            : base()
        {
            this.Init();
        }

        internal CheckAssignSimultaneityProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
        }

        public bool Run(HisServiceReqCheckAssignSimultaneitySDO data)
        {
            bool result = false;

            try
            {
                bool valid = true;
                CheckAssignSimultaneityCheck checker = new CheckAssignSimultaneityCheck(param);
                valid = valid && checker.VerifyRequireField(data);

                if (valid)
                {
                    List<HIS_EMPLOYEE> lstEmployee = HisEmployeeCFG.DATA.Where(o => data.CheckInfos.Any(c => c.LoginName == o.LOGINNAME) && o.DO_NOT_ALLOW_SIMULTANEITY == Constant.IS_TRUE).ToList();
                    if (IsNotNullOrEmpty(lstEmployee))
                        return CheckInfor(data);
                    result = true;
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

        internal bool CheckInfor(HisServiceReqCheckAssignSimultaneitySDO data)
        {
            bool result = true;

            try
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                StringBuilder sbSql = new StringBuilder("SELECT * FROM HIS_SERVICE_REQ ");
                sbSql.AppendLine("WHERE 1 = 1 ");
                sbSql.AppendLine("AND (IS_DELETE IS NULL OR IS_DELETE = 0) ");
                sbSql.AppendLine("AND (IS_ACTIVE IS NOT NULL AND IS_ACTIVE = 1) ");
                sbSql.Append("AND TREATMENT_ID <> :" + SqlBind.AddP(sqlParams, data.TreatmentId) + " ");
                sbSql.Append("AND ( ");
                int i = 0;
                foreach (var item in data.CheckInfos)
                {
                    if (i > 0) sbSql.Append(" OR "); // nối giữa các nhóm điều kiện
                    sbSql.AppendLine(" (");
                    //IN-list thoi gian la so noi bo (da tinh toan) giu inline; LoginName tu request -> bat buoc bind
                    string timesIn = string.Join(",", item.CheckTimes.Select(o => (o / 100) * 100));
                    sbSql.Append("(SERVICE_REQ_TYPE_ID = " + IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH + " AND EXECUTE_LOGINNAME = :" + SqlBind.AddP(sqlParams, item.LoginName) + " AND VIR_START_TIME_MIN IN (" + timesIn + "))");
                    sbSql.AppendLine(" OR ");
                    sbSql.Append(" (SERVICE_REQ_TYPE_ID <> " + IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH + " AND REQUEST_LOGINNAME = :" + SqlBind.AddP(sqlParams, item.LoginName) + " AND VIR_INTRUCTION_TIME_MIN IN (" + timesIn + "))");
                    sbSql.AppendLine(" )");

                    i++;
                }
                sbSql.Append(" ) ");
                List<HIS_SERVICE_REQ> lstHisServiceReq = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ>(sbSql.ToString(), sqlParams);
                if (IsNotNullOrEmpty(lstHisServiceReq))
                {
                    List<string> messages = new List<string>();
                    foreach (var item in data.CheckInfos.Select(o => o.LoginName).Distinct().ToList())
                    {
                        //xu ly y lenh kham
                        List<HIS_SERVICE_REQ> lstHisServiceReqExecuteLoginName = lstHisServiceReq.Where(o => o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH && o.EXECUTE_LOGINNAME == item).ToList();
                        if (IsNotNullOrEmpty(lstHisServiceReqExecuteLoginName))
                        {
                            List<string> serviceReqCodes = lstHisServiceReqExecuteLoginName.Select(o => o.SERVICE_REQ_CODE).ToList();
                            var lstStartTime = lstHisServiceReqExecuteLoginName.OrderBy(o => o.START_TIME).Select(o => Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond((o.START_TIME.Value / 100) * 100)).Distinct().ToList();
                            string startTime = IsNotNullOrEmpty(lstStartTime) ? string.Join(",", lstStartTime) : "";
                            string mess = string.Format(MOS.MANAGER.Base.MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.HisServiceReq_TaiKhoanCoXuLyYLenhTrongKhoangThoiGian, param.LanguageCode), item, string.Join(", ", lstHisServiceReqExecuteLoginName.Select(o => o.SERVICE_REQ_CODE)), startTime);
                            messages.Add(mess);

                        }
                        //xu ly y lenh khac kham
                        List<HIS_SERVICE_REQ> lstHisServiceReqRequestLoginName = lstHisServiceReq.Where(o => o.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH && o.REQUEST_LOGINNAME == item).ToList();
                        if (IsNotNullOrEmpty(lstHisServiceReqRequestLoginName))
                        {
                            List<string> serviceReqCodes = lstHisServiceReqRequestLoginName.Select(o => o.SERVICE_REQ_CODE).ToList();
                            var lstIntructionTime = lstHisServiceReqRequestLoginName.OrderBy(o => o.INTRUCTION_TIME).Select(o => Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond((o.INTRUCTION_TIME / 100) * 100)).Distinct().ToList();
                            string intructionTime = IsNotNullOrEmpty(lstIntructionTime) ? string.Join(",", lstIntructionTime) : "";

                            string mess = string.Format(MOS.MANAGER.Base.MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.HisServiceReq_TaiKhoanCoChiDinhYLenhTrongKhoangThoiGian, param.LanguageCode), item, string.Join(", ", lstHisServiceReqRequestLoginName.Select(o => o.SERVICE_REQ_CODE)), intructionTime);
                            messages.Add(mess);
                        }
                    }
                    if (IsNotNullOrEmpty(messages))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_TaiKhoanCoChiDinhYLenhTrongKhoangThoiGianGiaoVoiKhoangThoiGianThucHienDvuKhac, String.Join("\n", messages));
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }

            return result;
        }

        private void Rollback()
        {
        }
    }
}
