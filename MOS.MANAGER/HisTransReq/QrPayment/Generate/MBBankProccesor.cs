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
using SDA.SDO;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.QrPayment.Generate
{
    class MBBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("MB Bank");
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangSinhMaQRThatBai;
        private bool errorReported = false;

        internal MBBankProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, MOS.MANAGER.Config.HisTransReqCFG.MBBConfigInfo mbbBankConfig, HIS_BRANCH branch, ref HIS_TRANS_REQ updateTransReq)
        {
            bool result = true;
            MBBCreateOrderTDO createOrderTdo = null;
            MBBCreateOrderResultTDO orderResult = null;
            try
            {
                if (tdo.Bank == BankUtil.BANK_MBB_STR)
                {
                    createOrderTdo = MakeData(hisTransReq, mbbBankConfig, branch);
                    if (!this.CreateOrder(createOrderTdo, ref orderResult))
                    {
                        throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                    }
                    updateTransReq = this.MakeTransReq(tdo, hisTransReq, orderResult, mbbBankConfig);
                }
            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.Rollback();
                Inventec.Common.Logging.LogSystem.Error(ex);
                if (!this.errorReported)
                {
                    //vCong 62522: loi truoc/sau khi goi ngan hang (doc thoi han QR, ...) truoc day khong bao gi
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex);
                }
                result = false;
            }
            return result;
        }

        private HIS_TRANS_REQ MakeTransReq(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, MBBCreateOrderResultTDO orderResult, MOS.MANAGER.Config.HisTransReqCFG.MBBConfigInfo mbbBankConfig)
        {
            HIS_TRANS_REQ req = hisTransReq;
            req.QR_TEXT = orderResult.qr_info;
            DateTime expiredTime = DateTime.ParseExact(orderResult.expire_time, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                
            req.EXPIRED_TIME = expiredTime != null ? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(expiredTime) : null;
            req.REQUEST_ID = orderResult.session_id;
            req.BANK = tdo.Bank;
            req.QR_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
            req.MERCHANT_CODE = mbbBankConfig.MerchantCode;
            req.TERMINAL_ID = mbbBankConfig.TerminalId;
            req.ORDER_CODE = orderResult.order_reference;
            return req;
        }


        private MBBCreateOrderTDO MakeData(HIS_TRANS_REQ hisTransReq, MOS.MANAGER.Config.HisTransReqCFG.MBBConfigInfo mbbBankConfig, HIS_BRANCH branch)
        {
            //Noi dung giao dich dong: co cau hinh TransContent thi dung tu mau (toi da 25 ky tu),
            //khong co hoac dung ra rong thi giu nguyen nhu cu (ma dieu tri / "TT Benh vien")
            string orderInfo = !string.IsNullOrWhiteSpace(hisTransReq.TDL_TREATMENT_CODE) ? hisTransReq.TDL_TREATMENT_CODE : BankUtil.MBB_ORDER_INFO;
            if (!string.IsNullOrWhiteSpace(mbbBankConfig.TransContent))
            {
                string content = TransContentUtil.Build(mbbBankConfig.TransContent, hisTransReq, branch, BankUtil.MBB_ORDER_INFO_MAX_LENGTH);
                if (!string.IsNullOrWhiteSpace(content))
                {
                    orderInfo = content;
                }
            }

            MBBCreateOrderTDO tdo = new MBBCreateOrderTDO();
            tdo.amount = hisTransReq.AMOUNT.ToString();
            tdo.currency = BankUtil.CURRENCY;
            tdo.access_code = BankUtil.MBBAccessCode;
            tdo.merchant_id = mbbBankConfig.MerchantCode;
            //order_info nam trong chuoi ky MAC (MakeSign) - gan truoc khi ky
            tdo.order_info = orderInfo;
            tdo.order_reference = String.Format(BankUtil.MBB_ORDER_REFERENCE, mbbBankConfig.Channel, hisTransReq.TRANS_REQ_CODE);
            tdo.ipn_url = BankUtil.MBBLinkIPN;
            tdo.pay_type = BankUtil.MBB_PAY_TYPE;
            tdo.merchant_user_reference = "";
            tdo.token_issuer_code = "";
            tdo.token = "";
            tdo.ip_address = "";
            tdo.payment_method = BankUtil.MBB_PAYMENT_METHOD;
            tdo.mac_type = BankUtil.MBB_MAC_TYPE;
            tdo.mac = MakeSign(tdo);
            return tdo;
        }

        private string MakeSign(MBBCreateOrderTDO tdo)
        {
            var dataHash = new Dictionary<string, string>();
            dataHash.Add("amount", tdo.amount);
            dataHash.Add("currency", tdo.currency);
            dataHash.Add("access_code", tdo.access_code);
            dataHash.Add("merchant_id", tdo.merchant_id);
            dataHash.Add("order_info", tdo.order_info);
            dataHash.Add("order_reference", tdo.order_reference);
            dataHash.Add("ipn_url", tdo.ipn_url);
            dataHash.Add("pay_type", tdo.pay_type);
            dataHash.Add("merchant_user_reference", tdo.merchant_user_reference);
            dataHash.Add("payment_method", tdo.payment_method);
            dataHash = dataHash.OrderBy(o => o.Key).ToDictionary(k => k.Key, v => v.Value);
            String signData = BankUtil.MBBSecretKey + string.Join("&", dataHash.Where(x => !string.IsNullOrEmpty(x.Value)).Select(k => k.Key + "=" + k.Value));
            return Inventec.Common.HashUtil.HashProcessor.HashMD5(signData);
        }

        private bool CheckSumResult(MBBCreateOrderResultTDO tdo)
        {
            var dataHash = new Dictionary<string, string>();
            dataHash.Add("amount", tdo.amount);
            dataHash.Add("currency", tdo.currency);
            dataHash.Add("error_code", tdo.error_code);
            dataHash.Add("expire_time", tdo.expire_time);
            dataHash.Add("merchant_id", tdo.merchant_id);
            dataHash.Add("message", tdo.message);

            dataHash.Add("session_id", tdo.session_id);
            dataHash.Add("payment_url", tdo.payment_url);
            dataHash.Add("qr_url", tdo.qr_url);
            dataHash.Add("qr_info", tdo.qr_info);
            dataHash.Add("order_reference", tdo.order_reference);
            dataHash = dataHash.OrderBy(o => o.Key).ToDictionary(k => k.Key, v => v.Value);
            String signData = BankUtil.MBBSecretKey + string.Join("&", dataHash.Where(x => !string.IsNullOrEmpty(x.Value)).Select(k => k.Key + "=" + k.Value));
            string sign = Inventec.Common.HashUtil.HashProcessor.HashMD5(signData);
            return sign == tdo.mac;
        }

        private bool CreateOrder(MBBCreateOrderTDO tdo, ref MBBCreateOrderResultTDO orderResult)
        {
            bool result = true;
            string url = QrPaymentGenerateCheck.JoinUrl(BankUtil.MBBBaseURI, BankUtil.MBBUrlCreateOrder);
            HttpResponseMessage httpResp = null;
            string responseData = "";
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(BankUtil.MBBBaseURI);
                    client.DefaultRequestHeaders
                          .Accept
                          .Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT header
                    HttpResponseMessage resp = client.PostAsJsonAsync(BankUtil.MBBUrlCreateOrder, tdo).Result;
                    httpResp = resp;
                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", String.Format(BankUtil.MBBUrlCreateOrder, HisTransReqCFG.CONFIG_MBB_INFO.PartnerCode), resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented)));
                    }
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        orderResult = Newtonsoft.Json.JsonConvert.DeserializeObject<MBBCreateOrderResultTDO>(responseData);
                        if (!IsNotNull(orderResult) || orderResult.error_code != BankUtil.Generate__Success || !CheckSumResult(orderResult))
                        {
                            LogSystem.Info("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                            LogSystem.Info("responseData: " + responseData);
                            //vCong 62522: bao ro ly do (HTTP / ma loi MB tra ve / sai chu ky phan hoi)
                            if (!IsNotNull(orderResult) || String.IsNullOrWhiteSpace(orderResult.error_code))
                            {
                                if (!resp.IsSuccessStatusCode)
                                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.FromStatus(PARTNER, url, (int)resp.StatusCode, resp.ReasonPhrase, responseData));
                                else
                                    IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Phản hồi không có mã kết quả (error_code): " + responseData);
                            }
                            else if (orderResult.error_code != BankUtil.Generate__Success)
                            {
                                IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, string.Format("Mã {0}: {1}{2}", orderResult.error_code, orderResult.message,
                                    resp.IsSuccessStatusCode ? "" : string.Format(" (HTTP {0})", (int)resp.StatusCode)));
                            }
                            else
                            {
                                IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Config, PARTNER, "Chữ ký (mac) trên phản hồi của MB Bank không khớp khóa bí mật cấu hình trên máy chủ HIS (MOS.MANAGER.MBbank.SecretKey)");
                            }
                            this.errorReported = true;
                            Inventec.Common.Logging.LogSystem.Error("Gọi ngân hàng sinh mã qr thất bại");
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error(ex);
                        Inventec.Common.Logging.LogSystem.Error("Gọi ngân hàng sinh mã qr thất bại");
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                        if (!resp.IsSuccessStatusCode) throw IntegrationHttpError.FromStatus(PARTNER, url, (int)resp.StatusCode, resp.ReasonPhrase, responseData);
                        if (ex is Newtonsoft.Json.JsonException) throw IntegrationHttpError.ParseError(PARTNER, url, responseData, ex);
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                Exception reported = ex;
                if (httpResp != null && !httpResp.IsSuccessStatusCode && !(ex is IntegrationException))
                {
                    //HTTP loi (vd ghi log loi ngay sau khi nhan phan hoi) → bao theo ma HTTP
                    reported = IntegrationHttpError.FromStatus(PARTNER, url, (int)httpResp.StatusCode, httpResp.ReasonPhrase,
                        String.IsNullOrEmpty(responseData) ? IntegrationHttpError.ReadBody(httpResp) : responseData);
                }
                IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.WrapCall(reported, PARTNER, url));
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
