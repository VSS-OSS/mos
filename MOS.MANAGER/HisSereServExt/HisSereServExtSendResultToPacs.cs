using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.Pacs;
using MOS.PACS.Fhir;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MedilinkHL7.SDK;
using MOS.UTILITY;
using MOS.MANAGER.HisTreatmentBedRoom;
using MOS.MANAGER.HisServiceReq.Pacs.PacsProcessor.PacsBackKhoa;
using MOS.MANAGER.HisServiceReq.Pacs.PacsProcessor.PacsCarestream;
using MOS.MANAGER.HisServiceReq.Pacs.PacsProcessor.PacsSancy;
using MOS.MANAGER.HisKskContract;
using MOS.MANAGER.EventLogUtil;
using MOS.LibraryEventLog;

namespace MOS.MANAGER.HisSereServExt
{
    class HisSereServExtSendResultToPacs : BusinessBase
    {
        private FhirProcessor fhirProcessor;

        internal HisSereServExtSendResultToPacs()
            : base()
        {
        }

        internal HisSereServExtSendResultToPacs(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Gui du lieu sang he thong PACS
        /// </summary>
        /// <param name="sereServExt"></param>
        /// Chi khi co yeu cau moi xu ly gui chi dinh qua file (PACS Bach Khoa, MOS.PACS.CONNECTION_TYPE = 2)</param>
        /// <returns></returns>
        internal bool Run(HIS_SERE_SERV_EXT sereServExt)
        {
            bool result = false;
            try
            {
                if (sereServExt == null)
                {
                    return result;
                }
                if (PacsCFG.PACS_INTEGRATE_OPTION == 3)
                {
                    if (string.IsNullOrWhiteSpace(PacsCFG.FHIR_CONNECT_INFO))
                    {
                        throw new NullReferenceException("Cau hinh FHIR OPTION thieu thong tin");
                    }
                    List<string> list = PacsCFG.FHIR_CONNECT_INFO.Split('|').ToList();
                    if (list == null || list.Count < 3)
                    {
                        throw new ArgumentNullException("Cau hinh FHIR OPTION thieu thong tin");
                    }
                    string text = list[0];
                    string text2 = list[1];
                    string text3 = list[2];
                    string text4 = list[3];
                    if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(text2) || string.IsNullOrWhiteSpace(text3))
                    {
                        throw new ArgumentNullException("Cau hinh FHIR OPTION thieu thong tin");
                    }
                    if (string.IsNullOrWhiteSpace(text4) || (text4 != "1" && text4 != "2"))
                    {
                        return result;
                    }
                    HIS_SERE_SERV byId = new HisSereServGet().GetById(sereServExt.SERE_SERV_ID);
                    HIS_TREATMENT hIS_TREATMENT = ((byId != null && byId.TDL_TREATMENT_ID.HasValue) ? new HisTreatmentGet().GetById(byId.TDL_TREATMENT_ID.Value) : null);
                    HIS_SERVICE_REQ serviceReq = ((byId != null && byId.SERVICE_REQ_ID.HasValue) ? new HisServiceReqGet().GetById(byId.SERVICE_REQ_ID.Value) : null);
                    if (byId != null && hIS_TREATMENT != null)
                    {
                        if (text4 == "1" && (serviceReq == null || serviceReq.ALLOW_SEND_PACS != 1))
                        {
                            return result;
                        }
                        List<string> sqls = new List<string>();
                        Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                        if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.FILE)
                        {
                            if (HisSereServExtCFG.ALLOW_SEND_ORDER_PACS_CDHA)
                            {
                                PacsOrderData pacsOrderData = new PacsOrderData();
                                pacsOrderData.ServiceReq = serviceReq;
                                pacsOrderData.Availables = new List<HIS_SERE_SERV> { byId };
                                pacsOrderData.Treatment = ((serviceReq != null) ? new HisTreatmentGet().GetById(serviceReq.TREATMENT_ID) : null);
                                if (serviceReq.SERVICE_REQ_STT_ID == 2)
                                {
                                    pacsOrderData.Inserts = new List<HIS_SERE_SERV> { byId };
                                }
                                else if (serviceReq.SERVICE_REQ_STT_ID == 1)
                                {
                                    pacsOrderData.Deletes = new List<HIS_SERE_SERV> { byId };
                                }
                                IPacsProcessor processor = PacsFactory.GetProcessor(base.param);
                                if (processor.SendOrder(pacsOrderData, ref sqls, ref sqlParams))
                                {
                                    processor.UpdateStatus(new List<PacsOrderData> { pacsOrderData }, sqls, ref sqlParams);
                                }
                            }
                            return new PacsBackKhoaSendResultProcessor(base.param).SendResultByFile(hIS_TREATMENT, serviceReq, byId, sereServExt);
                        }
                        fhirProcessor = new FhirProcessor(text, text2, text3, HisEmployeeCFG.DATA, HisServiceCFG.DATA_VIEW, HisMachineCFG.DATA, PacsCFG.INSTRUCTION_NOTE_OPTION);
                        V_HIS_ROOM exeRoom = HisRoomCFG.DATA.FirstOrDefault((V_HIS_ROOM o) => o.ID == serviceReq.EXECUTE_ROOM_ID);
                        if (text4 == "1" && !PacsCFG.PACS_ADDRESS.Any((PacsAddress a) => a.RoomCode == exeRoom.ROOM_CODE && !string.IsNullOrWhiteSpace(a.Address)))
                        {
                            return result;
                        }
                        string studyID = "";
                        V_HIS_ROOM v_HIS_ROOM = HisRoomCFG.DATA.FirstOrDefault((V_HIS_ROOM o) => o.ID == serviceReq.REQUEST_ROOM_ID);
                        if (fhirProcessor.SendResult(hIS_TREATMENT, serviceReq, byId, v_HIS_ROOM, sereServExt, ref studyID))
                        {
                            string item = "UPDATE HIS_SERE_SERV_EXT SET JSON_PRINT_ID = :" + SqlBind.AddP(sqlParams, "studyID:" + studyID) + " WHERE ID = :" + SqlBind.AddP(sqlParams, sereServExt.ID);
                            sqls.Add(item);
                            new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, byId.TDL_SERVICE_NAME, v_HIS_ROOM.ROOM_CODE, ". Kết quả trả: Thành công.").ServiceReqCode(serviceReq.SERVICE_REQ_CODE).Run();
                        }
                        else
                        {
                            new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, byId.TDL_SERVICE_NAME, v_HIS_ROOM.ROOM_CODE, ". Kết quả trả: Thất bại.").ServiceReqCode(serviceReq.SERVICE_REQ_CODE).Run();
                            LogSystem.Warn($"Khong gui dc ket qua SERE_SERV_EXT_ID: {sereServExt.ID} SERE_SERV_ID: {byId.ID} ");
                        }
                        if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                        {
                            LogSystem.Warn("Update Status Pacs that bai sql: " + sqls.ToString());
                        }
                    }
                }
                else if (PacsCFG.PACS_INTEGRATE_OPTION == 2 && PacsCFG.LIBRARY_HL7_VERSION == SendSANCY.VersionV2.V27)
                {
                    HIS_SERVICE_REQ serviceReq2 = null;
                    HIS_TREATMENT treatment = null;
                    HIS_SERE_SERV sereServ = null;
                    PacsAddress pAdd = null;
                    HL7ResultData hL7ResultData = MakeHL7ResultData(sereServExt, ref treatment, ref serviceReq2, ref sereServ, ref pAdd);
                    if (hL7ResultData == null)
                    {
                        return result;
                    }
                    if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.TCP_IP)
                    {
                        string hl7MessageOrder = new SendSANCY().CreateResultHl7(hL7ResultData, PacsCFG.LIBRARY_HL7_VERSION, PacsCFG.PACS_HL7_VERSION == PacsHL7Version.V231V);
                        List<PacsAddress> list2 = (from p in PacsCFG.PACS_ADDRESS
                            where !string.IsNullOrWhiteSpace(p.Address)
                            group p by new { p.Address, p.Port } into g
                            select g.First()).ToList();
                        if (IsNotNullOrEmpty(list2))
                        {
                            foreach (PacsAddress item2 in list2)
                            {
                                new SendSANCY().SendHl7Message(hl7MessageOrder, item2.Address, item2.Port, "", string.Format("{0}_{1}_{2}", item2.Address, item2.Port, DateTime.Now.ToString("yyyyMMddHHmmssfff")));
                                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, item2.RoomCode, ". Kết quả trả: Thành công.").ServiceReqCode(serviceReq2.SERVICE_REQ_CODE).Run();
                            }
                            result = true;
                        }
                    }
                    else if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.FILE)
                    {
                        List<PacsFileAddress> list3 = (from p in PacsCFG.PACS_FILE_ADDRESSES
                            where !string.IsNullOrWhiteSpace(p.SaveFolder) && !string.IsNullOrWhiteSpace(p.Ip)
                            group p by new { p.SaveFolder, p.Ip } into g
                            select g.First()).ToList();
                        if (IsNotNullOrEmpty(list3))
                        {
                            using (List<PacsFileAddress>.Enumerator enumerator2 = list3.GetEnumerator())
                            {
                                if (enumerator2.MoveNext())
                                {
                                    PacsFileAddress current2 = enumerator2.Current;
                                    string text5 = string.Format("ORU_{0}_{1}_{2}.HL7", serviceReq2.SERVICE_REQ_CODE, sereServ.TDL_SERVICE_CODE, DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                                    string text6 = new SendSANCY().CreateResultHl7(hL7ResultData, PacsCFG.LIBRARY_HL7_VERSION, PacsCFG.PACS_HL7_VERSION == PacsHL7Version.V231V);
                                    if (FileHandler.Write(current2.Ip, current2.User, current2.Password, text6, text5, current2.SaveFolder))
                                    {
                                        new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, current2.RoomCode, $"SaveFolder: {current2.SaveFolder}. FileName: {text5}. Kết quả trả: Thành công.").ServiceReqCode(serviceReq2.SERVICE_REQ_CODE).Run();
                                        return true;
                                    }
                                    new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, current2.RoomCode, $"SaveFolder: {current2.SaveFolder}. FileName: {text5}. Kết quả trả: Thất bại.").ServiceReqCode(serviceReq2.SERVICE_REQ_CODE).Run();
                                    LogSystem.Error(" File: Tao du lieu HL7 va luu vao folder cua he thong PACS that bai. IP: " + current2.Ip + "; SaveFolder: " + current2.SaveFolder + "; pacsData: " + text6);
                                    return false;
                                }
                            }
                        }
                    }
                    else if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.API)
                    {
                        Output output = new SendSANCY().SendResultHl7ByApi(hL7ResultData, pAdd.Address, pAdd.Port, PacsCFG.PACS_API_INFO.SendResult, PacsCFG.PACS_API_INFO.Extend, PacsCFG.LIBRARY_HL7_VERSION, PacsCFG.PACS_HL7_VERSION == PacsHL7Version.V231V);
                        if (output != null && output.Success)
                        {
                            new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, pAdd.RoomCode, ". Kết quả trả: Thành công.").ServiceReqCode(serviceReq2.SERVICE_REQ_CODE).Run();
                            return true;
                        }
                        new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, pAdd.RoomCode, ". Kết quả trả: Thất bại.").ServiceReqCode(serviceReq2.SERVICE_REQ_CODE).Run();
                        LogSystem.Warn($"Cap nhat ket qua sang server Pacs Sancy that bai. Ma: {serviceReq2.SERVICE_REQ_CODE}-{sereServ.TDL_SERVICE_CODE}" + LogUtil.TraceData("\n Output", output));
                        return false;
                    }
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

        private HL7ResultData MakeHL7ResultData(HIS_SERE_SERV_EXT sereServExt, ref HIS_TREATMENT treatment, ref HIS_SERVICE_REQ serviceReq, ref HIS_SERE_SERV sereServ, ref PacsAddress pAdd)
        {
            HL7ResultData result = null;
            try
            {
                V_HIS_SERVICE service = null;
                V_HIS_ROOM exeRoom = null;
                List<PacsAddress> pAddresses = null;

                HisSereServCheck ssChecker = new HisSereServCheck(param);
                HisServiceReqCheck reqChecker = new HisServiceReqCheck(param);
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);

                bool valid = true;
                valid = valid && ssChecker.VerifyId(sereServExt.SERE_SERV_ID, ref sereServ);
                valid = valid && reqChecker.VerifyId(sereServ.SERVICE_REQ_ID.Value, ref serviceReq);
                valid = valid && treatmentChecker.VerifyId(serviceReq.TREATMENT_ID, ref treatment);
                valid = valid && this.IsValid(sereServ, ref exeRoom, ref pAddresses, ref service);
                if (valid)
                {
                    List<V_HIS_TREATMENT_BED_ROOM> treatBedRooms = new HisTreatmentBedRoomGet().GetViewCurrentInByTreatmentId(treatment.ID);
                    V_HIS_TREATMENT_BED_ROOM bedRoom = treatBedRooms != null ? treatBedRooms.FirstOrDefault() : null;
                    long requestRoomId = sereServ.TDL_REQUEST_ROOM_ID;
                    long excecuteRoomId = sereServ.TDL_EXECUTE_ROOM_ID;
                    V_HIS_ROOM reqroom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == requestRoomId);
                    V_HIS_ROOM exeroom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == excecuteRoomId);
                    pAdd = pAddresses.FirstOrDefault(o => o.RoomCode == exeRoom.ROOM_CODE);
                    V_HIS_KSK_CONTRACT kskContract = null;
                    if (serviceReq.TDL_KSK_CONTRACT_ID.HasValue)
                    {
                        kskContract = new HisKskContractGet().GetViewById(serviceReq.TDL_KSK_CONTRACT_ID.Value);
                    }

                    result = new PacsSancyProcessor(param).MakeHL7ResultData(treatment, serviceReq, reqroom, exeroom, bedRoom, sereServ, pAdd, kskContract, sereServExt);
                }
            }
            catch (Exception ex)
            {
                result = null;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private bool IsValid(HIS_SERE_SERV sereServ, ref  V_HIS_ROOM exeRoom, ref List<PacsAddress> pAddresses, ref V_HIS_SERVICE service)
        {
            bool valid = true;
            try
            {
                if (sereServ != null)
                {
                    service = HisServiceCFG.DATA_VIEW.FirstOrDefault(o => o.ID == sereServ.SERVICE_ID);
                    exeRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == sereServ.TDL_EXECUTE_ROOM_ID);
                    pAddresses = PacsCFG.PACS_ADDRESS;

                    if (service == null)
                    {
                        throw new Exception("Khong tim thay dich vu");
                    }

                    if (!HisServiceReqTypeCFG.PACS_TYPE_IDs.Contains(sereServ.TDL_SERVICE_REQ_TYPE_ID))
                    {
                        throw new Exception("Dich vu khong thuoc loai CDHA, NS, SA, TDCN");
                    }

                    if (exeRoom == null)
                    {
                        throw new Exception("Khong lay duoc thong tin phong thuc hien");
                    }

                    if (!IsNotNullOrEmpty(pAddresses))
                    {
                        throw new Exception("Khong lay duoc thong tin dia chi pacs");
                    }

                    List<string> roomCodes = pAddresses.Select(o => o.RoomCode).ToList();

                    if (!IsNotNullOrEmpty(roomCodes))
                    {
                        throw new Exception("Khong lay duoc thong tin ma phong thuc hien trong cau hinh dia chi Pacs");
                    }

                    if (!roomCodes.Contains(exeRoom.ROOM_CODE))
                    {
                        throw new Exception("Dich vu khong co phong xu ly duoc cau hinh tai cau hinh he thong MOS.PACS.ADDRESS");
                    }
                }
            }
            catch (Exception ex)
            {
                valid = false;
                LogSystem.Error(ex);
            }

            return valid;
        }

        /// <summary>
        /// PACS Carestream: gui ket qua doc phim sang PACS ngay khi bac si vua luu.
        ///
        /// Ham nay da duoc goi tren thread rieng (xem InitThreadSendResultToPacs cua
        /// HisSereServExtCreateFile / HisSereServExtUpdateFile) nen goi PACS tai day
        /// KHONG lam cham thao tac tra ket qua cua nguoi dung.
        ///
        /// Hai buoc:
        ///  1. Dua PACS_STT_ID ve PACS_STT_ID_RESULT neu truoc do da gui roi - de ban ket qua
        ///     vua sua duoc gui lai (tien trinh nen chi lay y lenh co PACS_STT_ID khac REPORT_SENT).
        ///  2. Gui ngay y lenh do sang PACS. That bai thi khong sao: co van o trang thai chua gui
        ///     nen tien trinh nen se gui lai o nhip sau.
        /// </summary>
        private bool MarkResendReportCarestream(HIS_SERE_SERV_EXT sereServExt)
        {
            try
            {
                long? serviceReqId = sereServExt.TDL_SERVICE_REQ_ID;
                if (!serviceReqId.HasValue)
                {
                    HIS_SERE_SERV sereServ = new HisSereServGet().GetById(sereServExt.SERE_SERV_ID);
                    serviceReqId = sereServ != null ? sereServ.SERVICE_REQ_ID : null;
                }

                if (!serviceReqId.HasValue)
                {
                    LogSystem.Warn("Khong xac dinh duoc y lenh de gui ket qua sang PACS Carestream. SERE_SERV_EXT_ID: " + sereServExt.ID);
                    return false;
                }

                string sql = "UPDATE HIS_SERVICE_REQ SET PACS_STT_ID = :param1 WHERE ID = :param2 AND PACS_STT_ID = :param3";
                if (!DAOWorker.SqlDAO.Execute(sql, PacsCFG.PACS_STT_ID_RESULT, serviceReqId.Value, PacsCFG.PACS_STT_ID_REPORT_SENT))
                {
                    LogSystem.Warn("Danh dau gui lai ket qua sang PACS Carestream that bai. SERVICE_REQ_ID: " + serviceReqId.Value);
                    return false;
                }

                //Gui ngay, khong cho toi nhip cua tien trinh nen.
                //Chua du dieu kien (y lenh chua hoan thanh, con dich vu chua co ket qua...) thi bo qua,
                //tien trinh nen se gui khi du dieu kien.
                return new CarestreamSendResultProcessor(param).SendResultByServiceReqId(serviceReqId.Value);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }
    }
}
