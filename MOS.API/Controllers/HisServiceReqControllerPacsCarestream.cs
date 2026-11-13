using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.MANAGER.HisServiceReq;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;

namespace MOS.API.Controllers
{
    /// <summary>
    /// API cho he thong PACS Carestream goi vao HIS.
    ///
    /// Day chi la lop adapter: doi ten truong cua PACS ve TDO noi bo, goi processor,
    /// va dich ket qua sang dung dinh dang hop dong (200/400/500 kem body success/error).
    /// KHONG dung ApiResult vi class do luon tra HTTP 200 va boc du lieu theo chuan noi bo.
    /// </summary>
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    public class HisPacsServiceReqCarestreamController : BaseApiController
    {
        // POST /api/studycompleted
        [HttpPost]
        [ActionName("StudyCompleted")]
        [AllowAnonymous]
        public HttpResponseMessage StudyCompleted(PacsCarestreamStudyCompletedTDO param)
        {
            string maChiDinh = param != null ? param.MaChiDinh : null;
            try
            {
                if (param == null)
                {
                    return this.MakeResponse(400,
                        PacsCarestreamResponseTDO.MakeError(null, "Bad Request", "Dữ liệu không hợp lệ"));
                }

                //Endpoint nay [AllowAnonymous] va khong con lop chan nao trong ung dung:
                //viec gioi han nguon goi do ha tang mang / firewall dam nhiem.
                //Van ghi lai IP nguon de tra cuu khi can.
                LogSystem.Info(String.Format("Nhan studycompleted tu PACS. IP: {0}, MaChiDinh: {1}, MaBenhNhan: {2}",
                    this.GetClientIp(), maChiDinh, param.MaBenhNhan));

                int httpStatus = 200;
                HisServiceReqManager mng = new HisServiceReqManager(new CommonParam());
                PacsCarestreamResponseTDO result = mng.PacsCarestreamStudyCompleted(param, ref httpStatus);

                return this.MakeResponse(httpStatus, result);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return this.MakeResponse(500,
                    PacsCarestreamResponseTDO.MakeError(maChiDinh, "Internal Server Error", "Server không thể xử lý được yêu cầu"));
            }
        }

        private HttpResponseMessage MakeResponse(int httpStatus, PacsCarestreamResponseTDO data)
        {
            HttpResponseMessage response = new HttpResponseMessage((HttpStatusCode)httpStatus);
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(data,
                new Newtonsoft.Json.JsonSerializerSettings()
                {
                    NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore
                });
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        private string GetClientIp()
        {
            try
            {
                if (HttpContext.Current != null && HttpContext.Current.Request != null)
                {
                    return HttpContext.Current.Request.UserHostAddress;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return null;
        }

    }
}
