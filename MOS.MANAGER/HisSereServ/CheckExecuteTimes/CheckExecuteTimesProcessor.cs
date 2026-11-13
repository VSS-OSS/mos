using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisEkipUser;
using MOS.MANAGER.HisServiceReq;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisSereServ.CheckExecuteTimes
{
    class CheckExecuteTimesProcessor : BusinessBase
    {
        internal CheckExecuteTimesProcessor()
            : base()
        {
            this.Init();
        }

        internal CheckExecuteTimesProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
        }

        public bool Run(HisSereServCheckExecuteTimesSDO data)
        {
            bool result = false;

            try
            {
                bool valid = true;
                CheckExecuteTimesCheck checker = new CheckExecuteTimesCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
                    result = this.CheckExecuteTimeLoginNames(data);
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

        //sua lai lay theo sql cho toi uu
        internal bool CheckExecuteTimeLoginNames(HisSereServCheckExecuteTimesSDO sdo)
        {
            bool valid = true;
            try
            {
                if (IsNotNullOrEmpty(sdo.Loginnames) && sdo.ExecuteTime != null)
                {
                    List<HIS_EMPLOYEE> employees = HisEmployeeCFG.DATA.Where(o => sdo.Loginnames.Contains(o.LOGINNAME) && o.DO_NOT_ALLOW_SIMULTANEITY == Constant.IS_TRUE).ToList();
                    if (IsNotNullOrEmpty(employees))
                    {
                        List<string> listLoginnames = employees.Select(o => o.LOGINNAME).Distinct().ToList();//danh sách B

                        Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                        StringBuilder sbSql = new StringBuilder("SELECT * FROM HIS_SERVICE_REQ ");
                        sbSql.AppendLine("WHERE 1 = 1 ");
                        sbSql.AppendLine("AND (IS_DELETE IS NULL OR IS_DELETE = 0) ");
                        sbSql.AppendLine("AND (IS_ACTIVE IS NOT NULL AND IS_ACTIVE = 1) ");
                        sbSql.Append("AND TREATMENT_ID <> :" + SqlBind.AddP(sqlParams, sdo.TreatmentId) + " ");
                        sbSql.Append("AND ( ");
                        int i = 0;						
                        foreach (var item in sdo.Loginnames)
                        {
                            if (i > 0) sbSql.Append(" OR "); // nối giữa các nhóm điều kiện
                            sbSql.AppendLine(" (");
                            //LoginName tu request -> bat buoc bind; BeginTime/EndTime dung chung 1 key trong cung method
                            sbSql.Append("(SERVICE_REQ_TYPE_ID = " + IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH + " AND EXECUTE_LOGINNAME = :" + SqlBind.AddP(sqlParams, item) + " AND START_TIME IS NOT NULL AND START_TIME BETWEEN :" + SqlBind.AddP(sqlParams, sdo.ExecuteTime.BeginTime) + " AND :" + SqlBind.AddP(sqlParams, sdo.ExecuteTime.EndTime) + ")");
                            sbSql.AppendLine(" OR ");
                            sbSql.Append(" (SERVICE_REQ_TYPE_ID <> " + IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH + "  AND REQUEST_LOGINNAME = :" + SqlBind.AddP(sqlParams, item) + " AND INTRUCTION_TIME BETWEEN :" + SqlBind.AddP(sqlParams, sdo.ExecuteTime.BeginTime) + " AND :" + SqlBind.AddP(sqlParams, sdo.ExecuteTime.EndTime) + ")");
                            sbSql.AppendLine(" ) ");
                            i++;
                        }
                        sbSql.Append(" ) ");
                        List<HIS_SERVICE_REQ> lstHisServiceReq = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ>(sbSql.ToString(), sqlParams);
                        if (IsNotNullOrEmpty(lstHisServiceReq))
                        {
                            string beginTime = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(sdo.ExecuteTime.BeginTime);
                            string endTime = Inventec.Common.DateTime.Convert.TimeNumberToTimeString(sdo.ExecuteTime.EndTime);
                            int index = 1;
                            List<string> messages = new List<string>();
                            foreach (var item in sdo.Loginnames)
                            {
                                //xu ly y lenh kham
                                List<HIS_SERVICE_REQ> lstHisServiceReqExecuteLoginName = lstHisServiceReq.Where(o => o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH && o.EXECUTE_LOGINNAME == item).ToList();
                                if (IsNotNullOrEmpty(lstHisServiceReqExecuteLoginName))
                                {
                                    List<string> serviceReqCodes = lstHisServiceReqExecuteLoginName.Select(o => o.SERVICE_REQ_CODE).ToList();
                                    var lstStartTime = lstHisServiceReqExecuteLoginName.OrderBy(o => o.START_TIME).Select(o => Inventec.Common.DateTime.Convert.TimeNumberToTimeString(o.START_TIME.Value)).Distinct().ToList();
                                    string intructionTime = IsNotNullOrEmpty(lstStartTime) ? string.Join(",", lstStartTime) : "";
                                    if (index == 1)
                                    {
                                        string mess = string.Format("Trong thời gian từ {0} đến {1}: ", beginTime, endTime);
                                        messages.Add(mess);
                                        index++;
                                    }
                                    string error = string.Format("- Tài khoản {0} có thực hiện y lệnh {1}[{2}] ", item, string.Join(",", serviceReqCodes), intructionTime);
                                    messages.Add(error);
                                }
                                //xu ly y lenh khac kham
                                List<HIS_SERVICE_REQ> lstHisServiceReqRequestLoginName = lstHisServiceReq.Where(o => o.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH && o.REQUEST_LOGINNAME == item).ToList();
                                if (IsNotNullOrEmpty(lstHisServiceReqRequestLoginName))
                                {
                                    List<string> serviceReqCodes = lstHisServiceReqRequestLoginName.Select(o => o.SERVICE_REQ_CODE).ToList();
                                    var lstStartTime = lstHisServiceReqRequestLoginName.OrderBy(o => o.INTRUCTION_TIME).Select(o => Inventec.Common.DateTime.Convert.TimeNumberToTimeString(o.INTRUCTION_TIME)).Distinct().ToList();
                                    string intructionTime = IsNotNullOrEmpty(lstStartTime) ? string.Join(",", lstStartTime) : "";
                                    if (index == 1)
                                    {
                                        string mess = string.Format("Trong thời gian từ {0} đến {1}: ", beginTime, endTime);
                                        messages.Add(mess);
                                        index++;
                                    }
                                    string error = string.Format("- Tài khoản {0} có chỉ định y lệnh {1}[{2}]. ", item, string.Join(",", serviceReqCodes), intructionTime);
                                    messages.Add(error);
                                }
                            }
                             if (IsNotNullOrEmpty(messages))
                             {
                                 MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_TaiKhoanCoChiDinhYLenhTrongKhoangThoiGianGiaoVoiKhoangThoiGianThucHienDvuKhac, String.Join(" \n ", messages));
                                 return false;
                             }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return valid;
        }

        private void Rollback()
        {
        }
    }
}
