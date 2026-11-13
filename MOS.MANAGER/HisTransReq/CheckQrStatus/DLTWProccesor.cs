using Inventec.Common.BankQrCode;
using Inventec.Common.BankQrCode.ADO;
using Inventec.Common.Logging;
using Inventec.Common.QRCoder;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.BIDV;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBranch;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTransReq.CreateByService;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.MANAGER.HisTransReq.QrPayment.GenerateImg;
using MOS.MANAGER.HisTransReq.Vietinbank;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.License;
using MOS.SDO;
using MOS.TDO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using SDA.SDO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.CheckQrStatus
{
    class DLTWProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Other("cổng thanh toán DLTW");
        private const string HEADLINE = "Kiểm tra trạng thái giao dịch DLTW thất bại";
        private bool errorReported = false;
        /// <summary>vCong 62522: lỗi khi gọi API tra cứu (CheckOrder chỉ ghi log rồi trả true nên phải giữ lại để báo đúng nguồn).</summary>
        private Exception callError = null;

        internal DLTWProccesor(CommonParam param)
            : base(param)
        {
        }

        /// <summary>vCong 62522: đưa thông báo đã phân loại nguồn lỗi vào param (máy trạm hiện nguyên văn).</summary>
        private void Report(string message)
        {
            IntegrationErrorUtil.Add(param, message);
            this.errorReported = true;
        }

        internal bool Run(HIS_TRANS_REQ data, ref HIS_TRANS_REQ updateTransReq, ref QrPaymentDLTWCheckStatusResponseTDO response)
        {
            bool result = true;
            string token = null;
            try
            {
                HisTransReqCFG.ConfigDLTWInfo config = HisTransReqCFG.CONFIG_DLTW_INFO;
                V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == data.REQUEST_ROOM_ID);
                if (config == null && (requestRoom == null || string.IsNullOrWhiteSpace(requestRoom.QR_CONFIG_JSON)))
                {
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                    this.Report(IntegrationErrorMessage.ConfigError(PARTNER, HEADLINE + ": chưa cấu hình tài khoản DLTW (cấu hình hệ thống HIS.Desktop.Plugins.PaymentQrCode.DLTWInfo hoặc thông tin QR của phòng tạo yêu cầu)"));
                    return false;
                }
                if (requestRoom != null && !string.IsNullOrWhiteSpace(requestRoom.QR_CONFIG_JSON))
                    config = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.ConfigDLTWInfo>(requestRoom.QR_CONFIG_JSON);

                if (string.IsNullOrWhiteSpace(BankUtil.DLTWUrlCheckTransaction))
                {
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình kết nối ngân hàng");
                    this.Report(IntegrationErrorMessage.ConfigError(PARTNER, HEADLINE + ": thiếu cấu hình địa chỉ tra cứu DLTW trên máy chủ HIS (khóa MOS.MANAGER.DLTW.CheckTransaction trong Web.config)"));
                    return false;
                }
                if (!VerifyToken(config, ref token))
                {
                    Inventec.Common.Logging.LogSystem.Error("Dang nhap ngan hang DLTW that bai");
                    return false;
                }
                string responseData = "";
                if (!this.CheckOrder(data, token, ref response, ref responseData))
                {
                    throw new Exception("DLTW goi ngan hang huy QR that bai");
                }
                updateTransReq = this.MakeTransReq(data, response, responseData);

            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.Rollback();
                Inventec.Common.Logging.LogSystem.Error(ex);
                if (!this.errorReported)
                {
                    // vCong 62522: ưu tiên lỗi khi gọi API tra cứu (timeout, mất kết nối...) nếu có, sau đó mới tới lỗi xử lý kết quả
                    Exception toReport = this.callError ?? (ex is JsonException
                        ? new IntegrationException(ErrorSource.Config, PARTNER, "Thông tin QR cấu hình tại phòng tạo yêu cầu thanh toán không đúng định dạng: " + ex.Message, ex)
                        : ex);
                    this.Report(IntegrationErrorMessage.FromException(toReport, PARTNER, null, HEADLINE));
                }
                result = false;
            }
            return result;
        }

        private HIS_TRANS_REQ MakeTransReq(HIS_TRANS_REQ hisTransReq, QrPaymentDLTWCheckStatusResponseTDO data, string responseData)
        {
            HIS_TRANS_REQ req = hisTransReq;
            req.CHECKED_COUNT = req.CHECKED_COUNT.HasValue ? req.CHECKED_COUNT : 1;
            req.BANK_QUERY_STATUS = data.result.status.ToString();
            req.BANK_QUERY_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
            req.BANK_QUERY_RESPONSE = responseData;
            return req;
        }

        private bool CheckOrder(HIS_TRANS_REQ hisTransReq, string token, ref QrPaymentDLTWCheckStatusResponseTDO orderResult, ref string responseData)
        {
            QrPaymentDLTWCheckStatusResponseTDO result = null;
            string orderId = long.Parse(hisTransReq.TRANS_REQ_CODE).ToString();
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            using (HttpClient httpClient = new HttpClient())
            {
                try
                {
                    httpClient.BaseAddress = new Uri(BankUtil.DLTWUrlDomain);
                    httpClient.DefaultRequestHeaders.Clear();
                    httpClient.DefaultRequestHeaders.Add("Abp.TenantId", "4");
                    httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    // GET với query parameter idPayment
                    string requestUrl = string.Format("{0}?idPayment={1}", BankUtil.DLTWUrlCheckTransaction, orderId);
                    LogSystem.Info("DLTW CheckPaymentStatus: idPayment = " + orderId);
                    responseData = "";
                    HttpResponseMessage resp = httpClient.GetAsync(requestUrl).Result;

                    if (resp == null || !resp.IsSuccessStatusCode)
                    {
                        int statusCode = resp != null ? resp.StatusCode.GetHashCode() : -1;
                        responseData = resp != null ? resp.Content.ReadAsStringAsync().Result : "";
                        LogSystem.Error(string.Format(
                            "Loi khi goi API CheckPaymentStatus: {0}{1}. StatusCode: {2}. idPayment: {3}. Response: {4}",
                            BankUtil.DLTWUrlDomain, requestUrl, statusCode, orderId, responseData));
                        this.Report(IntegrationErrorMessage.FromException(resp != null
                            ? IntegrationHttpError.FromStatus(PARTNER, BankUtil.DLTWUrlCheckTransaction, (int)resp.StatusCode, resp.ReasonPhrase, responseData)
                            : IntegrationHttpError.NoResponse(PARTNER, "tra cứu trạng thái giao dịch"), PARTNER, null, HEADLINE));
                        return false;
                    }

                    responseData = resp.Content.ReadAsStringAsync().Result;
                    LogSystem.Info("DLTW CheckPaymentStatus: " + responseData);
                    result = JsonConvert.DeserializeObject<QrPaymentDLTWCheckStatusResponseTDO>(responseData);
                }
                catch (System.Threading.Tasks.TaskCanceledException tex)
                {
                    LogSystem.Error("DLTW CheckPaymentStatus bi timeout: " + tex.ToString());
                    this.callError = IntegrationHttpError.WrapCall(tex, PARTNER, BankUtil.DLTWUrlCheckTransaction);
                }
                catch (Exception ex)
                {
                    LogSystem.Error("DLTW CheckPaymentStatus loi: " + ex);
                    this.callError = ex is JsonException
                        ? IntegrationHttpError.ParseError(PARTNER, BankUtil.DLTWUrlCheckTransaction, responseData, ex)
                        : IntegrationHttpError.WrapCall(ex, PARTNER, BankUtil.DLTWUrlCheckTransaction);
                }
            }

            return true;
        }

        private bool VerifyToken(HisTransReqCFG.ConfigDLTWInfo config, ref string token)
        {
            bool valid = true;
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                string requestUrl = BankUtil.DLTWUrlGetToken;

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(BankUtil.DLTWUrlDomain);
                    client.DefaultRequestHeaders.Clear();

                    client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("application/json")
                    );
                    var body = new { userNameOrEmailAddress = config.userNameOrEmailAddress, password = config.password };
                    HttpResponseMessage resp = client.PostAsJsonAsync(requestUrl, body).Result;

                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", requestUrl, resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(body, Newtonsoft.Json.Formatting.Indented)));
                        IntegrationErrorUtil.SetException(param, MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, PARTNER, IntegrationHttpError.FromStatus(PARTNER, requestUrl, resp));
                        this.errorReported = true;
                        return false;
                    }
                    string responseData = "";
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Debug("responseData: " + responseData);
                        DLTWLoginResponseTDO result = Newtonsoft.Json.JsonConvert.DeserializeObject<DLTWLoginResponseTDO>(responseData);
                        token = result.accessToken;
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(body, Newtonsoft.Json.Formatting.Indented));
                        // vCong 62522: trước đây báo nhầm "Lấy token VCB thất bại"; phản hồi đăng nhập rỗng/sai định dạng là lỗi phía đối tác
                        IntegrationErrorUtil.SetException(param, MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, PARTNER,
                            ex is JsonException || ex is NullReferenceException
                                ? (Exception)IntegrationHttpError.ParseError(PARTNER, requestUrl, responseData, ex)
                                : IntegrationHttpError.WrapCall(ex, PARTNER, requestUrl));
                        this.errorReported = true;
                        throw;
                    }
                }

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                if (!this.errorReported)
                {
                    // vCong 62522: trước đây không báo gì (mất mạng, timeout, SSL, thiếu tài khoản trong cấu hình QR...)
                    IntegrationErrorUtil.SetException(param, MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, PARTNER,
                        config == null
                            ? new IntegrationException(ErrorSource.Config, PARTNER, "Thông tin QR cấu hình tại phòng tạo yêu cầu thanh toán không có tài khoản đăng nhập DLTW", ex)
                            : IntegrationHttpError.WrapCall(ex, PARTNER, BankUtil.DLTWUrlGetToken));
                    this.errorReported = true;
                }
                return false;
            }
            return valid;
        }


        private void Rollback()
        {
            try
            {
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
