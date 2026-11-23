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
using MOS.LibraryMessage;
using Newtonsoft.Json;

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

        bool IPacsProcessor.SendOrder(PacsOrderData data, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                CarestreamInfo cARESTREAM_INFO = PacsCFG.CARESTREAM_INFO;
                if (cARESTREAM_INFO == null || !cARESTREAM_INFO.IsValid())
                {
                    LogSystem.Warn("Cau hinh MOS.PACS.CARESTREAM_CONNECT_INFO thieu thong tin ket noi PACS");
                    IntegrationErrorUtil.SetConfigError(base.param, Message.Enum.HisServiceReq_ChuaDuocCauHinhTichHopPacs, PARTNER, "thiếu ApiBaseUrl, UserName hoặc Password trong khóa cấu hình MOS.PACS.CARESTREAM_CONNECT_INFO");
                    return false;
                }
                V_HIS_ROOM exeRoom = HisRoomCFG.DATA.FirstOrDefault((V_HIS_ROOM o) => o.ID == data.ServiceReq.EXECUTE_ROOM_ID);
                bool? isSuccess = null;
                List<long> list = new List<long>();
                List<HIS_SERE_SERV> list2 = null;
                string trangThai = "NEW";
                bool flag = false;
                if (IsNotNullOrEmpty(data.Inserts))
                {
                    list2 = data.Inserts;
                }
                else if (data.ServiceReq.IS_SENT_EXT == 1 && data.ServiceReq.IS_UPDATED_EXT == 1 && IsNotNullOrEmpty(data.Availables))
                {
                    list2 = data.Availables;
                    trangThai = "UPDATE";
                    flag = true;
                }
                if (IsNotNullOrEmpty(list2))
                {
                    List<HIS_SERE_SERV_EXT> list3 = ProcessGetSsextBySsId(list2);
                    foreach (HIS_SERE_SERV sereServ in list2)
                    {
                        HIS_SERE_SERV_EXT hIS_SERE_SERV_EXT = (IsNotNullOrEmpty(list3) ? list3.FirstOrDefault((HIS_SERE_SERV_EXT o) => o.SERE_SERV_ID == sereServ.ID) : null);
                        if (flag && hIS_SERE_SERV_EXT != null && !string.IsNullOrWhiteSpace(hIS_SERE_SERV_EXT.CONCLUDE))
                        {
                            if (!isSuccess.HasValue)
                            {
                                isSuccess = true;
                            }
                            LogSystem.Warn($"Bo qua goi cap nhat tu dong sang PACS vi dich vu da co ket qua. SERE_SERV_ID: {sereServ.ID}");
                        }
                        else if (SendOrder(data.Treatment, data.ServiceReq, sereServ, exeRoom, trangThai, cARESTREAM_INFO))
                        {
                            if (!isSuccess.HasValue)
                            {
                                isSuccess = true;
                            }
                            list.Add(sereServ.ID);
                        }
                        else if (flag)
                        {
                            isSuccess = true;
                            ReportLastError();
                        }
                        else
                        {
                            isSuccess = false;
                            ReportLastError();
                        }
                    }
                }
                if (IsNotNullOrEmpty(data.Deletes))
                {
                    foreach (HIS_SERE_SERV delete in data.Deletes)
                    {
                        if (SendOrder(data.Treatment, data.ServiceReq, delete, exeRoom, "CANCEL", cARESTREAM_INFO))
                        {
                            if (!isSuccess.HasValue)
                            {
                                isSuccess = true;
                            }
                            list.Add(delete.ID);
                        }
                        else
                        {
                            isSuccess = false;
                            ReportLastError();
                        }
                    }
                }
                if (IsNotNullOrEmpty(list))
                {
                    string query = "UPDATE HIS_SERE_SERV SET IS_SENT_EXT = 1 WHERE IS_SENT_EXT IS NULL AND %IN_CLAUSE%";
                    query = DAOWorker.SqlDAO.AddInClause(list, query, "ID");
                    sqls.Add(query);
                }
                data.IsSuccess = isSuccess;
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogAction.Error(ex);
                IntegrationErrorUtil.Add(base.param, IntegrationErrorMessage.FromException(ex, PARTNER, null, "Gửi chỉ định " + ((data != null && data.ServiceReq != null) ? (data.ServiceReq.SERVICE_REQ_CODE + " ") : "") + "sang PACS Carestream thất bại"));
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, "", "", $". Kết quả: Thất bại. Nội dung: {ex.ToString()}").ServiceReqCode((data.ServiceReq != null) ? data.ServiceReq.SERVICE_REQ_CODE : "").Run();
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

        void IPacsProcessor.UpdateStatus(List<PacsOrderData> listData, List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                List<long> list = new List<long>();
                List<long> list2 = new List<long>();
                foreach (PacsOrderData listDatum in listData)
                {
                    if (listDatum.IsSuccess.HasValue && listDatum.IsSuccess.Value)
                    {
                        if (!listDatum.ServiceReq.IS_SENT_EXT.HasValue)
                        {
                            list.Add(listDatum.ServiceReq.ID);
                        }
                        else if (listDatum.ServiceReq.IS_SENT_EXT == 1 && listDatum.ServiceReq.IS_UPDATED_EXT == 1)
                        {
                            list2.Add(listDatum.ServiceReq.ID);
                        }
                    }
                }
                if (IsNotNullOrEmpty(list))
                {
                    string query = "UPDATE HIS_SERVICE_REQ SET IS_SENT_EXT = 1, IS_UPDATED_EXT = NULL WHERE %IN_CLAUSE% ";
                    query = DAOWorker.SqlDAO.AddInClause(list, query, "ID");
                    sqls.Add(query);
                }
                if (IsNotNullOrEmpty(list2))
                {
                    string query2 = "UPDATE HIS_SERVICE_REQ SET IS_UPDATED_EXT = NULL WHERE IS_UPDATED_EXT IS NOT NULL AND %IN_CLAUSE% ";
                    query2 = DAOWorker.SqlDAO.AddInClause(list2, query2, "ID");
                    sqls.Add(query2);
                }
                if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    LogSystem.Warn("Update Status Pacs Carestream that bai sql: " + string.Join("\r\n", sqls));
                    LogAction.Warn("Update Status Pacs Carestream that bai sql: " + string.Join("\r\n", sqls));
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
