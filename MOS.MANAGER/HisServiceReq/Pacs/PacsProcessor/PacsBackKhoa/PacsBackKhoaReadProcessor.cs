using EMR.TDO;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EmrIntegrate;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisServiceReq.Pacs.PacsUpdateResult;
using MOS.MANAGER.HisServiceReq.Update.Finish;
using MOS.MANAGER.HisServiceReq.Update.Status;
using MOS.MANAGER.HisTreatment;
using MOS.PACS.Fhir;
using MOS.UTILITY;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Inventec.Common.DateTime;
using Inventec.Common.String;
using MOS.LibraryBug;
using MOS.LibraryMessage;
using MOS.MANAGER.Base.IntegrationError;

namespace MOS.MANAGER.HisServiceReq.Pacs.PacsProcessor.PacsBackKhoa
{
    class PacsBackKhoaReadProcessor : BusinessBase, IPacsReadProcessor
    {
        private HisSereServExtUpdate hisSereServExtUpdate;
        private HisSereServExtCreate hisSereServExtCreate;
        private HisServiceReqUpdateFinish hisServiceReqUpdateFinish;
        private HisServiceReqUpdateStart hisServiceReqUpdateStart;
        private FhirProcessor fhirProcessor;

        internal PacsBackKhoaReadProcessor()
            : base()
        {
        }

        internal PacsBackKhoaReadProcessor(CommonParam param)
            : base(param)
        {

        }

        bool IPacsReadProcessor.ReadResult()
        {
            bool result = false;
            try
            {
                if (!String.IsNullOrWhiteSpace(PacsCFG.FHIR_CONNECT_INFO))
                {
                    List<string> cfgs = PacsCFG.FHIR_CONNECT_INFO.Split('|').ToList();
                    if (cfgs == null || cfgs.Count < 3)
                    {
                        throw new ArgumentNullException("Cau hinh FHIR OPTION thieu thong tin");
                    }

                    string uri = cfgs[0];
                    string loginname = cfgs[1];
                    string password = cfgs[2];
                    string getServiceTime = "";
                    string createPDF = "";
                    if (cfgs.Count > 4)
                    {
                        getServiceTime = cfgs[4];
                    }
                    if (cfgs.Count > 6)
                    {
                        createPDF = cfgs[6];
                    }

                    if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.FILE)
                    {
                        ReadResultByFile(getServiceTime, createPDF);
                    }
                    else
                    {
                        if (String.IsNullOrWhiteSpace(uri) || String.IsNullOrWhiteSpace(loginname) || String.IsNullOrWhiteSpace(password))
                            throw new ArgumentNullException("Cau hinh FHIR OPTION thieu thong tin");

                        fhirProcessor = new FhirProcessor(uri, loginname, password, Config.HisEmployeeCFG.DATA, Config.HisServiceCFG.DATA_VIEW, Config.HisMachineCFG.DATA, PacsCFG.INSTRUCTION_NOTE_OPTION);

                        List<HIS_SERE_SERV> sereServs = null;
                        List<HIS_SERVICE_REQ> serviceReqs = null;
                        List<HIS_TREATMENT> treatments = null;
                        GetData(ref sereServs, ref serviceReqs, ref treatments);

                        if (IsNotNullOrEmpty(sereServs))
                        {
                            foreach (var sereserv in sereServs)
                            {
                                if (sereserv.IS_DELETE == Constant.IS_TRUE)
                                    continue;

                                HIS_SERVICE_REQ serviceReq = serviceReqs.FirstOrDefault(o => o.ID == sereserv.SERVICE_REQ_ID);
                                if (!IsNotNull(serviceReq) || serviceReq.PACS_STT_ID == PacsCFG.PACS_STT_ID_RESULT)
                                    continue;
                                HIS_TREATMENT treatment = IsNotNullOrEmpty(treatments) ? treatments.FirstOrDefault(o => o.ID == sereserv.TDL_TREATMENT_ID) : null;

                                MOS.PACS.Fhir.PacsReceivedData dataResult = fhirProcessor.GetResult(sereserv.ID);
                                if (dataResult != null)
                                {
                                    UpdateReult(dataResult, sereserv, serviceReq, treatment, getServiceTime, createPDF);
                                }
                                else
                                {
                                    Inventec.Common.Logging.LogSystem.Warn("Khong co thong tin ket qua cua dv " + sereserv.ID);
                                    Inventec.Common.Logging.LogAction.Warn("Khong co thong tin ket qua cua dv " + sereserv.ID);
                                }
                            }
                        }
                    }
                }
                result = true;
            }
            catch (Exception ex)
            {
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, "", "", string.Format(". Kết quả: Thất bại. Nội dung: {0}", ex.ToString())).Run();
                LogSystem.Error(ex);
                LogAction.Error(ex);
                result = false;
            }
            return result;
        }

        private void ReadResultByFile(string getServiceTime, string createPDF)
        {
            try
            {
                foreach (PacsFileAddress pACS_FILE_ADDRESS in PacsCFG.PACS_FILE_ADDRESSES)
                {
                    FileHandlerType fileHandlerType = pACS_FILE_ADDRESS.GetFileHandlerType();
                    List<FileInfo> list = FileHandler.Read(pACS_FILE_ADDRESS.Ip, pACS_FILE_ADDRESS.User, pACS_FILE_ADDRESS.Password, pACS_FILE_ADDRESS.ReadFolder, fileHandlerType);
                    if (list != null && list.Count > 0)
                    {
                        foreach (FileInfo item in list)
                        {
                            if (item == null || string.IsNullOrEmpty(item.FileName) || string.IsNullOrEmpty(item.Data))
                            {
                                continue;
                            }
                            try
                            {
                                MOS.PACS.Fhir.PacsReceivedData pacsReceivedData = FhirProcessor.ParseResultFromJson(item.Data);
                                if (pacsReceivedData == null || pacsReceivedData.SereServId <= 0)
                                {
                                    goto IL_017e;
                                }
                                HIS_SERE_SERV byId = new HisSereServGet().GetById(pacsReceivedData.SereServId);
                                if (byId == null || !byId.SERVICE_REQ_ID.HasValue)
                                {
                                    goto IL_017e;
                                }
                                HIS_SERVICE_REQ byId2 = new HisServiceReqGet().GetById(byId.SERVICE_REQ_ID.Value);
                                HIS_TREATMENT byId3 = new HisTreatmentGet().GetById(byId.TDL_TREATMENT_ID.Value);
                                if (byId2 == null || !UpdateReult(pacsReceivedData, byId, byId2, byId3, getServiceTime, createPDF))
                                {
                                    goto IL_017e;
                                }
                                FileHandler.Move(pACS_FILE_ADDRESS.Ip, pACS_FILE_ADDRESS.User, pACS_FILE_ADDRESS.Password, item, "success", fileHandlerType);
                                goto end_IL_00a1;
                                IL_017e:
                                FileHandler.Move(pACS_FILE_ADDRESS.Ip, pACS_FILE_ADDRESS.User, pACS_FILE_ADDRESS.Password, item, "fail", fileHandlerType);
                                end_IL_00a1:;
                            }
                            catch (Exception ex)
                            {
                                LogSystem.Error("Loi xu ly file FHIR: " + item.FileName + ". " + ex.Message);
                                FileHandler.Move(pACS_FILE_ADDRESS.Ip, pACS_FILE_ADDRESS.User, pACS_FILE_ADDRESS.Password, item, "fail", fileHandlerType);
                            }
                        }
                    }
                    else
                    {
                        LogSystem.Debug("Khong doc duoc file ket qua FHIR tu folder: " + pACS_FILE_ADDRESS.ReadFolder);
                    }
                }
            }
            catch (Exception ex2)
            {
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, "", "", $". Kết quả: Thất bại. Nội dung: {ex2.ToString()}").Run();
                LogSystem.Error(ex2);
            }
        }

        private bool UpdateReult(MOS.PACS.Fhir.PacsReceivedData messageReceived, HIS_SERE_SERV sereserv, HIS_SERVICE_REQ serviceReq, HIS_TREATMENT treatment, string getServiceTime, string createPDF)
        {
            bool result = false;
            try
            {
                if (messageReceived != null && messageReceived.SereServId > 0)
                {
                    HIS_SERE_SERV sereServ = null;
                    bool valid = true;
                    valid = valid && new HisSereServCheck().VerifyId(messageReceived.SereServId, ref sereServ);
                    valid = valid && new PacsServiceReqUpdateResultCheck(param).IsValidCanCel(messageReceived.IsCancel, messageReceived.EndTime, treatment);
                    if (valid)
                    {
                        HIS_SERE_SERV_EXT sereServExt = null;
                        if (messageReceived.IsCancel)
                        {
                            if (serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT)
                            {
                                HIS_SERVICE_REQ resultData = null;
                                var finishServiceReq = new HisServiceReqUpdateUnfinish(param);
                                if (!finishServiceReq.Run(serviceReq.ID, ref resultData))
                                {
                                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceReq_CapNhatThatBai);
                                    throw new Exception("Ket thuc y lenh that bai." + LogUtil.TraceData("serviceReq", serviceReq));
                                }
                            }

                            sereServExt = new HisSereServExt.HisSereServExtGet().GetBySereServId(sereServ.ID);
                            if (sereServExt != null)
                            {
                                sereServExt.SUBCLINICAL_PRES_LOGINNAME = null;
                                sereServExt.SUBCLINICAL_PRES_USERNAME = null;
                                sereServExt.BEGIN_TIME = null;
                                sereServExt.END_TIME = null;
                                sereServExt.CONCLUDE = null;
                                sereServExt.DESCRIPTION = null;
                                sereServExt.NOTE = null;
                                sereServExt.SUBCLINICAL_RESULT_LOGINNAME = null;
                                sereServExt.SUBCLINICAL_RESULT_USERNAME = null;
                                sereServExt.MACHINE_CODE = null;
                                sereServExt.MACHINE_ID = null;
                                sereServExt.NUMBER_OF_FILM = null;
                                sereServExt.FILM_SIZE_ID = null;
                                sereServExt.JSON_FORM_ID = null;
                                sereServExt.RESULT_READ_TIME = null;
                                if (!this.hisSereServExtUpdate.Update(sereServExt, false))
                                {
                                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServExt_CapNhatThatBai);
                                    throw new Exception("Cap nhat thong tin dich vu SSEXT ve null that bai." + LogUtil.TraceData("ssExt", sereServExt));
                                }
                            }
                        }
                        else
                        {
                            //chưa bắt đầu thì bắt đầu
                            ProcessStartServiceReq(messageReceived, serviceReq);

                            sereServExt = new HisSereServExt.HisSereServExtGet().GetBySereServId(sereServ.ID);
                            if (sereServExt != null)
                            {
                                //Ba moc thoi gian phu thuoc cau hinh MOS.PACS.SERVICE_TIME.OPTION (viec 55784).
                                //Mac dinh (khong cau hinh) la PACS lam chu, vi api/HisPacsServiceReq/Start da tu ghi
                                //BEGIN_TIME = gio he thong nen neu de HIS lam chu thi gio chup that cua PACS
                                //khong bao gio vao duoc. Dat 1 moi giu gia tri HIS (hanh vi viec 3061-51474).
                                //Ghi chu ket qua (NOTE) cung theo cau hinh nay, giong hai moc thoi gian.
                                //Cau hinh cu getServiceTime (cfgs[4] cua FHIR_CONNECT_INFO) da het tac dung tu viec 3061-51474.
                                string noteFromPacs = Inventec.Common.String.CountVi.SubStringVi(messageReceived.Note, 3000);
                                if (PacsCFG.SERVICE_TIME_OPTION == PacsServiceTimeOption.TAKE_FROM_PACS)
                                {
                                    //PACS khong gui truong nao thi van giu truong do cua HIS.
                                    //Rieng ghi chu: PacsReceivedData.Note hien khong bao gio duoc gan trong FhirUtil
                                    //nen thuc te luon rong => ghi chu cua HIS khong bi xoa trang o luong nay.
                                    sereServExt.BEGIN_TIME = messageReceived.BeginTime.HasValue ? messageReceived.BeginTime : sereServExt.BEGIN_TIME;
                                    sereServExt.END_TIME = messageReceived.EndTime.HasValue ? messageReceived.EndTime : sereServExt.END_TIME;
                                    sereServExt.RESULT_READ_TIME = messageReceived.FinishTime.HasValue ? messageReceived.FinishTime : sereServExt.RESULT_READ_TIME;
                                    sereServExt.NOTE = !String.IsNullOrWhiteSpace(noteFromPacs) ? noteFromPacs : sereServExt.NOTE;
                                }
                                else
                                {
                                    sereServExt.BEGIN_TIME = sereServExt.BEGIN_TIME.HasValue ? sereServExt.BEGIN_TIME : messageReceived.BeginTime;
                                    sereServExt.END_TIME = sereServExt.END_TIME.HasValue ? sereServExt.END_TIME : messageReceived.EndTime;
                                    sereServExt.RESULT_READ_TIME = sereServExt.RESULT_READ_TIME.HasValue ? sereServExt.RESULT_READ_TIME : messageReceived.FinishTime;
                                    sereServExt.NOTE = !String.IsNullOrWhiteSpace(sereServExt.NOTE) ? sereServExt.NOTE : noteFromPacs;
                                }

                                sereServExt.CONCLUDE = Inventec.Common.String.CountVi.SubStringVi(messageReceived.Conclude, 3000);
                                sereServExt.DESCRIPTION = Inventec.Common.String.CountVi.SubStringVi(messageReceived.Description, 3000);
                                sereServExt.TDL_SERVICE_REQ_ID = sereServ.SERVICE_REQ_ID;
                                sereServExt.TDL_TREATMENT_ID = sereServ.TDL_TREATMENT_ID;
                                sereServExt.SUBCLINICAL_RESULT_USERNAME = messageReceived.SubclinicalResultUsername;
                                sereServExt.SUBCLINICAL_RESULT_LOGINNAME = messageReceived.SubclinicalResultLoginname;
                                sereServExt.NUMBER_OF_FILM = messageReceived.NumberOfFilm;
                                if (!String.IsNullOrWhiteSpace(messageReceived.studyID))
                                {
                                    sereServExt.JSON_PRINT_ID = string.Format("studyID:{0}", messageReceived.studyID);
                                }

                                if (!String.IsNullOrWhiteSpace(messageReceived.Machine))
                                {
                                    HIS_MACHINE machine = HisMachineCFG.DATA.FirstOrDefault(o => o.MACHINE_NAME.ToLower().Contains(messageReceived.Machine.ToLower()) || o.MACHINE_CODE.ToLower().Contains(messageReceived.Machine.ToLower()));
                                    if (machine != null)
                                    {
                                        sereServExt.MACHINE_ID = machine.ID;
                                        sereServExt.MACHINE_CODE = machine.MACHINE_CODE;
                                    }
                                }

                                hisSereServExtUpdate = new HisSereServExtUpdate();
                                hisSereServExtUpdate.Update(sereServExt, false);
                            }
                            else
                            {
                                //Dich vu chua co ban ghi ext => HIS dang trong, lay thang thoi gian cua PACS.
                                //Truoc day ba dong gan thoi gian nay nam TRUOC dong new HIS_SERE_SERV_EXT() ben duoi,
                                //tuc la gan vao sereServExt dang null => luon nem NullReferenceException (bi catch nuot),
                                //dich vu chua co ext khong bao gio nhan duoc ket qua tu PACS.
                                sereServExt = new HIS_SERE_SERV_EXT();
                                sereServExt.SERE_SERV_ID = sereServ.ID;
                                sereServExt.BEGIN_TIME = messageReceived.BeginTime;
                                sereServExt.END_TIME = messageReceived.EndTime;
                                sereServExt.RESULT_READ_TIME = messageReceived.FinishTime;
                                sereServExt.CONCLUDE = Inventec.Common.String.CountVi.SubStringVi(messageReceived.Conclude, 4000);
                                sereServExt.DESCRIPTION = Inventec.Common.String.CountVi.SubStringVi(messageReceived.Description, 4000);
                                sereServExt.NOTE = Inventec.Common.String.CountVi.SubStringVi(messageReceived.Note, 4000);
                                sereServExt.TDL_SERVICE_REQ_ID = sereServ.SERVICE_REQ_ID;
                                sereServExt.TDL_TREATMENT_ID = sereServ.TDL_TREATMENT_ID;
                                sereServExt.SUBCLINICAL_RESULT_USERNAME = messageReceived.SubclinicalResultUsername;
                                sereServExt.SUBCLINICAL_RESULT_LOGINNAME = messageReceived.SubclinicalResultLoginname;
                                sereServExt.NUMBER_OF_FILM = messageReceived.NumberOfFilm;
                                if (!String.IsNullOrWhiteSpace(messageReceived.studyID))
                                {
                                    sereServExt.JSON_PRINT_ID = string.Format("studyID:{0}", messageReceived.studyID);
                                }

                                if (!String.IsNullOrWhiteSpace(messageReceived.Machine))
                                {
                                    HIS_MACHINE machine = HisMachineCFG.DATA.FirstOrDefault(o => o.MACHINE_NAME.ToLower().Contains(messageReceived.Machine.ToLower()) || o.MACHINE_CODE.ToLower().Contains(messageReceived.Machine.ToLower()));
                                    if (machine != null)
                                    {
                                        sereServExt.MACHINE_ID = machine.ID;
                                        sereServExt.MACHINE_CODE = machine.MACHINE_CODE;
                                    }
                                }

                                HisSereServExtUtil.SetTdl(sereServExt, sereServ);

                                hisSereServExtCreate = new HisSereServExtCreate();
                                hisSereServExtCreate.Create(sereServExt);
                            }

                            ProcessFinishServiceReq(messageReceived, serviceReq);
                        }

                        //thread create EMR
                        if (createPDF == "1" && messageReceived.IsUpdatePdf && messageReceived.PdfData != null)
                        {
                            DeleteDocument(sereServExt);
                            CreateDocumentFromFhir(messageReceived, sereserv, serviceReq, treatment, sereServExt);
                        }
                        result = true;
                    }
                }
            }
            catch (Exception ex)
            {
                this.RollbackData();
                Inventec.Common.Logging.LogSystem.Error(ex);
                LogAction.Error(ex);
                result = false;
            }
            return result;
        }

        private void DeleteDocument(HIS_SERE_SERV_EXT sereServExt)
        {
            try
            {
                if (sereServExt != null && !string.IsNullOrWhiteSpace(sereServExt.JSON_PRINT_ID))
                {
                    //xoa loi thi xoa bang tay
                    new EmrDocumentManager().DeleteByCode(sereServExt.JSON_PRINT_ID);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void CreateDocumentFromFhir(PACS.Fhir.PacsReceivedData messageReceived, HIS_SERE_SERV sereserv, HIS_SERVICE_REQ serviceReq, HIS_TREATMENT treatment, HIS_SERE_SERV_EXT sereServExt)
        {
            try
            {
                if (messageReceived != null && messageReceived.PdfData != null)
                {
                    HIS_EMPLOYEE em = HisEmployeeCFG.DATA.FirstOrDefault(o => o.LOGINNAME == messageReceived.SubclinicalResultLoginname);
                    if (em == null)
                    {
                        em = HisEmployeeCFG.DATA.FirstOrDefault(o => !string.IsNullOrWhiteSpace(o.DIPLOMA) && o.DIPLOMA.Contains(messageReceived.SubclinicalResultLoginname));
                    }

                    DocumentTDO doc = new DocumentTDO();
                    doc.TreatmentCode = treatment.TREATMENT_CODE;
                    doc.DocumentName = string.Format("{1}({0}) (Mã y lệnh: {2})", sereserv.TDL_SERVICE_CODE, sereserv.TDL_SERVICE_NAME, sereserv.TDL_SERVICE_REQ_CODE);
                    doc.HisCode = string.Format("SERVICE_REQ_CODE:{0} SER_SERV_ID:{1}", sereserv.TDL_SERVICE_REQ_CODE, sereserv.ID);
                    doc.DocumentTypeId = IMSys.DbConfig.EMR_RS.EMR_DOCUMENT_TYPE.ID__SERVICE_RESULT;
                    doc.DocumentTime = messageReceived.FinishTime;
                    doc.OriginalVersion = new VersionTDO();
                    doc.OriginalVersion.Base64Data = System.Convert.ToBase64String(messageReceived.PdfData);
                    doc.FileType = EMR.TDO.FileType.PDF;

                    if (em != null)
                    {
                        doc.Signs = new List<SignTDO>();
                        doc.Signs.Add(new SignTDO
                        {
                            NumOrder = 1,
                            Loginname = em.LOGINNAME,
                            SignTime = messageReceived.FinishTime ?? messageReceived.EndTime ?? Inventec.Common.DateTime.Get.Now(),
                            IsSigned = true
                        });
                    }

                    HIS_BRANCH branch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == treatment.BRANCH_ID);
                    if (branch != null)
                    {
                        doc.MediOrgCode = branch.HEIN_MEDI_ORG_CODE;
                    }

                    var result = new EmrDocumentManager().CreateByTdo(doc);
                    if (result != null && !String.IsNullOrWhiteSpace(result.DocumentCode))
                    {
                        string updateDocumentCode = "UPDATE HIS_SERE_SERV_EXT SET JSON_PRINT_ID = :param_1 WHERE ID = :param_2";
                        if (!DAOWorker.SqlDAO.Execute(updateDocumentCode, result.DocumentCode, sereServExt.ID))
                        {
                            Inventec.Common.Logging.LogSystem.Error(string.Format("Cap nhat thong tin ma van ban that bai. SERVICE_REQ_CODE:{0}, DocumentCode:{1}", serviceReq.SERVICE_REQ_CODE, result.DocumentCode));
                            Inventec.Common.Logging.LogAction.Error(string.Format("Cap nhat thong tin ma van ban that bai. SERVICE_REQ_CODE:{0}, DocumentCode:{1}", serviceReq.SERVICE_REQ_CODE, result.DocumentCode));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                LogAction.Error(ex);
            }
        }

        private string CreateAuthenString(string loginname, string password)
        {
            if (string.IsNullOrWhiteSpace(loginname) || string.IsNullOrWhiteSpace(password))
            {
                throw new Exception("loginname, password khong duoc de trong");
            }

            string authenString = string.Format("{0}:{1}", loginname, password);

            return System.Convert.ToBase64String(Encoding.Default.GetBytes(authenString));
        }

        private void GetData(ref List<HIS_SERE_SERV> sereServs, ref List<HIS_SERVICE_REQ> serviceReqs, ref List<HIS_TREATMENT> treatments)
        {
            List<long> executeRoomIds = null;

            if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.FILE)
            {
                executeRoomIds = HisRoomCFG.DATA.Where(o => PacsCFG.PACS_FILE_ADDRESSES.Any(a => a.RoomCode == o.ROOM_CODE && !String.IsNullOrWhiteSpace(a.SaveFolder))).Select(s => s.ID).ToList();
            }
            else
            {
                executeRoomIds = HisRoomCFG.DATA.Where(o => PacsCFG.PACS_ADDRESS.Any(a => a.RoomCode == o.ROOM_CODE && !String.IsNullOrWhiteSpace(a.Address))).Select(s => s.ID).ToList();
            }

            if (executeRoomIds != null && executeRoomIds.Count > 0)
            {
                HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
                filter.IS_NOT_SENT__OR__UPDATED = false;  //lay cac y lenh da gui sang PACS
                filter.HAS_EXECUTE = true;
                filter.EXECUTE_ROOM_IDs = executeRoomIds;
                filter.SERVICE_REQ_STT_IDs = new List<long> { IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL, IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL };
                filter.ALLOW_SEND_PACS = true;
                filter.NOT_IN_SERVICE_REQ_TYPE_IDs = new List<long>() { IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN };
                filter.CREATE_TIME_FROM = System.Convert.ToInt64(DateTime.Now.AddDays(-HisServiceReqCFG.INTEGRATE_SYSTEM_DAY_NUM_SYNC).ToString("yyyyMMdd") + "000000");
                serviceReqs = new HisServiceReqGet().Get(filter);

                if (IsNotNullOrEmpty(serviceReqs))
                {
                    serviceReqs = serviceReqs.Where(o => o.PACS_STT_ID != PacsCFG.PACS_STT_ID_RESULT).ToList();
                }

                List<long> serviceReqIds = serviceReqs != null ? serviceReqs.Select(o => o.ID).ToList() : null;

                if (serviceReqIds != null && serviceReqIds.Count > 0)
                {
                    HisSereServFilterQuery ssFilter = new HisSereServFilterQuery();
                    ssFilter.HAS_EXECUTE = true;
                    ssFilter.SERVICE_REQ_IDs = serviceReqIds;
                    //voi sancy thi can lay ca cac du lieu da xoa (is_delete = 1)
                    ssFilter.IS_INCLUDE_DELETED = true;
                    sereServs = new HisSereServGet().Get(ssFilter);
                }

                if (IsNotNullOrEmpty(sereServs))
                {
                    HisTreatmentFilterQuery treaFilter = new HisTreatmentFilterQuery();
                    treaFilter.IDs = sereServs.Select(s => s.TDL_TREATMENT_ID ?? 0).Distinct().ToList();
                    treatments = new HisTreatmentGet().Get(treaFilter);
                }
            }
        }

        private void ProcessStartServiceReq(MOS.PACS.Fhir.PacsReceivedData data, HIS_SERVICE_REQ serviceReq)
        {
            bool valid = true;
            valid = valid && IsNotNull(data);
            valid = valid && IsNotNull(serviceReq);
            if (valid)
            {
                //if ((!serviceReq.START_TIME.HasValue) || (serviceReq.START_TIME.HasValue && data.BeginTime.HasValue && serviceReq.START_TIME.Value > data.BeginTime.Value))
                if (serviceReq.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                {
                    serviceReq.START_TIME = serviceReq.START_TIME.HasValue ? serviceReq.START_TIME.Value : data.BeginTime;
                    serviceReq.EXECUTE_LOGINNAME = data.SubclinicalResultLoginname;
                    serviceReq.EXECUTE_USERNAME = data.SubclinicalResultUsername;
                    HIS_SERVICE_REQ resultData = null;
                    if (!new HisServiceReqUpdateStart(param).StartWithTime(serviceReq, ref resultData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceReq_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisServiceReq that bai." + LogUtil.TraceData("data", serviceReq));
                    }

                }
            }
        }

        private void ProcessFinishServiceReq(MOS.PACS.Fhir.PacsReceivedData data, HIS_SERVICE_REQ serviceReq)
        {
            bool valid = true;
            valid = valid && IsNotNull(data);
            valid = valid && IsNotNull(serviceReq);
            if (valid)
            {
                bool finish = true;
                //1 y lenh co 2 dich vu chi nhan kq cua 1 dich vu
                //do khi gui chi dinh sang PACS da tao du lieu HIS_SERE_SERV_EXT luon nen cau kiem tra bi sai.
                string sql = "SELECT COUNT(*) FROM HIS_SERE_SERV SS WHERE NOT EXISTS(SELECT 1 FROM HIS_SERE_SERV_EXT WHERE SERE_SERV_ID = SS.ID AND CONCLUDE IS NOT NULL) AND SERVICE_REQ_ID = :param";
                long ssCheck = DAOWorker.SqlDAO.GetSqlSingle<long>(sql, serviceReq.ID);
                if (ssCheck > 0)
                {
                    finish = false;
                }

                if (finish)
                {
                    HIS_SERVICE_REQ serviceReqResult = new HIS_SERVICE_REQ();
                    hisServiceReqUpdateFinish = new HisServiceReqUpdateFinish();
                    if (!data.FinishTime.HasValue || data.FinishTime < serviceReq.START_TIME)
                        data.FinishTime = serviceReq.START_TIME;

                    if ((!serviceReq.FINISH_TIME.HasValue) || (serviceReq.FINISH_TIME.HasValue && data.FinishTime.HasValue && serviceReq.FINISH_TIME.Value < data.FinishTime.Value))
                    {
                        serviceReq.FINISH_TIME = data.FinishTime;
                    }
                    if (String.IsNullOrWhiteSpace(serviceReq.EXECUTE_LOGINNAME))
                    {
                        serviceReq.EXECUTE_LOGINNAME = data.SubclinicalResultLoginname;
                        serviceReq.EXECUTE_USERNAME = data.SubclinicalResultUsername;
                    }

                    if (!hisServiceReqUpdateFinish.FinishWithTime(serviceReq, ref serviceReqResult))
                    {
                        Inventec.Common.Logging.LogSystem.Error("ket thu dich vu that bai");
                        Inventec.Common.Logging.LogAction.Error("ket thu dich vu that bai");
                    }

                    string updateExecuteName = "UPDATE HIS_SERVICE_REQ SET PACS_STT_ID = :param_1 WHERE ID = :param_2";
                    if (!DAOWorker.SqlDAO.Execute(updateExecuteName, PacsCFG.PACS_STT_ID_RESULT, serviceReq.ID))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Cap nhat thong tin nguoi xu ly that bai. " + serviceReq.SERVICE_REQ_CODE + "__" + data.SubclinicalResultUsername);
                        Inventec.Common.Logging.LogAction.Error("Cap nhat thong tin nguoi xu ly that bai. " + serviceReq.SERVICE_REQ_CODE + "__" + data.SubclinicalResultUsername);
                    }
                }
            }
        }

        internal MOS.PACS.Fhir.PacsReceivedData GetResultBySereServId(long sereServId)
        {
            //vCong 62522: nguoi dung bam lay ket qua => thieu cau hinh thi bao ro (truoc day chi hien "chua co ket qua")
            if (string.IsNullOrWhiteSpace(PacsCFG.FHIR_CONNECT_INFO))
            {
                this.SetFhirConfigError();
                return null;
            }

            var cfgs = PacsCFG.FHIR_CONNECT_INFO.Split('|').ToList();
            if (cfgs == null || cfgs.Count < 3)
            {
                this.SetFhirConfigError();
                return null;
            }

            string uri = cfgs[0];
            string loginname = cfgs[1];
            string password = cfgs[2];

            if (string.IsNullOrWhiteSpace(uri) || string.IsNullOrWhiteSpace(loginname) || string.IsNullOrWhiteSpace(password))
            {
                this.SetFhirConfigError();
                return null;
            }

            var fhirProcessor = new FhirProcessor(uri, loginname, password, Config.HisEmployeeCFG.DATA, Config.HisServiceCFG.DATA_VIEW, Config.HisMachineCFG.DATA, PacsCFG.INSTRUCTION_NOTE_OPTION);
            //Luu y: MOS.PACS.Fhir nuot loi goi API (chi ghi log, tra null) nen khong phan biet duoc
            //"PACS chua co ket qua" voi "khong ket noi duoc PACS" - khong gan nguon loi o day de tranh bao sai
            return fhirProcessor.GetResult(sereServId);
        }

        /// <summary>
        /// vCong 62522: thiếu thông tin kết nối FHIR khi người dùng lấy kết quả từ PACS Bách Khoa.
        /// </summary>
        private void SetFhirConfigError()
        {
            MOS.MANAGER.Base.IntegrationError.IntegrationErrorUtil.SetConfigError(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_CauHinhFHIRThieuThongTin,
                PacsBackKhoaProcessor.PARTNER, "khóa cấu hình MOS.PACS.FHIR_CONNECT_INFO phải khai báo đủ địa chỉ|tài khoản|mật khẩu của PACS");
        }

        private void RollbackData()
        {
            try
            {
                if (hisSereServExtUpdate != null)
                    hisSereServExtUpdate.RollbackData();
                if (hisSereServExtCreate != null)
                    hisSereServExtCreate.RollbackData();
                if (hisServiceReqUpdateFinish != null)
                    hisServiceReqUpdateFinish.Rollback();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogAction.Error(ex);
            }
        }
    }
}
