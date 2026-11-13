using Inventec.Common.BankQrCode;
using Inventec.Common.BankQrCode.ADO;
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
    class NAPASBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("NAPAS");
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangSinhMaQRThatBai;
        private bool errorReported = false;
        //vCong 62522: loi khi sinh QR tai may chu HIS (truoc day bi nuot)
        private Exception localError = null;

        internal NAPASBankProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, MOS.MANAGER.Config.HisTransReqCFG.NAPASConfigInfo napasConfigInfo, ref HIS_TRANS_REQ updateTransReq)
        {
            bool result = true;
            string qrCode = null;
            try
            {
                if (!this.CreateOrder(hisTransReq, napasConfigInfo, ref qrCode))
                {
                    this.SetLocalError(this.localError);
                    throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                }
                updateTransReq = this.MakeTransReq(tdo, hisTransReq, qrCode, napasConfigInfo);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.Rollback();
                Inventec.Common.Logging.LogSystem.Error(ex);
                if (!this.errorReported)
                {
                    this.SetLocalError(ex);
                }
                result = false;
            }
            return result;
        }

        /// <summary>
        /// vCong 62522: ma QR NAPAS sinh ngay tren may chu HIS tu cau hinh QR cua phong (khong goi sang ngan hang),
        /// nen loi o day la do cau hinh hoac phan mem HIS, khong phai do ngan hang.
        /// </summary>
        private void SetLocalError(Exception ex)
        {
            ErrorSource source = ex != null ? IntegrationErrorClassifier.Classify(ex) : ErrorSource.Software;
            if (source == ErrorSource.Partner || source == ErrorSource.Connection || source == ErrorSource.Business)
            {
                source = ErrorSource.Config; //cau hinh QR cua phong khong dung dinh dang / thieu thong tin
            }
            IntegrationErrorUtil.SetMessage(param, MSG, source, PARTNER,
                "Mã QR NAPAS được sinh trên máy chủ HIS từ cấu hình QR của phòng (QR_CONFIG_JSON), không gọi sang ngân hàng, nhưng không sinh được"
                + (ex != null ? ": " + IntegrationErrorClassifier.GetDetail(ex) : ""));
            this.errorReported = true;
        }

        private HIS_TRANS_REQ MakeTransReq(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, string qrCode, MOS.MANAGER.Config.HisTransReqCFG.NAPASConfigInfo napasConfigInfo)
        {
            HIS_TRANS_REQ req = hisTransReq;
            req.QR_TEXT = qrCode;
            req.EXPIRED_TIME = null;
            req.REQUEST_ID = Guid.NewGuid().ToString();
            req.BANK = tdo.Bank;
            req.QR_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
            req.MERCHANT_CODE = napasConfigInfo.merchantOrConsumer;
            return req;
        }

        public string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        private bool CreateOrder(HIS_TRANS_REQ data, MOS.MANAGER.Config.HisTransReqCFG.NAPASConfigInfo napasConfigInfo, ref string qrCode)
        {
            try
            {
                //napasConfigInfo.merchantOrConsumer = napasConfigInfo.merchantOrConsumer + HIS.ERXConnect.ERXCode.Encode(long.Parse(data.TRANS_REQ_CODE));
                BankQrCodeInputADO inputData = new BankQrCodeInputADO();
                inputData.Amount = data.AMOUNT;
                inputData.TransactionCode = HIS.ERXConnect.ERXCode.Encode(long.Parse(data.TRANS_REQ_CODE));
                inputData.SystemConfig = JsonConvert.SerializeObject(napasConfigInfo);
                inputData.Purpose = !string.IsNullOrWhiteSpace(data.TDL_TREATMENT_CODE) ? data.TDL_TREATMENT_CODE : BankUtil.NAPAS_ORDER_INFO;
                BankQrCodeProcessor bankQrCode = new BankQrCodeProcessor(inputData);
                ProvinceType bankType = ProvinceType.LPBANK;
                ResultQrCode qrData = bankQrCode.GetQrCode(bankType);
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrData.Data, QRCodeGenerator.ECCLevel.Q);
                BitmapByteQRCode qrCodeByte = new BitmapByteQRCode(qrCodeData);
                byte[] qrCodeImage = qrCodeByte.GetGraphic(20);

                using (var ms = new MemoryStream(qrCodeImage))
                {
                    QRCodeResult[] QRCodeResultArray = (new QRDecoder()).ImageDecoder(new Bitmap(ms));
                    qrCode = QRCodeResult.ConvertResultToDisplayString(QRCodeResultArray);
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.localError = ex;
                return false;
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
