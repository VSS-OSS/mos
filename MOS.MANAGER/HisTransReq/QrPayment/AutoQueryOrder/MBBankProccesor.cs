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

namespace MOS.MANAGER.HisTransReq.QrPayment.AutoQueryOrder
{
    class MBBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("MB Bank");

        internal MBBankProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QueryOrderModel order, ref string updateTransReq)
        {
            bool result = false;
            MBBQueryOrderTDO queryOrderTdo = null;
            MBBQueryOrderResultTDO queryOrderResult = null;
            string responseData = "";
            try
            {
                queryOrderTdo = MakeData(order);
                if (!this.QueryOrder(queryOrderTdo, ref queryOrderResult, ref responseData))
                {
                    return result;
                }
                updateTransReq = "UPDATE HIS_TRANS_REQ SET BANK_QUERY_STATUS = '{0}',{1}BANK_QUERY_TIME = {2}, BANK_QUERY_RESPONSE = '{3}' WHERE ID = {4}";

                updateTransReq = String.Format(updateTransReq, queryOrderResult.error_code == BankUtil.Success && queryOrderResult.resp_code == BankUtil.Success ? BankUtil.Success : BankUtil.Fail, !String.IsNullOrWhiteSpace(queryOrderResult.amount) ? "BANK_QUERY_AMOUNT = " + queryOrderResult.amount + "," : "", Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now), responseData, order.ID);
                result = true;
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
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


        private MBBQueryOrderTDO MakeData(QueryOrderModel order)
        {
            MBBQueryOrderTDO tdo = new MBBQueryOrderTDO();
            tdo.pg_transaction_reference = order.BANK_TRANSACTION_CODE;
            tdo.merchant_id = order.MERCHANT_CODE;
            tdo.order_reference = order.ORDER_CODE;
            tdo.mac_type = BankUtil.MBB_MAC_TYPE;
            DateTime? date = order.VIR_QR_DATE.HasValue ? Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(order.VIR_QR_DATE.Value) : null;
            tdo.pay_date = date.HasValue ? date.Value.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture).Replace("/", "") : "";
            tdo.mac = MakeSign(tdo);
            return tdo;
        }

        private string MakeSign(MBBQueryOrderTDO tdo)
        {
            var dataHash = new Dictionary<string, string>();
            dataHash.Add("pg_transaction_reference", tdo.pg_transaction_reference);
            dataHash.Add("merchant_id", tdo.merchant_id);
            dataHash.Add("order_reference", tdo.order_reference);
            dataHash.Add("pay_date", tdo.pay_date);
            dataHash = dataHash.OrderBy(o => o.Key).ToDictionary(k => k.Key, v => v.Value);
            String signData = BankUtil.MBBSecretKey + string.Join("&", dataHash.Where(x => !string.IsNullOrEmpty(x.Value)).Select(k => k.Key + "=" + k.Value));
            return Inventec.Common.HashUtil.HashProcessor.HashMD5(signData);
        }

        private bool CheckSumResult(MBBQueryOrderResultTDO tdo)
        {
            var dataHash = new Dictionary<string, string>();
            dataHash.Add("error_code", tdo.error_code);
            dataHash.Add("message", tdo.message);
            dataHash.Add("amount", tdo.amount);
            dataHash.Add("currency", tdo.currency);
            dataHash.Add("merchant_id", tdo.merchant_id);
            dataHash.Add("order_info", tdo.order_info);

            dataHash.Add("order_reference", tdo.order_reference);
            dataHash.Add("transaction_number", tdo.transaction_number);
            dataHash.Add("issuer", tdo.issuer);
            dataHash.Add("resp_code", tdo.resp_code);
            dataHash.Add("pg_payment_method", tdo.pg_payment_method);
            dataHash.Add("trans_time", tdo.trans_time);
            dataHash = dataHash.OrderBy(o => o.Key).ToDictionary(k => k.Key, v => v.Value);
            String signData = BankUtil.MBBSecretKey + string.Join("&", dataHash.Where(x => !string.IsNullOrEmpty(x.Value)).Select(k => k.Key + "=" + k.Value));
            string sign = Inventec.Common.HashUtil.HashProcessor.HashMD5(signData);
            return sign == tdo.mac;
        }

        private bool QueryOrder(MBBQueryOrderTDO tdo, ref MBBQueryOrderResultTDO orderResult, ref string responseData)
        {
            bool result = true;
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(BankUtil.MBBBaseURI);
                    client.DefaultRequestHeaders
                          .Accept
                          .Add(new MediaTypeWithQualityHeaderValue("application/json"));//ACCEPT header                    
                    HttpResponseMessage resp = client.PostAsJsonAsync(BankUtil.MBBUrlQueryOrder, tdo).Result;
                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", String.Format(BankUtil.MBBUrlQueryOrder, HisTransReqCFG.CONFIG_MBB_INFO.PartnerCode), resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented)));
                        //vCong 62522: job nen -> log da phan loai nguon loi (luong xu ly giu nguyen)
                        LogSystem.Error(IntegrationErrorMessage.TagException(IntegrationHttpError.FromStatus(PARTNER, BankUtil.MBBUrlQueryOrder, resp), PARTNER));
                    }
                    responseData = "";
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Debug("responseData: " + responseData);
                        orderResult = Newtonsoft.Json.JsonConvert.DeserializeObject<MBBQueryOrderResultTDO>(responseData);
                        if (!IsNotNull(orderResult))
                        {
                            Inventec.Common.Logging.LogSystem.Error("Goi ngan han lay thong tin giao dich that bai");
                            LogSystem.Error(IntegrationErrorMessage.TagException(IntegrationHttpError.ParseError(PARTNER, BankUtil.MBBUrlQueryOrder, responseData, null), PARTNER));
                            return false;
                        }
                        else if (!String.IsNullOrWhiteSpace(orderResult.mac) && !CheckSumResult(orderResult))
                        {
                            Inventec.Common.Logging.LogSystem.Error("Kiem tra mac ngan hang that bai");
                            LogSystem.Error(IntegrationErrorMessage.TagText(ErrorSource.Config, PARTNER,
                                "MB Bank doi soat: mac phan hoi khong khop khoa bi mat cau hinh tren may chu HIS (MOS.MANAGER.MBbank.SecretKey). order_reference=" + tdo.order_reference));
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                        if (ex is Newtonsoft.Json.JsonException) throw IntegrationHttpError.ParseError(PARTNER, BankUtil.MBBUrlQueryOrder, responseData, ex);
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                Inventec.Common.Logging.LogSystem.Error("Goi ngan han lay thong tin giao dich that bai");
                LogSystem.Error(IntegrationErrorMessage.TagException(IntegrationHttpError.WrapCall(ex, PARTNER, BankUtil.MBBUrlQueryOrder), PARTNER));
                return false;
            }
            return result;
        }
    }
}
