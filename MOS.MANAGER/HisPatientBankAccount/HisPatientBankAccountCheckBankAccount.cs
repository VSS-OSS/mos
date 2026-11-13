using Inventec.Common.Logging;
using Inventec.Core;
using MOS.BankHub;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.BIDV;
using MOS.MANAGER.HisBankOauth;
using MOS.MANAGER.HisTransReq;
using MOS.SDO;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.BankHub.PVCB;
using MOS.MANAGER.Config.CFG;

namespace MOS.MANAGER.HisPatientBankAccount
{
    partial class HisPatientBankAccountCheckBankAccount : BusinessBase
    {
        private static readonly IntegrationPartner MBB_PARTNER = IntegrationPartner.Bank("MB Bank");
        private static readonly IntegrationPartner PVCB_PARTNER = IntegrationPartner.Bank("PVcomBank");
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai;
        /// <summary>vCong 62522: ngân hàng đang được gọi (null khi không trong bước gọi ngân hàng) để catch báo đúng nguồn lỗi.</summary>
        private IntegrationPartner callingPartner = null;

        private BIDVH2hProcessor bidvProcessor;

        internal HisPatientBankAccountCheckBankAccount()
            : base()
        {

        }

        internal HisPatientBankAccountCheckBankAccount(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.bidvProcessor = new BIDVH2hProcessor(param);
        }

        internal bool Run(BankAccountSDO data, ref BankAccountResultSDO bankAccountResultSDO)
        {
            bool result = false;
            try
            {
                List<HIS_BANK_OAUTH> auths = new List<HIS_BANK_OAUTH>();
                string url = "";

                HisBankOauthCheck oauthCheck = new HisBankOauthCheck(param);
                HisPatientBankAccountCheck checker = new HisPatientBankAccountCheck(param);
                HisTransReqCheck reqChecker = new HisTransReqCheck(param);

                bool valid = true;
                valid = valid && oauthCheck.CheckExpiry(auths);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && reqChecker.ValidBankRepayConfig(data.BankCode, ref url);

                if (valid)
                {
                    HIS_BANK_OAUTH auth = auths.Where(o => o.BANK_CODE == data.BankCode).OrderByDescending(o => o.ACCESS_TOKEN_EXPIRY ?? 0).ThenByDescending(o => o.ID).First();
                    if (!IsNotNull(auth) || String.IsNullOrWhiteSpace(auth.ACCESS_TOKEN) || auth.ACCESS_TOKEN_EXPIRY < Inventec.Common.DateTime.Get.Now())
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisBankOauth_ThongTinTokenKhongHopLe);
                        LogSystem.Error("Token khong hop le hoac da het han. BankCode: " + data.BankCode);
                        return false;
                    }

                    if (data.BankCode == BankUtil.BANK_MBB_STR)
                    {
                        #region BANK_MBB
                        //Inventec.Common.Logging.LogSystem.Info("auth.ID=" + auth.ID + ", BANK_CODE=" + auth.BANK_CODE + ", ACCESS_TOKEN_EXPIRY=" + auth.ACCESS_TOKEN_EXPIRY + ", ACCESS_TOKEN length=" + (auth.ACCESS_TOKEN != null ? auth.ACCESS_TOKEN.Length.ToString() : "null") + ", ACCESS_TOKEN (first 50)=" + (auth.ACCESS_TOKEN != null && auth.ACCESS_TOKEN.Length > 50 ? auth.ACCESS_TOKEN.Substring(0, 50) : auth.ACCESS_TOKEN));
                        this.callingPartner = MBB_PARTNER;
                        var benInfo = new BankHubApiClient(url, auth.ACCESS_TOKEN).GetBenName(data.BenAccountNumber, "ACCOUNT", data.BenBankCode);
                        this.callingPartner = null;
                        //Inventec.Common.Logging.LogSystem.Info("url api: " + url);
                        //Inventec.Common.Logging.LogSystem.Info("BenAccountNumber: " + data.BenAccountNumber);
                        //Inventec.Common.Logging.LogSystem.Info("BenBankCode: " + data.BenBankCode);
                        //Inventec.Common.Logging.LogSystem.Info("GetBenName response: status=" + (IsNotNull(benInfo) ? benInfo.status.ToString() : "null")
                        //    + ", data=" + (IsNotNull(benInfo) && IsNotNull(benInfo.data) ? "not null" : "null")
                        //    + ", result.ok=" + (IsNotNull(benInfo) && IsNotNull(benInfo.data) && IsNotNull(benInfo.data.result) ? benInfo.data.result.ok.ToString() : "null")
                        //    + ", result.message=" + (IsNotNull(benInfo) && IsNotNull(benInfo.data) && IsNotNull(benInfo.data.result) ? benInfo.data.result.message : "null"));
                        if (!IsNotNull(benInfo))
                        {
                            IntegrationErrorUtil.SetNoResponse(param, MSG, MBB_PARTNER, "kiểm tra tài khoản thụ hưởng");
                            LogSystem.Error("GetBenName tra ve null. BenAccountNumber: " + data.BenAccountNumber + ", BenBankCode: " + data.BenBankCode);
                            return false;
                        }

                        if (!benInfo.IsSuccess() || !IsNotNull(benInfo.data))
                        {
                            if (benInfo.errorCode == "401")
                            {
                                // Phiên đăng nhập (OAuth) MB BankHub của người dùng hết hạn/không hợp lệ: thông báo cũ đã đủ rõ
                                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisBankOauth_ThongTinTokenKhongHopLe);
                            }
                            else
                            {
                                // vCong 62522: trước đây đưa nguyên văn mô tả của ngân hàng, không nói lỗi ở đâu
                                string errMsg = benInfo.GetErrorDescription();
                                string code = !String.IsNullOrWhiteSpace(benInfo.errorCode) ? benInfo.errorCode
                                    : (!String.IsNullOrWhiteSpace(benInfo.soaErrorCode) ? benInfo.soaErrorCode : benInfo.status.ToString());
                                IntegrationErrorUtil.SetPartnerError(param, MSG, MBB_PARTNER, String.IsNullOrWhiteSpace(errMsg)
                                    ? (benInfo.IsSuccess() ? "Mã " + code + ": phản hồi không có thông tin tài khoản" : "Mã " + code)
                                    : string.Format("Mã {0}: {1}", code, errMsg));
                            }
                            LogSystem.Warn("GetBenName that bai. Status: " + benInfo.status + ", ErrorCode: " + benInfo.errorCode + ", ErrorDesc: " + benInfo.GetErrorDescription());
                            return false;
                        }

                        bankAccountResultSDO = new BankAccountResultSDO();
                        bankAccountResultSDO.AccountName = benInfo.data.accountName;
                        bankAccountResultSDO.AccountNumber = benInfo.data.accountNumber;
                        if (IsNotNull(benInfo.data.result))
                        {
                            bankAccountResultSDO.Status = benInfo.data.result.ok;
                            bankAccountResultSDO.Message = benInfo.data.result.message;
                            if (!benInfo.data.result.ok)
                            {
                                // vCong 62522: ngân hàng trả lời không tìm thấy/không hợp lệ tài khoản -> nêu rõ là phản hồi của MB Bank
                                IntegrationErrorUtil.SetPartnerError(param, MSG, MBB_PARTNER,
                                    String.IsNullOrWhiteSpace(benInfo.data.result.message) && String.IsNullOrWhiteSpace(benInfo.data.result.responseCode)
                                        ? "MB Bank không xác nhận được tài khoản thụ hưởng nhưng không trả về mô tả lỗi"
                                        : string.Format("Mã {0}: {1}", benInfo.data.result.responseCode, benInfo.data.result.message));
                                LogSystem.Warn("GetBenName that bai. ResponseCode: " + benInfo.data.result.responseCode + ", Message: " + benInfo.data.result.message);
                                return false;
                            }
                        }
                        else
                        {
                            bankAccountResultSDO.Status = false;
                            bankAccountResultSDO.Message = "";
                        }
                        #endregion
                    }
                    else if (data.BankCode == BankUtil.BANK_PVCB_STR)
                    {
                        #region pvcb
                        PvcbInquiryClient pvcb = new PvcbInquiryClient(url, auth.BANK_LOGINNAME, HisPatientBankAccountCFG.PVCB_BANK_PROD_PRIVATE_KEY_PEM, HisPatientBankAccountCFG.PVCB_BANK_PROD_PUBLIC_KEY);
                        InquiryRequest req = new InquiryRequest();
                        req.BinCode = data.BenBankCode;
                        req.DateTime = PvcbInquiryClient.FormatDateTime(DateTime.Now);
                        req.SourceNumber = data.BenAccountNumber;
                        req.SourceType = "ACC";
                        req.TransId = DateTime.Now.ToString("yyMMddHHmmss");

                        this.callingPartner = PVCB_PARTNER;
                        var benInfo = pvcb.InquiryAsync(req, auth.ACCESS_TOKEN).Result;
                        this.callingPartner = null;
                        if (IsNotNull(benInfo))
                        {
                            bankAccountResultSDO = new BankAccountResultSDO();
                            bankAccountResultSDO.AccountName = benInfo.SourceName;
                            bankAccountResultSDO.AccountNumber = benInfo.SourceNumber;
                            bankAccountResultSDO.Status = benInfo.IsSuccess;
                            bankAccountResultSDO.Message = benInfo.Message;
                            if (!benInfo.IsSuccess)
                            {
                                // vCong 62522: trước đây đưa nguyên văn mô tả của ngân hàng, không nói lỗi ở đâu
                                if (String.IsNullOrWhiteSpace(benInfo.Message) && (benInfo.HttpStatus < 200 || benInfo.HttpStatus >= 300))
                                {
                                    IntegrationErrorUtil.SetException(param, MSG, PVCB_PARTNER, IntegrationHttpError.FromStatus(PVCB_PARTNER, url, benInfo.HttpStatus, null, benInfo.RawBody));
                                }
                                else
                                {
                                    IntegrationErrorUtil.SetPartnerError(param, MSG, PVCB_PARTNER,
                                        string.Format("Mã {0}: {1}{2}", benInfo.Code, benInfo.Message, benInfo.HttpStatus >= 300 ? " (HTTP " + benInfo.HttpStatus + ")" : ""));
                                }
                                Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => benInfo), benInfo));
                                return false;
                            }
                        }
                        else
                        {
                            IntegrationErrorUtil.SetNoResponse(param, MSG, PVCB_PARTNER, "kiểm tra tài khoản thụ hưởng");
                            LogSystem.Error("PVCB Inquiry tra ve null. BenAccountNumber: " + data.BenAccountNumber + ", BenBankCode: " + data.BenBankCode);
                            return false;
                        }
                        #endregion
                    }
                    else
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai);
                        LogSystem.Error("BankCode khong duoc ho tro: " + data.BankCode);
                        return false;
                    }
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                if (this.callingPartner != null)
                {
                    // vCong 62522: lỗi khi đang gọi ngân hàng (mất mạng, timeout, chữ ký phản hồi...) trước đây không báo gì
                    Exception root = IntegrationErrorClassifier.GetRoot(ex);
                    IntegrationErrorUtil.SetException(param, MSG, this.callingPartner, root is PvcbInquiryException
                        ? new IntegrationException(ErrorSource.Config, this.callingPartner, "Chữ ký (JWS) trên phản hồi của PVcomBank không khớp khóa công khai PVcomBank cấu hình trong HIS: " + root.Message, ex)
                        : ex);
                }
                result = false;
            }
            return result;
        }

        internal bool CheckBankConfig(ref MOS.MANAGER.Config.HisTransReqCFG.ConfigBIDVInfo _config)
        {
            bool valid = true;
            try
            {
                _config = MOS.MANAGER.Config.HisTransReqCFG.CONFIG_BIDV_INFO;
                if (!IsNotNull(_config) ||
                    (string.IsNullOrWhiteSpace(_config.MerchantCode) ||
                    string.IsNullOrWhiteSpace(_config.TerminalLabel) ||
                    string.IsNullOrWhiteSpace(_config.Channel)))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, param.LanguageCode);
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                    return false;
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


    }
}
