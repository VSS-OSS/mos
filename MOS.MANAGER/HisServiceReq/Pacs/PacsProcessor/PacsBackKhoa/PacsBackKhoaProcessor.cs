using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq.Pacs.PacsThread;
using MOS.PACS.Fhir;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Pacs.PacsProcessor.PacsBackKhoa
{
    class PacsBackKhoaProcessor : BusinessBase, IPacsProcessor
    {
        internal static readonly IntegrationPartner PARTNER = IntegrationPartner.Pacs("PACS Bách Khoa");

        /// <summary>
        /// vCong 62522: MOS.PACS.Fhir nuốt hết exception (chỉ ghi log, trả false) nên HIS không biết lý do cụ thể.
        /// </summary>
        private const string FHIR_NO_REASON = "Thư viện kết nối FHIR (MOS.PACS.Fhir) không trả về lý do cụ thể (mất kết nối, PACS trả mã lỗi HTTP hoặc không dựng được bản tin); xem log máy chủ HIS tại thời điểm gửi";

        private FhirProcessor fhirProcessor;

        /// <summary>vCong 62522: địa chỉ FHIR đang gửi (không chứa tài khoản/mật khẩu), dùng trong thông báo lỗi.</summary>
        private string fhirUri;

        /// <summary>vCong 62522: đã đưa thông báo lỗi có nguồn vào param (tránh báo lặp ở catch ngoài).</summary>
        private bool errorReported = false;

        internal PacsBackKhoaProcessor()
            : base()
        {
        }

        internal PacsBackKhoaProcessor(CommonParam param)
            : base(param)
        {

        }

        bool IPacsProcessor.SendOrder(PacsOrderData data, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            bool result = false;
            this.errorReported = false;
            try
            {
                bool? valid = null;
                V_HIS_ROOM exeRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == data.ServiceReq.EXECUTE_ROOM_ID);
                string newHeadline = String.Format("Gửi chỉ định {0} sang PACS Bách Khoa thất bại", data.ServiceReq.SERVICE_REQ_CODE);
                string deleteHeadline = String.Format("Gửi hủy chỉ định {0} sang PACS Bách Khoa thất bại", data.ServiceReq.SERVICE_REQ_CODE);

                List<string> cfgs = PacsCFG.FHIR_CONNECT_INFO.Split('|').ToList();
                if (cfgs == null || cfgs.Count < 3)
                {
                    this.SetFhirConfigError();
                    throw new ArgumentNullException("Cau hinh FHIR OPTION thieu thong tin");
                }

                string uri = cfgs[0];
                string loginname = cfgs[1];
                string password = cfgs[2];

                if (String.IsNullOrWhiteSpace(uri) || String.IsNullOrWhiteSpace(loginname) || String.IsNullOrWhiteSpace(password))
                {
                    this.SetFhirConfigError();
                    throw new ArgumentNullException("Cau hinh FHIR OPTION thieu thong tin");
                }

                this.fhirUri = uri;
                fhirProcessor = new FhirProcessor(uri, loginname, password, Config.HisEmployeeCFG.DATA, Config.HisServiceCFG.DATA_VIEW, Config.HisMachineCFG.DATA, PacsCFG.INSTRUCTION_NOTE_OPTION);

                List<long> successIds = new List<long>();
                if (IsNotNullOrEmpty(data.Inserts) ||
                    (data.ServiceReq.IS_SENT_EXT == Constant.IS_TRUE && data.ServiceReq.IS_UPDATED_EXT == Constant.IS_TRUE && IsNotNullOrEmpty(data.Availables)))
                {
                    List<HIS_SERE_SERV> listSereServ = null;
                    //Inserts rong => day la GOI CAP NHAT tu dong cua tien trinh nen (gui lai ca y lenh).
                    //Cac duong con lai (gui tay RequestOrder, doi trang thai, huy, cap nhat vien phi...)
                    //deu tu dat Inserts nen khong bi coi la goi cap nhat tu dong.
                    bool isAutoResendPacket = false;
                    if (IsNotNullOrEmpty(data.Inserts))
                    {
                        listSereServ = data.Inserts;
                    }
                    else
                    {
                        listSereServ = data.Availables;
                        isAutoResendPacket = true;
                    }

                    List<HIS_SERE_SERV_EXT> sereServExt = ProcessGetSsextBySsId(listSereServ);
                    foreach (HIS_SERE_SERV sereServ in listSereServ)
                    {
                        HIS_SERE_SERV_EXT ext = IsNotNullOrEmpty(sereServExt) ? sereServExt.FirstOrDefault(o => o.SERE_SERV_ID == sereServ.ID) : null;

                        //CHI chan goi cap nhat TU DONG khi dich vu da co ket qua tu PACS:
                        //gui lai la PUT de tron goi len cung bundle id, se de mat ban tin ket qua dang luu ben PACS.
                        //Gui tay va cac duong khac van gui binh thuong - do la chi thi tuong minh cua nguoi dung.
                        //Van tinh la thanh cong de UpdateStatus xoa co IS_UPDATED_EXT, neu khong job se lap lai moi nhip.
                        if (isAutoResendPacket && ext != null && !String.IsNullOrWhiteSpace(ext.CONCLUDE))
                        {
                            if (!valid.HasValue) valid = true;
                            LogSystem.Warn(String.Format("Bo qua goi cap nhat tu dong sang PACS vi dich vu da co ket qua. SERE_SERV_ID: {0}", sereServ.ID));
                            LogAction.Warn(String.Format("Bo qua goi cap nhat tu dong sang PACS vi dich vu da co ket qua. SERE_SERV_ID: {0}", sereServ.ID));
                            continue;
                        }

                        string studyID = "";
                        V_HIS_ROOM reqRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == data.ServiceReq.REQUEST_ROOM_ID);

                        bool sendSuccess = false;
                        this.lastError = null;
                        if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.FILE)
                        {
                            sendSuccess = SendNewOrderByFile(data.Treatment, data.ServiceReq, sereServ, reqRoom, ext, exeRoom);
                        }
                        else
                        {
                            sendSuccess = fhirProcessor.SendNewOrder(data.Treatment, data.ServiceReq, sereServ, reqRoom, ext, ref studyID);
                            if (!sendSuccess)
                            {
                                this.lastError = this.MakeFhirSendError(newHeadline);
                            }
                        }
                        if (!sendSuccess)
                        {
                            //vCong 62522: ke ca truong hop van tinh la thanh cong ben duoi (goi cap nhat), van bao ly do cho nguoi gui lai
                            this.ReportLastError();
                        }

                        if (sendSuccess)
                        {
                            if (!valid.HasValue) valid = true;
                            successIds.Add(sereServ.ID);

                            //studyID do PACS tra ve -> bind
                            if (ext != null && !String.IsNullOrWhiteSpace(studyID))
                            {
                                sqls.Add("UPDATE HIS_SERE_SERV_EXT SET JSON_PRINT_ID = :" + SqlBind.AddP(sqlParams, "studyID:" + studyID) + " WHERE ID = :" + SqlBind.AddP(sqlParams, ext.ID));
                            }
                            else if (!IsNotNull(ext))
                            {
                                sqls.Add("INSERT INTO HIS_SERE_SERV_EXT(SERE_SERV_ID, JSON_PRINT_ID, TDL_SERVICE_REQ_ID, TDL_TREATMENT_ID) VALUES(:" + SqlBind.AddP(sqlParams, sereServ.ID)
                                    + ", :" + SqlBind.AddP(sqlParams, "studyID:" + studyID)
                                    + ", :" + SqlBind.AddP(sqlParams, sereServ.SERVICE_REQ_ID)
                                    + ", :" + SqlBind.AddP(sqlParams, sereServ.TDL_TREATMENT_ID) + ")");
                            }
                            if (PacsCFG.CONNECTION_TYPE != PacsConnectionType.FILE)
                                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, ".Kết quả: Thành công.")
                                .ServiceReqCode(data.ServiceReq.SERVICE_REQ_CODE)
                                .Run();
                        }
                        else if (data.ServiceReq.IS_SENT_EXT == Constant.IS_TRUE && data.ServiceReq.IS_UPDATED_EXT == Constant.IS_TRUE)
                        {
                            valid = true;
                            if (PacsCFG.CONNECTION_TYPE != PacsConnectionType.FILE)
                                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, ". Kết quả: Thành công. IS_SENT_EXT = 1, IS_UPDATED_EXT = 1")
                                .ServiceReqCode(data.ServiceReq.SERVICE_REQ_CODE)
                                .Run();
                        }
                        else
                        {
                            valid = false;
                            if (PacsCFG.CONNECTION_TYPE != PacsConnectionType.FILE)
                                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, ". Kết quả: Thất bại.")
                                .ServiceReqCode(data.ServiceReq.SERVICE_REQ_CODE)
                                .Run();
                        }
                    }
                }

                if (IsNotNullOrEmpty(data.Deletes))
                {
                    List<HIS_SERE_SERV_EXT> sereServExt = ProcessGetSsextBySsId(data.Deletes);
                    foreach (HIS_SERE_SERV sereServ in data.Deletes)
                    {
                        HIS_SERE_SERV_EXT ext = IsNotNullOrEmpty(sereServExt) ? sereServExt.FirstOrDefault(o => o.SERE_SERV_ID == sereServ.ID) : null;
                        if (ext != null && !String.IsNullOrWhiteSpace(ext.JSON_PRINT_ID))
                        {
                            string bundleId = ext.JSON_PRINT_ID.Replace("studyID:", "").Trim();
                            bool deleteSuccess = false;
                            this.lastError = null;
                            if (PacsCFG.CONNECTION_TYPE == PacsConnectionType.FILE)
                            {
                                deleteSuccess = SendDeleteOrderByFile(data.ServiceReq, sereServ, exeRoom);
                            }
                            else
                            {
                                deleteSuccess = fhirProcessor.SendDeleteFhir(bundleId);
                                if (!deleteSuccess)
                                {
                                    this.lastError = this.MakeFhirSendError(deleteHeadline);
                                }
                            }
                            if (!deleteSuccess)
                            {
                                this.ReportLastError();
                            }

                            if (deleteSuccess)
                            {
                                if (!valid.HasValue) valid = true;
                                successIds.Add(sereServ.ID);
                                if (PacsCFG.CONNECTION_TYPE != PacsConnectionType.FILE)
                                    new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, ".Kết quả: Thành công.")
                                .ServiceReqCode(data.ServiceReq.SERVICE_REQ_CODE)
                                .Run();
                            }
                            else
                            {
                                valid = false;
                                if (PacsCFG.CONNECTION_TYPE != PacsConnectionType.FILE)
                                    new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, ".Kết quả: Thất bại.")
                                .ServiceReqCode(data.ServiceReq.SERVICE_REQ_CODE)
                                .Run();
                            }
                        }
                    }
                }

                if (IsNotNullOrEmpty(successIds))
                {
                    string sql = "UPDATE HIS_SERE_SERV SET IS_SENT_EXT = 1 WHERE IS_SENT_EXT IS NULL AND " + SqlBind.AddIn(sqlParams, "ID", successIds);
                    sqls.Add(sql);
                }

                Inventec.Common.Logging.LogAction.Debug("IsSuccess: " + valid);
                data.IsSuccess = valid;
                return true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogAction.Error(ex);
                if (!this.errorReported)
                {
                    //vCong 62522: FHIR_CONNECT_INFO rong thi Split nem NullReference => van la thieu cau hinh
                    if (String.IsNullOrWhiteSpace(PacsCFG.FHIR_CONNECT_INFO))
                    {
                        this.SetFhirConfigError();
                    }
                    else
                    {
                        IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(ex, PARTNER, null,
                            "Gửi chỉ định " + (data != null && data.ServiceReq != null ? data.ServiceReq.SERVICE_REQ_CODE + " " : "") + "sang PACS Bách Khoa thất bại"));
                    }
                }
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, "", "", string.Format(". Kết quả: Thất bại. Nội dung: {0}", ex.ToString()))
                            .ServiceReqCode(data.ServiceReq.SERVICE_REQ_CODE)
                            .Run();
                result = false;
            }
            return result;
        }

        /// <summary>vCong 62522: lý do (đã gắn nguồn lỗi) của lần gửi/hủy chỉ định gần nhất thất bại.</summary>
        private string lastError;

        /// <summary>
        /// vCong 62522: đưa lý do lần gửi gần nhất thất bại vào param trả về máy trạm (gửi lại chỉ định thấy được).
        /// </summary>
        private void ReportLastError()
        {
            if (!String.IsNullOrWhiteSpace(this.lastError))
            {
                IntegrationErrorUtil.Add(param, this.lastError);
            }
        }

        /// <summary>
        /// vCong 62522: thiếu thông tin kết nối FHIR. Giữ MessageCode cũ (HisServiceReq_CauHinhFHIRThieuThongTin), câu có nguồn lỗi + khóa cấu hình.
        /// </summary>
        private void SetFhirConfigError()
        {
            IntegrationErrorUtil.SetConfigError(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_CauHinhFHIRThieuThongTin, PARTNER,
                "khóa cấu hình MOS.PACS.FHIR_CONNECT_INFO phải khai báo đủ địa chỉ|tài khoản|mật khẩu của PACS");
            this.errorReported = true;
        }

        /// <summary>
        /// vCong 62522: FhirProcessor trả false (thư viện không cho biết lý do).
        /// </summary>
        private string MakeFhirSendError(string headline)
        {
            return IntegrationErrorMessage.Build(ErrorSource.Connection, PARTNER,
                String.Format("{0}: PACS Bách Khoa ({1}) không tiếp nhận bản tin FHIR", headline, this.fhirUri), FHIR_NO_REASON);
        }

        /// <summary>
        /// vCong 62522: ghi file bản tin vào thư mục chia sẻ thất bại (MOS.UTILITY.FileHandler nuốt exception, chỉ trả false).
        /// </summary>
        private static string MakeFileWriteError(PacsFileAddress fileAdd, string headline)
        {
            return IntegrationErrorMessage.Build(ErrorSource.Connection, PARTNER,
                String.Format("{0}: không ghi được file bản tin vào thư mục chia sẻ của PACS (máy {1}, thư mục {2})", headline,
                    fileAdd != null ? fileAdd.Ip : "", fileAdd != null ? fileAdd.SaveFolder : ""),
                "Kiểm tra máy chủ HIS truy cập được thư mục chia sẻ (hoặc FTP), tài khoản/mật khẩu trong khóa cấu hình MOS.PACS.FILE_ADDRESS và quyền ghi thư mục; lỗi gốc xem log máy chủ HIS");
        }

        /// <summary>vCong 62522: phòng xử lý chưa khai báo thư mục PACS (gửi qua file).</summary>
        private static string MakeRoomFileConfigError(V_HIS_ROOM exeRoom, string headline)
        {
            return IntegrationErrorMessage.ConfigError(PARTNER, String.Format("{0}: phòng {1} ({2}) chưa được cấu hình thư mục trao đổi file với PACS (khóa cấu hình MOS.PACS.FILE_ADDRESS)",
                headline, exeRoom != null ? exeRoom.ROOM_NAME : "", exeRoom != null ? exeRoom.ROOM_CODE : ""));
        }

        private List<HIS_SERE_SERV_EXT> ProcessGetSsextBySsId(List<HIS_SERE_SERV> listSereServ)
        {
            List<HIS_SERE_SERV_EXT> result = null;
            try
            {
                if (IsNotNullOrEmpty(listSereServ))
                {
                    List<long> sereServIds = listSereServ.Select(s => s.ID).Distinct().ToList();
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    string sql = "SELECT * FROM HIS_SERE_SERV_EXT WHERE " + SqlBind.AddIn(ps, "SERE_SERV_ID", sereServIds);
                    result = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV_EXT>(sql, ps);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogAction.Error(ex);
            }
            return result;
        }

        void IPacsProcessor.UpdateStatus(List<PacsOrderData> listData, List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                List<long> newIds = new List<long>();
                List<long> updateIds = new List<long>();

                foreach (PacsOrderData item in listData)
                {
                    if (!item.IsSuccess.HasValue) continue;
                    if (item.IsSuccess.Value)
                    {
                        if (!item.ServiceReq.IS_SENT_EXT.HasValue)
                        {
                            newIds.Add(item.ServiceReq.ID);
                        }
                        else if (item.ServiceReq.IS_SENT_EXT == Constant.IS_TRUE
                            && item.ServiceReq.IS_UPDATED_EXT == Constant.IS_TRUE)
                        {
                            updateIds.Add(item.ServiceReq.ID);
                        }
                    }
                }

                if (IsNotNullOrEmpty(newIds))
                {
                    string sql = "UPDATE HIS_SERVICE_REQ SET IS_SENT_EXT = 1, IS_UPDATED_EXT = NULL WHERE " + SqlBind.AddIn(sqlParams, "ID", newIds);
                    sqls.Add(sql);
                }
                if (IsNotNullOrEmpty(updateIds))
                {
                    string sql = "UPDATE HIS_SERVICE_REQ SET IS_UPDATED_EXT = NULL WHERE IS_UPDATED_EXT IS NOT NULL AND " + SqlBind.AddIn(sqlParams, "ID", updateIds);
                    sqls.Add(sql);
                }

                if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    LogSystem.Warn("Update Status Pacs that bai sql: " + string.Join("\r\n", sqls));
                    LogAction.Warn("Update Status Pacs that bai sql: " + string.Join("\r\n", sqls));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogAction.Error(ex);
            }
        }

        bool IPacsProcessor.UpdatePatientInfo(HIS_PATIENT patient, ref List<string> messages)
        {
            bool result = true;
            try
            {
                if (IsNotNull(patient))
                {
                    List<string> cfgs = PacsCFG.FHIR_CONNECT_INFO.Split('|').ToList();
                    if (cfgs == null || cfgs.Count < 3)
                    {
                        this.SetFhirConfigError();
                        throw new ArgumentNullException("Cau hinh FHIR OPTION thieu thong tin");
                    }

                    string uri = cfgs[0];
                    string loginname = cfgs[1];
                    string password = cfgs[2];

                    if (String.IsNullOrWhiteSpace(uri) || String.IsNullOrWhiteSpace(loginname) || String.IsNullOrWhiteSpace(password))
                    {
                        this.SetFhirConfigError();
                        throw new ArgumentNullException("Cau hinh FHIR OPTION thieu thong tin");
                    }

                    var fhirProcessor = new FhirProcessor(uri, loginname, password, Config.HisEmployeeCFG.DATA, Config.HisServiceCFG.DATA_VIEW, Config.HisMachineCFG.DATA, PacsCFG.INSTRUCTION_NOTE_OPTION);

                    HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
                    filter.IS_NOT_SENT__OR__UPDATED = false; //lay cac y lenh chua gui sang PACS hoac co cap nhat
                    filter.SERVICE_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL;
                    filter.ALLOW_SEND_PACS = true;
                    filter.NOT_IN_SERVICE_REQ_TYPE_IDs = new List<long>() { IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN };
                    filter.TDL_PATIENT_ID = patient.ID;
                    List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().Get(filter);
                    if (IsNotNullOrEmpty(serviceReqs))
                    {
                        List<HIS_SERE_SERV> sereServs = new List<HIS_SERE_SERV>();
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

                        List<PacsOrderData> orderData = GetDataProcessor.Prepare(sereServs, serviceReqs);

                        foreach (var data in orderData)
                        {
                            if (IsNotNullOrEmpty(data.Availables))
                            {
                                List<HIS_SERE_SERV_EXT> sereServExt = ProcessGetSsextBySsId(data.Availables);
                                foreach (HIS_SERE_SERV sereServ in data.Availables)
                                {
                                    if (sereServ.IS_DELETE == Constant.IS_TRUE)
                                    {
                                        HIS_SERE_SERV_EXT ext = IsNotNullOrEmpty(sereServExt) ? sereServExt.FirstOrDefault(o => o.SERE_SERV_ID == sereServ.ID) : null;
                                        if (ext != null && !String.IsNullOrWhiteSpace(ext.JSON_PRINT_ID))
                                        {
                                            string bundleId = ext.JSON_PRINT_ID.Replace("studyID:", "").Trim();
                                            if (!fhirProcessor.SendDeleteFhir(bundleId))
                                            {
                                                Inventec.Common.Logging.LogSystem.Error("Gui chi dinh sang he thong PACS that bai");
                                                Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => sereServ), sereServ));
                                                Inventec.Common.Logging.LogAction.Error("Gui chi dinh sang he thong PACS that bai");
                                                Inventec.Common.Logging.LogAction.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => sereServ), sereServ));
                                                return false;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        V_HIS_ROOM reqRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == data.ServiceReq.REQUEST_ROOM_ID);
                                        HIS_SERE_SERV_EXT ext = IsNotNullOrEmpty(sereServExt) ? sereServExt.FirstOrDefault(o => o.SERE_SERV_ID == sereServ.ID) : null;
                                        string studyID = "";
                                        if (!fhirProcessor.SendNewOrder(data.Treatment, data.ServiceReq, sereServ, reqRoom, ext, ref studyID))
                                        {
                                            Inventec.Common.Logging.LogSystem.Error("Gui chi dinh sang he thong PACS that bai");
                                            Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => sereServ), sereServ));
                                            Inventec.Common.Logging.LogAction.Error("Gui chi dinh sang he thong PACS that bai");
                                            Inventec.Common.Logging.LogAction.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => sereServ), sereServ));
                                            return false;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogAction.Error(ex);
                result = false;
            }
            return result;
        }

        private bool SendNewOrderByFile(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ, V_HIS_ROOM room, HIS_SERE_SERV_EXT ext, V_HIS_ROOM exeRoom)
        {
            string headline = String.Format("Gửi chỉ định {0} sang PACS Bách Khoa thất bại", serviceReq != null ? serviceReq.SERVICE_REQ_CODE : "");
            try
            {
                PacsFileAddress fileAdd = PacsCFG.PACS_FILE_ADDRESSES.FirstOrDefault(o => o.RoomCode == exeRoom.ROOM_CODE && !String.IsNullOrWhiteSpace(o.SaveFolder));
                if (fileAdd == null)
                {
                    LogSystem.Warn("Phong xu ly khong co cau hinh dia chi file PACS: " + exeRoom.ROOM_CODE);
                    this.lastError = MakeRoomFileConfigError(exeRoom, headline);
                    return false;
                }

                string jsonData = fhirProcessor.SerializeOrderToJson(treatment, serviceReq, sereServ, room, ext);
                if (String.IsNullOrWhiteSpace(jsonData))
                {
                    LogSystem.Warn("Loi tao du lieu FHIR SERE_SERV_ID: " + sereServ.ID);
                    this.lastError = IntegrationErrorMessage.SoftwareError(PARTNER, headline + ": không dựng được bản tin FHIR cho dịch vụ " + sereServ.TDL_SERVICE_CODE,
                        "MOS.PACS.Fhir trả về rỗng; xem log máy chủ HIS");
                    return false;
                }
                string fileName = string.Format("POST_{0}.json", sereServ.ID);

                if (FileHandler.Write(fileAdd.Ip, fileAdd.User, fileAdd.Password, jsonData, fileName, fileAdd.SaveFolder, fileAdd.GetFileHandlerType()))
                {
                    new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format("SaveFolder: {0}. FileName: {1}. Kết quả: Thành công.", fileAdd.SaveFolder, fileName))
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                            .Run();
                    return true;
                }
                else
                {
                    new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format("SaveFolder: {0}. FileName: {1}. Kết quả: Thất bại.", fileAdd.SaveFolder, fileName))
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                            .Run();
                    LogSystem.Error("Luu file FHIR sang PACS that bai. IP: " + fileAdd.Ip + "; SaveFolder: " + fileAdd.SaveFolder);
                    this.lastError = MakeFileWriteError(fileAdd, headline);
                    return false;
                }
            }
            catch (Exception ex)
            {
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, "", "", string.Format(". Kết quả: Thất bại. Nội dung: {0}", ex.ToString()))
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                            .Run();
                LogSystem.Error(ex);
                this.lastError = IntegrationErrorMessage.FromException(ex, PARTNER, null, headline);
                return false;
            }
        }

        private bool SendDeleteOrderByFile(HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ, V_HIS_ROOM exeRoom)
        {
            string headline = String.Format("Gửi hủy chỉ định {0} sang PACS Bách Khoa thất bại", serviceReq != null ? serviceReq.SERVICE_REQ_CODE : "");
            try
            {
                PacsFileAddress fileAdd = PacsCFG.PACS_FILE_ADDRESSES.FirstOrDefault(o => o.RoomCode == exeRoom.ROOM_CODE && !String.IsNullOrWhiteSpace(o.SaveFolder));
                if (fileAdd == null)
                {
                    LogSystem.Warn("Phong xu ly khong co cau hinh dia chi file PACS: " + exeRoom.ROOM_CODE);
                    this.lastError = MakeRoomFileConfigError(exeRoom, headline);
                    return false;
                }

                var deleteData = new { Action = "DELETE", SereServId = sereServ.ID, ServiceReqCode = serviceReq.SERVICE_REQ_CODE, ServiceCode = sereServ.TDL_SERVICE_CODE };
                string jsonData = Newtonsoft.Json.JsonConvert.SerializeObject(deleteData);
                string fileName = string.Format("DELETE_{0}.json", sereServ.ID);

                if (FileHandler.Write(fileAdd.Ip, fileAdd.User, fileAdd.Password, jsonData, fileName, fileAdd.SaveFolder, fileAdd.GetFileHandlerType()))
                {
                    new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format("SaveFolder: {0}. FileName: {1}. Kết quả gửi file Xóa: Thành công.", fileAdd.SaveFolder, fileName))
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                            .Run();
                    return true;
                }
                else
                {
                    new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, exeRoom.ROOM_NAME, string.Format("SaveFolder: {0}. FileName: {1}. Kết quả gửi file Xóa: Thất bại.", fileAdd.SaveFolder, fileName))
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                            .Run();
                    LogSystem.Error("Luu file FHIR DELETE sang PACS that bai. IP: " + fileAdd.Ip + "; SaveFolder: " + fileAdd.SaveFolder);
                    this.lastError = MakeFileWriteError(fileAdd, headline);
                    return false;
                }
            }
            catch (Exception ex)
            {
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, "", "", string.Format(". Kết quả: Thất bại. Nội dung: {0}", ex.ToString()))
                            .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                            .Run();
                LogSystem.Error(ex);
                this.lastError = IntegrationErrorMessage.FromException(ex, PARTNER, null, headline);
                return false;
            }
        }
    }
}
