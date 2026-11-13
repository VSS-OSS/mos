using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.BIDV;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.QrPayment.GenerateImg
{
    class BIDVProcessor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("BIDV");
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangSinhMaQRThatBai;
        private bool errorReported = false;

        internal BIDVProcessor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ transReq, HisTransReqCFG.ConfigBIDVInfo config, ref string imgQrBase64)
        {
            bool result = true;
            BIDVGenQRModel reqDto = null;
            BIDVGenQRResponseModel rspDto = null;
            try
            {
                string requestId = Guid.NewGuid().ToString();
                reqDto = MakeData(transReq, config);
                if (!this.CreateOrder(reqDto, transReq, config, requestId, ref rspDto))
                {
                    throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                }
                if (rspDto != null && rspDto.errorCode == BIDVUtil.BIDV_ErrorCode__Success)
                {
                    imgQrBase64 = rspDto.dataImgQr;
                }
            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.Rollback();
                Inventec.Common.Logging.LogSystem.Error(ex);
                if (!this.errorReported)
                {
                    //vCong 62522: loi truoc/sau khi goi ngan hang truoc day khong bao gi
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex);
                }
                result = false;
            }
            return result;
        }

        private BIDVGenQRModel MakeData(HIS_TRANS_REQ transReq, HisTransReqCFG.ConfigBIDVInfo config)
        {
            BIDVGenQRModel tdo = new BIDVGenQRModel();
            tdo.amount = transReq.AMOUNT.ToString();
            tdo.billNumber = transReq.TRANS_REQ_CODE;
            tdo.merchantCity = config.MerchantCity;
            tdo.merchantName = config.MerchantName;
            tdo.purpose = transReq.TDL_TREATMENT_CODE;
            tdo.storeId = config.StoreLabel;
            tdo.terminalId = config.TerminalLabel;
            tdo.merchantCC = config.MCC;
            tdo.merchantCode = config.MerchantCode;
            return tdo;
        }

        private bool CreateOrder(BIDVGenQRModel reqDto, HIS_TRANS_REQ transReq, HisTransReqCFG.ConfigBIDVInfo config, string requestId, ref BIDVGenQRResponseModel rspDto)
        {
            bool result = true;
            //vCong 62522: da bat dau goi API chua (truoc do la ma hoa/ky bang chung thu tren may chu HIS)
            bool calling = false;
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string req_json = Newtonsoft.Json.JsonConvert.SerializeObject(reqDto);
                    BIDVPayloadModel payload = BIDVProcessorUtil.JWEEncode(req_json);
                    string payload_json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                    string signature = BIDVProcessorUtil.JWSSignature(payload_json);

                    calling = true;
                    if (!BIDVProcessorUtil.VerifyToken())
                    {
                        LogSystem.Warn("Khong lay duoc token BIDV");
                        //vCong 62522: truoc day khong bao gi. BIDVProcessorUtil khong tra ly do (chi ghi log) nen chi bao duoc la dang nhap that bai
                        IntegrationErrorUtil.SetLoginError(param, MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, PARTNER,
                            "Không lấy được token từ BIDV (" + BIDVUtil.BIDV_GetTokenUrl + "), mã HTTP/nội dung BIDV trả về xem trong log máy chủ MOS (\"BIDV GetToken\")");
                        this.errorReported = true;
                        return false;
                    }

                    StringContent content = new StringContent(payload_json, Encoding.UTF8, "application/json");


                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", BIDVProcessorUtil.Token.access_token);
                    client.DefaultRequestHeaders.Add("User-Agent", "HISPRO-VietQR");
                    client.DefaultRequestHeaders.Add("Channel", config.Channel);
                    client.DefaultRequestHeaders.Add("Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.fffK", CultureInfo.InvariantCulture));
                    //client.DefaultRequestHeaders.Add("X-API-Interaction-ID", transReq.ID.ToString());
                    client.DefaultRequestHeaders.Add("X-API-Interaction-ID", requestId);
                    client.DefaultRequestHeaders.Add("X-JWS-Signature", signature);
                    client.DefaultRequestHeaders.Add("X-Client-Certificate", BIDVUtil.BIDV_CERTIFICATE);

                    HttpResponseMessage resp = client.PostAsync(BIDVUtil.BIDV_GenQRUrl, content).Result;
                    string responseData = "";
                    if (!resp.IsSuccessStatusCode)
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Error(string.Format("Loi khi goi API BIDV gen qr: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_GenQRUrl, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                        IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.FromStatus(PARTNER, BIDVUtil.BIDV_GenQRUrl, (int)resp.StatusCode, resp.ReasonPhrase, responseData));
                        this.errorReported = true;
                        return false;
                    }
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        rspDto = Newtonsoft.Json.JsonConvert.DeserializeObject<BIDVGenQRResponseModel>(responseData);
                        if (rspDto == null || rspDto.errorCode != BIDVUtil.BIDV_ErrorCode__Success)
                        {
                            if (rspDto == null)
                                IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Phản hồi rỗng hoặc không có mã kết quả: " + responseData);
                            else
                                IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, string.Format("Mã {0}: {1}", rspDto.errorCode, rspDto.errorDesc));
                            this.errorReported = true;
                            LogSystem.Error(string.Format("Goi API BIDV gen qr that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_GenQRUrl, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex is Newtonsoft.Json.JsonException ? IntegrationHttpError.ParseError(PARTNER, BIDVUtil.BIDV_GenQRUrl, responseData, ex) : ex);
                        this.errorReported = true;
                        LogSystem.Error(string.Format("Goi API BIDV gen qr that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_GenQRUrl, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                        LogSystem.Error(ex);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    //Truoc khi goi API: loi ma hoa/ky bang chung thu tren may chu HIS → giu nguyen de tu phan loai
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, calling ? IntegrationHttpError.WrapCall(ex, PARTNER, BIDVUtil.BIDV_GenQRUrl) : ex);
                    this.errorReported = true;
                    Inventec.Common.Logging.LogSystem.Error("Goi API BIDV gen qr that bai");
                    result = false;
                }
                return result;
            }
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
