using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBranch;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTransReq.CreateByService;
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
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.QrPayment.Generate
{
    class CTGBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("VietinBank");
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangSinhMaQRThatBai;
        private bool errorReported = false;

        internal CTGBankProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, CTGConfigInfo cTGConfigInfo, HIS_BRANCH branch, ref HIS_TRANS_REQ updateTransReq)
        {
            bool result = true;
            QrPaymentCreateOrderCTGTDO createOrderTdo = null;
            QrPaymentCreateOrderCTGResultTDO orderResult = null;
            try
            {
                createOrderTdo = MakeData(hisTransReq, cTGConfigInfo, branch);
                if (!this.CreateOrder(createOrderTdo, cTGConfigInfo, ref orderResult))
                {
                    throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                }
                updateTransReq = this.MakeTransReq(tdo, hisTransReq, createOrderTdo, orderResult, cTGConfigInfo);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.Rollback();
                Inventec.Common.Logging.LogSystem.Error(ex);
                if (!this.errorReported)
                {
                    // vCong 62522: lỗi trước/sau khi gọi ngân hàng (ký bằng chứng thư trên máy chủ, giải mã QR...) trước đây không báo gì
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex);
                }
                result = false;
            }
            return result;
        }

        private HIS_TRANS_REQ MakeTransReq(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq,QrPaymentCreateOrderCTGTDO createOrderTdo, QrPaymentCreateOrderCTGResultTDO orderResult,CTGConfigInfo cTGConfigInfo)
        {
            HIS_TRANS_REQ req = hisTransReq;
            req.QR_TEXT = Base64Decode(orderResult.data.base64QRCode);
            req.EXPIRED_TIME = null;
            req.REQUEST_ID = createOrderTdo.requestId;
            req.BANK = tdo.Bank;
            req.QR_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
            req.MERCHANT_CODE = cTGConfigInfo.MerchantCode;
            req.TERMINAL_ID = cTGConfigInfo.TeriminalId;
            req.PROVIDER_ID = cTGConfigInfo.ProviderId;
            return req;
        }

        private QrPaymentCreateOrderCTGTDO MakeData(HIS_TRANS_REQ hisTransReq, CTGConfigInfo cTGConfigInfo, HIS_BRANCH branch)
        {
            //Noi dung giao dich dong: co cau hinh TransContent thi dung tu mau (toi da 25 ky tu),
            //khong co hoac dung ra rong thi giu nguyen nhu cu (ma dieu tri)
            string purpose = hisTransReq.TDL_TREATMENT_CODE;
            if (!string.IsNullOrWhiteSpace(cTGConfigInfo.TransContent))
            {
                string content = TransContentUtil.Build(cTGConfigInfo.TransContent, hisTransReq, branch, BankUtil.CTG_PURPOSE_MAX_LENGTH);
                if (!string.IsNullOrWhiteSpace(content))
                {
                    purpose = content;
                }
            }

            QrPaymentCreateOrderCTGTDO tdo = new QrPaymentCreateOrderCTGTDO();
            tdo.requestId = Guid.NewGuid().ToString();
            tdo.merchantId = cTGConfigInfo.MerchantCode;
            tdo.providerId = cTGConfigInfo.ProviderId;
            tdo.channel = cTGConfigInfo.Channel;
            tdo.version = cTGConfigInfo.Version;
            tdo.clientIP = "";
            tdo.language = BankUtil.LANGUAGE;
            tdo.clientDt = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.fffK", CultureInfo.InvariantCulture);
            tdo.data = new QrPaymentCreateOrderCTGDataTDO();
            tdo.data.accountNumber = cTGConfigInfo.VACCode + hisTransReq.TRANS_REQ_CODE;
            tdo.data.amount = hisTransReq.AMOUNT.ToString();
            tdo.data.storeLabel = cTGConfigInfo.StoreId;
            tdo.data.referenceLabel = "";
            tdo.data.customerLabel = "";
            tdo.data.terminalId = cTGConfigInfo.TeriminalId;
            //purposeOfTrans khong nam trong chuoi ky (MakeSign) nen khong anh huong chu ky
            tdo.data.purposeOfTrans = purpose;
            tdo.signature = MakeSign(tdo);
            return tdo;
        }

        private string MakeSign(QrPaymentCreateOrderCTGTDO tdo)
        {
            String signData = tdo.requestId + tdo.providerId + tdo.merchantId + tdo.clientDt + tdo.data.accountNumber;

            return MOS.MANAGER.Base.Crypto.Sign(signData, BankUtil.CTGPrivateCertPath, BankUtil.CTGPrivateCertPass, BankUtil.CTG_HASH_ALG);
        }

        private bool CheckSumResult(QrPaymentCreateOrderCTGResultTDO tdo)
        {
            String signData = tdo.requestId + tdo.providerId + tdo.merchantId + tdo.clientDt + tdo.status.statusCode;
            Inventec.Common.Logging.LogSystem.Info("CheckSumResult signData: " + signData);
            return MOS.MANAGER.Base.Crypto.Verify(tdo.signature, signData, BankUtil.CTGGenQRPublicCertPath, BankUtil.CTG_HASH_ALG);
        }

        public string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        private bool CreateOrder(QrPaymentCreateOrderCTGTDO tdo, CTGConfigInfo cTGConfigInfo, ref QrPaymentCreateOrderCTGResultTDO orderResult)
        {
            bool result = true;
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            using (HttpClient httpClient = new HttpClient())
            {
                try
                {
                    string jsonRequest = JsonConvert.SerializeObject(tdo, new JsonSerializerSettings
                    {
                        ContractResolver = new CamelCasePropertyNamesContractResolver()
                    });
                    StringContent content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                    httpClient.DefaultRequestHeaders.Add("x-ibm-client-id", BankUtil.CTGClientId);
                    httpClient.DefaultRequestHeaders.Add("x-ibm-client-secret", BankUtil.CTGClientSecret);
                    HttpResponseMessage resp = httpClient.PostAsync(BankUtil.CTGUrlGenerateQR.ToString(), content).Result;
                    LogSystem.Info("Vietinbank genqr input: " + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                    
                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", String.Format(BankUtil.CTGUrlGenerateQR, cTGConfigInfo.VACCode), resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented)));
                        IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.FromStatus(PARTNER, BankUtil.CTGUrlGenerateQR, resp));
                        this.errorReported = true;
                        return false;
                    }
                    string responseData = "";
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Info("Vietinbank genqr responseData: " + responseData);
                        orderResult = Newtonsoft.Json.JsonConvert.DeserializeObject<QrPaymentCreateOrderCTGResultTDO>(responseData);
                        if (!IsNotNull(orderResult) || !IsNotNull(orderResult.status))
                        {
                            IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Phản hồi không có trạng thái xử lý: " + responseData);
                            this.errorReported = true;
                            return false;
                        }
                        if (orderResult.status.statusCode != BankUtil.CTG_STATUS_CODE)
                        {
                            IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, string.Format("Mã {0}: {1}{2}", orderResult.status.statusCode, orderResult.status.statusDesc, orderResult.status.errorInfo != null ? " - " + JsonConvert.SerializeObject(orderResult.status.errorInfo) : ""));
                            this.errorReported = true;
                            return false;
                        }
                        if (!IsNotNull(orderResult.data) || String.IsNullOrWhiteSpace(orderResult.data.base64QRCode))
                        {
                            IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Ngân hàng báo thành công nhưng không trả về mã QR: " + responseData);
                            this.errorReported = true;
                            return false;
                        }
                        if (!CheckSumResult(orderResult))
                        {
                            IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Config, PARTNER, "Chữ ký trên phản hồi của ngân hàng không khớp chứng thư công khai VietinBank cấu hình trên máy chủ HIS");
                            this.errorReported = true;
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                        if (ex is JsonException) throw IntegrationHttpError.ParseError(PARTNER, BankUtil.CTGUrlGenerateQR, responseData, ex);
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.WrapCall(ex, PARTNER, BankUtil.CTGUrlGenerateQR));
                    this.errorReported = true;
                    result = false;
                }
                return result;
            }
        }

        private static string CreateAuthenString(string ClientId, string ClientSecret)
        {
            if (string.IsNullOrWhiteSpace(ClientId) || string.IsNullOrWhiteSpace(ClientSecret))
            {
                throw new Exception("ClientId, ClientSecret khong duoc de trong");
            }

            string authenString = string.Format("{0}:{1}", ClientId, ClientSecret);

            return Convert.ToBase64String(Encoding.Default.GetBytes(authenString));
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
