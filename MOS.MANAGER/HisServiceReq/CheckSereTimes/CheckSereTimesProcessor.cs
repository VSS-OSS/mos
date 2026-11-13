using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServ;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.CheckSereTimes
{
    class CheckSereTimesProcessor : BusinessBase
    {
        internal CheckSereTimesProcessor()
            : base()
        {
            this.Init();
        }

        internal CheckSereTimesProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
        }

        public bool Run(HisServiceReqCheckSereTimesSDO data)
        {
            bool result = false;

            try
            {
                bool valid = true;
                CheckSereTimesCheck checker = new CheckSereTimesCheck(param);
                valid = valid && checker.VerifyRequireField(data);

                if (valid)
                {
                    result = this.CheckSereTimesLoginName(data);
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

        internal bool CheckSereTimesLoginName(HisServiceReqCheckSereTimesSDO sdo)
        {
            bool valid = true;
            try
            {
                if (IsNotNullOrEmpty(sdo.Loginnames) && IsNotNullOrEmpty(sdo.SereTimes))
                {
                    List<HIS_EMPLOYEE> employees = HisEmployeeCFG.DATA.Where(o => sdo.Loginnames.Contains(o.LOGINNAME) && o.DO_NOT_ALLOW_SIMULTANEITY == Constant.IS_TRUE).ToList();
                    if (IsNotNullOrEmpty(employees))
                    {
                        List<string> listLoginnames = employees.Select(o => o.LOGINNAME).Distinct().ToList();
                        if (IsNotNullOrEmpty(listLoginnames))
                        {
                            List<long> serviceTypeIds = new List<long>(){
                                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__PT,
                                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__TT,
                                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__NS,
                                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__SA,
                                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__CDHA,
                                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__TDCN,
                                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__GPBL,
                                    };

                            //Bind theo ten + theo dung thu tu xuat hien trong cau sql, khong noi chuoi gia tri tu request vao sql
                            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                            StringBuilder sbSql = new StringBuilder();
                            //Nhanh 1: tai khoan la nguoi thuc hien y lenh
                            this.AppendSereServExtSql(sbSql, sqlParams, sdo, listLoginnames, serviceTypeIds, false);
                            sbSql.Append("UNION ");//thay cho OR
                            //Nhanh 2: tai khoan la thanh vien kip thuc hien dich vu
                            this.AppendSereServExtSql(sbSql, sqlParams, sdo, listLoginnames, serviceTypeIds, true);

                            LogSystem.Info("IsValidLoginName: " + sbSql.ToString());
                            List<HisSereServExtADO> ssExts = DAOWorker.SqlDAO.GetSql<HisSereServExtADO>(sbSql.ToString(), sqlParams);
                            if (IsNotNullOrEmpty(ssExts))
                            {
                                List<HIS_SERE_SERV> ss = new HisSereServGet().GetByIds(ssExts.Select(o => o.SERE_SERV_ID).Distinct().ToList());
                                //SERVICE_REQ_ID la nullable nen phai loc HasValue truoc khi lay Value
                                List<long> serviceReqIds = IsNotNullOrEmpty(ss) ? ss.Where(o => o.SERVICE_REQ_ID.HasValue).Select(o => o.SERVICE_REQ_ID.Value).Distinct().ToList() : null;
                                List<HIS_SERVICE_REQ> reqs = IsNotNullOrEmpty(serviceReqIds) ? new HisServiceReqGet().GetByIds(serviceReqIds) : null;
                                if (!IsNotNullOrEmpty(ss) || !IsNotNullOrEmpty(reqs))
                                {
                                    //Cau sql da tim thay ban ghi trung nhung khong doc duoc chi tiet de bao loi -> chan lai cho an toan
                                    LogSystem.Warn("CheckSereTimesLoginName: khong lay duoc HIS_SERE_SERV/HIS_SERVICE_REQ tuong ung voi ket qua cau sql.");
                                    param.HasException = true;
                                    return false;
                                }

                                List<string> messages = new List<string>();
                                foreach (var executeLoginname in listLoginnames)
                                {
                                    //Nhom theo loginname that su lam ban ghi bi trung (lay tu chinh cau sql), khong tra nguoc theo EXECUTE_LOGINNAME
                                    List<HisSereServExtADO> lstExtOfLoginname = ssExts.Where(o => o.MATCH_LOGINNAME == executeLoginname).ToList();
                                    if (!IsNotNullOrEmpty(lstExtOfLoginname)) continue;

                                    List<long> sereServIds = lstExtOfLoginname.Select(o => o.SERE_SERV_ID).Distinct().ToList();
                                    List<HIS_SERE_SERV> lstSereServOfLoginname = ss.Where(o => sereServIds.Contains(o.ID) && o.SERVICE_REQ_ID.HasValue).ToList();
                                    if (!IsNotNullOrEmpty(lstSereServOfLoginname)) continue;

                                    List<HIS_SERVICE_REQ> lstServiceReqsExecuteLoginName = reqs.Where(o => lstSereServOfLoginname.Any(s => s.SERVICE_REQ_ID.Value == o.ID)).ToList();
                                    int index = 1;

                                    foreach (var serviceReq in lstServiceReqsExecuteLoginName)
                                    {
                                        //Phai khai bao trong vong lap: de ngoai thi y lenh sau se an theo ket qua cua y lenh truoc va bao trung oan
                                        List<string> matchingTimes = new List<string>();
                                        List<string> sortedTimeRanges = new List<string>();

                                        List<HIS_SERE_SERV> lstHisSereServServiceReq = lstSereServOfLoginname.Where(o => o.SERVICE_REQ_ID.Value == serviceReq.ID).Distinct().ToList();
                                        List<HisSereServExtADO> lstSSExts = lstExtOfLoginname.Where(o => lstHisSereServServiceReq.Any(s => s.ID == o.SERE_SERV_ID)).OrderBy(ext => ext.BEGIN_TIME).ThenBy(ext => ext.END_TIME).ToList();
                                        List<string> serviceNames = IsNotNullOrEmpty(lstHisSereServServiceReq) ? lstHisSereServServiceReq.Select(o => o.TDL_SERVICE_NAME).Distinct().ToList() : new List<string>();

                                        foreach (var ext in lstSSExts)
                                        {
                                            if (!ext.BEGIN_TIME.HasValue) continue;
                                            long beginMin = ext.BEGIN_TIME.Value / 100;
                                            //END_TIME NULL thi BETWEEN cua cau sql cung khong khop -> bo qua cho dong bo
                                            if (!ext.END_TIME.HasValue) continue;
                                            long endMin = ext.END_TIME.Value / 100;
                                            foreach (var time in sdo.SereTimes)
                                            {
                                                long timeMin = time / 100;
                                                //Lay ca hai bien cho khop voi BETWEEN cua cau sql
                                                if (beginMin <= timeMin && timeMin <= endMin)
                                                {
                                                    matchingTimes.Add(Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(time));
                                                    // Lọc và sắp xếp các cặp BEGIN_TIME - END_TIME
                                                    string timeFomat = string.Format("{0} - {1}",
                                                        Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(ext.BEGIN_TIME.Value),
                                                        Inventec.Common.DateTime.Convert.TimeNumberToTimeStringWithoutSecond(ext.END_TIME.Value));
                                                    if (!string.IsNullOrWhiteSpace(timeFomat))
                                                    {
                                                        sortedTimeRanges.Add(timeFomat);
                                                    }
                                                }
                                            }
                                        }
                                        if (!IsNotNullOrEmpty(matchingTimes)) continue;

                                        string timeError = IsNotNullOrEmpty(sortedTimeRanges) ? string.Join(",", sortedTimeRanges.Distinct()) : "";
                                        if (index == 1)
                                        {
                                            string mess = string.Format(MOS.MANAGER.Base.MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.HisServiceReq_TaiKhoanTrongThoiGianCoThucHienDichVu, param.LanguageCode), executeLoginname);
                                            messages.Add(mess);
                                            index++;
                                        }
                                        //Mau cau: "Y lenh {0} dich vu {1}[{2}] trong thoi gian {3}" -> {0} la ma y lenh, {1} la ten dich vu
                                        string messErr = string.Format(MOS.MANAGER.Base.MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.HisServiceReq_TaiKhoanCoThucHienDichVuTrongThoiGian, param.LanguageCode), serviceReq.SERVICE_REQ_CODE, string.Join(",", serviceNames), timeError, String.Join(", ", matchingTimes.Distinct()));
                                        messages.Add(messErr);
                                    }
                                }
                                if (IsNotNullOrEmpty(messages))
                                {
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_TaiKhoanCoChiDinhYLenhTrongKhoangThoiGianGiaoVoiKhoangThoiGianThucHienDvuKhac, String.Join(" \n", messages));
                                    return false;
                                }

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                //Ham chan nghiep vu: co loi thi phai chan lai, khong duoc cho luu
                valid = false;
            }

            return valid;
        }

        /// <summary>
        /// Sinh mot nhanh cua cau sql tim dich vu dang chiem thoi gian cua tai khoan.
        /// byEkip = false: khop theo nguoi thuc hien y lenh. byEkip = true: khop theo thanh vien kip.
        /// Moi nhanh dung bo bind rieng vi bind duoc gan theo thu tu xuat hien trong cau sql.
        /// </summary>
        private void AppendSereServExtSql(StringBuilder sbSql, Dictionary<string, object> sqlParams, HisServiceReqCheckSereTimesSDO sdo, List<string> listLoginnames, List<long> serviceTypeIds, bool byEkip)
        {
            sbSql.Append("SELECT EXT.ID, EXT.BEGIN_TIME, EXT.END_TIME, EXT.TDL_SERVICE_REQ_ID, EXT.TDL_TREATMENT_ID, EXT.SERE_SERV_ID, ");
            sbSql.Append(byEkip ? "EU.LOGINNAME AS MATCH_LOGINNAME " : "SR.EXECUTE_LOGINNAME AS MATCH_LOGINNAME ");
            sbSql.Append("FROM HIS_SERE_SERV_EXT EXT ");
            sbSql.Append("JOIN HIS_SERE_SERV SS ON SS.ID = EXT.SERE_SERV_ID ");
            sbSql.Append("JOIN HIS_SERVICE SV ON SV.ID = SS.SERVICE_ID ");
            sbSql.Append("JOIN HIS_SERVICE_REQ SR ON SR.ID = SS.SERVICE_REQ_ID ");
            if (byEkip)
            {
                sbSql.Append("JOIN HIS_EKIP_USER EU ON EU.EKIP_ID = SS.EKIP_ID ");
            }
            sbSql.Append("WHERE 1 = 1 ");
            //Bo ban ghi da xoa / khong con hieu luc, neu khong se bao trung voi y lenh da huy
            sbSql.Append("AND (EXT.IS_DELETE IS NULL OR EXT.IS_DELETE = 0) AND (EXT.IS_ACTIVE IS NOT NULL AND EXT.IS_ACTIVE = 1) ");
            sbSql.Append("AND (SS.IS_DELETE IS NULL OR SS.IS_DELETE = 0) AND (SS.IS_ACTIVE IS NOT NULL AND SS.IS_ACTIVE = 1) ");
            sbSql.Append("AND (SR.IS_DELETE IS NULL OR SR.IS_DELETE = 0) AND (SR.IS_ACTIVE IS NOT NULL AND SR.IS_ACTIVE = 1) ");
            sbSql.AppendFormat("AND SS.TDL_SERVICE_TYPE_ID IN ({0}) ", string.Join(", ", serviceTypeIds));
            sbSql.Append("AND SS.IS_NO_EXECUTE IS NULL ");
            sbSql.Append("AND (SV.ALLOW_SIMULTANEITY IS NULL OR SV.ALLOW_SIMULTANEITY = 0) ");
            //NULL <> :p tra ve UNKNOWN nen ban ghi chua gan ho so se bi loai oan, phai bat rieng
            sbSql.Append("AND (SS.TDL_TREATMENT_ID IS NULL OR SS.TDL_TREATMENT_ID <> :" + SqlBind.AddP(sqlParams, sdo.TreatmentId) + ") ");

            List<string> loginnameBinds = new List<string>();
            foreach (var loginname in listLoginnames)
            {
                loginnameBinds.Add(":" + SqlBind.AddP(sqlParams, loginname));
            }
            sbSql.AppendFormat("AND {0} IN ({1}) ", byEkip ? "EU.LOGINNAME" : "SR.EXECUTE_LOGINNAME", string.Join(", ", loginnameBinds));

            // Điều kiện về thời gian [VIR_BEGIN_TIME_MIN <= Tn <= VIR_END_TIME_MIN]
            sbSql.Append("AND (");
            for (int i = 0; i < sdo.SereTimes.Count; i++)
            {
                if (i > 0)
                {
                    sbSql.Append(" OR ");
                }
                sbSql.AppendFormat(":{0} BETWEEN EXT.VIR_BEGIN_TIME_MIN AND EXT.VIR_END_TIME_MIN", SqlBind.AddP(sqlParams, sdo.SereTimes[i] / 100));
            }
            sbSql.Append(") ");
        }

        private void Rollback()
        {
        }
    }
}
