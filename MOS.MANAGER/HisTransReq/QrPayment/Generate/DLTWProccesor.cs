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
    class DLTWProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = QrPaymentGenerateCheck.GetPartner(BankUtil.BANK_DLTW_STR);
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangSinhMaQRThatBai;
        private bool errorReported = false;

        internal DLTWProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, HisTransReqCFG.ConfigDLTWInfo dltwConfig, string token, ref HIS_TRANS_REQ updateTransReq)
        {
            bool result = true;
            DLTWCreateQRPaymentRequestTDO createOrderTdo = null;
            DLTWCreateQRPaymentResponseTDO orderResult = null;
            string responseData = null;
            try
            {
                createOrderTdo = MakeData(hisTransReq, dltwConfig);
                if (!this.CreateOrder(createOrderTdo, token, ref orderResult, ref responseData))
                {
                    throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                }
                updateTransReq = this.MakeTransReq(tdo, orderResult, hisTransReq, responseData);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.Rollback();
                Inventec.Common.Logging.LogSystem.Error(ex);
                if (!this.errorReported)
                {
                    //vCong 62522: loi truoc khi goi cong thanh toan (orderType/paymentGateway/idBankAccount trong cau hinh QR khong phai so...) truoc day khong bao gi
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex);
                }
                result = false;
            }
            return result;
        }

        private HIS_TRANS_REQ MakeTransReq(QrPaymentGenerateTDO tdo, DLTWCreateQRPaymentResponseTDO result, HIS_TRANS_REQ hisTransReq, string responseData)
        {
            HIS_TRANS_REQ req = hisTransReq;
            req.QR_TEXT = result.result.paymentPayload;
            //req.REQUEST_ID = tdo.TransReqId.ToString();
            req.BANK = tdo.Bank;
            req.QR_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
            //req.ORDER_CODE = hisTransReq.TRANS_REQ_CODE;
            req.BANK_JSON_DATA = responseData;
            return req;
        }

        private DLTWCreateQRPaymentRequestTDO MakeData(HIS_TRANS_REQ hisTransReq, HisTransReqCFG.ConfigDLTWInfo dltwConfig)
        {
            DLTWCreateQRPaymentRequestTDO tdo = new DLTWCreateQRPaymentRequestTDO();
            tdo.orderId = long.Parse(hisTransReq.TRANS_REQ_CODE);
            tdo.orderType = int.Parse(dltwConfig.orderType);
            tdo.paymentGateway = int.Parse(dltwConfig.paymentGateway);
            tdo.idBankAccount = !string.IsNullOrWhiteSpace(dltwConfig.idBankAccount) ? (long?)long.Parse(dltwConfig.idBankAccount) : null;
            tdo.amount = hisTransReq.AMOUNT;
            tdo.orderInfo = dltwConfig.orderInfo;
            tdo.ipAddress = dltwConfig.ipAddress;
            tdo.locale = dltwConfig.locale;
            tdo.genQRCode = true;
            tdo.cashierRoomCode = hisTransReq.REQUEST_ROOM_ID.HasValue ? HisRoomCFG.DATA.FirstOrDefault(o => o.ID == hisTransReq.REQUEST_ROOM_ID.Value).ROOM_CODE : null;
            return tdo;
        }

        private bool CreateOrder(DLTWCreateQRPaymentRequestTDO tdo, string token, ref DLTWCreateQRPaymentResponseTDO orderResult, ref string responseData)
        {
            bool result = true;
            string url = QrPaymentGenerateCheck.JoinUrl(BankUtil.DLTWUrlDomain, BankUtil.DLTWUrlGenQR);
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(BankUtil.DLTWUrlDomain);
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    client.DefaultRequestHeaders.Add("Abp.TenantId", "4");
                    var json = JsonConvert.SerializeObject(tdo);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    LogSystem.Info("DLTWProccesor InputData: " + json);

                    HttpResponseMessage resp = client.PostAsync(BankUtil.DLTWUrlGenQR, content).Result;
                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("DLTWProccesor Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", String.Format(BankUtil.DLTWUrlGenQR), resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented)));
                    }
                    responseData = "";
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Info("DLTWProccesor responseData: " + responseData);
                        orderResult = Newtonsoft.Json.JsonConvert.DeserializeObject<DLTWCreateQRPaymentResponseTDO>(responseData);
                        if (!IsNotNull(orderResult) || !IsNotNull(orderResult.result) || string.IsNullOrWhiteSpace(orderResult.result.paymentPayload))
                        {
                            //vCong 62522: bao ro ly do (HTTP / loi cong thanh toan tra ve / phan hoi thieu ma QR)
                            if (!resp.IsSuccessStatusCode)
                            {
                                IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.FromStatus(PARTNER, url, (int)resp.StatusCode, resp.ReasonPhrase, responseData));
                            }
                            else if (IsNotNull(orderResult) && (!orderResult.success || !string.IsNullOrWhiteSpace(orderResult.error)))
                            {
                                IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, !string.IsNullOrWhiteSpace(orderResult.error) ? orderResult.error : responseData);
                            }
                            else
                            {
                                string payloadMessage = IsNotNull(orderResult) && IsNotNull(orderResult.result) ? orderResult.result.message : null;
                                IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Phản hồi không có mã QR (result.paymentPayload)"
                                    + (!string.IsNullOrWhiteSpace(payloadMessage) ? ": " + payloadMessage : ": " + responseData));
                            }
                            this.errorReported = true;
                            Inventec.Common.Logging.LogSystem.Error("DLTWProccesor Gọi ngân hàng sinh mã qr thất bại");
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error("Exption " + ex);
                        LogSystem.Error("DLTWProccesor responseData: " + responseData);
                        LogSystem.Error("DLTWProccesor Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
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
                Inventec.Common.Logging.LogSystem.Error("DLTWProccesor Gọi ngân hàng sinh mã qr thất bại");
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
