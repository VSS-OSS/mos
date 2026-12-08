using Hl7.Fhir.Model;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.PACS.Fhir;
using MOS.UTILITY;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Pacs.PacsProcessor.PacsBackKhoa
{
    class PacsBackKhoaSendResultProcessor : BusinessBase
    {
        private FhirProcessor fhirProcessor;

        internal PacsBackKhoaSendResultProcessor()
            : base()
        {
        }

        internal PacsBackKhoaSendResultProcessor(CommonParam param)
            : base(param)
        {

        }

        internal bool SendResult()
        {
            bool result = false;
            try
            {
                if (PacsCFG.PACS_INTEGRATE_OPTION != (int)PacsIntegrateOption.PACS_BACH_KHOA)
                    return result;

                if (String.IsNullOrWhiteSpace(PacsCFG.FHIR_CONNECT_INFO))
                    throw new NullReferenceException("Cau hinh FHIR OPTION thieu thong tin");

                List<string> cfgs = PacsCFG.FHIR_CONNECT_INFO.Split('|').ToList();
                if (cfgs == null || cfgs.Count < 5)
                {
                    return false;
                    //throw new ArgumentNullException("Cau hinh FHIR OPTION thieu thong tin");
                }

                string uri = cfgs[0];
                string loginname = cfgs[1];
                string password = cfgs[2];
                string IsSend = "";
                if (cfgs.Count > 5)
                {
                    IsSend = cfgs[5];
                }

                if (IsSend != "1")
                {
                    return result;
                }

                if (String.IsNullOrWhiteSpace(uri) || String.IsNullOrWhiteSpace(loginname) || String.IsNullOrWhiteSpace(password))
                    throw new ArgumentNullException("Cau hinh FHIR OPTION thieu thong tin");

                fhirProcessor = new FhirProcessor(uri, loginname, password, Config.HisEmployeeCFG.DATA, Config.HisServiceCFG.DATA_VIEW, Config.HisMachineCFG.DATA, PacsCFG.INSTRUCTION_NOTE_OPTION);

                List<HIS_SERE_SERV_EXT> sereServExts = null;
                List<HIS_SERE_SERV> sereServs = null;
                List<HIS_TREATMENT> treatments = null;
                List<HIS_SERVICE_REQ> serviceReqs = null;
                GetData(ref sereServs, ref sereServExts, ref treatments, ref serviceReqs);

                if (IsNotNullOrEmpty(sereServExts) && IsNotNullOrEmpty(sereServs) && IsNotNullOrEmpty(treatments))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    foreach (var ext in sereServExts)
                    {
                        HIS_SERE_SERV ss = sereServs.FirstOrDefault(o => o.ID == ext.SERE_SERV_ID);
                        if (!IsNotNull(ss))
                            continue;

                        HIS_TREATMENT treatment = treatments.FirstOrDefault(o => o.ID == ss.TDL_TREATMENT_ID);
                        if (!IsNotNull(treatment))
                            continue;

                        HIS_SERVICE_REQ serviceReq = serviceReqs.FirstOrDefault(o => o.ID == ss.SERVICE_REQ_ID);
                        if (!IsNotNull(serviceReq))
                            continue;

                        V_HIS_ROOM reqRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == serviceReq.REQUEST_ROOM_ID);
                        string studyID = "";
                        bool sendSuccess = false;

                        if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.FILE)
                        {
                            sendSuccess = SendResultByFile(treatment, serviceReq, ss, reqRoom, ext);
                        }
                        else
                        {
                            sendSuccess = fhirProcessor.SendResult(treatment, serviceReq, ss, reqRoom, ext, ref studyID);
                        }

                        if (sendSuccess)
                        {
                            //studyID do PACS tra ve -> bind
                            string sql = "UPDATE HIS_SERE_SERV_EXT SET JSON_PRINT_ID = :" + SqlBind.AddP(sqlParams, "studyID:" + studyID) + " WHERE ID = :" + SqlBind.AddP(sqlParams, ext.ID);
                            sqls.Add(sql);
                        }
                        else
                        {
                            Inventec.Common.Logging.LogSystem.Warn(string.Format("Khong gui dc ket qua SERE_SERV_EXT_ID: {0} SERE_SERV_ID: {1} ", ext.ID, ss.ID));
                            Inventec.Common.Logging.LogAction.Warn(string.Format("Khong gui dc ket qua SERE_SERV_EXT_ID: {0} SERE_SERV_ID: {1} ", ext.ID, ss.ID));
                        }
                    }

                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        LogSystem.Warn("Update Status Pacs that bai sql: " + sqls.ToString());
                        LogAction.Warn("Update Status Pacs that bai sql: " + sqls.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, "", "", string.Format(". Kết quả: Thất bại. Nội dung: {0}", ex.ToString())).Run();
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogAction.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// Gui ket qua cua 1 dich vu sang he thong PACS Bach Khoa qua file (MOS.PACS.CONNECTION_TYPE = FILE)
        /// Dung khi goi truc tiep tu chuc nang tra ket qua CLS (khong cho job ReadResultFromPacs quet)
        /// Du lieu treatment/serviceReq/sereServ do ben goi truyen vao de khong phai truy van lai
        /// </summary>
        internal bool SendResultByFile(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ, HIS_SERE_SERV_EXT ext)
        {
            bool result = false;
            try
            {
                if (PacsCFG.PACS_INTEGRATE_OPTION != (int)PacsIntegrateOption.PACS_BACH_KHOA)
                    return result;

                if (PacsCFG.CONNECTION_TYPE != PacsConnectionType.FILE)
                    return result;

                if (!IsNotNull(treatment) || !IsNotNull(serviceReq) || !IsNotNull(sereServ) || !IsNotNull(ext))
                {
                    LogSystem.Warn("Thieu du lieu de gui ket qua sang PACS qua file. SERE_SERV_EXT_ID: " + (ext != null ? ext.ID + "" : "null"));
                    return result;
                }

                if (String.IsNullOrWhiteSpace(PacsCFG.FHIR_CONNECT_INFO))
                    throw new NullReferenceException("Cau hinh FHIR OPTION thieu thong tin");

                List<string> cfgs = PacsCFG.FHIR_CONNECT_INFO.Split('|').ToList();
                if (cfgs == null || cfgs.Count < 3)
                {
                    throw new ArgumentNullException("Cau hinh FHIR OPTION thieu thong tin");
                }

                string uri = cfgs[0];
                string loginname = cfgs[1];
                string password = cfgs[2];

                //gui qua file khong dung den uri/loginname/password
                //van khoi tao FhirProcessor de dung lai ham dung du lieu FHIR (SerializeResultToJson)
                fhirProcessor = new FhirProcessor(uri, loginname, password, Config.HisEmployeeCFG.DATA, Config.HisServiceCFG.DATA_VIEW, Config.HisMachineCFG.DATA, PacsCFG.INSTRUCTION_NOTE_OPTION);

                V_HIS_ROOM reqRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == serviceReq.REQUEST_ROOM_ID);

                result = this.SendResultByFile(treatment, serviceReq, sereServ, reqRoom, ext);
                if (!result)
                {
                    LogSystem.Warn(string.Format("Khong gui dc ket qua qua file SERE_SERV_EXT_ID: {0} SERE_SERV_ID: {1} ", ext.ID, sereServ.ID));
                }
            }
            catch (Exception ex)
            {
                result = false;
                LogSystem.Error(ex);
                LogAction.Error(ex);
            }
            return result;
        }

        private void GetData(ref List<HIS_SERE_SERV> sereServs, ref List<HIS_SERE_SERV_EXT> sereServExts, ref List<HIS_TREATMENT> treatments, ref List<HIS_SERVICE_REQ> serviceReqs)
        {
            try
            {
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                string sql = "SELECT * FROM HIS_SERE_SERV_EXT EXT WHERE EXT.JSON_PRINT_ID IS NULL AND CREATE_TIME >= :" + SqlBind.AddP(sqlParams, Convert.ToInt64(DateTime.Now.AddDays(-HisServiceReqCFG.INTEGRATE_SYSTEM_DAY_NUM_SYNC).ToString("yyyyMMdd") + "000000")) + " AND EXISTS (SELECT 1 FROM HIS_SERE_SERV SS WHERE EXT.SERE_SERV_ID = SS.ID AND SS.IS_DELETE = 0 AND SS.IS_SENT_EXT IS NULL AND SS.TDL_TREATMENT_ID IS NOT NULL AND EXISTS (SELECT 1 FROM HIS_SERVICE_REQ WHERE SS.SERVICE_REQ_ID = ID AND IS_SENT_EXT IS NULL AND PACS_STT_ID IS NULL AND PACS_STT_ID IS NULL AND ALLOW_SEND_PACS = 1))";

                sereServExts = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV_EXT>(sql, sqlParams);
                if (IsNotNullOrEmpty(sereServExts))
                {
                    Dictionary<string, object> ssPs = new Dictionary<string, object>();
                    string ssSql = "SELECT * FROM HIS_SERE_SERV WHERE " + SqlBind.AddIn(ssPs, "ID", sereServExts.Select(s => s.SERE_SERV_ID).ToList());
                    sereServs = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(ssSql, ssPs);

                    if (IsNotNullOrEmpty(sereServs))
                    {
                        Dictionary<string, object> treatPs = new Dictionary<string, object>();
                        string treatSql = "SELECT * FROM HIS_TREATMENT WHERE " + SqlBind.AddIn(treatPs, "ID", sereServs.Select(s => s.TDL_TREATMENT_ID ?? 0).Distinct().ToList());
                        treatments = DAOWorker.SqlDAO.GetSql<HIS_TREATMENT>(treatSql, treatPs);

                        Dictionary<string, object> reqPs = new Dictionary<string, object>();
                        string reqSql = "SELECT * FROM HIS_SERVICE_REQ WHERE " + SqlBind.AddIn(reqPs, "ID", sereServs.Select(s => s.SERVICE_REQ_ID ?? 0).Distinct().ToList());
                        serviceReqs = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ>(reqSql, reqPs);
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogAction.Error(ex);
            }
        }

        private bool SendResultByFile(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ, V_HIS_ROOM reqRoom, HIS_SERE_SERV_EXT ext)
        {
            try
            {
                V_HIS_ROOM exeRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == serviceReq.EXECUTE_ROOM_ID);
                if (exeRoom == null) return false;

                PacsFileAddress fileAdd = PacsCFG.PACS_FILE_ADDRESSES.FirstOrDefault(o => o.RoomCode == exeRoom.ROOM_CODE && (!String.IsNullOrWhiteSpace(o.SaveFolder) || !String.IsNullOrWhiteSpace(o.ResultFolder)));
                if (fileAdd == null)
                {
                    LogSystem.Warn("Phong xu ly khong co cau hinh dia chi file PACS: " + exeRoom.ROOM_CODE);
                    return false;
                }

                string jsonData = fhirProcessor.SerializeResultToJson(treatment, serviceReq, sereServ, reqRoom, ext);
                if (String.IsNullOrWhiteSpace(jsonData))
                {
                    LogSystem.Warn("Loi tao du lieu FHIR result SERE_SERV_ID: " + sereServ.ID);
                    return false;
                }
                string fileName = string.Format("POST_{0}.json", sereServ.ID);
                string folder = !String.IsNullOrWhiteSpace(fileAdd.ResultFolder) ? fileAdd.ResultFolder : fileAdd.SaveFolder;
                bool result = FileHandler.Write(fileAdd.Ip, fileAdd.User, fileAdd.Password, jsonData, fileName, folder, fileAdd.GetFileHandlerType());
                if (!result)
                {
                    new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format("SaveFolder: {0}. FileName: {1}. Kết quả gửi file: Thất bại.", folder, fileName))
                               .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                               .Run();
                }else
                {

                    new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format("SaveFolder: {0}. FileName: {1}. Kết quả gửi file: Thành công.", folder, fileName))
                                .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                                .Run();
                }
                return result;
            }
            catch (Exception ex)
            {
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, "", "", string.Format(". Kết quả: Thất bại. Nội dung: {0}", ex.ToString())).Run();
                LogSystem.Error(ex);
                return false;
            }
        }
    }
}
