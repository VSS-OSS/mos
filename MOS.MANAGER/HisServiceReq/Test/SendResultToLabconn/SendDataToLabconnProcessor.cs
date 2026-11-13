using MOS.TDO;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.HisServiceReq.Test.LisIntegreateProcessor;

using Inventec.Common.Logging;

using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using AutoMapper;

namespace MOS.MANAGER.HisServiceReq.Test.SendResultToLabconn
{
    public class SendDataToLabconnProcessor
    {
        private static readonly IntegrationPartner PARTNER = LisIntegrationErrorHelper.LisLabconn;
        private const string HEADLINE_ORDER = "Gửi chỉ định xét nghiệm sang LIS Labconn thất bại";
        private const string HEADLINE_PATIENT = "Cập nhật thông tin bệnh nhân sang LIS Labconn thất bại";

        /// <summary>
        /// vCong 62522: thông báo lỗi (đã gắn nguồn lỗi, liên hệ ai) của lần gửi gần nhất bị thất bại; null nếu lần gửi gần nhất thành công.
        /// Lớp này không có CommonParam nên nơi gọi tự đưa LastError vào param.
        /// </summary>
        public string LastError { get; private set; }

        public bool SendToLabconn(LisLabconnSenderTDO tdo, string uri)
        {
            this.LastError = null;
            string api = "LisReceiver/web/SavePatientSequence";
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(uri);
                    LogSystem.Info("uriLabconn__:" + uri + " URL: LisReceiver/web/SavePatientSequence");
                    var response = client.PostAsJsonAsync<LisLabconnSenderTDO>("LisReceiver/web/SavePatientSequence", tdo).Result;
                    LogSystem.Info(LogUtil.TraceData("response from lislabconn__:", response));
                    if (response.IsSuccessStatusCode)
                    {
                        var successResponse = response.Content.ReadAsStringAsync().Result;
                        LabconnResponseTDO resTDO = JsonConvert.DeserializeObject<LabconnResponseTDO>(successResponse);
                        LogSystem.Info(LogUtil.TraceData("response from lislabconn__:", response.Content.ReadAsStringAsync().Result));
                        bool success = (resTDO != null && resTDO.IsSuccess && resTDO.ErrorMessage == null);
                        if (!success) this.SetResultError(resTDO, successResponse, HEADLINE_ORDER);
                        return success;
                    }
                    this.SetHttpError(response, LisIntegrationErrorHelper.JoinUrl(uri, api), HEADLINE_ORDER);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.SetCallError(ex, LisIntegrationErrorHelper.JoinUrl(uri, api), HEADLINE_ORDER);
                return false;
            }
            return false;
        }

        public bool SendPatiInfoToLabconn(UpdatePatientInfoTDO tdo, string uri)
        {
            this.LastError = null;
            string api = "LisReceiver/web/UpdatePatientInfo";
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(uri);
                    LogSystem.Info("uriLabconn__:" + uri + " URL: LisReceiver/web/UpdatePatientInfo");
                    var response = client.PostAsJsonAsync<UpdatePatientInfoTDO>("LisReceiver/web/UpdatePatientInfo", tdo).Result;
                    LogSystem.Info(LogUtil.TraceData("response from lislabconn__:", response));
                    if (response.IsSuccessStatusCode)
                    {
                        var successResponse = response.Content.ReadAsStringAsync().Result;
                        LabconnResponseTDO resTDO = JsonConvert.DeserializeObject<LabconnResponseTDO>(successResponse);
                        LogSystem.Info(LogUtil.TraceData("response from lislabconn__:", response.Content.ReadAsStringAsync().Result));
                        bool success = (resTDO != null && resTDO.IsSuccess && resTDO.ErrorMessage == null);
                        if (!success) this.SetResultError(resTDO, successResponse, HEADLINE_PATIENT);
                        return success;
                    }
                    this.SetHttpError(response, LisIntegrationErrorHelper.JoinUrl(uri, api), HEADLINE_PATIENT);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.SetCallError(ex, LisIntegrationErrorHelper.JoinUrl(uri, api), HEADLINE_PATIENT);
                return false;
            }
            return false;
        }

        public bool SendPatiInfoV2ToLabconn(UpdatePatientInfoV2TDO tdo, string uri)
        {
            this.LastError = null;
            string api = "api/HISIntergrate/PatientInfo";
            try
            {
                using (var client = new HttpClient())
                {
                    Mapper.CreateMap<UpdatePatientInfoV2TDO, UpdatePatientInfoV2TDO>();
                    UpdatePatientInfoV2TDO tdoMap = Mapper.Map<UpdatePatientInfoV2TDO>(tdo);
                    if (!string.IsNullOrWhiteSpace(tdo.DateOfBirth))
                    {
                        DateTime? dob = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(long.Parse(tdo.DateOfBirth));
                        tdoMap.DateOfBirth = dob.HasValue ? dob.Value.ToString("yyyy-MM-ddTHH:mm:ss") : tdoMap.DateOfBirth;
                    }
                    
                    client.BaseAddress = new Uri(uri);
                    LogSystem.Info("uriLabconn_v2__:" + uri + "URL: api/HISIntergrate/PatientInfo");
                    var response = client.PostAsJsonAsync<UpdatePatientInfoV2TDO>("api/HISIntergrate/PatientInfo", tdoMap).Result;
                    LogSystem.Info(LogUtil.TraceData("response from lislabconn_v2__:", response));
                    if (response.IsSuccessStatusCode)
                    {
                        var successResponse = response.Content.ReadAsStringAsync().Result;
                        LabconnResponseTDO resTDO = JsonConvert.DeserializeObject<LabconnResponseTDO>(successResponse);
                        LogSystem.Info(LogUtil.TraceData("response from lislabconn_v2__:", response.Content.ReadAsStringAsync().Result));
                        bool success = (resTDO != null && resTDO.IsSuccess && resTDO.ErrorMessage == null);
                        if (!success) this.SetResultError(resTDO, successResponse, HEADLINE_PATIENT);
                        return success;
                    }
                    this.SetHttpError(response, LisIntegrationErrorHelper.JoinUrl(uri, api), HEADLINE_PATIENT);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.SetCallError(ex, LisIntegrationErrorHelper.JoinUrl(uri, api), HEADLINE_PATIENT);
                return false;
            }
            return false;
        }

        /// <summary>vCong 62522: lỗi khi gọi Labconn (mất kết nối, timeout, sai địa chỉ, dữ liệu trả về sai định dạng...)</summary>
        private void SetCallError(Exception ex, string url, string headline)
        {
            try
            {
                this.LastError = LisIntegrationErrorHelper.FromCallException(ex, PARTNER, url, headline);
            }
            catch (Exception e)
            {
                LogSystem.Error(e);
            }
        }

        /// <summary>vCong 62522: Labconn trả HTTP không thành công → phân loại theo mã HTTP, kèm nội dung trả về</summary>
        private void SetHttpError(HttpResponseMessage response, string url, string headline)
        {
            try
            {
                this.LastError = IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, url, response), PARTNER, null, headline);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// vCong 62522: Labconn phản hồi nhưng báo không thành công → lấy nguyên văn ErrorMessage của Labconn
        /// (API V2 trả lỗi dạng khác nên khi không có ErrorMessage thì lấy nguyên nội dung phản hồi)
        /// </summary>
        private void SetResultError(LabconnResponseTDO resTDO, string responseData, string headline)
        {
            try
            {
                string detail = resTDO != null && !String.IsNullOrWhiteSpace(resTDO.ErrorMessage) ? resTDO.ErrorMessage : responseData;
                this.LastError = IntegrationErrorMessage.PartnerError(PARTNER, detail, headline);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
