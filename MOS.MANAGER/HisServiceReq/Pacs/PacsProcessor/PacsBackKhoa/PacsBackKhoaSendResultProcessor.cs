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
                if (PacsCFG.PACS_INTEGRATE_OPTION != 3)
                {
                    return result;
                }
                if (string.IsNullOrWhiteSpace(PacsCFG.FHIR_CONNECT_INFO))
                {
                    throw new NullReferenceException("Cau hinh FHIR OPTION thieu thong tin");
                }
                List<string> list = PacsCFG.FHIR_CONNECT_INFO.Split('|').ToList();
                if (list == null || list.Count < 5)
                {
                    return false;
                }
                string text = list[0];
                string text2 = list[1];
                string text3 = list[2];
                string text4 = "";
                if (list.Count > 5)
                {
                    text4 = list[5];
                }
                if (text4 != "1")
                {
                    return result;
                }
                if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(text2) || string.IsNullOrWhiteSpace(text3))
                {
                    throw new ArgumentNullException("Cau hinh FHIR OPTION thieu thong tin");
                }
                fhirProcessor = new FhirProcessor(text, text2, text3, HisEmployeeCFG.DATA, HisServiceCFG.DATA_VIEW, HisMachineCFG.DATA, PacsCFG.INSTRUCTION_NOTE_OPTION);
                List<HIS_SERE_SERV_EXT> sereServExts = null;
                List<HIS_SERE_SERV> sereServs = null;
                List<HIS_TREATMENT> treatments = null;
                List<HIS_SERVICE_REQ> serviceReqs = null;
                GetData(ref sereServs, ref sereServExts, ref treatments, ref serviceReqs);
                if (IsNotNullOrEmpty(sereServExts) && IsNotNullOrEmpty(sereServs) && IsNotNullOrEmpty(treatments))
                {
                    List<string> list2 = new List<string>();
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    foreach (HIS_SERE_SERV_EXT ext in sereServExts)
                    {
                        HIS_SERE_SERV ss = sereServs.FirstOrDefault((HIS_SERE_SERV o) => o.ID == ext.SERE_SERV_ID);
                        if (!IsNotNull(ss))
                        {
                            continue;
                        }
                        HIS_TREATMENT hIS_TREATMENT = treatments.FirstOrDefault((HIS_TREATMENT o) => o.ID == ss.TDL_TREATMENT_ID);
                        if (!IsNotNull(hIS_TREATMENT))
                        {
                            continue;
                        }
                        HIS_SERVICE_REQ serviceReq = serviceReqs.FirstOrDefault((HIS_SERVICE_REQ o) => o.ID == ss.SERVICE_REQ_ID);
                        if (IsNotNull(serviceReq))
                        {
                            V_HIS_ROOM v_HIS_ROOM = HisRoomCFG.DATA.FirstOrDefault((V_HIS_ROOM o) => o.ID == serviceReq.REQUEST_ROOM_ID);
                            string studyID = "";
                            bool flag = false;
                            if ((PacsCFG.CONNECTION_TYPE != PacsConnectionType.FILE) ? fhirProcessor.SendResult(hIS_TREATMENT, serviceReq, ss, v_HIS_ROOM, ext, ref studyID) : SendResultByFile(hIS_TREATMENT, serviceReq, ss, v_HIS_ROOM, ext))
                            {
                                string item = "UPDATE HIS_SERE_SERV_EXT SET JSON_PRINT_ID = :" + SqlBind.AddP(dictionary, "studyID:" + studyID) + " WHERE ID = :" + SqlBind.AddP(dictionary, ext.ID);
                                list2.Add(item);
                            }
                            else
                            {
                                LogSystem.Warn($"Khong gui dc ket qua SERE_SERV_EXT_ID: {ext.ID} SERE_SERV_ID: {ss.ID} ");
                                LogAction.Warn($"Khong gui dc ket qua SERE_SERV_EXT_ID: {ext.ID} SERE_SERV_ID: {ss.ID} ");
                            }
                        }
                    }
                    if (!DAOWorker.SqlDAO.Execute(list2, dictionary))
                    {
                        LogSystem.Warn("Update Status Pacs that bai sql: " + list2.ToString());
                        LogAction.Warn("Update Status Pacs that bai sql: " + list2.ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, "", "", $". Kết quả: Thất bại. Nội dung: {ex.ToString()}").Run();
                result = false;
                LogSystem.Error(ex);
                LogAction.Error(ex);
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
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                string sql = "SELECT * FROM HIS_SERE_SERV_EXT EXT WHERE EXT.JSON_PRINT_ID IS NULL AND CREATE_TIME >= :" + SqlBind.AddP(dictionary, Convert.ToInt64(DateTime.Now.AddDays(-HisServiceReqCFG.INTEGRATE_SYSTEM_DAY_NUM_SYNC).ToString("yyyyMMdd") + "000000")) + " AND EXISTS (SELECT 1 FROM HIS_SERE_SERV SS WHERE EXT.SERE_SERV_ID = SS.ID AND SS.IS_DELETE = 0 AND SS.IS_SENT_EXT IS NULL AND SS.TDL_TREATMENT_ID IS NOT NULL AND EXISTS (SELECT 1 FROM HIS_SERVICE_REQ WHERE SS.SERVICE_REQ_ID = ID AND IS_SENT_EXT IS NULL AND PACS_STT_ID IS NULL AND PACS_STT_ID IS NULL AND ALLOW_SEND_PACS = 1))";
                sereServExts = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV_EXT>(sql, dictionary);
                if (!IsNotNullOrEmpty(sereServExts))
                {
                    return;
                }
                string query = "SELECT * FROM HIS_SERE_SERV WHERE %IN_CLAUSE%";
                query = DAOWorker.SqlDAO.AddInClause(sereServExts.Select((HIS_SERE_SERV_EXT s) => s.SERE_SERV_ID).ToList(), query, "ID");
                sereServs = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(query, new object[0]);
                if (IsNotNullOrEmpty(sereServs))
                {
                    string query2 = "SELECT * FROM HIS_TREATMENT WHERE %IN_CLAUSE%";
                    query2 = DAOWorker.SqlDAO.AddInClause(sereServs.Select((HIS_SERE_SERV s) => s.TDL_TREATMENT_ID.GetValueOrDefault()).Distinct().ToList(), query2, "ID");
                    treatments = DAOWorker.SqlDAO.GetSql<HIS_TREATMENT>(query2, new object[0]);
                    string query3 = "SELECT * FROM HIS_SERVICE_REQ WHERE %IN_CLAUSE%";
                    query3 = DAOWorker.SqlDAO.AddInClause(sereServs.Select((HIS_SERE_SERV s) => s.SERVICE_REQ_ID.GetValueOrDefault()).Distinct().ToList(), query3, "ID");
                    serviceReqs = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ>(query3, new object[0]);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogAction.Error(ex);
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
