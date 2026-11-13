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
using MOS.TDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Pacs.PacsProcessor.PacsCarestream
{
    /// <summary>
    /// Gui chi dinh CDHA sang he thong PACS Carestream qua API /api/neworder.
    /// Moi dich vu (HIS_SERE_SERV) la mot ban tin rieng vi payload cua PACS chi chua mot MaDichVu.
    /// </summary>
    class CarestreamProcessor : BusinessBase, IPacsProcessor
    {
        private static readonly IntegrationPartner PARTNER = CarestreamApiClient.PARTNER;

        /// <summary>
        /// vCong 62522: lý do (đã gắn nguồn lỗi) của lần gửi gần nhất thất bại.
        /// SendOrder đưa vào param (người dùng gửi lại chỉ định thấy được), cập nhật thông tin bệnh nhân chỉ ghi log.
        /// </summary>
        private string lastError;

        internal CarestreamProcessor()
            : base()
        {
        }

        internal CarestreamProcessor(CommonParam param)
            : base(param)
        {
        }

        bool IPacsProcessor.SendOrder(PacsOrderData data, ref List<string> sqls)
        {
            try
            {
                CarestreamInfo cfg = PacsCFG.CARESTREAM_INFO;
                if (cfg == null || !cfg.IsValid())
                {
                    LogSystem.Warn("Cau hinh MOS.PACS.CARESTREAM_CONNECT_INFO thieu thong tin ket noi PACS");
                    IntegrationErrorUtil.SetConfigError(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_ChuaDuocCauHinhTichHopPacs, PARTNER,
                        "thiếu ApiBaseUrl, UserName hoặc Password trong khóa cấu hình MOS.PACS.CARESTREAM_CONNECT_INFO");
                    return false;
                }

                V_HIS_ROOM exeRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == data.ServiceReq.EXECUTE_ROOM_ID);

                bool? valid = null;
                List<long> successIds = new List<long>();

                //Xac dinh danh sach dich vu can gui va trang thai tuong ung.
                //Inserts rong nhung y lenh co co cap nhat => day la goi CAP NHAT (gui lai ca y lenh).
                List<HIS_SERE_SERV> listSereServ = null;
                string trangThai = PacsCarestreamOrderStatus.NEW;
                bool isAutoResendPacket = false;

                if (IsNotNullOrEmpty(data.Inserts))
                {
                    listSereServ = data.Inserts;
                }
                else if (data.ServiceReq.IS_SENT_EXT == Constant.IS_TRUE
                    && data.ServiceReq.IS_UPDATED_EXT == Constant.IS_TRUE
                    && IsNotNullOrEmpty(data.Availables))
                {
                    listSereServ = data.Availables;
                    trangThai = PacsCarestreamOrderStatus.UPDATE;
                    isAutoResendPacket = true;
                }

                if (IsNotNullOrEmpty(listSereServ))
                {
                    List<HIS_SERE_SERV_EXT> sereServExts = ProcessGetSsextBySsId(listSereServ);
                    foreach (HIS_SERE_SERV sereServ in listSereServ)
                    {
                        HIS_SERE_SERV_EXT ext = IsNotNullOrEmpty(sereServExts)
                            ? sereServExts.FirstOrDefault(o => o.SERE_SERV_ID == sereServ.ID)
                            : null;

                        //Chan goi cap nhat TU DONG khi dich vu da co ket qua: gui lai se lam PACS ghi de
                        //thong tin ca chup dang co. Gui tay va cac duong khac van gui binh thuong.
                        //Van tinh la thanh cong de UpdateStatus xoa co IS_UPDATED_EXT, neu khong job se lap lai moi nhip.
                        if (isAutoResendPacket && ext != null && !String.IsNullOrWhiteSpace(ext.CONCLUDE))
                        {
                            if (!valid.HasValue) valid = true;
                            LogSystem.Warn(String.Format("Bo qua goi cap nhat tu dong sang PACS vi dich vu da co ket qua. SERE_SERV_ID: {0}", sereServ.ID));
                            continue;
                        }

                        if (this.SendOrder(data.Treatment, data.ServiceReq, sereServ, exeRoom, trangThai, cfg))
                        {
                            if (!valid.HasValue) valid = true;
                            successIds.Add(sereServ.ID);
                        }
                        else if (isAutoResendPacket)
                        {
                            //goi cap nhat that bai: van xoa co de job khong lap lai vo han,
                            //nguoi dung se gui lai bang tay neu can
                            valid = true;
                            this.ReportLastError();
                        }
                        else
                        {
                            valid = false;
                            this.ReportLastError();
                        }
                    }
                }

                if (IsNotNullOrEmpty(data.Deletes))
                {
                    foreach (HIS_SERE_SERV sereServ in data.Deletes)
                    {
                        if (this.SendOrder(data.Treatment, data.ServiceReq, sereServ, exeRoom, PacsCarestreamOrderStatus.CANCEL, cfg))
                        {
                            if (!valid.HasValue) valid = true;
                            successIds.Add(sereServ.ID);
                        }
                        else
                        {
                            valid = false;
                            this.ReportLastError();
                        }
                    }
                }

                if (IsNotNullOrEmpty(successIds))
                {
                    string sql = "UPDATE HIS_SERE_SERV SET IS_SENT_EXT = 1 WHERE IS_SENT_EXT IS NULL AND %IN_CLAUSE%";
                    sql = DAOWorker.SqlDAO.AddInClause(successIds, sql, "ID");
                    sqls.Add(sql);
                }

                data.IsSuccess = valid;
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogAction.Error(ex);
                IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(ex, PARTNER, null,
                    "Gửi chỉ định " + (data != null && data.ServiceReq != null ? data.ServiceReq.SERVICE_REQ_CODE + " " : "") + "sang PACS Carestream thất bại"));
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, "", "", String.Format(". Kết quả: Thất bại. Nội dung: {0}", ex.ToString()))
                    .ServiceReqCode(data.ServiceReq != null ? data.ServiceReq.SERVICE_REQ_CODE : "")
                    .Run();
                return false;
            }
        }

        /// <summary>
        /// vCong 62522: đưa lý do lần gửi gần nhất thất bại (đã gắn nguồn lỗi) vào param trả về máy trạm.
        /// </summary>
        private void ReportLastError()
        {
            if (!String.IsNullOrWhiteSpace(this.lastError))
            {
                IntegrationErrorUtil.Add(param, this.lastError);
            }
        }

        /// <summary>
        /// vCong 62522: câu nghiệp vụ theo trạng thái gửi.
        /// </summary>
        private static string MakeHeadline(HIS_SERVICE_REQ serviceReq, string trangThai)
        {
            string code = serviceReq != null ? serviceReq.SERVICE_REQ_CODE : "";
            if (trangThai == PacsCarestreamOrderStatus.CANCEL)
            {
                return String.Format("Gửi hủy chỉ định {0} sang PACS Carestream thất bại", code);
            }
            if (trangThai == PacsCarestreamOrderStatus.UPDATE)
            {
                return String.Format("Gửi cập nhật chỉ định {0} sang PACS Carestream thất bại", code);
            }
            return String.Format("Gửi chỉ định {0} sang PACS Carestream thất bại", code);
        }

        /// <summary>
        /// Gui mot dich vu sang PACS voi trang thai NEW / UPDATE / CANCEL
        /// </summary>
        private bool SendOrder(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ,
            V_HIS_ROOM exeRoom, string trangThai, CarestreamInfo cfg)
        {
            string roomName = exeRoom != null ? exeRoom.ROOM_NAME : "";
            string headline = MakeHeadline(serviceReq, trangThai);
            this.lastError = null;
            try
            {
                if (String.IsNullOrWhiteSpace(sereServ.TDL_PACS_TYPE_CODE))
                {
                    //PACS bat buoc co NhomDichVu, thieu thi gui bao nhieu lan cung bi tu choi
                    LogSystem.Warn(String.Format("Dich vu chua cau hinh nhom PACS (TDL_PACS_TYPE_CODE). SERE_SERV_ID: {0}, ma dich vu: {1}",
                        sereServ.ID, sereServ.TDL_SERVICE_CODE));
                    new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, roomName,
                        String.Format(". SereServId: {0}. Kết quả: Thất bại. Nội dung: Dịch vụ chưa cấu hình nhóm PACS.", sereServ.ID))
                        .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                        .Run();
                    this.lastError = IntegrationErrorMessage.BusinessError(PARTNER, String.Format(
                        "{0}: dịch vụ {1} - {2} chưa khai báo loại PACS (nhóm dịch vụ PACS) trong danh mục dịch vụ HIS nên PACS Carestream không nhận được",
                        headline, sereServ.TDL_SERVICE_CODE, sereServ.TDL_SERVICE_NAME));
                    return false;
                }

                PacsCarestreamOrderTDO order = CarestreamMapper.MakeOrder(treatment, serviceReq, sereServ, trangThai);
                string logData = Newtonsoft.Json.JsonConvert.SerializeObject(order);

                CarestreamApiResult result = CarestreamApiClient.Post(cfg, CarestreamApiClient.PATH_NEW_ORDER, order, logData);

                if (result.IsSuccess())
                {
                    new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, roomName,
                        String.Format(". SereServId: {0}. Trạng thái: {1}. Kết quả: Thành công.", sereServ.ID, trangThai))
                        .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                        .Run();
                    return true;
                }

                //vCong 62522: ly do da gan nguon loi (ket noi / dang nhap / cau hinh / PACS tu choi)
                Exception error = result.ToError();
                this.lastError = IntegrationErrorMessage.FromException(error, PARTNER, null, headline);

                LogSystem.Warn(String.Format("Gui chi dinh sang PACS Carestream that bai. MaChiDinh: {0}, TrangThai: {1}. {2}",
                    order.MaChiDinh, trangThai, result.Describe()));
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, roomName,
                    String.Format(". SereServId: {0}. Trạng thái: {1}. Kết quả: Thất bại. Nội dung: {2}", sereServ.ID, trangThai, IntegrationErrorMessage.TagException(error, PARTNER)))
                    .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                    .Run();
                return false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.lastError = IntegrationErrorMessage.FromException(ex, PARTNER, null, headline);
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, roomName,
                    String.Format(". SereServId: {0}. Kết quả: Thất bại. Nội dung: {1}", sereServ.ID, ex.ToString()))
                    .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                    .Run();
                return false;
            }
        }

        private List<HIS_SERE_SERV_EXT> ProcessGetSsextBySsId(List<HIS_SERE_SERV> listSereServ)
        {
            try
            {
                if (!IsNotNullOrEmpty(listSereServ))
                {
                    return null;
                }
                List<long> sereServIds = listSereServ.Select(s => s.ID).Distinct().ToList();
                string sql = "SELECT * FROM HIS_SERE_SERV_EXT WHERE %IN_CLAUSE%";
                sql = DAOWorker.SqlDAO.AddInClause(sereServIds, sql, "SERE_SERV_ID");
                return DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV_EXT>(sql);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        void IPacsProcessor.UpdateStatus(List<PacsOrderData> listData, List<string> sqls)
        {
            try
            {
                List<long> newIds = new List<long>();
                List<long> updateIds = new List<long>();

                foreach (PacsOrderData item in listData)
                {
                    if (!item.IsSuccess.HasValue || !item.IsSuccess.Value) continue;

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

                if (IsNotNullOrEmpty(newIds))
                {
                    string sql = "UPDATE HIS_SERVICE_REQ SET IS_SENT_EXT = 1, IS_UPDATED_EXT = NULL WHERE %IN_CLAUSE% ";
                    sql = DAOWorker.SqlDAO.AddInClause(newIds, sql, "ID");
                    sqls.Add(sql);
                }
                if (IsNotNullOrEmpty(updateIds))
                {
                    string sql = "UPDATE HIS_SERVICE_REQ SET IS_UPDATED_EXT = NULL WHERE IS_UPDATED_EXT IS NOT NULL AND %IN_CLAUSE% ";
                    sql = DAOWorker.SqlDAO.AddInClause(updateIds, sql, "ID");
                    sqls.Add(sql);
                }

                if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls))
                {
                    LogSystem.Warn("Update Status Pacs Carestream that bai sql: " + String.Join("\r\n", sqls));
                    LogAction.Warn("Update Status Pacs Carestream that bai sql: " + String.Join("\r\n", sqls));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogAction.Error(ex);
            }
        }

        /// <summary>
        /// Benh nhan doi thong tin hanh chinh => gui lai cac y lenh chua xu ly de PACS cap nhat theo.
        /// </summary>
        bool IPacsProcessor.UpdatePatientInfo(HIS_PATIENT patient, ref List<string> messages)
        {
            try
            {
                if (!IsNotNull(patient))
                {
                    return true;
                }

                CarestreamInfo cfg = PacsCFG.CARESTREAM_INFO;
                if (cfg == null || !cfg.IsValid())
                {
                    LogSystem.Warn("Khong gui cap nhat thong tin benh nhan sang PACS Carestream vi thieu cau hinh");
                    return false;
                }

                HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
                filter.IS_NOT_SENT__OR__UPDATED = false; //lay cac y lenh chua gui sang PACS hoac co cap nhat
                filter.SERVICE_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL;
                filter.ALLOW_SEND_PACS = true;
                filter.NOT_IN_SERVICE_REQ_TYPE_IDs = new List<long>() { IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN };
                filter.TDL_PATIENT_ID = patient.ID;
                List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().Get(filter);

                if (!IsNotNullOrEmpty(serviceReqs))
                {
                    return true;
                }

                List<long> serviceReqIds = serviceReqs.Select(o => o.ID).ToList();
                HisSereServFilterQuery ssFilter = new HisSereServFilterQuery();
                ssFilter.HAS_EXECUTE = true;
                ssFilter.SERVICE_REQ_IDs = serviceReqIds;
                ssFilter.IS_INCLUDE_DELETED = true;
                List<HIS_SERE_SERV> sereServs = new HisSereServGet().Get(ssFilter);

                List<PacsOrderData> orderData = GetDataProcessor.Prepare(sereServs, serviceReqs);
                if (!IsNotNullOrEmpty(orderData))
                {
                    return true;
                }

                bool result = true;
                foreach (PacsOrderData data in orderData)
                {
                    if (!IsNotNullOrEmpty(data.Availables)) continue;

                    V_HIS_ROOM exeRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == data.ServiceReq.EXECUTE_ROOM_ID);
                    foreach (HIS_SERE_SERV sereServ in data.Availables)
                    {
                        string trangThai = sereServ.IS_DELETE == Constant.IS_TRUE
                            ? PacsCarestreamOrderStatus.CANCEL
                            : PacsCarestreamOrderStatus.UPDATE;

                        if (!this.SendOrder(data.Treatment, data.ServiceReq, sereServ, exeRoom, trangThai, cfg))
                        {
                            //ghi nhan that bai nhung van gui tiep cac dich vu con lai
                            LogSystem.Warn("Gui cap nhat thong tin benh nhan sang PACS Carestream that bai. SERE_SERV_ID: " + sereServ.ID + ". " + this.lastError);
                            result = false;
                        }
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogAction.Error(ex);
                return false;
            }
        }
    }
}
