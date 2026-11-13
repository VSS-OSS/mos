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
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.UpdateCancel
{
    class PVCBBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("PVcomBank");
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangHuyMaQRThatBai;
        private const string HEADLINE = "Hủy mã QR PVcomBank (tiến trình nền sau khi hủy yêu cầu thanh toán) thất bại";
        private bool errorLogged = false;

        internal PVCBBankProccesor(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// vCong 62522: tiến trình nền, không có người xem param -> ghi log đã phân loại nguồn lỗi.
        /// Không ghi BANK_MESSAGE khi lỗi: BANK_MESSAGE có giá trị sẽ chặn lần hủy sau gọi lại ngân hàng (HisTransReqUpdateExistCode).
        /// </summary>
        private void LogError(string message)
        {
            Inventec.Common.Logging.LogSystem.Error(message);
            this.errorLogged = true;
        }

        internal bool Run(HIS_TRANS_REQ data)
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
                    this.LogError(IntegrationErrorMessage.ConfigError(PARTNER, HEADLINE + ": chưa cấu hình tài khoản PVcomBank (cấu hình hệ thống HIS.Desktop.Plugins.PaymentQrCode.PVCBInfo hoặc thông tin QR của phòng tạo yêu cầu). TRANS_REQ_CODE=" + data.TRANS_REQ_CODE));
                    return false;
                }
                if (requestRoom != null && !string.IsNullOrWhiteSpace(requestRoom.QR_CONFIG_JSON))
                {
                    // QR_CONFIG_JSON la object boc ngoai {"BANK":"PVCB","VALUE":"<config that>"} - phai boc lay VALUE giong luong generate
                    QR_CONFIG_SDO qrConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<QR_CONFIG_SDO>(requestRoom.QR_CONFIG_JSON);
                    if (qrConfig != null && !string.IsNullOrWhiteSpace(qrConfig.VALUE))
                        config = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.ConfigPVcombank>(qrConfig.VALUE);
                }

                if (config == null || string.IsNullOrWhiteSpace(config.accountNo) || string.IsNullOrWhiteSpace(config.merchantName))
                {
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng PVCB (accountNo/merchantName) khi hủy QR");
                    this.LogError(IntegrationErrorMessage.ConfigError(PARTNER, HEADLINE + ": cấu hình tài khoản PVcomBank thiếu accountNo/merchantName. TRANS_REQ_CODE=" + data.TRANS_REQ_CODE));
                    return false;
                }

                if (string.IsNullOrWhiteSpace(BankUtil.PVCBankClientId) || string.IsNullOrWhiteSpace(BankUtil.PVCBankClientSecret) || string.IsNullOrWhiteSpace(BankUtil.PVCBankUrlLogin) || string.IsNullOrWhiteSpace(BankUtil.PVCBankUrlUpdateInvoice))
                {
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình kết nối ngân hàng");
                    this.LogError(IntegrationErrorMessage.ConfigError(PARTNER, HEADLINE + ": thiếu cấu hình kết nối PVcomBank trên máy chủ HIS (khóa MOS.MANAGER.PVcombank.ClientId, ClientSecret, UrlLogin, UrlUpdateInvoice trong Web.config). TRANS_REQ_CODE=" + data.TRANS_REQ_CODE));
                    return false;
                }
                if (!VerifyTokenPVCBank(ref token))
                {
                    Inventec.Common.Logging.LogSystem.Error("Dang nhap ngan hang PVCB that bai");
                    return false;
                }

                PVComBankUpdateRequestTDO request = this.MakeData(data, config);
                PVComBankUpdateResponseTDO response = null;
                string responseData = "";
                if (!this.CreateOrder(request, token, ref response, ref responseData))
                {
                    throw new Exception("PVComBank goi ngan hang huy QR that bai");
                }
                HIS_TRANS_REQ updateTransReq = this.MakeTransReq(data,responseData);
                HisTransReqUpdate hisTransReqUpdate = new HisTransReqUpdate(param);
                if (!hisTransReqUpdate.Update(updateTransReq))
                {
                    throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                }

            }
            catch (Exception ex)
            {
                param.HasException = true;
                this.Rollback();
                Inventec.Common.Logging.LogSystem.Error(ex);
                if (!this.errorLogged && ex is JsonException)
                {
                    this.LogError(IntegrationErrorMessage.ConfigError(PARTNER, HEADLINE + ": thông tin QR cấu hình tại phòng tạo yêu cầu thanh toán không đúng định dạng (" + ex.Message + "). TRANS_REQ_CODE=" + data.TRANS_REQ_CODE));
                }
                result = false;
            }
            return result;
        }

        private HIS_TRANS_REQ MakeTransReq(HIS_TRANS_REQ hisTransReq, string responseData)
        {
            HIS_TRANS_REQ req = hisTransReq;
            req.BANK_MESSAGE = responseData;
            return req;
        }

        private PVComBankUpdateRequestTDO MakeData(HIS_TRANS_REQ hisTransReq, HisTransReqCFG.ConfigPVcombank pvcBankConfig)
        {

            PVComBankUpdateRequestTDO tdo = new PVComBankUpdateRequestTDO();
            tdo.invoice_code = hisTransReq.TRANS_REQ_CODE;
            tdo.alias = hisTransReq.REQUEST_ID;
            tdo.force_expire_now = true;
            tdo.merchant = new PVComBankUpdateMerchantInfoTDO(BankUtil.PVCBankClientId, pvcBankConfig.merchantName, pvcBankConfig.accountNo);
            return tdo;
        }

        private bool CreateOrder(PVComBankUpdateRequestTDO tdo, string token, ref PVComBankUpdateResponseTDO orderResult, ref string responseData)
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
                    HttpResponseMessage resp = httpClient.PostAsJsonAsync(BankUtil.PVCBankUrlUpdateInvoice, tdo).Result;
                    LogSystem.Info("PVComBank update cancel input: " + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", BankUtil.PVCBankUrlUpdateInvoice, resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented)));
                        // vCong 62522: trước đây báo nhầm "Gọi ngân hàng sinh mã QR thất bại"
                        IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.FromStatus(PARTNER, BankUtil.PVCBankUrlUpdateInvoice, resp));
                        this.errorLogged = true;
                        return false;
                    }
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Info("PVComBank update cancel responseData: " + responseData);
                        orderResult = Newtonsoft.Json.JsonConvert.DeserializeObject<PVComBankUpdateResponseTDO>(responseData);
                        if (!IsNotNull(orderResult) || string.IsNullOrWhiteSpace(orderResult.statusCode) || !IsNotNull(orderResult.invoice) || !IsNotNull(orderResult.invoice.status) || String.IsNullOrWhiteSpace(orderResult.invoice.alias) || orderResult.statusCode != BankUtil.PVCBankStatusCodeSuccess)
                        {
                            Inventec.Common.Logging.LogSystem.Error("PVComBank goi ngan hang huy QR that bai");
                            this.LogError(IsNotNull(orderResult) && !string.IsNullOrWhiteSpace(orderResult.statusCode) && orderResult.statusCode != BankUtil.PVCBankStatusCodeSuccess
                                ? IntegrationErrorMessage.PartnerError(PARTNER, string.Format("Mã {0}: {1}", orderResult.statusCode, orderResult.message), HEADLINE)
                                : IntegrationErrorMessage.Build(ErrorSource.Partner, PARTNER, HEADLINE + ": phản hồi thiếu trạng thái/thông tin hóa đơn", responseData));
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        Inventec.Common.Logging.LogSystem.Error("PVComBank goi ngan hang huy QR that bai");
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                        if (ex is JsonException) throw IntegrationHttpError.ParseError(PARTNER, BankUtil.PVCBankUrlUpdateInvoice, responseData, ex);
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    Inventec.Common.Logging.LogSystem.Error("PVComBank goi ngan hang huy QR that bai");
                    this.LogError(IntegrationErrorMessage.FromException(IntegrationHttpError.WrapCall(ex, PARTNER, BankUtil.PVCBankUrlUpdateInvoice), PARTNER, null, HEADLINE));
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
                        this.errorLogged = true;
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
                        // vCong 62522: trước đây báo nhầm "Lấy token VCB thất bại"
                        IntegrationErrorUtil.SetException(param, MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, PARTNER,
                            ex is JsonException || ex is NullReferenceException
                                ? (Exception)IntegrationHttpError.ParseError(PARTNER, BankUtil.PVCBankUrlLogin, responseData, ex)
                                : IntegrationHttpError.WrapCall(ex, PARTNER, BankUtil.PVCBankUrlLogin));
                        this.errorLogged = true;
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                // vCong 62522: log rõ nguồn lỗi khi đăng nhập PVcomBank (mất mạng, timeout, SSL...)
                this.LogError(IntegrationErrorMessage.FromException(IntegrationHttpError.WrapCall(ex, PARTNER, BankUtil.PVCBankUrlLogin), PARTNER, null, HEADLINE));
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
