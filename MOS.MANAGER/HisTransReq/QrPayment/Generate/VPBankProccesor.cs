using Inventec.Common.Logging;
using Inventec.Common.QRCoder;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBranch;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTransReq.CreateByService;
using MOS.MANAGER.HisTransReq.QrPayment.VPBank;
using MOS.MANAGER.HisTransReq.Vietinbank;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.License;
using MOS.SDO;
using MOS.TDO;
using MOS.UTILITY;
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
using Inventec.Common.DateTime;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisTransReq.QrPayment.Generate
{
    class VPBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = VPBankClient.PARTNER;
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangSinhMaQRThatBai;
        private bool errorReported = false;

        internal VPBankProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, HisTransReqCFG.VPBankConfigInfo vpBankConfigInfo, string token, HIS_BRANCH branch, ref HIS_TRANS_REQ updateTransReq)
        {
            bool result = true;
            QrPaymentVPBankDataTDO qrPaymentVPBankDataTDO = null;
            QrPaymentVPBankResultDataTDO orderResult = null;
            try
            {
                string billNumber = BankUtil.Base62Encode(hisTransReq.TRANS_REQ_CODE);
                qrPaymentVPBankDataTDO = MakeData(hisTransReq, vpBankConfigInfo, billNumber, branch);
                if (!CreateOrder(qrPaymentVPBankDataTDO, ref orderResult))
                {
                    throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                }
                updateTransReq = MakeTransReq(tdo, hisTransReq, orderResult, vpBankConfigInfo, billNumber);
            }
            catch (Exception ex)
            {
                base.param.HasException = true;
                Rollback();
                LogSystem.Error(ex);
                if (!errorReported)
                {
                    IntegrationErrorUtil.SetException(base.param, Message.Enum.HisTransReq_GoiNganHangSinhMaQRThatBai, PARTNER, ex);
                }
                result = false;
            }
            return result;
        }

        private HIS_TRANS_REQ MakeTransReq(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, QrPaymentVPBankResultDataTDO orderResult, MOS.MANAGER.Config.HisTransReqCFG.VPBankConfigInfo vpBankConfigInfo, string billNumber)
        {
            HIS_TRANS_REQ req = hisTransReq;
            try
            {
                req.QR_TEXT = orderResult.qrData;
                req.BANK = tdo.Bank;
                req.QR_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
                req.TERMINAL_ID = vpBankConfigInfo.terminalId;
                req.ORDER_CODE = billNumber;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return req;
        }

        private QrPaymentVPBankDataTDO MakeData(HIS_TRANS_REQ hisTransReq, HisTransReqCFG.VPBankConfigInfo vpBankConfigInfo, string billNumber, HIS_BRANCH branch)
        {
            string purpose = vpBankConfigInfo.purpose;
            if (!string.IsNullOrWhiteSpace(vpBankConfigInfo.TransContent))
            {
                string text = TransContentUtil.Build(vpBankConfigInfo.TransContent, hisTransReq, branch, 25);
                if (!string.IsNullOrWhiteSpace(text))
                {
                    purpose = text;
                }
            }
            QrPaymentVPBankDataTDO qrPaymentVPBankDataTDO = new QrPaymentVPBankDataTDO();
            qrPaymentVPBankDataTDO.type = vpBankConfigInfo.type;
            qrPaymentVPBankDataTDO.terminalId = vpBankConfigInfo.terminalId;
            qrPaymentVPBankDataTDO.amount = hisTransReq.AMOUNT.ToString("0.##", CultureInfo.InvariantCulture);
            qrPaymentVPBankDataTDO.standard = (from o in vpBankConfigInfo.standard.Split(new char[1] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                select o.Trim()).ToList();
            qrPaymentVPBankDataTDO.additionalData = new QrPaymentVPBankAdditionalData(billNumber, null, null, null, null, null, purpose, null, null, vpBankConfigInfo.taxCode);
            qrPaymentVPBankDataTDO.languageTemplate = new QrPaymentVPBankLanguageTemplate(vpBankConfigInfo.languagePreference, null, vpBankConfigInfo.merchantName);
            return qrPaymentVPBankDataTDO;
        }

        private bool CreateOrder(QrPaymentVPBankDataTDO tdo, ref QrPaymentVPBankResultDataTDO orderResult)
        {
            string responseData = null;
            int httpStatus = 0;
            //Response HTTP 200 sau giai ma: {status: 200, message, qrData} (bang dac ta ghi resultCode/resultMessage)
            if (!VPBankClient.Post(BankUtil.VPBankUrlGenQR, tdo, "genqr", ref orderResult, ref responseData, ref httpStatus)
                || orderResult == null
                || (orderResult.status.ToString() != BankUtil.VPBANK_STATUS_CODE && orderResult.resultCode != BankUtil.VPBANK_STATUS_CODE)
                || string.IsNullOrWhiteSpace(orderResult.qrData))
            {
                LogSystem.Error(string.Format("Gọi ngân hàng VPBank sinh mã qr thất bại. HttpStatus: {0}. Response: {1}", httpStatus, responseData));
                //vCong 62522: bao ro ly do (VPBankClient giu ly do khi goi that bai; ma loi / thieu qrData khi VPBank tra ve)
                if (orderResult == null)
                {
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, VPBankClient.LastError ?? IntegrationHttpError.NoResponse(PARTNER, "sinh mã QR"));
                }
                else if (orderResult.status.ToString() != BankUtil.VPBANK_STATUS_CODE && orderResult.resultCode != BankUtil.VPBANK_STATUS_CODE)
                {
                    string code = !string.IsNullOrWhiteSpace(orderResult.resultCode) ? orderResult.resultCode : orderResult.status.ToString();
                    string message = !string.IsNullOrWhiteSpace(orderResult.resultMessage) ? orderResult.resultMessage : orderResult.message;
                    IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, string.Format("Mã {0}: {1}", code, message));
                }
                else
                {
                    IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Ngân hàng báo thành công nhưng không trả về mã QR (qrData): " + responseData);
                }
                this.errorReported = true;
                return false;
            }
            return true;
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
