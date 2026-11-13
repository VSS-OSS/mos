using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.QrPayment.Debt.MBB
{
    class MBBankProccesor : BusinessBase
    {
        internal MBBankProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq)
        {
            bool result = true;
            MBBCreateOrderTDO createOrderTdo = null;
            MBBCreateOrderResultTDO orderResult = null;
            try
            {
                //if (tdo.Bank == BankUtil.BANK_MBB_STR)
                //{
                //    createOrderTdo = MakeData(hisTransReq, MbbConfig);
                //    if (!this.CreateOrder(createOrderTdo, ref orderResult))
                //    {
                //        throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                //    }
                //    hisTransReq = this.MakeTransReq(tdo, MbbConfig, hisTransReq, orderResult);
                //}
            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.Rollback();
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private HIS_TRANS_REQ MakeTransReq(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, MBBCreateOrderResultTDO orderResult)
        {
            HIS_TRANS_REQ req = hisTransReq;
            req.QR_TEXT = orderResult.qr_string;
            DateTime expiredTime = DateTime.Parse(orderResult.expire_time);
            req.EXPIRED_TIME = expiredTime != null ? Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(expiredTime) : null;
            req.REQUEST_ID = orderResult.session_id;
            req.BANK = tdo.Bank;
            req.QR_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
            //req.MERCHANT_CODE = MbbConfig.MerchantCode;
            //req.TERMINAL_ID = MbbConfig.TerminalId;
            return req;
        }


        private MBBCreateOrderTDO MakeData(HIS_TRANS_REQ hisTransReq)
        {
            MBBCreateOrderTDO tdo = new MBBCreateOrderTDO();
            //tdo.amount = hisTransReq.AMOUNT.ToString();
            //tdo.currency = BankUtil.CURRENCY;
            //tdo.access_code = BankUtil.MBBAccessCode;
            //tdo.merchant_id = MbbConfig.MerchantCode;
            //tdo.order_info = BankUtil.MBB_ORDER_INFO;
            //tdo.order_reference = String.Format(BankUtil.MBB_ORDER_REFERENCE, MbbConfig.Channel, hisTransReq.TRANS_REQ_CODE);
            //tdo.ipn_url = "";
            //tdo.pay_type = BankUtil.MBB_PAY_TYPE;
            //tdo.merchant_user_reference = "";
            //tdo.token_issuer_code = "";
            //tdo.token = "";
            //tdo.ip_address = "";
            //tdo.payment_method = BankUtil.MBB_PAYMENT_METHOD;
            //tdo.mac_type = BankUtil.MBB_MAC_TYPE;
            //tdo.mac = MakeSign(tdo);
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
            String signData = string.Join("&", dataHash.Where(x => !string.IsNullOrEmpty(x.Value)).Select(k => k.Key + "=" + k.Value));
            return Inventec.Common.HashUtil.HashProcessor.HashSHA256(signData, BankUtil.MBBSecretKey);
        }

        private bool CheckSumResult(MBBCreateOrderResultTDO tdo)
        {
            var dataHash = new Dictionary<string, string>();
            dataHash.Add("session_id", tdo.session_id);
            dataHash.Add("payment_url", tdo.payment_url);
            dataHash.Add("qr_url", tdo.qr_url);
            dataHash.Add("qr_string", tdo.qr_string);
            dataHash.Add("expire_time", tdo.expire_time);
            dataHash.Add("error_code", tdo.error_code);
            dataHash.Add("message", tdo.message);
            dataHash.Add("merchant_id", tdo.merchant_id);
            dataHash.Add("amount", tdo.amount);
            dataHash.Add("currency", tdo.currency);
            dataHash = dataHash.OrderBy(o => o.Key).ToDictionary(k => k.Key, v => v.Value);
            String signData = string.Join("&", dataHash.Where(x => !string.IsNullOrEmpty(x.Value)).Select(k => k.Key + "=" + k.Value));
            return Inventec.Common.HashUtil.HashProcessor.HashSHA256(signData, BankUtil.MBBSecretKey) == tdo.mac;
        }

        private bool CreateOrder(MBBCreateOrderTDO tdo, ref MBBCreateOrderResultTDO orderResult)
        {
            bool result = true;
            try
            {
                orderResult = MOS.ApiConsumerManager.ApiConsumerStore.MbbConsumer.Post<MBBCreateOrderResultTDO>(BankUtil.MBBUrlCreateOrder, param, tdo);
                if (!IsNotNull(orderResult) || orderResult.error_code != BankUtil.Generate__Success || !CheckSumResult(orderResult))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HoSoBenhAnDaDong);
                    Inventec.Common.Logging.LogSystem.Error("Gọi ngân hàng sinh mã qr thất bại");
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HoSoBenhAnDaDong);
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
