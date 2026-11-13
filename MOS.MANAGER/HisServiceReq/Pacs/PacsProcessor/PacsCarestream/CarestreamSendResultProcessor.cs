using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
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
    /// Gui ket qua doc phim (bac si nhap tren HIS) sang PACS Carestream qua API /api/newreport.
    /// Chay theo tien trinh nen ReadResultFromPacs.
    ///
    /// Chi gui khi TAT CA dich vu cua y lenh da co ket qua, vi co danh dau da gui
    /// (HIS_SERVICE_REQ.PACS_STT_ID) o muc y lenh chu khong phai tung dich vu.
    /// </summary>
    class CarestreamSendResultProcessor : BusinessBase
    {
        /// <summary>So y lenh xu ly toi da moi nhip, tranh job chay qua lau</summary>
        private const int MAX_SERVICE_REQ_PER_TURN = 200;

        internal CarestreamSendResultProcessor()
            : base()
        {
        }

        internal CarestreamSendResultProcessor(CommonParam param)
            : base(param)
        {
        }

        internal bool SendResult()
        {
            try
            {
                if (PacsCFG.PACS_INTEGRATE_OPTION != (int)PacsIntegrateOption.PACS_CARESTREAM)
                {
                    return false;
                }

                CarestreamInfo cfg = PacsCFG.CARESTREAM_INFO;
                if (cfg == null || !cfg.IsValid())
                {
                    LogSystem.Warn("Cau hinh MOS.PACS.CARESTREAM_CONNECT_INFO thieu thong tin ket noi PACS");
                    return false;
                }

                List<HIS_SERVICE_REQ> serviceReqs = this.GetServiceReqs();
                if (!IsNotNullOrEmpty(serviceReqs))
                {
                    return true;
                }

                foreach (HIS_SERVICE_REQ serviceReq in serviceReqs)
                {
                    this.SendResultOfServiceReq(serviceReq, cfg);
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogAction.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Gui ket qua cua MOT y lenh ngay khi bac si vua luu ket qua, khong cho toi nhip cua tien trinh nen.
        /// Duoc goi tu HisSereServExtSendResultToPacs (da chay tren thread rieng nen khong lam cham thao tac).
        ///
        /// That bai thi KHONG bao loi ra ngoai: co PACS_STT_ID van o trang thai chua gui
        /// nen tien trinh nen se gui lai o nhip sau.
        /// </summary>
        internal bool SendResultByServiceReqId(long serviceReqId)
        {
            try
            {
                if (PacsCFG.PACS_INTEGRATE_OPTION != (int)PacsIntegrateOption.PACS_CARESTREAM)
                {
                    return false;
                }

                CarestreamInfo cfg = PacsCFG.CARESTREAM_INFO;
                if (cfg == null || !cfg.IsValid())
                {
                    return false;
                }

                //Dung lai dung dieu kien cua tien trinh nen: y lenh phai da gui PACS, DA HOAN THANH,
                //moi dich vu deu co ket qua va chua gui ket qua sang PACS.
                List<HIS_SERVICE_REQ> serviceReqs = this.GetServiceReqs(serviceReqId);
                if (!IsNotNullOrEmpty(serviceReqs))
                {
                    //Chua du dieu kien: pho bien nhat la y lenh chua hoan thanh, hoac y lenh nhieu dich vu
                    //ma moi co ket qua mot phan. Ghi ro ly do de van hanh truy vet duoc
                    //"vi sao chua thay ket qua ben PACS".
                    this.LogSkipReason(serviceReqId);
                    return false;
                }

                this.SendResultOfServiceReq(serviceReqs[0], cfg);
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Ghi log ly do chua gui duoc ket qua cua mot y lenh sang PACS.
        /// Chi phuc vu truy vet van hanh, khong anh huong nghiep vu.
        /// </summary>
        private void LogSkipReason(long serviceReqId)
        {
            try
            {
                List<HIS_SERVICE_REQ> serviceReqs = DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ>(
                    "SELECT * FROM HIS_SERVICE_REQ WHERE ID = :param1", serviceReqId);
                if (!IsNotNullOrEmpty(serviceReqs))
                {
                    LogSystem.Warn("Khong tim thay y lenh de gui ket qua sang PACS Carestream. SERVICE_REQ_ID: " + serviceReqId);
                    return;
                }

                HIS_SERVICE_REQ serviceReq = serviceReqs[0];

                if (serviceReq.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT)
                {
                    LogSystem.Info(String.Format(
                        "Chua gui ket qua sang PACS Carestream vi y lenh CHUA HOAN THANH. SERVICE_REQ_CODE: {0}, SERVICE_REQ_STT_ID: {1}",
                        serviceReq.SERVICE_REQ_CODE, serviceReq.SERVICE_REQ_STT_ID));
                    return;
                }

                if (serviceReq.PACS_STT_ID == PacsCFG.PACS_STT_ID_REPORT_SENT)
                {
                    LogSystem.Info("Ket qua cua y lenh da duoc gui sang PACS Carestream truoc do. SERVICE_REQ_CODE: " + serviceReq.SERVICE_REQ_CODE);
                    return;
                }

                if (serviceReq.IS_SENT_EXT != Constant.IS_TRUE)
                {
                    LogSystem.Info("Chua gui ket qua sang PACS Carestream vi y lenh chua duoc gui chi dinh. SERVICE_REQ_CODE: " + serviceReq.SERVICE_REQ_CODE);
                    return;
                }

                long missing = DAOWorker.SqlDAO.GetSqlSingle<long>(
                    @"SELECT COUNT(*) FROM HIS_SERE_SERV SS
 WHERE SS.SERVICE_REQ_ID = :param1 AND SS.IS_DELETE = 0
   AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_EXT E WHERE E.SERE_SERV_ID = SS.ID AND E.CONCLUDE IS NOT NULL)",
                    serviceReqId);
                if (missing > 0)
                {
                    LogSystem.Info(String.Format(
                        "Chua gui ket qua sang PACS Carestream vi con {0} dich vu chua co ket qua. SERVICE_REQ_CODE: {1}",
                        missing, serviceReq.SERVICE_REQ_CODE));
                    return;
                }

                LogSystem.Info("Chua gui ket qua sang PACS Carestream (ngoai khoang ngay dong bo hoac khong cho phep gui PACS). SERVICE_REQ_CODE: "
                    + serviceReq.SERVICE_REQ_CODE);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Lay cac y lenh da gui PACS, da hoan thanh, moi dich vu deu co ket qua va chua gui ket qua sang PACS.
        /// </summary>
        private List<HIS_SERVICE_REQ> GetServiceReqs()
        {
            return this.GetServiceReqs(null);
        }

        /// <summary>
        /// serviceReqId co gia tri: chi lay dung y lenh do (dung khi gui ngay sau luu ket qua).
        /// </summary>
        private List<HIS_SERVICE_REQ> GetServiceReqs(long? serviceReqId)
        {
            try
            {
                long createTimeFrom = Convert.ToInt64(
                    DateTime.Now.AddDays(-HisServiceReqCFG.INTEGRATE_SYSTEM_DAY_NUM_SYNC).ToString("yyyyMMdd") + "000000");

                string sql = @"SELECT * FROM HIS_SERVICE_REQ SR
 WHERE SR.IS_SENT_EXT = 1
   AND SR.ALLOW_SEND_PACS = 1
   AND SR.SERVICE_REQ_STT_ID = :param1
   AND (SR.PACS_STT_ID IS NULL OR SR.PACS_STT_ID <> :param2)
   AND SR.CREATE_TIME >= :param3
   AND EXISTS (SELECT 1 FROM HIS_SERE_SERV SS
                WHERE SS.SERVICE_REQ_ID = SR.ID AND SS.IS_DELETE = 0)
   AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV SS
                    WHERE SS.SERVICE_REQ_ID = SR.ID AND SS.IS_DELETE = 0
                      AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_EXT E
                                       WHERE E.SERE_SERV_ID = SS.ID AND E.CONCLUDE IS NOT NULL))";

                if (serviceReqId.HasValue)
                {
                    sql += " AND SR.ID = :param4";
                    return DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ>(sql,
                        IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT,
                        PacsCFG.PACS_STT_ID_REPORT_SENT,
                        createTimeFrom,
                        serviceReqId.Value);
                }

                sql += " AND ROWNUM <= :param4";
                return DAOWorker.SqlDAO.GetSql<HIS_SERVICE_REQ>(sql,
                    IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT,
                    PacsCFG.PACS_STT_ID_REPORT_SENT,
                    createTimeFrom,
                    MAX_SERVICE_REQ_PER_TURN);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Gui ket qua tat ca dich vu cua mot y lenh. Chi danh dau da gui khi tat ca deu thanh cong.
        /// </summary>
        private void SendResultOfServiceReq(HIS_SERVICE_REQ serviceReq, CarestreamInfo cfg)
        {
            try
            {
                List<HIS_SERE_SERV> sereServs = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(
                    "SELECT * FROM HIS_SERE_SERV WHERE SERVICE_REQ_ID = :param1 AND IS_DELETE = 0", serviceReq.ID);
                if (!IsNotNullOrEmpty(sereServs))
                {
                    return;
                }

                List<HIS_SERE_SERV_EXT> exts = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV_EXT>(
                    "SELECT * FROM HIS_SERE_SERV_EXT WHERE TDL_SERVICE_REQ_ID = :param1", serviceReq.ID);

                HIS_TREATMENT treatment = null;
                if (sereServs[0].TDL_TREATMENT_ID.HasValue)
                {
                    List<HIS_TREATMENT> treatments = DAOWorker.SqlDAO.GetSql<HIS_TREATMENT>(
                        "SELECT * FROM HIS_TREATMENT WHERE ID = :param1", sereServs[0].TDL_TREATMENT_ID.Value);
                    treatment = IsNotNullOrEmpty(treatments) ? treatments[0] : null;
                }

                bool allSuccess = true;
                foreach (HIS_SERE_SERV sereServ in sereServs)
                {
                    HIS_SERE_SERV_EXT ext = IsNotNullOrEmpty(exts)
                        ? exts.FirstOrDefault(o => o.SERE_SERV_ID == sereServ.ID)
                        : null;

                    if (ext == null || String.IsNullOrWhiteSpace(ext.CONCLUDE))
                    {
                        //dieu kien lay du lieu da dam bao co ket qua; vao day nghia la du lieu vua doi
                        allSuccess = false;
                        continue;
                    }

                    if (!this.SendReport(treatment, serviceReq, sereServ, ext, cfg))
                    {
                        allSuccess = false;
                    }
                }

                if (allSuccess)
                {
                    string sql = "UPDATE HIS_SERVICE_REQ SET PACS_STT_ID = :param1 WHERE ID = :param2";
                    if (!DAOWorker.SqlDAO.Execute(sql, PacsCFG.PACS_STT_ID_REPORT_SENT, serviceReq.ID))
                    {
                        LogSystem.Warn("Cap nhat trang thai da gui ket qua sang PACS that bai. SERVICE_REQ_ID: " + serviceReq.ID);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                LogAction.Error(ex);
            }
        }

        private bool SendReport(HIS_TREATMENT treatment, HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ,
            HIS_SERE_SERV_EXT ext, CarestreamInfo cfg)
        {
            V_HIS_ROOM exeRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == serviceReq.EXECUTE_ROOM_ID);
            string roomName = exeRoom != null ? exeRoom.ROOM_NAME : "";
            try
            {
                string pdfBase64 = CarestreamResultPdfProvider.GetBase64(ext);
                PacsCarestreamReportTDO report = CarestreamMapper.MakeReport(treatment, serviceReq, sereServ, ext, pdfBase64);

                //KHONG log KQ_Base64: file PDF co the vai MB va la du lieu benh an
                string logData = CarestreamMapper.DescribeReport(report);

                CarestreamApiResult result = CarestreamApiClient.Post(cfg, CarestreamApiClient.PATH_NEW_REPORT, report, logData);

                if (result.IsSuccess())
                {
                    new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, roomName,
                        String.Format(". SereServId: {0}. Gửi kết quả sang PACS. Kết quả: Thành công.", sereServ.ID))
                        .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                        .Run();
                    return true;
                }

                //vCong 62522: tien trinh nen khong co nguoi xem param, khong co cot ly do loi
                //=> ghi log + nhat ky su kien voi nhan nguon loi (ket noi / dang nhap / cau hinh / PACS tu choi)
                string tagged = MOS.MANAGER.Base.IntegrationError.IntegrationErrorMessage.TagException(result.ToError(), CarestreamApiClient.PARTNER);
                LogSystem.Warn(String.Format("Gui ket qua sang PACS Carestream that bai. MaChiDinh: {0}. {1}. {2}",
                    report.MaChiDinh, result.Describe(), tagged));
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, roomName,
                    String.Format(". SereServId: {0}. Gửi kết quả sang PACS. Kết quả: Thất bại. Nội dung: {1}", sereServ.ID, tagged))
                    .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                    .Run();
                return false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, roomName,
                    String.Format(". SereServId: {0}. Gửi kết quả sang PACS. Kết quả: Thất bại. Nội dung: {1}", sereServ.ID, ex.ToString()))
                    .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                    .Run();
                return false;
            }
        }
    }
}
