using Inventec.Common.BankQrCode;
using Inventec.Common.BankQrCode.ADO;
using Inventec.Common.Logging;
using Inventec.Common.QRCoder;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.BIDV;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBranch;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTransReq.CreateByService;
using MOS.MANAGER.HisTransReq.QrPayment.GenerateImg;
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
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.QrPayment.Generate
{
    class PVCBBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("PVcomBank");
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangSinhMaQRThatBai;
        private bool errorReported = false;
        //vCong 62522: loi khi sinh QR tai may chu HIS (truoc day bi nuot)
        private Exception localError = null;

        internal PVCBBankProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, HisTransReqCFG.ConfigPVcombank pvcBankConfig, string token, ref HIS_TRANS_REQ updateTransReq)
        {
            bool result = true;
            try
            {
                string qrCode = "";

                if (string.IsNullOrWhiteSpace(pvcBankConfig.GenQrMethod) || pvcBankConfig.GenQrMethod == BankUtil.BANK_LOCAL_STR)
                {
                    Inventec.Common.Logging.LogSystem.Info("GenQR PVCB dong");
                    QR_CONFIG_SDO qrConfig = new QR_CONFIG_SDO();
                    qrConfig.BANK = tdo.Bank;
                    qrConfig.VALUE = tdo.BankConfig;
                    this.QrGeneratePVCB(hisTransReq, qrConfig, ref qrCode);
                    if (string.IsNullOrWhiteSpace(qrCode))
                    {
                        this.SetLocalError(this.localError);
                        throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                    }
                    updateTransReq = this.MakeTransReq(tdo, hisTransReq, null, null, qrCode);
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Info("GenQR PVCB API");
                    PVComBankInvoiceRequestTDO request = this.MakeData(hisTransReq, pvcBankConfig);
                    PVComBankInvoiceResponseTDO response = null;
                    string responseData = "";
                    if (!this.CreateOrder(request, token, ref response, ref responseData))
                    {
                        throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                    }
                    updateTransReq = this.MakeTransReq(tdo, hisTransReq, response, responseData, null);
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
                    if (string.IsNullOrWhiteSpace(pvcBankConfig != null ? pvcBankConfig.GenQrMethod : null) || pvcBankConfig.GenQrMethod == BankUtil.BANK_LOCAL_STR)
                        this.SetLocalError(ex);
                    else
                        IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex);
                }
                result = false;
            }
            return result;
        }

        /// <summary>
        /// vCong 62522: ma QR PVcomBank (che do LOCAL) sinh ngay tren may chu HIS tu cau hinh QR cua phong,
        /// khong goi sang ngan hang, nen loi o day la do cau hinh hoac phan mem HIS, khong phai do ngan hang.
        /// </summary>
        private void SetLocalError(Exception ex)
        {
            ErrorSource source = ex != null ? IntegrationErrorClassifier.Classify(ex) : ErrorSource.Software;
            if (source == ErrorSource.Partner || source == ErrorSource.Connection || source == ErrorSource.Business)
            {
                source = ErrorSource.Config; //cau hinh QR cua phong khong dung dinh dang / thieu thong tin
            }
            IntegrationErrorUtil.SetMessage(param, MSG, source, PARTNER,
                "Mã QR PVcomBank được sinh trên máy chủ HIS từ cấu hình QR của phòng (QR_CONFIG_JSON, GenQrMethod trống/LOCAL), không gọi sang ngân hàng, nhưng không sinh được"
                + (ex != null ? ": " + IntegrationErrorClassifier.GetDetail(ex) : ""));
            this.errorReported = true;
        }

        private HIS_TRANS_REQ MakeTransReq(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, PVComBankInvoiceResponseTDO response, string responseData, string qrText)
        {
            HisTransReqCFG.ConfigPVcombank config = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.ConfigPVcombank>(tdo.BankConfig);

            HIS_TRANS_REQ req = hisTransReq;
            req.QR_TEXT = response != null ? response.invoice.next_action.qr_code : qrText;
            //req.EXPIRED_TIME = response != null && !string.IsNullOrWhiteSpace(response.invoice.invoice_expiry_time) ? (long?)long.Parse(response.invoice.invoice_expiry_time) : null;
            req.BANK = tdo.Bank;
            req.QR_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
            req.REQUEST_ID = response != null ? response.invoice.alias : null;
            req.MERCHANT_CODE = config != null ? config.merchantCode : null;
            req.TERMINAL_ID = config != null ? config.terminalId : null;
            req.BANK_JSON_DATA = responseData;
            return req;
        }

        private void QrGeneratePVCB(HIS_TRANS_REQ data, QR_CONFIG_SDO qrConfig, ref string qrCode)
        {
            try
            {
                BankQrCodeInputADO inputData = new BankQrCodeInputADO();
                inputData.Amount = data.AMOUNT;
                inputData.TransactionCode = data.TRANS_REQ_CODE;
                inputData.SystemConfig = qrConfig.VALUE;
                inputData.Purpose = BankUtil.PVCBankDescriptionPrefix + data.TDL_TREATMENT_CODE;
                BankQrCodeProcessor bankQrCode = new BankQrCodeProcessor(inputData);
                ProvinceType bankType = ProvinceType.PVCB;

                ResultQrCode qrData = bankQrCode.GetQrCode(bankType);
                QRCodeGenerator qrGenerator = new QRCodeGenerator();

                QRCodeData qrCodeData = qrGenerator.CreateQrCode(qrData.Data, QRCodeGenerator.ECCLevel.Q);
                BitmapByteQRCode qrCodeByte = new BitmapByteQRCode(qrCodeData);
                byte[] qrCodeImage = qrCodeByte.GetGraphic(20);
                using (var ms = new MemoryStream(qrCodeImage))
                {
                    QRCodeResult[] QRCodeResultArray = (new QRDecoder()).ImageDecoder(new Bitmap(ms));
                    qrCode = QRCodeResult.ConvertResultToDisplayString(QRCodeResultArray);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.localError = ex;
            }
        }

        private PVComBankInvoiceRequestTDO MakeData(HIS_TRANS_REQ hisTransReq,HisTransReqCFG.ConfigPVcombank pvcBankConfig)
        {

            PVComBankInvoiceRequestTDO tdo = new PVComBankInvoiceRequestTDO();
            tdo.amount = hisTransReq.AMOUNT.ToString();
            tdo.currency = BankUtil.PVCBankCurrency;
            tdo.invoice_code = hisTransReq.TRANS_REQ_CODE;
            string type = hisTransReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT ? BankUtil.PVCBankDescriptionTUVP : BankUtil.PVCBankDescriptionTTVP;
            //description phai trung voi orderId o CheckQrStatus/PVCBBankProccesor.MakeData
            tdo.description = BankUtil.PVCBankDescriptionPrefix + type + hisTransReq.TDL_TREATMENT_CODE + BankUtil.PVCBankDescriptionTNB + this.RemoveVietnameseDiacritics(hisTransReq.TDL_PATIENT_NAME) + BankUtil.PVCBankDescriptionHD + hisTransReq.TRANS_REQ_CODE + BankUtil.PVCBankDescriptionTTBV;
            tdo.payment_method = BankUtil.PVCBankPaymentMethod;
            tdo.payment_method_type = BankUtil.PVCBankPaymentMethodType;
            tdo.invoice_expiry_seconds = null;
            tdo.customer = new PVComBankInvoiceRequestCustomerInfoTDO();
            PVComBankInvoiceRequestMerchantInfoTDO merchant = new PVComBankInvoiceRequestMerchantInfoTDO(BankUtil.PVCBankClientId, pvcBankConfig.merchantName, pvcBankConfig.accountNo);
            tdo.merchant = merchant;
            return tdo;
        }

        private bool CreateOrder(PVComBankInvoiceRequestTDO tdo, string token, ref PVComBankInvoiceResponseTDO orderResult, ref string responseData)
        {
            bool result = true;
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            using (HttpClient httpClient = new HttpClient())
            {
                try
                {
                    httpClient.DefaultRequestHeaders.Clear();
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    httpClient.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("application/json")
                    );
                    HttpResponseMessage resp = httpClient.PostAsJsonAsync(BankUtil.PVCBankUrlCreateInvoice, tdo).Result;
                    LogSystem.Info("PVComBank genqr input: " + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", BankUtil.SHBUrlGenQR, resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented)));
                        IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.FromStatus(PARTNER, BankUtil.PVCBankUrlCreateInvoice, resp));
                        this.errorReported = true;
                        return false;
                    }
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Info("PVComBank genqr responseData: " + responseData);
                        orderResult = Newtonsoft.Json.JsonConvert.DeserializeObject<PVComBankInvoiceResponseTDO>(responseData);
                        if (!IsNotNull(orderResult) || string.IsNullOrWhiteSpace(orderResult.statusCode) || !IsNotNull(orderResult.invoice) || !IsNotNull(orderResult.invoice.next_action) || String.IsNullOrWhiteSpace(orderResult.invoice.next_action.qr_code) || orderResult.statusCode != BankUtil.PVCBankStatusCodeSuccess)
                        {
                            //vCong 62522: bao ro ly do (ma loi PVcomBank tra ve / phan hoi thieu ma QR)
                            if (!IsNotNull(orderResult) || string.IsNullOrWhiteSpace(orderResult.statusCode))
                            {
                                IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Phản hồi không có mã kết quả (statusCode): " + responseData);
                            }
                            else if (orderResult.statusCode != BankUtil.PVCBankStatusCodeSuccess)
                            {
                                IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, string.Format("Mã {0}: {1}", orderResult.statusCode, orderResult.message));
                            }
                            else
                            {
                                IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Ngân hàng báo thành công nhưng không trả về mã QR (invoice.next_action.qr_code): " + responseData);
                            }
                            this.errorReported = true;
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                        if (ex is JsonException) throw IntegrationHttpError.ParseError(PARTNER, BankUtil.PVCBankUrlCreateInvoice, responseData, ex);
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.WrapCall(ex, PARTNER, BankUtil.PVCBankUrlCreateInvoice));
                    this.errorReported = true;
                    result = false;
                }
                return result;
            }
        }

        private string RemoveVietnameseDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            // Chuẩn hóa Unicode thành base + dấu
            string normalized = text.Normalize(NormalizationForm.FormD);

            // Loại bỏ toàn bộ dấu
            Regex regex = new Regex(@"\p{IsCombiningDiacriticalMarks}+");
            string result = regex.Replace(normalized, "");

            // Xử lý chữ đ/Đ
            result = result.Replace("đ", "d").Replace("Đ", "D");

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
