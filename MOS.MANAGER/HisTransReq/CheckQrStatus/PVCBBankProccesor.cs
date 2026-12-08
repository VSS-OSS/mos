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
using MOS.MANAGER.HisTransReq.QrPayment;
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

namespace MOS.MANAGER.HisTransReq.CheckQrStatus
{
    class PVCBBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("PVcomBank");
        private const string HEADLINE = "Kiểm tra trạng thái giao dịch PVcomBank thất bại";
        private bool errorReported = false;

        internal PVCBBankProccesor(CommonParam param)
            : base(param)
        {
        }

        /// <summary>vCong 62522: đưa thông báo đã phân loại nguồn lỗi vào param (máy trạm hiện nguyên văn).</summary>
        private void Report(string message)
        {
            IntegrationErrorUtil.Add(param, message);
            this.errorReported = true;
        }

        internal bool Run(HIS_TRANS_REQ data, ref HIS_TRANS_REQ updateTransReq, ref PVComBankCheckTransactionResponseTDO response)
        {
            bool result = true;
            string token = null;
            try
            {
                HisTransReqCFG.ConfigPVcombank config = HisTransReqCFG.CONFIG_PVCOMBANK_DATA;

                V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == data.REQUEST_ROOM_ID);
                if (config == null && (requestRoom == null || string.IsNullOrWhiteSpace(requestRoom.QR_CONFIG_JSON)))
                {
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                    this.Report(IntegrationErrorMessage.ConfigError(PARTNER, HEADLINE + ": chưa cấu hình tài khoản PVcomBank (cấu hình hệ thống HIS.Desktop.Plugins.PaymentQrCode.PVCBInfo hoặc thông tin QR của phòng tạo yêu cầu)"));
                    return false;
                }
                if (requestRoom != null && !string.IsNullOrWhiteSpace(requestRoom.QR_CONFIG_JSON))
                    config = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.ConfigPVcombank>(requestRoom.QR_CONFIG_JSON);

                if (string.IsNullOrWhiteSpace(BankUtil.PVCBankClientId) || string.IsNullOrWhiteSpace(BankUtil.PVCBankClientSecret) || string.IsNullOrWhiteSpace(BankUtil.PVCBankUrlLogin) || string.IsNullOrWhiteSpace(BankUtil.PVCBankUrlUpdateInvoice))
                {
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình kết nối ngân hàng");
                    this.Report(IntegrationErrorMessage.ConfigError(PARTNER, HEADLINE + ": thiếu cấu hình kết nối PVcomBank trên máy chủ HIS (khóa MOS.MANAGER.PVcombank.ClientId, ClientSecret, UrlLogin, UrlUpdateInvoice trong Web.config)"));
                    return false;
                }
                if (!VerifyTokenPVCBank(ref token))
                {
                    Inventec.Common.Logging.LogSystem.Error("Dang nhap ngan hang PVCB that bai");
                    return false;
                }

                PVComBankCheckTransactionRequestTDO request = this.MakeData(data, config);
                string responseData = "";
                if (!this.CreateOrder(request, token, ref response, ref responseData))
                {
                    throw new Exception("PVComBank goi ngan hang huy QR that bai");
                }
                updateTransReq = this.MakeTransReq(data, response, responseData);

            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.Rollback();
                Inventec.Common.Logging.LogSystem.Error(ex);
                if (!this.errorReported)
                {
                    // vCong 62522: lỗi trước/sau khi gọi ngân hàng (đọc cấu hình QR của phòng, dựng dữ liệu...)
                    this.Report(IntegrationErrorMessage.FromException(ex is JsonException
                        ? new IntegrationException(ErrorSource.Config, PARTNER, "Thông tin QR cấu hình tại phòng tạo yêu cầu thanh toán không đúng định dạng: " + ex.Message, ex)
                        : ex, PARTNER, null, HEADLINE));
                }
                result = false;
            }
            return result;
        }

        private HIS_TRANS_REQ MakeTransReq(HIS_TRANS_REQ hisTransReq, PVComBankCheckTransactionResponseTDO data, string responseData)
        {
            HIS_TRANS_REQ req = hisTransReq;
            req.CHECKED_COUNT = req.CHECKED_COUNT.HasValue ? req.CHECKED_COUNT : 1;
            req.BANK_QUERY_STATUS = data.statusCode;
            req.BANK_QUERY_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
            req.BANK_QUERY_RESPONSE = responseData;
            return req;
        }

        private PVComBankCheckTransactionRequestTDO MakeData(HIS_TRANS_REQ hisTransReq, HisTransReqCFG.ConfigPVcombank pvcBankConfig)
        {

            PVComBankCheckTransactionRequestTDO tdo = new PVComBankCheckTransactionRequestTDO();
            tdo.account = pvcBankConfig.accountNo;
            tdo.clientId = BankUtil.PVCBankClientId;
            string type = hisTransReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT ? BankUtil.PVCBankDescriptionTUVP : BankUtil.PVCBankDescriptionTTVP;
            //orderId phai trung voi description luc sinh QR (QrPayment/Generate/PVCBBankProccesor.MakeData)
            tdo.orderId = BankUtil.PVCBankDescriptionPrefix + type + hisTransReq.TDL_TREATMENT_CODE + BankUtil.PVCBankDescriptionTNB + this.RemoveVietnameseDiacritics(hisTransReq.TDL_PATIENT_NAME) + BankUtil.PVCBankDescriptionHD + hisTransReq.TRANS_REQ_CODE + BankUtil.PVCBankDescriptionTTBV; ;
            return tdo;
        }

        private bool CreateOrder(PVComBankCheckTransactionRequestTDO tdo, string token, ref PVComBankCheckTransactionResponseTDO orderResult, ref string responseData)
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
                    HttpResponseMessage resp = httpClient.PostAsJsonAsync(BankUtil.PVCBankUrlQueryTransaction, tdo).Result;
                    LogSystem.Info("PVComBank van tin input: " + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", BankUtil.PVCBankUrlQueryTransaction, resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented)));
                        this.Report(IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, BankUtil.PVCBankUrlQueryTransaction, resp), PARTNER, null, HEADLINE));
                        return false;
                    }
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Info("PVComBank van tin responseData: " + responseData);
                        orderResult = Newtonsoft.Json.JsonConvert.DeserializeObject<PVComBankCheckTransactionResponseTDO>(responseData);
                        if (!IsNotNull(orderResult) || string.IsNullOrWhiteSpace(orderResult.statusCode) || !IsNotNull(orderResult.data) || orderResult.statusCode != BankUtil.PVCBankStatusCodeSuccess)
                        {
                            Inventec.Common.Logging.LogSystem.Error("PVComBank goi ngan hang van tin that bai. Giao dich chua thanh cong");
                            if (IsNotNull(orderResult) && !string.IsNullOrWhiteSpace(orderResult.statusCode) && orderResult.statusCode != BankUtil.PVCBankStatusCodeSuccess)
                            {
                                this.Report(IntegrationErrorMessage.PartnerError(PARTNER, string.Format("Mã {0}: {1}", orderResult.statusCode, orderResult.message), HEADLINE));
                            }
                            else
                            {
                                this.Report(IntegrationErrorMessage.Build(ErrorSource.Partner, PARTNER, HEADLINE + ": phản hồi tra cứu không có trạng thái/thông tin giao dịch", responseData));
                            }
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error("PVComBank goi ngan hang van tin that bai. Giao dich chua thanh cong");
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                        if (ex is JsonException) throw IntegrationHttpError.ParseError(PARTNER, BankUtil.PVCBankUrlQueryTransaction, responseData, ex);
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    Inventec.Common.Logging.LogSystem.Error("PVComBank goi ngan hang van tin that bai. Giao dich chua thanh cong");
                    this.Report(IntegrationErrorMessage.FromException(IntegrationHttpError.WrapCall(ex, PARTNER, BankUtil.PVCBankUrlQueryTransaction), PARTNER, null, HEADLINE));
                    result = false;
                }
                return result;
            }
        }

        private bool VerifyTokenPVCBank(ref string token)
        {
            try
            {
                ServicePointManager.SecurityProtocol =
                    SecurityProtocolType.Tls
                    | SecurityProtocolType.Tls11
                    | SecurityProtocolType.Tls12;

                using (HttpClient client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("application/json")
                    );
                    var body = new { client_id = BankUtil.PVCBankClientId, client_secret = BankUtil.PVCBankClientSecret };
                    HttpResponseMessage resp = client.PostAsJsonAsync(BankUtil.PVCBankUrlLogin, body).Result;

                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", BankUtil.PVCBankUrlLogin, resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(body, Newtonsoft.Json.Formatting.Indented)));
                        IntegrationErrorUtil.SetException(param, MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, PARTNER, IntegrationHttpError.FromStatus(PARTNER, BankUtil.PVCBankUrlLogin, resp));
                        this.errorReported = true;
                        return false;
                    }
                    string responseData = "";
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Debug("responseData: " + responseData);
                        PVComBankLoginResponseTDO result = Newtonsoft.Json.JsonConvert.DeserializeObject<PVComBankLoginResponseTDO>(responseData);
                        token = result.token;
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(body, Newtonsoft.Json.Formatting.Indented));
                        // vCong 62522: trước đây báo nhầm "Lấy token VCB thất bại"; phản hồi đăng nhập rỗng/sai định dạng là lỗi phía PVcomBank
                        IntegrationErrorUtil.SetException(param, MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, PARTNER,
                            ex is JsonException || ex is NullReferenceException
                                ? (Exception)IntegrationHttpError.ParseError(PARTNER, BankUtil.PVCBankUrlLogin, responseData, ex)
                                : IntegrationHttpError.WrapCall(ex, PARTNER, BankUtil.PVCBankUrlLogin));
                        this.errorReported = true;
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                // vCong 62522: trước đây không báo gì (mất mạng, timeout, SSL... khi đăng nhập PVcomBank)
                IntegrationErrorUtil.SetException(param, MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, PARTNER, IntegrationHttpError.WrapCall(ex, PARTNER, BankUtil.PVCBankUrlLogin));
                this.errorReported = true;
                return false;
            }
            return true;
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
