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

        internal bool Run(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, MOS.MANAGER.Config.HisTransReqCFG.VPBankConfigInfo vpBankConfigInfo, string token, HIS_BRANCH branch, ref HIS_TRANS_REQ updateTransReq)
        {
            bool result = true;
            QrPaymentVPBankDataTDO createOrderTdo = null;
            QrPaymentVPBankResultDataTDO orderResult = null;
            try
            {
                string billNumber = BankUtil.Base36Encode(hisTransReq.TRANS_REQ_CODE);
                createOrderTdo = MakeData(hisTransReq, vpBankConfigInfo, billNumber, branch);
                if (!this.CreateOrder(createOrderTdo, ref orderResult))
                {
                    throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                }

                updateTransReq = this.MakeTransReq(tdo, hisTransReq, orderResult, vpBankConfigInfo, billNumber);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.Rollback();
                Inventec.Common.Logging.LogSystem.Error(ex);
                if (!this.errorReported)
                {
                    //vCong 62522: loi truoc khi goi ngan hang (ma giao dich khong ma hoa duoc sang billNumber...) truoc day khong bao gi
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex);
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

        private QrPaymentVPBankDataTDO MakeData(HIS_TRANS_REQ hisTransReq, MOS.MANAGER.Config.HisTransReqCFG.VPBankConfigInfo vpBankConfigInfo, string billNumber, HIS_BRANCH branch)
        {
            //additionalData.purpose (toi da 25 ky tu), thu tu uu tien:
            // 1. Co cau hinh TransContent -> dung tu mau
            // 2. Ma dieu tri cua benh nhan (TDL_TREATMENT_CODE)
            // 3. Khong co ma dieu tri -> purpose tinh trong cau hinh nhu cu
            string purpose = null;
            if (!string.IsNullOrWhiteSpace(vpBankConfigInfo.TransContent))
            {
                purpose = TransContentUtil.Build(vpBankConfigInfo.TransContent, hisTransReq, branch, BankUtil.VPBANK_PURPOSE_MAX_LENGTH);
            }
            if (string.IsNullOrWhiteSpace(purpose) && !string.IsNullOrWhiteSpace(hisTransReq.TDL_TREATMENT_CODE))
            {
                purpose = LimitLength(hisTransReq.TDL_TREATMENT_CODE.Trim(), BankUtil.VPBANK_PURPOSE_MAX_LENGTH, "purpose", hisTransReq);
            }
            if (string.IsNullOrWhiteSpace(purpose))
            {
                purpose = vpBankConfigInfo.purpose;
            }

            //additionalData.referenceLabel (toi da 25 ky tu) = ma yeu cau thanh toan.
            //billNumber giu nguyen (Base36 chu HOA cua TRANS_REQ_CODE) vi API bao co/kiem tra trang thai tim YCTT theo billNumber.
            string referenceLabel = string.IsNullOrWhiteSpace(hisTransReq.TRANS_REQ_CODE)
                ? null
                : LimitLength(hisTransReq.TRANS_REQ_CODE.Trim(), BankUtil.VPBANK_REFERENCE_LABEL_MAX_LENGTH, "referenceLabel", hisTransReq);

            QrPaymentVPBankDataTDO tdo = new QrPaymentVPBankDataTDO();
            tdo.type = vpBankConfigInfo.type;
            tdo.terminalId = vpBankConfigInfo.terminalId;
            //Phan thap phan ngan cach bang ".", toi da 13 ky tu
            tdo.amount = hisTransReq.AMOUNT.ToString("0.##", CultureInfo.InvariantCulture);
            //Cho phep cau hinh nhieu chuan QR, ngan cach boi dau phay. VD: VIETQR,MASTERCARD
            tdo.standard = vpBankConfigInfo.standard.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries).Select(o => o.Trim()).ToList();
            tdo.additionalData = new QrPaymentVPBankAdditionalData(billNumber, null, null, null, null, null, purpose, referenceLabel, null, vpBankConfigInfo.taxCode);
            tdo.languageTemplate = new QrPaymentVPBankLanguageTemplate(vpBankConfigInfo.languagePreference, null, vpBankConfigInfo.merchantName);
            return tdo;
        }

        /// <summary>
        /// Cat chuoi theo do dai toi da cua VPBank, co ghi log canh bao khi phai cat.
        /// </summary>
        private string LimitLength(string value, int maxLength, string fieldName, HIS_TRANS_REQ hisTransReq)
        {
            if (value != null && value.Length > maxLength)
            {
                string truncated = value.Substring(0, maxLength);
                LogSystem.Warn(string.Format("VPBank: {0} dai qua {1} ky tu, bi cat. HIS_TRANS_REQ.ID={2}, gia tri='{3}', sau khi cat='{4}'",
                    fieldName, maxLength, hisTransReq.ID, value, truncated));
                return truncated;
            }
            return value;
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
