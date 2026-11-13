using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBranch;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTransReq.CreateByService;
using MOS.MANAGER.HisTransReq.QrPayment;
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
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.CheckQrStatus
{
    class VietinBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("VietinBank");
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_KiemTraTrangThaiGiaoDichNganHangVietinBankThatBai;
        private bool errorReported = false;

        internal VietinBankProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HIS_TRANS_REQ hisTransReq, ref HIS_TRANS_REQ updateTransReq, ref VietinbankCheckResponseTDO response)
        {
            bool result = true;
            VietinbankCheckRequestTDO request = null;
            try
            {
                HisTransReqCFG.CTGConfigInfo cTGConfigInfo = HisTransReqCFG.CONFIG_CTG_INFO;
                V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == hisTransReq.REQUEST_ROOM_ID);
                if (cTGConfigInfo == null && (requestRoom == null || string.IsNullOrWhiteSpace(requestRoom.QR_CONFIG_JSON)))
                {
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                    // vCong 62522: trước đây không báo gì cho người dùng
                    IntegrationErrorUtil.SetConfigError(param, MSG, PARTNER, "Chưa cấu hình tài khoản VietinBank (cấu hình hệ thống HIS.Desktop.Plugins.PaymentQrCode.CTG Info hoặc thông tin QR của phòng tạo yêu cầu)");
                    return false;
                }
                if (requestRoom != null && !string.IsNullOrWhiteSpace(requestRoom.QR_CONFIG_JSON))
                    cTGConfigInfo = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.CTGConfigInfo>(requestRoom.QR_CONFIG_JSON);

                if (cTGConfigInfo == null)
                {
                    IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReqNaPas_ThieuThongTin, PARTNER, "Thông tin QR cấu hình tại phòng tạo yêu cầu thanh toán không có thông tin tài khoản VietinBank");
                    return false;
                }
                request = MakeData(hisTransReq, cTGConfigInfo);
                string responseData = null;
                if (!this.Check(request, cTGConfigInfo, ref response, ref responseData))
                {
                    throw new Exception("Gọi ngân hàng kiểm tra thất bại.");
                }
                updateTransReq = this.MakeTransReq(hisTransReq, response, responseData);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
                if (!this.errorReported)
                {
                    // vCong 62522: lỗi trước khi gọi ngân hàng (ký bằng chứng thư trên máy chủ, đọc cấu hình QR của phòng...)
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex is JsonException
                        ? new IntegrationException(ErrorSource.Config, PARTNER, "Thông tin QR cấu hình tại phòng tạo yêu cầu thanh toán không đúng định dạng: " + ex.Message, ex)
                        : ex);
                }
                result = false;
            }
            return result;
        }

        private HIS_TRANS_REQ MakeTransReq(HIS_TRANS_REQ hisTransReq, VietinbankCheckResponseTDO data, string responseData)
        {
            HIS_TRANS_REQ req = hisTransReq;
            req.CHECKED_COUNT = req.CHECKED_COUNT.HasValue ? req.CHECKED_COUNT : 1;
            req.BANK_QUERY_STATUS = data.status.statusCode;
            req.BANK_QUERY_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
            req.BANK_QUERY_RESPONSE = responseData;
            return req;
        }

        private VietinbankCheckRequestTDO MakeData(HIS_TRANS_REQ hisTransReq, HisTransReqCFG.CTGConfigInfo cTGConfigInfo)
        {
            VietinbankCheckRequestTDO tdo = new VietinbankCheckRequestTDO();
            tdo.requestId = Guid.NewGuid().ToString();
            tdo.clientDt = DateTime.UtcNow.ToString("yyyy-MM-dd'T'HH:mm:ss.fffK", CultureInfo.InvariantCulture);
            tdo.providerId = cTGConfigInfo.ProviderIdCheck;
            tdo.merchantId = cTGConfigInfo.MerchantCodeCheck;
            tdo.channel = cTGConfigInfo.Channel;
            //tdo.version = cTGConfigInfo.Version;
            tdo.data = new VietinbankCheckRequestDataTDO();
            tdo.data.virAcct = cTGConfigInfo.VACCode + hisTransReq.TRANS_REQ_CODE;
            tdo.data.tranDate = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(hisTransReq.QR_TIME.Value).Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            tdo.data.amount = (double)hisTransReq.AMOUNT;
            tdo.data.pageIndex = 1;
            tdo.data.pageSize = 20;
            tdo.signature = this.MakeSign(tdo);

            return tdo;
        }

        private string MakeSign(VietinbankCheckRequestTDO tdo)
        {
            String signData = tdo.requestId + tdo.providerId + tdo.merchantId + tdo.clientDt + tdo.data.virAcct;
            return MOS.MANAGER.Base.Crypto.Sign(signData, BankUtil.CTGPrivateCertPath, BankUtil.CTGPrivateCertPass, BankUtil.CTG_HASH_ALG);
        }

        private bool CheckSumResult(VietinbankCheckResponseTDO tdo)
        {
            String signData = tdo.requestId + tdo.providerId + tdo.merchantId + tdo.clientDt + tdo.status.statusCode;
            Inventec.Common.Logging.LogSystem.Info("CheckSumResult signData: " + signData);
            return MOS.MANAGER.Base.Crypto.Verify(tdo.signature, signData, BankUtil.CTGGenQRPublicCertPath, BankUtil.CTG_HASH_ALG);
        }

        public string Base64Decode(string base64EncodedData)
        {
            var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedData);
            return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
        }

        private bool Check(VietinbankCheckRequestTDO tdo, HisTransReqCFG.CTGConfigInfo cTGConfigInfo, ref VietinbankCheckResponseTDO response, ref string responseData)
        {
            bool result = true;
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            using (HttpClient httpClient = new HttpClient())
            {
                try
                {
                    string jsonRequest = JsonConvert.SerializeObject(tdo, new JsonSerializerSettings
                    {
                        ContractResolver = new CamelCasePropertyNamesContractResolver()
                    });
                    StringContent content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");
                    httpClient.DefaultRequestHeaders.Add("x-ibm-client-id", BankUtil.CTGClientId);
                    httpClient.DefaultRequestHeaders.Add("x-ibm-client-secret", BankUtil.CTGClientSecret);
                    HttpResponseMessage resp = httpClient.PostAsync(BankUtil.CTGUrlCheckTransStatus, content).Result;
                    LogSystem.Info("Vietinbank check input: " + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));

                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", String.Format(BankUtil.CTGUrlCheckTransStatus, cTGConfigInfo.VACCode), resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented)));
                        IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.FromStatus(PARTNER, BankUtil.CTGUrlCheckTransStatus, resp));
                        this.errorReported = true;
                        return false;
                    }
                    responseData = "";
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Info("Vietinbank check responseData: " + responseData);
                        response = Newtonsoft.Json.JsonConvert.DeserializeObject<VietinbankCheckResponseTDO>(responseData);
                        if (!IsNotNull(response) || !IsNotNull(response.status) || response.status.statusCode != BankUtil.CTG_CHECK_STATUS_CODE || response.data == null || response.data.info == null || !IsNotNullOrEmpty(response.data.info.transactionData))
                        {
                            if (!IsNotNull(response) || !IsNotNull(response.status))
                            {
                                IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Phản hồi không có trạng thái xử lý: " + responseData);
                            }
                            else if (response.status.statusCode != BankUtil.CTG_CHECK_STATUS_CODE)
                            {
                                IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, string.Format("Mã {0}: {1}", response.status.statusCode, response.status.statusDesc));
                            }
                            else
                            {
                                // Ngân hàng trả lời thành công nhưng chưa có giao dịch nào: trạng thái nghiệp vụ (chưa thanh toán), giữ thông báo cũ
                                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MSG);
                            }
                            this.errorReported = true;
                            return false;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                        if (ex is JsonException) throw IntegrationHttpError.ParseError(PARTNER, BankUtil.CTGUrlCheckTransStatus, responseData, ex);
                        throw;
                    }
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                    // vCong 62522: thay "Có lỗi xảy ra" bằng thông báo có nguồn lỗi (kết nối, phía ngân hàng, dữ liệu sai định dạng...)
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, IntegrationHttpError.WrapCall(ex, PARTNER, BankUtil.CTGUrlCheckTransStatus));
                    this.errorReported = true;
                    result = false;
                }
                return result;
            }
        }

        private static string CreateAuthenString(string ClientId, string ClientSecret)
        {
            if (string.IsNullOrWhiteSpace(ClientId) || string.IsNullOrWhiteSpace(ClientSecret))
            {
                throw new Exception("ClientId, ClientSecret khong duoc de trong");
            }

            string authenString = string.Format("{0}:{1}", ClientId, ClientSecret);

            return Convert.ToBase64String(Encoding.Default.GetBytes(authenString));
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
