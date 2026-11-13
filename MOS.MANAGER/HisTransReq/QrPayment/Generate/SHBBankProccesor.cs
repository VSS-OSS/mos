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
    class SHBBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("SHB");
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangSinhMaQRThatBai;
        private bool errorReported = false;

        internal SHBBankProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, MOS.MANAGER.Config.HisTransReqCFG.SHBConfigInfo shbConfigInfo, string token, ref HIS_TRANS_REQ updateTransReq)
        {
            bool result = true;
            QrPaymentSHBTDO createOrderTdo = null;
            QrPaymentSHBResultTDO orderResult = null;
            try
            {
                createOrderTdo = MakeData(hisTransReq, shbConfigInfo);
                if (!this.CreateOrder(createOrderTdo, shbConfigInfo, token, ref orderResult))
                {
                    throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                }

                updateTransReq = this.MakeTransReq(tdo, hisTransReq, orderResult, shbConfigInfo);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.Rollback();
                Inventec.Common.Logging.LogSystem.Error(ex);
                if (!this.errorReported)
                {
                    //vCong 62522: loi ma hoa du lieu gui SHB (khoa SHB.PublicKeyPath tren may chu HIS)... truoc day khong bao gi
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex);
                }
                result = false;
            }
            return result;
        }

        private HIS_TRANS_REQ MakeTransReq(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, QrPaymentSHBResultTDO orderResult, MOS.MANAGER.Config.HisTransReqCFG.SHBConfigInfo shbConfigInfo)
        {
            HIS_TRANS_REQ req = hisTransReq;
            try
            {
                string AESKey = MOS.MANAGER.Base.Crypto.DecryptWithPrivateKey(orderResult.responseHeader.key, BankUtil.SHBPrivateKey);
                LogSystem.Info("AESKey: " + AESKey);
                string json = Encoding.UTF8.GetString(Convert.FromBase64String(AESKey));
                AESKeyDto aesKeyDto = JsonConvert.DeserializeObject<AESKeyDto>(json);
                QrPaymentSHBDataResultTDO result = MOS.MANAGER.Base.Crypto.AESDecryptToObject<QrPaymentSHBDataResultTDO>(orderResult.data, aesKeyDto.key, aesKeyDto.iv);
                LogSystem.Info("QrPaymentSHBDataResultTDO: " + Newtonsoft.Json.JsonConvert.SerializeObject(result, Newtonsoft.Json.Formatting.Indented));
                //string qrText = "";
                //byte[] qrcode = Convert.FromBase64String(ConvertString(result.debtQrCode));
                //using (var ms = new MemoryStream(qrcode))
                //{
                //    QRCodeResult[] QRCodeResultArray = (new QRDecoder()).ImageDecoder(new Bitmap(ms));
                //    qrText = QRCodeResult.ConvertResultToDisplayString(QRCodeResultArray);
                //}
                req.QR_TEXT = result.qrContent;
                //req.QR_TEXT = result.debtQrCode;
                //req.EXPIRED_TIME = null;
                //req.REQUEST_ID = createOrderTdo.requestId;
                req.BANK = tdo.Bank;
                req.QR_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
                //req.MERCHANT_CODE = cTGConfigInfo.MerchantCode;
                //req.TERMINAL_ID = cTGConfigInfo.TeriminalId;
                //req.PROVIDER_ID = shbConfigInfo.ProviderId;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return req;
        }

        private QrPaymentSHBTDO MakeData(HIS_TRANS_REQ hisTransReq, MOS.MANAGER.Config.HisTransReqCFG.SHBConfigInfo shbConfigInfo)
        {
            QrPaymentSHBDataTDO tdo = new QrPaymentSHBDataTDO();
            tdo.msgId = Guid.NewGuid().ToString();
            tdo.clientId = BankUtil.SHBClientId;
            tdo.clientSecret = BankUtil.SHBClientSecret;
            tdo.taxNo = shbConfigInfo.taxNo;
            tdo.accountNo = shbConfigInfo.accountNo;
            tdo.aliasAccountNo = shbConfigInfo.prefixAlias + hisTransReq.TRANS_REQ_CODE;
            tdo.aliasAccountName = shbConfigInfo.prefixName;
            tdo.debtAmount = (long)hisTransReq.AMOUNT;
            tdo.isValidateAmount = Constant.IS_TRUE.ToString();
            tdo.provinceCd = shbConfigInfo.provinceCd;
            tdo.saleTypeCd = shbConfigInfo.saleTypeCd;
            tdo.billCode = hisTransReq.TRANS_REQ_CODE;
            long duration = 0;
            if (!string.IsNullOrWhiteSpace(shbConfigInfo.expirationDate) && long.TryParse(shbConfigInfo.expirationDate, out duration))
            {
                tdo.duration = duration;
            }
            QrPaymentSHBTDO data = MakeSign(tdo);
            return data;
        }

        private QrPaymentSHBTDO MakeSign(QrPaymentSHBDataTDO tdo)
        {
            QrPaymentSHBTDO shbTdo = new QrPaymentSHBTDO();
            String signData = JsonConvert.SerializeObject(tdo);
            AESKeyDto aesKeyDTO = MOS.MANAGER.Base.Crypto.GenerateKeyIV();
            shbTdo.header = new QrPaymentSHBHeaderTDO();
            string jsonAesKeyDTO = JsonConvert.SerializeObject(aesKeyDTO);
            shbTdo.header.key = MOS.MANAGER.Base.Crypto.EncryptWithPublicKey(Convert.ToBase64String(Encoding.UTF8.GetBytes(jsonAesKeyDTO)), BankUtil.SHBPublicKey);
            shbTdo.data = MOS.MANAGER.Base.Crypto.AESEncrypt(signData, aesKeyDTO.key, aesKeyDTO.iv);
            return shbTdo;
        }

        public string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        private bool CreateOrder(QrPaymentSHBTDO tdo, MOS.MANAGER.Config.HisTransReqCFG.SHBConfigInfo shbConfigInfo, string token, ref QrPaymentSHBResultTDO orderResult)
        {
            bool result = true;
            string url = QrPaymentGenerateCheck.JoinUrl(BankUtil.SHBDomain, BankUtil.SHBUrlGenQR);
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            using (HttpClient httpClient = new HttpClient())
            {
                try
                {
                    httpClient.BaseAddress = new Uri(BankUtil.SHBDomain);
                    httpClient.DefaultRequestHeaders.Clear();
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    httpClient.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("application/json")
                    );
                    HttpResponseMessage resp = httpClient.PostAsJsonAsync(BankUtil.SHBUrlGenQR, tdo).Result;
                    LogSystem.Info("SHB genqr input: " + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", BankUtil.SHBUrlGenQR, resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented)));
                        IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.FromStatus(PARTNER, url, resp));
                        this.errorReported = true;
                        return false;
                    }
                    string responseData = "";
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Info("SHB genqr responseData: " + responseData);
                        orderResult = Newtonsoft.Json.JsonConvert.DeserializeObject<QrPaymentSHBResultTDO>(responseData);
                        if (!IsNotNull(orderResult) || string.IsNullOrWhiteSpace(orderResult.data) || !IsNotNull(orderResult.responseHeader) || String.IsNullOrWhiteSpace(orderResult.responseHeader.code) || String.IsNullOrWhiteSpace(orderResult.responseHeader.key) || orderResult.responseHeader.code != BankUtil.SHB_STATUS_CODE)
                        {
                            //vCong 62522: bao ro ly do (ma loi SHB tra ve / phan hoi thieu du lieu)
                            if (!IsNotNull(orderResult) || !IsNotNull(orderResult.responseHeader) || String.IsNullOrWhiteSpace(orderResult.responseHeader.code))
                            {
                                IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Phản hồi không có trạng thái xử lý (responseHeader.code): " + responseData);
                            }
                            else if (orderResult.responseHeader.code != BankUtil.SHB_STATUS_CODE)
                            {
                                IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, string.Format("Mã {0}: {1}", orderResult.responseHeader.code, orderResult.responseHeader.msg));
                            }
                            else
                            {
                                IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Ngân hàng báo thành công nhưng không trả về dữ liệu mã QR (data/responseHeader.key)");
                            }
                            this.errorReported = true;
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                        if (ex is JsonException) throw IntegrationHttpError.ParseError(PARTNER, url, responseData, ex);
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.WrapCall(ex, PARTNER, url));
                    this.errorReported = true;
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
