using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisTransReq.QrPayment.Generate;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.TDO;
using MOS.UTILITY;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.OpenSsl;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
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
    class QrPaymentCancleCheck : BusinessBase
    {
        internal QrPaymentCancleCheck(CommonParam param)
            : base(param)
        {

        }
        internal bool VerifyValid(QrPaymentCancelSDO tdo)
        {
            bool valid = true;
            try
            {
                if (tdo == null) throw new ArgumentNullException("QrPaymentCancelTDO");
                if (string.IsNullOrWhiteSpace(tdo.Bank)) throw new ArgumentNullException("tdo.Bank");
                if (string.IsNullOrWhiteSpace(tdo.BankConfig)) throw new ArgumentNullException("tdo.BankConfig");
                if (!tdo.TransReqId.HasValue) throw new ArgumentNullException("tdo.TransReqId");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool VerifyBank(QrPaymentCancelSDO tdo)
        {
            bool valid = true;
            try
            {
                if (tdo.Bank != BankUtil.BANK_VCB_STR && tdo.Bank != BankUtil.BANK_MBB_STR && tdo.Bank != BankUtil.BANK_SHB_STR)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinNganHangKhongHopLe, param.LanguageCode);
                    Inventec.Common.Logging.LogSystem.Error("Thông tin ngân hàng không hợp lệ. Vui lòng kiểm tra lại");
                    return false;
                }
            }
            catch (ArgumentNullException ex)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinNganHangKhongHopLe, param.LanguageCode);
                Inventec.Common.Logging.LogSystem.Error("Thông tin ngân hàng không hợp lệ. Vui lòng kiểm tra lại");
                return false;
            }
            catch (Exception ex)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinNganHangKhongHopLe, param.LanguageCode);
                Inventec.Common.Logging.LogSystem.Error("Thông tin ngân hàng không hợp lệ. Vui lòng kiểm tra lại");
                return false;
            }
            return valid;
        }

        internal bool VerifyTransReq(QrPaymentCancelSDO tdo, ref HIS_TRANS_REQ transReq, ref bool returnResult)
        {
            bool valid = true;
            try
            {
                transReq = new HisTransReqGet().GetById(tdo.TransReqId.Value);
                if (!IsNotNull(transReq))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongTonTai, param.LanguageCode);
                    Inventec.Common.Logging.LogSystem.Error("Thông tin giao dịch không tồn tại");
                    return false;
                }
                else if (transReq.TRANS_REQ_STT_ID.Value == BankUtil.TRANS_REQ_STT_ID_SUCCESS)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_GiaoDichDaThanhToanThanhCong, param.LanguageCode);
                    Inventec.Common.Logging.LogSystem.Error("Giao dịch đã thanh toán thành công");
                    return false;
                }
                else if (transReq.TRANS_REQ_STT_ID.Value == BankUtil.TRANS_REQ_STT_ID_FAIL)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_GiaoDichThanhToanThatBai, param.LanguageCode);
                    Inventec.Common.Logging.LogSystem.Error("Giao dịch thanh toán thất bại");
                    return false;
                }
                else if (transReq.TRANS_REQ_STT_ID.Value == BankUtil.TRANS_REQ_STT_ID_CANCLE)
                {
                    returnResult = true;
                    return returnResult;
                }
                else if (String.IsNullOrWhiteSpace(transReq.BANK) && transReq.BANK != tdo.Bank)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongHopLe, param.LanguageCode);
                    Inventec.Common.Logging.LogSystem.Error("Thông tin giao dịch không hợp lệ");
                    return false;
                }
                else if (string.IsNullOrWhiteSpace(transReq.QR_TEXT))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_GiaoDichChuaDuocSinhQR, param.LanguageCode);
                    Inventec.Common.Logging.LogSystem.Error("Giao dịch chưa được sinh qr");
                    return false;
                }
                else if (transReq.EXPIRED_TIME.HasValue && transReq.EXPIRED_TIME <= Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_GiaoDichDaHetHan, param.LanguageCode);
                    Inventec.Common.Logging.LogSystem.Error("Giao dich da het han");
                    return false;
                }
            }
            catch (ArgumentNullException ex)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongHopLe, param.LanguageCode);
                Inventec.Common.Logging.LogSystem.Error("Thông tin ngân hàng không hợp lệ. Vui lòng kiểm tra lại");
                return false;
            }
            catch (Exception ex)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongHopLe, param.LanguageCode);
                Inventec.Common.Logging.LogSystem.Error("Thông tin ngân hàng không hợp lệ. Vui lòng kiểm tra lại");
                return false;
            }
            return valid;
        }

        internal bool CheckConfig(QrPaymentCancelSDO data)
        {
            bool valid = true;
            try
            {
                if (data.Bank == BankUtil.BANK_MBB_STR && !MOS.MANAGER.HisTransReq.MBB.MBBVietQrApiClient.IsConnectionConfigured())
                {
                    IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhKetNoiNganHang, IntegrationPartner.Bank("MB Bank"),
                        "Thiếu cấu hình kết nối hủy mã QR MB Bank trên máy chủ HIS (khóa MOS.MANAGER.MBbank.BaseURI, TokenUser, TokenPass, ApiUsername, ApiSecretKey trong Web.config)");
                    Inventec.Common.Logging.LogSystem.Error("Thiếu cấu hình kết nối MB hủy mã QR (MOS.MANAGER.MBbank.BaseURI/TokenUser/TokenPass/ApiUsername/ApiSecretKey)");
                    return false;
                }
                //if (data.Bank == BankUtil.BANK_VCB_STR && (string.IsNullOrWhiteSpace(BankUtil.VCBClientId) || string.IsNullOrWhiteSpace(BankUtil.VCBClientSecret) || string.IsNullOrWhiteSpace(BankUtil.VCBSecretKey) || string.IsNullOrWhiteSpace(BankUtil.VCBUrlCreateOrder) || string.IsNullOrWhiteSpace(BankUtil.VCBUrlToken) || string.IsNullOrWhiteSpace(BankUtil.VCBUrlCancelOrder)))
                //{
                //    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhKetNoiNganHang, param.LanguageCode);
                //    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình kết nối ngân hàng");
                //    return false;
                //}
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool CheckBankConfig(QrPaymentCancelSDO data, ref HisTransReqCFG.SHBConfigInfo shbBankConfig)
        {
            bool valid = true;
            try
            {
                if (data.Bank == BankUtil.BANK_VCB_STR)
                {
                    //if (!IsNotNull(HisTransReqCFG.CONFIG_VCB_INFO) ||
                    //    (string.IsNullOrWhiteSpace(HisTransReqCFG.CONFIG_VCB_INFO.MerchantCode) ||
                    //    string.IsNullOrWhiteSpace(HisTransReqCFG.CONFIG_VCB_INFO.TerminalId) ||
                    //    string.IsNullOrWhiteSpace(HisTransReqCFG.CONFIG_VCB_INFO.PartnerCode) ||
                    //    string.IsNullOrWhiteSpace(HisTransReqCFG.CONFIG_VCB_INFO.Channel) ||
                    //    string.IsNullOrWhiteSpace(HisTransReqCFG.CONFIG_VCB_INFO.ChannelUser) ||
                    //    string.IsNullOrWhiteSpace(HisTransReqCFG.CONFIG_VCB_INFO.ChannelUserBranch)
                    //    ))
                    //{
                    //    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, param.LanguageCode);
                    //    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                    //    return false;
                    //}
                }
                else if (data.Bank == BankUtil.BANK_SHB_STR)
                {
                    shbBankConfig = Newtonsoft.Json.JsonConvert.DeserializeObject<MOS.MANAGER.Config.HisTransReqCFG.SHBConfigInfo>(data.BankConfig);
                    if (!IsNotNull(shbBankConfig) ||
                            (string.IsNullOrWhiteSpace(shbBankConfig.taxNo) ||
                            string.IsNullOrWhiteSpace(shbBankConfig.accountNo) ||
                            string.IsNullOrWhiteSpace(shbBankConfig.prefixAlias) ||
                            string.IsNullOrWhiteSpace(shbBankConfig.saleTypeCd) ||
                            string.IsNullOrWhiteSpace(shbBankConfig.provinceCd)))
                    {
                        IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, IntegrationPartner.Bank("SHB"),
                            "Thông tin cấu hình tài khoản SHB thiếu một trong các trường taxNo, accountNo, prefixAlias, saleTypeCd, provinceCd");
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng SHB");
                        return false;
                    }
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                Inventec.Common.Logging.LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool VerifyToken(QrPaymentCancelSDO data, ref string token)
        {
            bool valid = true;
            try
            {
                //if (data.Bank == BankUtil.BANK_VCB_STR && (!IsNotNull(VCBCFG.DATA) || String.IsNullOrWhiteSpace(VCBCFG.DATA.expires) || DateTime.Parse(VCBCFG.DATA.expires) == null || DateTime.Parse(VCBCFG.DATA.expires) < DateTime.Now))
                //{
                //    Dictionary<string, string> tdo = new Dictionary<string, string>();
                //    tdo.Add("gran_type", Constant.APPLICATION_CODE);
                //    tdo.Add("client_id", BankUtil.VCBClientId);
                //    tdo.Add("client_secret", BankUtil.VCBClientSecret);
                //    string requestUrl = BankUtil.VCBUrlToken;
                //    using (HttpClient client = new HttpClient())
                //    {
                //        client.BaseAddress = new Uri(BankUtil.VCBBaseURI);
                //        client.DefaultRequestHeaders.Add("Content-Type", "x-www-form-urlencoded");
                //        HttpResponseMessage resp = client.PostAsJsonAsync(requestUrl, tdo).Result;
                //        if (!resp.IsSuccessStatusCode)
                //        {
                //            LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", requestUrl, resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented)));
                //        }
                //        string responseData = "";
                //        try
                //        {
                //            responseData = resp.Content.ReadAsStringAsync().Result;
                //            LogSystem.Debug("responseData: " + responseData);
                //            VCBTokenTDO result = Newtonsoft.Json.JsonConvert.DeserializeObject<VCBTokenTDO>(responseData);
                //            VCBCFG.setData(result);
                //        }
                //        catch (Exception ex)
                //        {
                //            LogSystem.Error("responseData: " + responseData);
                //            LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(tdo, Newtonsoft.Json.Formatting.Indented));
                //            throw ex;
                //        }
                //    }
                //}
                if (data.Bank == BankUtil.BANK_SHB_STR && !VerifyTokenSHB(ref token))
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool VerifyTokenSHB(ref string token)
        {
            bool valid = true;
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                string requestUrl = BankUtil.SHBUrlGetToken;

                using (HttpClient client = new HttpClient())
                {
                    client.BaseAddress = new Uri(BankUtil.SHBDomain);
                    client.DefaultRequestHeaders.Clear();
                    client.DefaultRequestHeaders.Add("Authorization", string.Format("Basic {0}", Convert.ToBase64String(Encoding.UTF8.GetBytes(string.Format("{0}:{1}", BankUtil.SHBConsumerKey, BankUtil.SHBConsumerSecret)))));

                    client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("application/json")
                    );
                    var body = new { grant_type = BankUtil.SHB__Grant_Type, username = BankUtil.SHBUser, password = BankUtil.SHBPass };
                    HttpResponseMessage resp = client.PostAsJsonAsync(BankUtil.SHBUrlGetToken, body).Result;

                    if (!resp.IsSuccessStatusCode)
                    {
                        LogSystem.Error(string.Format("Loi khi goi API: {0}. StatusCode: {1}. Input: \n{2}.", requestUrl, resp.StatusCode.GetHashCode(), Newtonsoft.Json.JsonConvert.SerializeObject(body, Newtonsoft.Json.Formatting.Indented)));
                        IntegrationErrorUtil.SetException(param, MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, SHB_PARTNER, IntegrationHttpError.FromStatus(SHB_PARTNER, requestUrl, resp));
                        return false;
                    }
                    string responseData = "";
                    try
                    {
                        responseData = resp.Content.ReadAsStringAsync().Result;
                        LogSystem.Debug("responseData: " + responseData);
                        SHBTokenTDO result = Newtonsoft.Json.JsonConvert.DeserializeObject<SHBTokenTDO>(responseData);
                        token = result.access_token;
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error("responseData: " + responseData);
                        LogSystem.Error("Input: \n" + Newtonsoft.Json.JsonConvert.SerializeObject(body, Newtonsoft.Json.Formatting.Indented));
                        // vCong 62522: trước đây báo nhầm "Lấy token VCB thất bại"; phản hồi đăng nhập rỗng/sai định dạng là lỗi phía SHB
                        if (ex is JsonException || ex is NullReferenceException) throw IntegrationHttpError.ParseError(SHB_PARTNER, requestUrl, responseData, ex);
                        throw;
                    }
                }

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                // vCong 62522: lỗi đăng nhập SHB (mất mạng, timeout, SSL, phản hồi sai định dạng...) trước đây không rõ nguồn
                IntegrationErrorUtil.SetException(param, MOS.LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, SHB_PARTNER,
                    IntegrationHttpError.WrapCall(ex, SHB_PARTNER, BankUtil.SHBUrlGetToken));
                return false;
            }
            return valid;
        }

        private static readonly IntegrationPartner SHB_PARTNER = IntegrationPartner.Bank("SHB");
    }
}
