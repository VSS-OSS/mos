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

namespace MOS.MANAGER.HisTransReq.QrPayment.Cancel
{
    class SHBBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("SHB");
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangHuyMaQRThatBai;
        private bool errorReported = false;

        internal SHBBankProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QrPaymentCancelSDO tdo, HIS_TRANS_REQ hisTransReq, MOS.MANAGER.Config.HisTransReqCFG.SHBConfigInfo shbConfigInfo, string token)
        {
            bool result = true;
            QrPaymentSHBTDO cancleOrderTdo = null;
            QrPaymentSHBResultTDO orderResult = null;
            try
            {
                cancleOrderTdo = MakeData(hisTransReq, shbConfigInfo);
                if (!this.CancelOrder(cancleOrderTdo, shbConfigInfo, token, ref orderResult))
                {
                    if (!this.errorReported)
                    {
                        IntegrationErrorUtil.SetNoResponse(param, MSG, PARTNER, "hủy mã QR");
                        this.errorReported = true;
                    }
                    throw new Exception("Gọi ngân hàng hủy mã qr thất bại.");
                }

                string AESKey = MOS.MANAGER.Base.Crypto.DecryptWithPrivateKey(orderResult.responseHeader.key, BankUtil.SHBPrivateKey);
                LogSystem.Info("AESKey: " + AESKey);
                string json = Encoding.UTF8.GetString(Convert.FromBase64String(AESKey));
                AESKeyDto aesKeyDto = JsonConvert.DeserializeObject<AESKeyDto>(json);
                QrPaymentCancelSHBDataResultTDO dataResult = MOS.MANAGER.Base.Crypto.AESDecryptToObject<QrPaymentCancelSHBDataResultTDO>(orderResult.data, aesKeyDto.key, aesKeyDto.iv);
                if (dataResult == null || dataResult.status != BankUtil.SHB_DATA_STATUS_CODE)
                {
                    if (dataResult != null)
                    {
                         LogSystem.Info("SHBBankProccesor: " + dataResult.message);
                    }
                    // vCong 62522: nêu rõ SHB từ chối hủy (mã + mô tả của ngân hàng)
                    if (dataResult != null)
                    {
                        IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, string.Format("Mã {0}: {1}", dataResult.status, dataResult.message));
                    }
                    else
                    {
                        IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Dữ liệu SHB trả về sau giải mã rỗng hoặc không đúng định dạng");
                    }
                    this.errorReported = true;
                    throw new Exception("Gọi ngân hàng hủy mã qr thất bại.");
                }
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                if (!this.errorReported)
                {
                    // vCong 62522: lỗi giải mã khóa AES bằng khóa riêng cấu hình trên máy chủ, dữ liệu SHB trả về sai định dạng...
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex is JsonException
                        ? new IntegrationException(ErrorSource.Partner, PARTNER, "Không đọc được dữ liệu SHB trả về sau giải mã: " + ex.Message, ex)
                        : ex);
                    this.errorReported = true;
                }
                result = false;
            }
            return result;
        }

        private QrPaymentSHBTDO MakeData(HIS_TRANS_REQ hisTransReq, MOS.MANAGER.Config.HisTransReqCFG.SHBConfigInfo shbConfigInfo)
        {
            QrPaymentCancelSHBDataTDO tdo = new QrPaymentCancelSHBDataTDO();
            tdo.msgId = Guid.NewGuid().ToString();
            tdo.clientId = BankUtil.SHBClientId;
            tdo.clientSecret = BankUtil.SHBClientSecret;
            tdo.taxNo = shbConfigInfo.taxNo;
            tdo.accountNo = shbConfigInfo.accountNo;
            tdo.aliasAccountNo = shbConfigInfo.prefixAlias + hisTransReq.TRANS_REQ_CODE;
            tdo.aliasAccountName = shbConfigInfo.prefixName;
            QrPaymentSHBTDO data = MakeSign(tdo);
            return data;
        }

        private QrPaymentSHBTDO MakeSign(QrPaymentCancelSHBDataTDO tdo)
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

        private bool CancelOrder(QrPaymentSHBTDO tdo, MOS.MANAGER.Config.HisTransReqCFG.SHBConfigInfo shbConfigInfo, string token, ref QrPaymentSHBResultTDO orderResult)
        {
            bool result = true;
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
                    HttpResponseMessage resp = httpClient.PostAsJsonAsync(BankUtil.SHBUrlCancelQR, tdo).Result;
                    LogSystem.Info("SHB cancel input: " + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", BankUtil.SHBUrlGenQR, resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented)));
                        IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.FromStatus(PARTNER, BankUtil.SHBUrlCancelQR, resp));
                        this.errorReported = true;
                        return false;
                    }
                    string responseData = "";
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Info("SHB cancel responseData: " + responseData);
                        orderResult = Newtonsoft.Json.JsonConvert.DeserializeObject<QrPaymentSHBResultTDO>(responseData);
                        if (!IsNotNull(orderResult) || string.IsNullOrWhiteSpace(orderResult.data) || !IsNotNull(orderResult.responseHeader) || String.IsNullOrWhiteSpace(orderResult.responseHeader.code) || String.IsNullOrWhiteSpace(orderResult.responseHeader.key) || orderResult.responseHeader.code != BankUtil.SHB_STATUS_CODE)
                        {
                            if (IsNotNull(orderResult) && IsNotNull(orderResult.responseHeader) && !String.IsNullOrWhiteSpace(orderResult.responseHeader.code) && orderResult.responseHeader.code != BankUtil.SHB_STATUS_CODE)
                            {
                                IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, string.Format("Mã {0}: {1}", orderResult.responseHeader.code, orderResult.responseHeader.msg));
                            }
                            else
                            {
                                IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Phản hồi thiếu mã trạng thái/khóa/dữ liệu: " + responseData);
                            }
                            this.errorReported = true;
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                        if (ex is JsonException) throw IntegrationHttpError.ParseError(PARTNER, BankUtil.SHBUrlCancelQR, responseData, ex);
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.WrapCall(ex, PARTNER, BankUtil.SHBUrlCancelQR));
                    this.errorReported = true;
                    result = false;
                }
                return result;
            }
        }
    }
}
