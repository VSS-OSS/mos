using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.BIDV;
using MOS.SDO;
using MOS.TDO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.BIDV
{
    class BIDVH2hProcessor : BusinessBase
    {
        internal BIDVH2hProcessor(CommonParam param)
            : base(param)
        {
        }

        private BIDVH2hInqBankAccountBody AccountInqMakeData(BankAccountSDO data, string BIDVPublicCertPath)
        {
            //if (data.BankNumber == )  
            //{
                
            //}
            string signData = JsonConvert.SerializeObject(new {acctNo = data.BenAccountNumber});
            string sign = Crypto.PgpSign(signData, BIDVPublicCertPath, BIDVUtil.BIDV_HASH_ALG);
            return new BIDVH2hInqBankAccountBody(sign);
        }

        //kiểm tra số tài khoản thụ hưởng và lấy tên thụ hưởng BIDV
        public bool AccountInq(BankAccountSDO data, string BIDVPublicCertPath, ref BIDVH2hInqBankAccountResponse response)
        {
            bool result = true;
            BIDVH2hInqBankAccountBody body = this.AccountInqMakeData(data, BIDVPublicCertPath);
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string req_json = Newtonsoft.Json.JsonConvert.SerializeObject(body);
                    var payload = BIDVProcessorUtil.JWEEncode(req_json);
                    string payload_json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                    string signature = BIDVProcessorUtil.JWSSignature(payload_json);

                    if (!BIDVProcessorUtil.VerifyToken())
                    {
                        LogSystem.Warn("Khong lay duoc token BIDV");
                        return false;
                    }

                    StringContent content = new StringContent(payload_json, Encoding.UTF8, "application/json");


                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", BIDVProcessorUtil.Token.access_token);
                    client.DefaultRequestHeaders.Add("User-Agent", "HISPRO-VietQR");
                    //client.DefaultRequestHeaders.Add("Channel", config.Channel);
                    client.DefaultRequestHeaders.Add("Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.fffK", CultureInfo.InvariantCulture));
                    client.DefaultRequestHeaders.Add("X-API-Interaction-ID", Guid.NewGuid().ToString());
                    client.DefaultRequestHeaders.Add("X-JWS-Signature", signature);
                    client.DefaultRequestHeaders.Add("X-Client-Certificate", BIDVUtil.BIDV_CERTIFICATE);
                    client.DefaultRequestHeaders.Add("MerchantId", "VN867880");

                    HttpResponseMessage resp = client.PostAsync(BIDVUtil.BIDV_URLH2hAccountInq, content).Result;
                    string responseData = "";
                    if (!resp.IsSuccessStatusCode)
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Error(string.Format("Loi khi goi API BIDV kiem tra thong tin nguoi thu huong: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_URLH2hAccountInq, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                        return false;
                    }
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        var rspDto = Newtonsoft.Json.JsonConvert.DeserializeObject<BIDVH2hInqBankAccountResponse>(responseData);
                        if (rspDto == null || rspDto.body == null)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                            LogSystem.Error(string.Format("Goi API BIDV kiem tra that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_URLH2hAccountInq, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                            return false;
                        }
                        response = rspDto;
                    }
                    catch (Exception ex)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                        LogSystem.Error(string.Format("Goi API BIDV kiem tra thong tin nguoi thu huong that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_URLH2hAccountInq, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                        LogSystem.Error(ex);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                    Inventec.Common.Logging.LogSystem.Error("Goi API BIDV kiem tra thong tin nguoi thu huong that bai");
                    result = false;
                }
                return result;
            }
        }

        //tạo lệnh chuyển tiền với trạng thái chờ duyệt
        public bool DomesticPayment(OpenCommonRequest<DomesticPaymentBody> data, HisTransReqCFG.ConfigBIDVInfo config, ref DomesticPaymentResponse response)
        {
            bool result = true;
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string req_json = Newtonsoft.Json.JsonConvert.SerializeObject(data);
                    var payload = BIDVProcessorUtil.JWEEncode(req_json);
                    string payload_json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                    string signature = BIDVProcessorUtil.JWSSignature(payload_json);

                    if (!BIDVProcessorUtil.VerifyToken())
                    {
                        LogSystem.Warn("Khong lay duoc token BIDV");
                        return false;
                    }

                    StringContent content = new StringContent(payload_json, Encoding.UTF8, "application/json");

                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", BIDVProcessorUtil.Token.access_token);
                    client.DefaultRequestHeaders.Add("User-Agent", "HISPRO-VietQR");
                    client.DefaultRequestHeaders.Add("Channel", config.Channel);
                    client.DefaultRequestHeaders.Add("Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.fffK", CultureInfo.InvariantCulture));
                    //client.DefaultRequestHeaders.Add("X-API-Interaction-ID", transReq.ID.ToString());
                    client.DefaultRequestHeaders.Add("X-API-Interaction-ID", Guid.NewGuid().ToString());
                    client.DefaultRequestHeaders.Add("X-JWS-Signature", signature);
                    client.DefaultRequestHeaders.Add("X-Client-Certificate", BIDVUtil.BIDV_CERTIFICATE);

                    HttpResponseMessage resp = client.PostAsync(BIDVUtil.BIDV_DomesticPayment, content).Result;
                    string responseData = "";
                    if (!resp.IsSuccessStatusCode)
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Error(string.Format("Loi khi goi API BIDV kiem tra thong tin nguoi thu huong: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_DomesticPayment, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                        return false;
                    }
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        var rspDto = Newtonsoft.Json.JsonConvert.DeserializeObject<OpenResponseBody<DomesticPaymentResponse>>(responseData);
                        if (rspDto == null || rspDto.Data == null)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                            LogSystem.Error(string.Format("Goi API BIDV kiem tra that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_DomesticPayment, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                            return false;
                        }
                        response = rspDto.Data;
                    }
                    catch (Exception ex)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                        LogSystem.Error(string.Format("Goi API BIDV kiem tra thong tin nguoi thu huong that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_DomesticPayment, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                        LogSystem.Error(ex);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                    Inventec.Common.Logging.LogSystem.Error("Goi API BIDV kiem tra thong tin nguoi thu huong that bai");
                    result = false;
                }
                return result;
            }
        }

        //kiểm tra trạng thái giao dịch hoàn ứng ngân hàng
        public bool PaymentInquire(OpenCommonRequest<PaymentInquireBody> data, HisTransReqCFG.ConfigBIDVInfo config, ref List<PaymentInquireResponse> response)
        {
            bool result = true;
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string req_json = Newtonsoft.Json.JsonConvert.SerializeObject(data);
                    var payload = BIDVProcessorUtil.JWEEncode(req_json);
                    string payload_json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                    string signature = BIDVProcessorUtil.JWSSignature(payload_json);

                    if (!BIDVProcessorUtil.VerifyToken())
                    {
                        LogSystem.Warn("Khong lay duoc token BIDV");
                        return false;
                    }

                    StringContent content = new StringContent(payload_json, Encoding.UTF8, "application/json");

                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", BIDVProcessorUtil.Token.access_token);
                    client.DefaultRequestHeaders.Add("User-Agent", "HISPRO-VietQR");
                    client.DefaultRequestHeaders.Add("Channel", config.Channel);
                    client.DefaultRequestHeaders.Add("Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.fffK", CultureInfo.InvariantCulture));
                    //client.DefaultRequestHeaders.Add("X-API-Interaction-ID", transReq.ID.ToString());
                    client.DefaultRequestHeaders.Add("X-API-Interaction-ID", Guid.NewGuid().ToString());
                    client.DefaultRequestHeaders.Add("X-JWS-Signature", signature);
                    client.DefaultRequestHeaders.Add("X-Client-Certificate", BIDVUtil.BIDV_CERTIFICATE);

                    HttpResponseMessage resp = client.PostAsync(BIDVUtil.BIDV_DomesticPayment, content).Result;
                    string responseData = "";
                    if (!resp.IsSuccessStatusCode)
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Error(string.Format("Loi khi goi API BIDV kiem tra thong tin nguoi thu huong: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_DomesticPayment, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                        return false;
                    }
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        var rspDto = Newtonsoft.Json.JsonConvert.DeserializeObject<OpenResponseBody<List<PaymentInquireResponse>>>(responseData);
                        if (rspDto == null || rspDto.Data == null)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                            LogSystem.Error(string.Format("Goi API BIDV kiem tra that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_DomesticPayment, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                            return false;
                        }
                        response = rspDto.Data;
                    }
                    catch (Exception ex)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                        LogSystem.Error(string.Format("Goi API BIDV kiem tra thong tin nguoi thu huong that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_DomesticPayment, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                        LogSystem.Error(ex);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                    Inventec.Common.Logging.LogSystem.Error("Goi API BIDV kiem tra thong tin nguoi thu huong that bai");
                    result = false;
                }
                return result;
            }
        }
        
    }
}
