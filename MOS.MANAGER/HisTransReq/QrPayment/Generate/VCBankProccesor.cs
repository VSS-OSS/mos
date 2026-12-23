using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBranch;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTransReq.CreateByService;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.License;
using MOS.SDO;
using MOS.TDO;
using Newtonsoft.Json;
using SDA.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.QrPayment.Generate
{
    class VCBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("Vietcombank");
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangSinhMaQRThatBai;
        private bool errorReported = false;

        internal VCBankProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, MOS.MANAGER.Config.HisTransReqCFG.VCBConfigInfo vcbBankConfig, HIS_BRANCH branch, ref HIS_TRANS_REQ updateTransReq)
        {
            bool result = true;
            VCBCreateOrderTDO createOrderTdo = null;
            VCBCreateOrderResultTDO orderResult = null;
            try
            {
                if (tdo.Bank == BankUtil.BANK_VCB_STR)
                {
                    createOrderTdo = MakeData(hisTransReq, vcbBankConfig, branch);
                    if (!this.CreateOrder(createOrderTdo, ref orderResult))
                    {
                        throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                    }
                    updateTransReq = this.MakeTransReq(tdo, orderResult, hisTransReq);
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

        private HIS_TRANS_REQ MakeTransReq(QrPaymentGenerateTDO tdo,VCBCreateOrderResultTDO result, HIS_TRANS_REQ hisTransReq)
        {
            HIS_TRANS_REQ req = hisTransReq;
            req.QR_TEXT = result.payload.data;
            //req.EXPIRED_TIME = GetMessageTime(tdo.payload.);
            req.REQUEST_ID = tdo.TransReqId.ToString();
            req.BANK = tdo.Bank;
            //req.BANK_TRANS_CODE = orderResult.paymentRef;
            req.QR_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
            //req.MERCHANT_CODE = HisTransReqCFG.CONFIG_MBB_INFO.MerchantCode;
            //req.TERMINAL_ID = HisTransReqCFG.CONFIG_MBB_INFO.TerminalId;
            req.ORDER_CODE = string.Format(BankUtil.VCB_ORDER_REFERENCE, BankUtil.BANK_VCB_STR, hisTransReq.TRANS_REQ_CODE);
            return req;
        }

        private VCBCreateOrderTDO MakeData(HIS_TRANS_REQ hisTransReq, MOS.MANAGER.Config.HisTransReqCFG.VCBConfigInfo vcbBankConfig, HIS_BRANCH branch)
        {
            VCBCreateOrderTDO tdo = new VCBCreateOrderTDO();
            tdo.context = new ContextTDO(vcbBankConfig.AppId, Guid.NewGuid().ToString(), DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"), new RoutingTDO(vcbBankConfig.ServiceCode));
            PayloadTDO payload = new PayloadTDO();
            payload.MID = string.Format(BankUtil.VCB_ORDER_REFERENCE, vcbBankConfig.MID, hisTransReq.TRANS_REQ_CODE);
            payload.qrType = vcbBankConfig.QrType;
            payload.country = vcbBankConfig.Country;
            payload.amount = new AmountTDO(hisTransReq.AMOUNT, vcbBankConfig.Currency);
            payload.masterCode = vcbBankConfig.MasterCode;
            //Co mau TransContent thi dung mau, khong co hoac ket qua rong thi giu nhu cu (ma dieu tri)
            string purpose = null;
            if (!string.IsNullOrWhiteSpace(vcbBankConfig.TransContent))
                purpose = TransContentUtil.Build(vcbBankConfig.TransContent, hisTransReq, branch, BankUtil.VCB_PURPOSE_MAX_LENGTH);
            payload.purpose = !string.IsNullOrWhiteSpace(purpose) ? purpose : hisTransReq.TDL_TREATMENT_CODE;
            tdo.payload = payload;
            tdo.signature = MakeSign(tdo);
            return tdo;
        }

        private string MakeSign(VCBCreateOrderTDO tdo)
        {
            String checkSum = String.Format(BankUtil.VCB_CHECK_SUM_GENERATE_REQUEST_STR, tdo.context.appId, tdo.context.messageId, "", GetMessageTime(tdo.context.messageTime));
            string sign = string.IsNullOrWhiteSpace(BankUtil.VCBHashAlg) || !BankUtil.VCBHashAlg.Equals("SHA256") ? BankUtil.VCBDoSigningMessageMD5(BankUtil.VCBSecretKey, checkSum) : BankUtil.VCBDoSigningMessageSHA256(BankUtil.VCBSecretKey, checkSum);
            return sign;
        }

        private string GetMessageTime(string time) {

            DateTime utcTime = DateTime.Parse(time, null, System.Globalization.DateTimeStyles.RoundtripKind);
            string messageTime = utcTime.ToString("yyyyMMddHHmmss");
            return messageTime;
        }

        private bool CheckSumResult(VCBCreateOrderResultTDO tdo)
        {
            String checkSum = String.Format(BankUtil.VCB_CHECK_SUM_GENERATE_RESULT_STR, tdo.context.appId, tdo.context.messageId, tdo.context.refMessageId, GetMessageTime(tdo.context.messageTime));
            bool sign = string.IsNullOrWhiteSpace(BankUtil.VCBHashAlg) || !BankUtil.VCBHashAlg.Equals("SHA256") ? BankUtil.VCBVerifyMessageMD5(BankUtil.VCBSecretKey, checkSum, tdo.signature) : BankUtil.VCBVerifyMessageSHA256(BankUtil.VCBSecretKey, checkSum, tdo.signature);
            return sign;
        }

        private bool CreateOrder(VCBCreateOrderTDO tdo, ref VCBCreateOrderResultTDO orderResult)
        {
            bool result = true;
            string url = QrPaymentGenerateCheck.JoinUrl(BankUtil.VCBBaseURI, BankUtil.VCBUrlCreateOrder);
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(BankUtil.VCBBaseURI);
                    //client.DefaultRequestHeaders.Add("Content-Type", "x-www-form-urlencoded");
                    //client.DefaultRequestHeaders.Add("Authorization", VCBCFG.DATA.access_token);
                    client.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue("Bearer", VCBCFG.DATA.access_token);

                    var json = JsonConvert.SerializeObject(tdo);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    LogSystem.Info("InputData: " + json);

                    HttpResponseMessage resp = client.PostAsync(BankUtil.VCBUrlCreateOrder, content).Result;
                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", String.Format(BankUtil.VCBUrlCreateOrder), resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented)));
                    }
                    string responseData = "";
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Info("responseData: " + responseData);
                        orderResult = Newtonsoft.Json.JsonConvert.DeserializeObject<VCBCreateOrderResultTDO>(responseData);
                        if (!IsNotNull(orderResult) || !IsNotNull(orderResult.context) || !IsNotNull(orderResult.context.responseStatus) || orderResult.context.responseStatus.errorCode != BankUtil.VCB__ERRORCODE_Success || !CheckSumResult(orderResult))
                        {
                            //vCong 62522: bao ro ly do (HTTP / ma loi VCB tra ve / sai chu ky phan hoi)
                            if (!IsNotNull(orderResult) || !IsNotNull(orderResult.context) || !IsNotNull(orderResult.context.responseStatus))
                            {
                                if (!resp.IsSuccessStatusCode)
                                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.FromStatus(PARTNER, url, (int)resp.StatusCode, resp.ReasonPhrase, responseData));
                                else
                                    IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Phản hồi không có trạng thái xử lý (context.responseStatus): " + responseData);
                            }
                            else if (orderResult.context.responseStatus.errorCode != BankUtil.VCB__ERRORCODE_Success)
                            {
                                IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, string.Format("Mã {0}: {1}{2}", orderResult.context.responseStatus.errorCode, orderResult.context.responseStatus.errorMessage,
                                    resp.IsSuccessStatusCode ? "" : string.Format(" (HTTP {0})", (int)resp.StatusCode)));
                            }
                            else
                            {
                                IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Config, PARTNER, "Chữ ký (signature) trên phản hồi của Vietcombank không khớp khóa bí mật cấu hình trên máy chủ HIS (MOS.MANAGER.Vietcombank.SecretKey, MOS.MANAGER.Vietcombank.HashAlg)");
                            }
                            this.errorReported = true;
                            Inventec.Common.Logging.LogSystem.Error("Gọi ngân hàng sinh mã qr thất bại");
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Exption " + ex);
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                        if (!resp.IsSuccessStatusCode) throw IntegrationHttpError.FromStatus(PARTNER, url, (int)resp.StatusCode, resp.ReasonPhrase, responseData);
                        if (ex is JsonException) throw IntegrationHttpError.ParseError(PARTNER, url, responseData, ex);
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.WrapCall(ex, PARTNER, url));
                this.errorReported = true;
                Inventec.Common.Logging.LogSystem.Error("Gọi ngân hàng sinh mã qr thất bại");
                result = false;
            }
            return result;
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
