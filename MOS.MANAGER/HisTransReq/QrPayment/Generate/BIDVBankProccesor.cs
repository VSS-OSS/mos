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
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.QrPayment.Generate
{
    class BIDVBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("BIDV");
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangSinhMaQRThatBai;
        private bool errorReported = false;
        //vCong 62522: loi khi sinh QR tai may chu HIS (truoc day bi nuot)
        private Exception localError = null;

        internal BIDVBankProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, HisTransReqCFG.ConfigBIDVInfo bidvBankConfig, HIS_BRANCH branch, ref HIS_TRANS_REQ updateTransReq)
        {
            bool result = true;
            BIDVGenQRModel createOrderTdo = null;
            BIDVGenQRResponseModel orderResult = null;
            try
            {
                string requestId = Guid.NewGuid().ToString();
                //Noi dung giao dich dung chung cho ca 2 nhanh (goi API / sinh cuc bo)
                string purpose = this.ResolvePurpose(hisTransReq, bidvBankConfig, branch);
                if (bidvBankConfig != null && bidvBankConfig.DppQrOption == 1)
                {
                    //Thu ho qua tai khoan dinh danh (chi khi bat DppQrOption = 1, mac dinh giu luong cu ben duoi):
                    //VietQR chuyen khoan vao TK dinh danh = DppPrefix + TRANS_REQ_CODE, BIDV goi van tin/bao co ve bidv/dpp/*.
                    if (string.IsNullOrWhiteSpace(bidvBankConfig.DppPrefix))
                    {
                        IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Config, PARTNER,
                            "Cấu hình BIDVInfo bật DppQrOption = 1 (QR tài khoản định danh) nhưng chưa khai báo mã đầu DppPrefix do BIDV cấp");
                        this.errorReported = true;
                        throw new Exception("BIDVInfo DppQrOption = 1 nhung thieu DppPrefix");
                    }
                    string virtualAccount = MOS.MANAGER.HisTransReq.BIDV.Dpp.BidvDppUtil.BuildVirtualAccount(bidvBankConfig.DppPrefix, hisTransReq.TRANS_REQ_CODE);
                    if (virtualAccount.Length > MOS.MANAGER.HisTransReq.BIDV.Dpp.BidvDppUtil.VA_MAX_LENGTH)
                    {
                        IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Config, PARTNER, string.Format(
                            "Số tài khoản định danh BIDV {0} dài {1} ký tự, vượt quá {2} ký tự BIDV cho phép (mã đầu DppPrefix + mã yêu cầu thanh toán)",
                            virtualAccount, virtualAccount.Length, MOS.MANAGER.HisTransReq.BIDV.Dpp.BidvDppUtil.VA_MAX_LENGTH));
                        this.errorReported = true;
                        throw new Exception("So tai khoan dinh danh BIDV vuot qua do dai cho phep: " + virtualAccount);
                    }
                    Inventec.Common.Logging.LogSystem.Info("GenQR BIDV thu ho dinh danh, TK dinh danh: " + virtualAccount);
                    string vaQr = MOS.MANAGER.HisTransReq.BIDV.Dpp.BidvDppUtil.BuildVietQrText(virtualAccount, hisTransReq.AMOUNT, purpose);
                    updateTransReq = this.MakeTransReq(tdo, hisTransReq, requestId, vaQr, bidvBankConfig);
                    if (!string.IsNullOrWhiteSpace(bidvBankConfig.DppTerminalCode))
                    {
                        updateTransReq.TERMINAL_ID = bidvBankConfig.DppTerminalCode.Trim();
                    }
                    return result;
                }
                if (!string.IsNullOrWhiteSpace(BIDVUtil.BIDV_ClientId)
                && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_ClientSecret)
                && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_GenQRUrl)
                && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_GetTokenUrl)
                && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_JWEEncryptKey)
                && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_PrivateCertPass)
                && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_PrivateCertPath)
                    //|| string.IsNullOrWhiteSpace(BIDVUtil.BIDV_PublicCertPath)
                && !string.IsNullOrWhiteSpace(BIDVUtil.BIDV_CERTIFICATE))
                {
                    Inventec.Common.Logging.LogSystem.Info("GenQR BIDV moi, goi api");
                    createOrderTdo = MakeData(hisTransReq, bidvBankConfig, purpose);

                    if (!this.CreateOrder(createOrderTdo, hisTransReq, bidvBankConfig, requestId, ref orderResult))
                    {
                        throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                    }
                    if (orderResult != null && orderResult.errorCode == BIDVUtil.BIDV_ErrorCode__Success)
                    {
                        updateTransReq = this.MakeTransReq(tdo, hisTransReq, requestId, orderResult.dataImgQr, bidvBankConfig);
                    }
                    else
                    {
                        if (!this.errorReported)
                        {
                            IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, orderResult != null ? string.Format("Mã {0}: {1}", orderResult.errorCode, orderResult.errorDesc) : null);
                            this.errorReported = true;
                        }
                        throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                    }
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Info("GenQR BIDV dong");
                    QR_CONFIG_SDO qrConfig = new QR_CONFIG_SDO();
                    qrConfig.BANK = tdo.Bank;
                    qrConfig.VALUE = tdo.BankConfig;
                    string qrCode = "";
                    this.QrGenerateBIDV(hisTransReq, qrConfig, purpose, ref qrCode);
                    if (string.IsNullOrWhiteSpace(qrCode))
                    {
                        this.SetLocalError(this.localError);
                        throw new Exception("Gọi ngân hàng sinh mã qr thất bại.");
                    }
                    updateTransReq = this.MakeTransReq(tdo, hisTransReq, requestId, qrCode, bidvBankConfig);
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
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex);
                }
                result = false;
            }
            return result;
        }

        /// <summary>
        /// vCong 62522: ma QR BIDV (che do khong goi API) sinh ngay tren may chu HIS tu cau hinh QR cua phong,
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
                "Mã QR BIDV được sinh trên máy chủ HIS từ cấu hình QR của phòng (QR_CONFIG_JSON), không gọi sang ngân hàng (web.config chưa khai báo đủ kết nối API BIDV MOS.MANAGER.BIDV.*), nhưng không sinh được"
                + (ex != null ? ": " + IntegrationErrorClassifier.GetDetail(ex) : ""));
            this.errorReported = true;
        }

        private HIS_TRANS_REQ MakeTransReq(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, string requestId, string qrText, HisTransReqCFG.ConfigBIDVInfo config)
        {
            HIS_TRANS_REQ req = hisTransReq;
            req.QR_TEXT = qrText;
            req.EXPIRED_TIME = null;
            req.REQUEST_ID = requestId;
            req.BANK = tdo.Bank;
            req.QR_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
            req.MERCHANT_CODE = config.MerchantCode;
            req.TERMINAL_ID = config.TerminalLabel;
            //TKT-63: giu cho phan tien dang cho nguoi benh quet ma (luong kiosk / don mua ngoai).
            HisTransReqUtil.ApplyHoldIfEnabled(req);

            return req;
        }

        private bool CreateOrder(BIDVGenQRModel reqDto, HIS_TRANS_REQ transReq, HisTransReqCFG.ConfigBIDVInfo config, string requestId, ref BIDVGenQRResponseModel rspDto)
        {
            bool result = true;
            //vCong 62522: da bat dau goi API chua (truoc do la ma hoa/ky bang chung thu tren may chu HIS)
            bool calling = false;
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string req_json = Newtonsoft.Json.JsonConvert.SerializeObject(reqDto);
                    BIDVPayloadModel payload = BIDVProcessorUtil.JWEEncode(req_json);
                    string payload_json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                    string signature = BIDVProcessorUtil.JWSSignature(payload_json);

                    calling = true;
                    if (!BIDVProcessorUtil.VerifyToken())
                    {
                        LogSystem.Warn("Khong lay duoc token BIDV");
                        //vCong 62522: truoc day khong bao gi. BIDVProcessorUtil khong tra ly do (chi ghi log) nen chi bao duoc la dang nhap that bai
                        IntegrationErrorUtil.SetLoginError(param, MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, PARTNER,
                            "Không lấy được token từ BIDV (" + BIDVUtil.BIDV_GetTokenUrl + "), mã HTTP/nội dung BIDV trả về xem trong log máy chủ MOS (\"BIDV GetToken\")");
                        this.errorReported = true;
                        return false;
                    }

                    StringContent content = new StringContent(payload_json, Encoding.UTF8, "application/json");


                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", BIDVProcessorUtil.Token.access_token);
                    client.DefaultRequestHeaders.Add("User-Agent", "HISPRO-VietQR");
                    client.DefaultRequestHeaders.Add("Channel", config.Channel);
                    client.DefaultRequestHeaders.Add("Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.fffK", CultureInfo.InvariantCulture));
                    //client.DefaultRequestHeaders.Add("X-API-Interaction-ID", transReq.ID.ToString());
                    client.DefaultRequestHeaders.Add("X-API-Interaction-ID", requestId);
                    client.DefaultRequestHeaders.Add("X-JWS-Signature", signature);
                    client.DefaultRequestHeaders.Add("X-Client-Certificate", BIDVUtil.BIDV_CERTIFICATE);

                    HttpResponseMessage resp = client.PostAsync(BIDVUtil.BIDV_GenQRUrl, content).Result;
                    string responseData = "";
                    if (!resp.IsSuccessStatusCode)
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Error(string.Format("Loi khi goi API BIDV gen qr: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_GenQRUrl, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                        IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.FromStatus(PARTNER, BIDVUtil.BIDV_GenQRUrl, (int)resp.StatusCode, resp.ReasonPhrase, responseData));
                        this.errorReported = true;
                        return false;
                    }
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        rspDto = Newtonsoft.Json.JsonConvert.DeserializeObject<BIDVGenQRResponseModel>(responseData);
                        if (rspDto == null || rspDto.errorCode != BIDVUtil.BIDV_ErrorCode__Success)
                        {
                            if (rspDto == null)
                                IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Phản hồi rỗng hoặc không có mã kết quả: " + responseData);
                            else
                                IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, string.Format("Mã {0}: {1}", rspDto.errorCode, rspDto.errorDesc));
                            this.errorReported = true;
                            LogSystem.Error(string.Format("Goi API BIDV gen qr that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_GenQRUrl, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex is JsonException ? IntegrationHttpError.ParseError(PARTNER, BIDVUtil.BIDV_GenQRUrl, responseData, ex) : ex);
                        this.errorReported = true;
                        LogSystem.Error(string.Format("Goi API BIDV gen qr that bai: {0}. StatusCode: {1}. ReqData: \n{2}. Payload: \n{3}. Response: \n{4}", BIDVUtil.BIDV_GenQRUrl, resp.StatusCode.GetHashCode(), req_json, payload_json, responseData));
                        LogSystem.Error(ex);
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    //Truoc khi goi API: loi ma hoa/ky bang chung thu tren may chu HIS → giu nguyen de tu phan loai
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, calling ? IntegrationHttpError.WrapCall(ex, PARTNER, BIDVUtil.BIDV_GenQRUrl) : ex);
                    this.errorReported = true;
                    Inventec.Common.Logging.LogSystem.Error("Goi API BIDV gen qr that bai");
                    result = false;
                }
                return result;
            }
        }

        /// <summary>
        /// Noi dung giao dich dong: co cau hinh TransContent thi dung tu mau (toi da 25 ky tu),
        /// khong co hoac dung ra rong thi giu nguyen nhu cu (ma dieu tri)
        /// </summary>
        private string ResolvePurpose(HIS_TRANS_REQ transReq, HisTransReqCFG.ConfigBIDVInfo config, HIS_BRANCH branch)
        {
            string purpose = transReq.TDL_TREATMENT_CODE;
            if (config != null && !string.IsNullOrWhiteSpace(config.TransContent))
            {
                string content = TransContentUtil.Build(config.TransContent, transReq, branch, BankUtil.BIDV_PURPOSE_MAX_LENGTH);
                if (!string.IsNullOrWhiteSpace(content))
                {
                    purpose = content;
                }
            }
            return purpose;
        }

        private BIDVGenQRModel MakeData(HIS_TRANS_REQ transReq, HisTransReqCFG.ConfigBIDVInfo config, string purpose)
        {
            BIDVGenQRModel tdo = new BIDVGenQRModel();
            tdo.amount = transReq.AMOUNT.ToString();
            tdo.billNumber = transReq.TRANS_REQ_CODE;
            tdo.merchantCity = config.MerchantCity;
            tdo.merchantName = config.MerchantName;
            tdo.purpose = purpose;
            tdo.storeId = config.StoreLabel;
            tdo.terminalId = config.TerminalLabel;
            tdo.merchantCC = config.MCC;
            tdo.merchantCode = config.MerchantCode;
            return tdo;
        }

        private void QrGenerateBIDV(QR_CONFIG_SDO qrConfig, HIS_TRANS_REQ transReq, ref string qrCode)
        {
            try
            {
                QrPaymentGenerateTDO tdo = new QrPaymentGenerateTDO();
                tdo.TransReqId = transReq.ID;
                tdo.Bank = qrConfig.BANK;
                tdo.BankConfig = qrConfig.VALUE;
                QrPaymentGenerateResultTDO resultData = null;
                if (!new QrPaymentGenerateImg(param).Run(tdo, false, ref resultData))
                {
                    Inventec.Common.Logging.LogSystem.Info("GenQR BIDV that bai TransReqId: " + transReq.ID + "" + qrConfig.BANK);
                    return;
                }
                if (resultData != null && !string.IsNullOrWhiteSpace(resultData.ImgQrBase64))
                {
                    var imgByte = Convert.FromBase64String(ConvertString(resultData.ImgQrBase64));
                    using (var ms = new MemoryStream(imgByte))
                    {
                        QRCodeResult[] QRCodeResultArray = (new QRDecoder()).ImageDecoder(new Bitmap(ms));
                        qrCode = QRCodeResult.ConvertResultToDisplayString(QRCodeResultArray);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private string ConvertString(string imgBase64)
        {
            try
            {
                int n = imgBase64.Length % 4;
                if (n > 0)
                {
                    for (int i = 0; i < (4 - n); i++)
                    {
                        imgBase64 += "=";
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return imgBase64;
        }

        private void QrGenerateBIDV(HIS_TRANS_REQ data, QR_CONFIG_SDO qrConfig, string purpose, ref string qrCode)
        {
            try
            {
                BankQrCodeInputADO inputData = new BankQrCodeInputADO();
                inputData.Amount = data.AMOUNT;
                inputData.TransactionCode = data.TRANS_REQ_CODE;
                inputData.SystemConfig = qrConfig.VALUE;
                //tag 62.08
                inputData.Purpose = purpose;
                BankQrCodeProcessor bankQrCode = new BankQrCodeProcessor(inputData);
                ProvinceType bankType = ProvinceType.BIDV;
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
