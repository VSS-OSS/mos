using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisServiceReq.Pacs.PacsProcessor.PacsCarestream;
using MOS.MANAGER.HisServiceReq.Update.Status;
using MOS.TDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Pacs.PacsUpdateResult
{
    /// <summary>
    /// Xu ly ban tin PACS Carestream bao ca chup hoan thanh: POST /api/studycompleted
    ///
    /// CHI lam hai viec: luu link xem anh va bat dau y lenh neu dang cho xu ly.
    /// KHONG dung PacsServiceReqUpdateResult vi class do duoc thiet ke cho mo hinh PACS doc phim:
    ///  - ghi de CONCLUDE/DESCRIPTION bang du lieu PACS (Carestream khong gui 2 truong nay
    ///    nen ket qua bac si da nhap se bi xoa trang),
    ///  - tu dong hoan thanh y lenh khi moi dich vu da co HIS_SERE_SERV_EXT,
    ///  - keo theo tu dong ke tieu hao.
    /// Voi Carestream, ban tin nay chi bao DA CHUP XONG, chua co ket qua doc phim.
    /// </summary>
    class PacsCarestreamStudyCompletedProcessor : BusinessBase
    {
        private HisSereServExtUpdate updateSSExt;
        private HisSereServExtCreate createSSExt;
        private HisServiceReqUpdateStart startServiceReq;

        internal PacsCarestreamStudyCompletedProcessor()
            : base()
        {
            this.Init();
        }

        internal PacsCarestreamStudyCompletedProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.updateSSExt = new HisSereServExtUpdate(param);
            this.createSSExt = new HisSereServExtCreate(param);
            this.startServiceReq = new HisServiceReqUpdateStart(param);
        }

        /// <summary>
        /// Tra ve ban tin ket qua dung dinh dang hop dong voi PACS.
        /// httpStatus tra ve theo tham chieu de controller dat dung ma HTTP.
        /// </summary>
        internal PacsCarestreamResponseTDO Run(PacsCarestreamStudyCompletedTDO data, ref int httpStatus)
        {
            string maChiDinh = data != null ? data.MaChiDinh : null;
            try
            {
                //Link KHONG bat buoc: PACS chi bao da chup xong, HIS tu sinh link da ma hoa
                //khi nguoi dung bam xem anh (CarestreamViewerLink -> EncryptQSSecure).
                if (data == null || String.IsNullOrWhiteSpace(data.MaChiDinh)
                    || String.IsNullOrWhiteSpace(data.MaBenhNhan))
                {
                    httpStatus = 400;
                    return PacsCarestreamResponseTDO.MakeError(maChiDinh, "Bad Request",
                        "Thiếu thông tin bắt buộc: MaChiDinh, MaBenhNhan");
                }

                HIS_SERE_SERV sereServ = this.FindSereServ(data.MaChiDinh);
                if (sereServ == null)
                {
                    httpStatus = 400;
                    return PacsCarestreamResponseTDO.MakeError(maChiDinh, "Bad Request", "Không tìm thấy chỉ định");
                }

                if (!sereServ.SERVICE_REQ_ID.HasValue)
                {
                    httpStatus = 400;
                    return PacsCarestreamResponseTDO.MakeError(maChiDinh, "Bad Request", "Chỉ định không hợp lệ");
                }

                HIS_SERVICE_REQ serviceReq = new HisServiceReqGet().GetById(sereServ.SERVICE_REQ_ID.Value);
                if (serviceReq == null)
                {
                    httpStatus = 400;
                    return PacsCarestreamResponseTDO.MakeError(maChiDinh, "Bad Request", "Không tìm thấy y lệnh của chỉ định");
                }

                //Chong nham benh nhan: PACS gui nham MaChiDinh cua benh nhan khac thi phai chan lai
                if (!this.IsSamePatient(serviceReq, data.MaBenhNhan))
                {
                    LogSystem.Warn(String.Format("Ma benh nhan khong khop. MaChiDinh: {0}, PACS gui: {1}, HIS: {2}",
                        data.MaChiDinh, data.MaBenhNhan, serviceReq.TDL_PATIENT_CODE));
                    httpStatus = 400;
                    return PacsCarestreamResponseTDO.MakeError(maChiDinh, "Bad Request", "Mã bệnh nhân không khớp với chỉ định");
                }

                long? thoiGianChup = data.GetThoiGianChup();

                //PACS van co the gui kem Link. Co thi luu lai lam du phong cho luc khong
                //goi duoc EncryptQSSecure; khong co thi bo qua, khong bao loi.
                string link = null;
                if (!String.IsNullOrWhiteSpace(data.Link))
                {
                    //Chuan hoa host neu 2 ben dung IP noi bo / ten mien khac nhau.
                    //urltoken da duoc URL-encode san => GIU NGUYEN, khong encode lai.
                    link = this.NormalizeLink(data.Link);
                    if (!this.IsValidLink(link))
                    {
                        LogSystem.Warn("Bo qua Link khong hop le PACS gui sang. MaChiDinh: " + data.MaChiDinh);
                        link = null;
                    }
                }

                if (!this.SaveStudyCompleted(sereServ, serviceReq, link, thoiGianChup))
                {
                    httpStatus = 500;
                    return PacsCarestreamResponseTDO.MakeError(maChiDinh, "Internal Server Error",
                        "Server không thể xử lý được yêu cầu");
                }

                //Chua bat dau thi bat dau. KHONG hoan thanh y lenh: ket qua doc phim do bac si nhap tren HIS.
                this.ProcessStartServiceReq(serviceReq, thoiGianChup);

                new EventLogGenerator(EventLog.Enum.GuiYlenhPacs, sereServ.TDL_SERVICE_NAME, "",
                    String.Format(". SereServId: {0}. PACS báo đã chụp xong. Kết quả: Thành công.", sereServ.ID))
                    .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                    .Run();

                httpStatus = 200;
                return PacsCarestreamResponseTDO.MakeSuccess(maChiDinh);
            }
            catch (Exception ex)
            {
                this.Rollback();
                LogSystem.Error(ex);
                LogAction.Error(ex);
                param.HasException = true;
                httpStatus = 500;
                return PacsCarestreamResponseTDO.MakeError(maChiDinh, "Internal Server Error",
                    "Server không thể xử lý được yêu cầu");
            }
        }

        /// <summary>
        /// MaChiDinh do HIS sinh khi gui chi dinh (CarestreamMapper.MakeOrderCode) chinh la SERE_SERV.ID.
        /// </summary>
        private HIS_SERE_SERV FindSereServ(string maChiDinh)
        {
            try
            {
                long sereServId = 0;
                if (!long.TryParse(maChiDinh.Trim(), out sereServId) || sereServId <= 0)
                {
                    LogSystem.Warn("MaChiDinh khong dung dinh dang: " + maChiDinh);
                    return null;
                }
                return new HisSereServGet().GetById(sereServId);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Doi scheme/host/port cua link theo cau hinh ViewerBaseUrl, GIU NGUYEN duong dan va query
        /// (phan urltoken da duoc PACS ma hoa va URL-encode san).
        /// Khong cau hinh, hoac link/cau hinh khong parse duoc => giu nguyen link PACS gui.
        /// </summary>
        private string NormalizeLink(string link)
        {
            string result = link.Trim();
            try
            {
                CarestreamInfo cfg = PacsCFG.CARESTREAM_INFO;
                if (cfg == null || String.IsNullOrWhiteSpace(cfg.ViewerBaseUrl))
                {
                    return result;
                }

                Uri source = null;
                Uri target = null;
                if (!Uri.TryCreate(result, UriKind.Absolute, out source)
                    || !Uri.TryCreate(cfg.ViewerBaseUrl.Trim(), UriKind.Absolute, out target))
                {
                    return result;
                }

                if (String.Equals(source.Host, target.Host, StringComparison.OrdinalIgnoreCase)
                    && String.Equals(source.Scheme, target.Scheme, StringComparison.OrdinalIgnoreCase))
                {
                    return result;
                }

                UriBuilder builder = new UriBuilder(source);
                builder.Scheme = target.Scheme;
                builder.Host = target.Host;
                builder.Port = target.IsDefaultPort ? -1 : target.Port;

                string normalized = builder.Uri.ToString();
                LogSystem.Info(String.Format("Chuan hoa host link PACS: {0} -> {1}", source.Host, target.Host));
                return normalized;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return result;
            }
        }

        /// <summary>
        /// Link (neu PACS co gui kem) phai la URL tuyet doi thi moi luu.
        /// </summary>
        private bool IsValidLink(string link)
        {
            Uri uri = null;
            return Uri.TryCreate(link, UriKind.Absolute, out uri);
        }

        private bool IsSamePatient(HIS_SERVICE_REQ serviceReq, string maBenhNhan)
        {
            if (String.IsNullOrWhiteSpace(serviceReq.TDL_PATIENT_CODE))
            {
                //HIS khong co ma de doi chieu thi khong chan
                return true;
            }

            string fromPacs = maBenhNhan.Trim();
            string prefix = PacsCFG.PATIENT_CODE_PREFIX;
            if (!String.IsNullOrWhiteSpace(prefix) && fromPacs.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                fromPacs = fromPacs.Substring(prefix.Length);
            }

            return String.Equals(fromPacs, serviceReq.TDL_PATIENT_CODE.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Luu link vao HIS_SERE_SERV_EXT.JSON_FORM_ID - dung noi giao dien HIS dang doc link.
        /// Ghi de link moi nhat; thoi gian chi lay khi HIS chua co.
        /// </summary>
        private bool SaveStudyCompleted(HIS_SERE_SERV sereServ, HIS_SERVICE_REQ serviceReq, string link, long? thoiGianChup)
        {
            HIS_SERE_SERV_EXT ext = new HisSereServExtGet().GetBySereServId(sereServ.ID);

            if (ext != null)
            {
                //Chi ghi de link khi PACS co gui; khong gui thi giu nguyen link cu (neu co)
                if (!String.IsNullOrWhiteSpace(link))
                {
                    ext.JSON_FORM_ID = link;
                }
                ext.BEGIN_TIME = ext.BEGIN_TIME.HasValue ? ext.BEGIN_TIME : thoiGianChup;
                ext.END_TIME = ext.END_TIME.HasValue ? ext.END_TIME : thoiGianChup;
                //KHONG dung CONCLUDE / DESCRIPTION / NOTE: ket qua doc phim do bac si nhap tren HIS

                HisSereServExtUtil.SetTdl(ext, sereServ);
                if (!this.updateSSExt.Update(ext, false))
                {
                    BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServExt_CapNhatThatBai);
                    LogSystem.Error("Cap nhat thong tin ca chup tu PACS that bai. SERE_SERV_EXT_ID: " + ext.ID);
                    return false;
                }
            }
            else
            {
                ext = new HIS_SERE_SERV_EXT();
                ext.SERE_SERV_ID = sereServ.ID;
                ext.JSON_FORM_ID = link;
                ext.BEGIN_TIME = thoiGianChup;
                ext.END_TIME = thoiGianChup;

                HisSereServExtUtil.SetTdl(ext, sereServ);
                if (!this.createSSExt.Create(ext))
                {
                    BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServExt_ThemMoiThatBai);
                    LogSystem.Error("Them moi thong tin dich vu khi nhan bao chup xong that bai. SERE_SERV_ID: " + sereServ.ID);
                    return false;
                }
            }

            HisSereServExtUtil.Log(serviceReq, sereServ, ext);
            return true;
        }

        /// <summary>
        /// Y lenh dang cho xu ly thi chuyen sang dang xu ly. Loi o buoc nay khong lam hong viec luu link.
        /// </summary>
        private void ProcessStartServiceReq(HIS_SERVICE_REQ serviceReq, long? thoiGianChup)
        {
            try
            {
                if (serviceReq.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL)
                {
                    return;
                }

                serviceReq.START_TIME = serviceReq.START_TIME.HasValue ? serviceReq.START_TIME : thoiGianChup;
                HIS_SERVICE_REQ resultData = null;
                if (!this.startServiceReq.StartWithTime(serviceReq, ref resultData))
                {
                    LogSystem.Warn("Bat dau y lenh that bai khi nhan ket qua hinh anh tu PACS. SERVICE_REQ_ID: " + serviceReq.ID);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void Rollback()
        {
            try
            {
                if (this.createSSExt != null) this.createSSExt.RollbackData();
                if (this.updateSSExt != null) this.updateSSExt.RollbackData();
                if (this.startServiceReq != null) this.startServiceReq.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
