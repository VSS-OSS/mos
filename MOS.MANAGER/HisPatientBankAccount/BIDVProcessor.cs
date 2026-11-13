using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.BIDV;
using MOS.SDO;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisPatientBankAccount
{
    class BIDVProcessor : BusinessBase
    {
        internal BIDVProcessor(CommonParam param)
            : base(param)
        {
        }

        public string PaymentStatusCodeSuccess = "6";

        internal bool Run(BankAccountSDO data, HisTransReqCFG.ConfigBIDVInfo config, ref InquireBeneficiaryAccountResponse rspDto)
        {
            bool result = true;
            OpenCommonRequest<InquireBeneficiaryAccountBody> reqDto = null;
            try
            {
                string requestId = Guid.NewGuid().ToString();
                reqDto = MakeData(data);
                if (!this.InquireBeneficiaryAccount(reqDto, config, ref rspDto))
                {
                    throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                }
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private OpenCommonRequest<InquireBeneficiaryAccountBody> MakeData(BankAccountSDO data)
        {
            OpenCommonRequest<InquireBeneficiaryAccountBody> tdo = new OpenCommonRequest<InquireBeneficiaryAccountBody>();
            tdo.body = new InquireBeneficiaryAccountBody();
            tdo.body.account = new Account(data.AccountNumber);
            tdo.body.bankNumber = data.BankNumber;
            tdo.body.isPaymentIBFT = BIDVUtil.BIDV_IsPaymentIBFT_N;
            return tdo;
        }

        //kiểm tra số tài khoản thụ hưởng và lấy tên thụ hưởng
        private bool InquireBeneficiaryAccount(OpenCommonRequest<InquireBeneficiaryAccountBody> data, HisTransReqCFG.ConfigBIDVInfo config, ref InquireBeneficiaryAccountResponse response)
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

                    HttpResponseMessage resp = client.PostAsync(BIDVUtil.BIDV_InquireBeneficiaryAccount, content).Result;
                    string responseData = "";
                    if (!resp.IsSuccessStatusCode)
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Error(string.Format("Loi khi goi API BIDV kiem tra thong tin nguoi thu huong: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_InquireBeneficiaryAccount, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                        return false;
                    }
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        var rspDto = Newtonsoft.Json.JsonConvert.DeserializeObject<OpenResponseBody<InquireBeneficiaryAccountResponse>>(responseData);
                        if (rspDto == null || rspDto.Data == null)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                            LogSystem.Error(string.Format("Goi API BIDV kiem tra that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_InquireBeneficiaryAccount, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                            return false;
                        }
                        response = rspDto.Data;
                    }
                    catch (Exception ex)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                        LogSystem.Error(string.Format("Goi API BIDV kiem tra thong tin nguoi thu huong that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_InquireBeneficiaryAccount, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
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
                        LogSystem.Error(string.Format("Loi khi goi API BIDV kiem tra thong tin nguoi thu huong: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_InquireBeneficiaryAccount, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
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
                            LogSystem.Error(string.Format("Goi API BIDV kiem tra that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_InquireBeneficiaryAccount, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                            return false;
                        }
                        response = rspDto.Data;
                    }
                    catch (Exception ex)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                        LogSystem.Error(string.Format("Goi API BIDV kiem tra thong tin nguoi thu huong that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_InquireBeneficiaryAccount, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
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
                        LogSystem.Error(string.Format("Loi khi goi API BIDV kiem tra thong tin nguoi thu huong: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_InquireBeneficiaryAccount, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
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
                            LogSystem.Error(string.Format("Goi API BIDV kiem tra that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_InquireBeneficiaryAccount, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                            return false;
                        }
                        response = rspDto.Data;
                    }
                    catch (Exception ex)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                        LogSystem.Error(string.Format("Goi API BIDV kiem tra thong tin nguoi thu huong that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_InquireBeneficiaryAccount, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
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
