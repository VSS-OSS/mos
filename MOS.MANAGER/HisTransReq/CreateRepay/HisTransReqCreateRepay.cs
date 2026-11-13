using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Token.ResourceSystem;
using MOS.BankHub;
using MOS.BankHub.Models;
using MOS.EFMODEL.DataModels;
using MOS.DAO.StagingObject;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBankOauth;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.HisTransReq.CreateSdo;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.License;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.BankHub.PVCB;
using MOS.MANAGER.Config.CFG;

namespace MOS.MANAGER.HisTransReq.CreateRepay
{
    class HisTransReqCreateRepay : BusinessBase
    {
        private HisTransReqCreate hisTransReqCreate;
        private List<HIS_TRANSACTION> beforeUpdateHisTransactions = new List<HIS_TRANSACTION>();

        private static readonly IntegrationPartner MBB_PARTNER = IntegrationPartner.Bank("MB Bank");
        private static readonly IntegrationPartner PVCB_PARTNER = IntegrationPartner.Bank("PVcomBank");
        /// <summary>vCong 62522: ngân hàng đang được gọi (null khi không trong bước gọi ngân hàng) để catch báo đúng nguồn lỗi.</summary>
        private IntegrationPartner callingPartner = null;

        internal HisTransReqCreateRepay(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        /// <summary>
        /// vCong 62522: câu "Gọi sang hệ thống ngân hàng thất bại. {0}" có tham số nên dựng tay thay cho IntegrationErrorUtil;
        /// vẫn ghi MessageCode HisTransReq_GoiNganHangThatBai và bỏ câu thường của enum nếu đã có.
        /// </summary>
        private string BankFailHeadline()
        {
            MOS.LibraryMessage.Message.Enum en = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangThatBai;
            string headline = MessageUtil.GetMessage(en, param.LanguageCode);
            headline = headline != null ? headline.Replace("{0}", "").Trim() : null;
            if (param.MessageCodes == null) param.MessageCodes = new List<string>();
            if (!param.MessageCodes.Contains(en.ToString())) param.MessageCodes.Add(en.ToString());
            if (param.Messages != null && headline != null) param.Messages.Remove(headline);
            return headline;
        }

        /// <summary>vCong 62522: ngân hàng trả lỗi nghiệp vụ (mã + mô tả của họ).</summary>
        private void AddBankPartnerError(IntegrationPartner partner, string apiMessage)
        {
            IntegrationErrorUtil.Add(param, IntegrationErrorMessage.PartnerError(partner, apiMessage, this.BankFailHeadline()));
        }

        /// <summary>vCong 62522: lỗi exception khi gọi ngân hàng.</summary>
        private void AddBankException(IntegrationPartner partner, Exception ex)
        {
            Exception root = IntegrationErrorClassifier.GetRoot(ex);
            if (root is PvcbInquiryException || root is PvcbTransferException)
            {
                //Thư viện PVCB chỉ ném 2 exception này khi chữ ký JWS trên phản hồi không khớp khóa công khai cấu hình
                ex = new IntegrationException(ErrorSource.Config, partner,
                    "Chữ ký (JWS) trên phản hồi của PVcomBank không khớp khóa công khai PVcomBank cấu hình trong HIS: " + root.Message, ex);
            }
            else if (root is ArgumentException && !(root is ArgumentNullException) && root.TargetSite != null && root.TargetSite.DeclaringType != null
                && root.TargetSite.DeclaringType.Namespace != null && root.TargetSite.DeclaringType.Namespace.StartsWith("MOS.BankHub"))
            {
                //Thư viện ngân hàng kiểm tra dữ liệu trước khi gửi (độ dài nội dung, số tiền, mã ngân hàng...)
                ex = new IntegrationException(ErrorSource.Business, partner, root.Message, ex);
            }
            IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(ex, partner, null, this.BankFailHeadline()));
        }

        private void Init()
        {
            this.hisTransReqCreate = new HisTransReqCreate(param);
        }

        internal bool Run(TransReqCreateSDO data, ref HIS_TRANS_REQ resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TREATMENT treatment = null;
                HIS_TRANS_REQ tranReq = null;
                HIS_TRANSACTION transaction = null;
                HIS_BANK_OAUTH auth = null;
                string url = "";

                HisTransReqCreateRepayCheck checker = new HisTransReqCreateRepayCheck(param);
                HisTransReqCheck reqChecker = new HisTransReqCheck(param);
                HisTreatmentCheck treatChecker = new HisTreatmentCheck(param);
                HisTransactionCheck transactionChecker = new HisTransactionCheck(param);
                VerifyLicenseCheck checkLiciense = new VerifyLicenseCheck(param);
                valid = valid && IsNotNull(data);
                valid = valid && checker.VerifyRequireField(data);
                if (data.RequestRoomId.HasValue)
                {
                    V_HIS_ROOM reqRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == data.RequestRoomId.Value);
                    if (reqRoom != null)
                    {
                        HIS_BRANCH branch = HisBranchCFG.DATA.FirstOrDefault(o => o.ID == reqRoom.BRANCH_ID);
                        valid = valid && checkLiciense.VerifyLicense(branch.HEIN_MEDI_ORG_CODE, VerifyLicenseCheck.AppCode.QR_PAYMENT);
                    }
                }
                HisBankOauthFilterQuery filter = new HisBankOauthFilterQuery();
                filter.LOGINNAME__EXACT = ResourceTokenManager.GetLoginName();
                filter.BANK_CODE__EXACT = data.BankCode;
                filter.ACCESS_TOKEN_EXPIRY_FROM = Inventec.Common.DateTime.Get.Now();
                var auths = new HisBankOauthGet().Get(filter);
                if (IsNotNullOrEmpty(auths))
                {
                    auth = auths.OrderByDescending(o => o.ACCESS_TOKEN_EXPIRY ?? 0).ThenByDescending(o => o.ID).First();
                }

                if (data.TreatmentId.HasValue)
                {
                    valid = valid && treatChecker.VerifyId(data.TreatmentId.Value, ref treatment);
                }
                if (data.TransactionId.HasValue)
                {
                    valid = valid && transactionChecker.VerifyId(data.TransactionId.Value, ref transaction);
                }
                valid = valid && checker.IsValidCheck(data, transaction, auth);
                valid = valid && reqChecker.ValidBankRepayConfig(data.BankCode, ref url);

                if (valid)
                {
                    if (data.BankCode == BankUtil.BANK_MBB_STR)
                    {
                        #region BANK_MBB
                        //cần bổ sung xử lý nhận diện ngân hàng MB
                        //gọi thư viện gửi sang bank
                        // Khởi tạo
                        this.callingPartner = MBB_PARTNER;
                        var client = new BankHubApiClient(url, auth.ACCESS_TOKEN);
                        var req = new MakeTransferRequest
                        {
                            sourceAccount = data.SourceAccount,
                            amount = (long)data.Amount,
                            benBankCode = data.BenBankCode,
                            benAccount = data.BenAccount,
                            benName = data.BenAccountName,
                            benAccountType = AccountType.ACCOUNT,
                            description = data.BenDescription,
                            feeType = FeeType.SENDER
                        };

                        var transfer = client.MakeTransfer(req);
                        this.callingPartner = null;
                        Inventec.Common.Logging.LogSystem.Info("MakeTransfer response: status=" + (IsNotNull(transfer) ? transfer.status.ToString() : "null")
                            + ", errorCode=" + (IsNotNull(transfer) ? transfer.errorCode : "null")
                            + ", data=" + (IsNotNull(transfer) && IsNotNull(transfer.data) ? "not null" : "null")
                            + ", refNo=" + (IsNotNull(transfer) && IsNotNull(transfer.data) ? transfer.data.refNo : "null"));

                        if (!IsNotNull(transfer))
                        {
                            // vCong 62522: báo rõ nguồn lỗi thay cho "Gọi sang hệ thống ngân hàng thất bại"
                            IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(IntegrationHttpError.NoResponse(MBB_PARTNER, "tạo lệnh chuyển tiền hoàn trả"), MBB_PARTNER, null, this.BankFailHeadline()));
                            LogSystem.Error("MakeTransfer tra ve null");
                        }
                        else if (!transfer.IsSuccess() || !IsNotNull(transfer.data))
                        {
                            if (transfer.errorCode == "401")
                            {
                                // Phiên đăng nhập (OAuth) MB BankHub của người dùng hết hạn/không hợp lệ: thông báo cũ đã đủ rõ
                                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisBankOauth_ThongTinTokenKhongHopLe);
                            }
                            else
                            {
                                // vCong 62522: trước đây đưa nguyên văn mô tả của ngân hàng, không nói lỗi ở đâu
                                this.AddBankPartnerError(MBB_PARTNER, FormatBankHubError(transfer));
                            }
                            LogSystem.Warn("MakeTransfer that bai. Status: " + transfer.status + ", ErrorCode: " + transfer.errorCode + ", ErrorDesc: " + transfer.GetErrorDescription());
                        }
                        else if (IsNotNull(transfer.data.result) && !transfer.data.result.ok)
                        {
                            this.AddBankPartnerError(MBB_PARTNER, string.IsNullOrWhiteSpace(transfer.data.result.message) && string.IsNullOrWhiteSpace(transfer.data.result.responseCode)
                                ? "MB Bank từ chối lệnh chuyển tiền nhưng không trả về mô tả lỗi"
                                : string.Format("Mã {0}: {1}", transfer.data.result.responseCode, transfer.data.result.message));
                            LogSystem.Warn("MakeTransfer that bai. ResponseCode: " + transfer.data.result.responseCode + ", Message: " + transfer.data.result.message);
                        }
                        else if (!String.IsNullOrWhiteSpace(transfer.data.refNo))
                        {
                            string bankMessage = IsNotNull(transfer.data.result) ? transfer.data.result.message : null;
                            this.ProcessTranReq(data, treatment, transaction, transfer.data.refNo, bankMessage, ref tranReq);

                            if (data.TransactionId.HasValue || IsNotNullOrEmpty(data.TransactionIds))
                            {
                                this.ProcessTransaction(tranReq, transaction);
                            }

                            resultData = tranReq;
                            result = true;
                        }
                        else
                        {
                            IntegrationErrorUtil.Add(param, IntegrationErrorMessage.Build(ErrorSource.Partner, MBB_PARTNER, this.BankFailHeadline(),
                                "MB Bank báo thành công nhưng không trả về số tham chiếu giao dịch (refNo)" + (IsNotNull(transfer.data.result) ? ": " + transfer.data.result.message : "")));
                            LogSystem.Warn("MakeTransfer: refNo rong. data.result=" + (IsNotNull(transfer.data.result) ? transfer.data.result.message : "null"));
                        }
                        #endregion
                    }
                    else if (data.BankCode == BankUtil.BANK_PVCB_STR)
                    {
                        #region pvcb
                        if (data.Amount > HisTransReqCFG.REFUND_BY_TRANSFER_LIMIT)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_SoTienHoanVuotHanMuc, string.Format("{0:#,##0}", data.Amount), string.Format("{0:#,##0}", HisTransReqCFG.REFUND_BY_TRANSFER_LIMIT));
                            return false;
                        }

                        PvcbInquiryClient pvcbInquiry = new PvcbInquiryClient(url, auth.BANK_LOGINNAME, HisPatientBankAccountCFG.PVCB_BANK_PROD_PRIVATE_KEY_PEM, HisPatientBankAccountCFG.PVCB_BANK_PROD_PUBLIC_KEY);
                        InquiryRequest inquiryReq = new InquiryRequest();
                        inquiryReq.BinCode = data.BenBankCode;
                        inquiryReq.DateTime = PvcbInquiryClient.FormatDateTime(DateTime.Now);
                        inquiryReq.SourceNumber = data.BenAccount;
                        inquiryReq.SourceType = "ACC";
                        inquiryReq.TransId = DateTime.Now.ToString("yyMMddHHmmss");

                        this.callingPartner = PVCB_PARTNER;
                        var inquiryInfo = pvcbInquiry.InquiryAsync(inquiryReq, auth.ACCESS_TOKEN).Result;
                        this.callingPartner = null;
                        if (!IsNotNull(inquiryInfo) || !inquiryInfo.IsSuccess)
                        {
                            // vCong 62522: trước đây đưa nguyên văn mô tả của ngân hàng, không nói lỗi ở đâu
                            if (!IsNotNull(inquiryInfo))
                            {
                                IntegrationErrorUtil.SetNoResponse(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai, PVCB_PARTNER, "kiểm tra tài khoản thụ hưởng");
                            }
                            else if (String.IsNullOrWhiteSpace(inquiryInfo.Message) && (inquiryInfo.HttpStatus < 200 || inquiryInfo.HttpStatus >= 300))
                            {
                                IntegrationErrorUtil.SetException(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai, PVCB_PARTNER,
                                    IntegrationHttpError.FromStatus(PVCB_PARTNER, url, inquiryInfo.HttpStatus, null, inquiryInfo.RawBody));
                            }
                            else
                            {
                                IntegrationErrorUtil.SetPartnerError(param, MOS.LibraryMessage.Message.Enum.HisPatientBankAccount_GoiApiKiemTraThongTinNguoiThuHuongThatBai, PVCB_PARTNER,
                                    string.Format("Mã {0}: {1}{2}", inquiryInfo.Code, inquiryInfo.Message, inquiryInfo.HttpStatus >= 300 ? " (HTTP " + inquiryInfo.HttpStatus + ")" : ""));
                            }
                            LogSystem.Warn("PVCB Inquiry that bai truoc khi chuyen tien. BenAccount=" + data.BenAccount + ", Message=" + (IsNotNull(inquiryInfo) ? inquiryInfo.Message : "null"));
                            return false;
                        }

                        PvcbTransferClient pvcb = new PvcbTransferClient(url, auth.BANK_LOGINNAME, HisPatientBankAccountCFG.PVCB_BANK_PROD_PRIVATE_KEY_PEM, HisPatientBankAccountCFG.PVCB_BANK_PROD_PUBLIC_KEY);
                        DepositRequest req = new DepositRequest();
                        req.Amount = (long)Math.Truncate(data.Amount ?? 0);
                        req.BinCode = data.BenBankCode;
                        req.DateTime = PvcbTransferClient.FormatDateTime(DateTime.Now);
                        req.SourceName = inquiryInfo.SourceName;
                        req.SourceNumber = inquiryInfo.SourceNumber;
                        req.SourceType = "ACC";
                        req.TransRefNum = inquiryInfo.TransRefNum;
                        // PVCB gioi han TransId <= 12 ky tu; TRANS_REQ_CODE chua ton tai o buoc nay va thuong dai hon 12 ky tu.
                        // Dung timestamp 12 ky tu giong buoc inquiry. Doi soat voi DB qua BANK_REF_NO (RefNum) ben duoi.
                        req.TransId = DateTime.Now.ToString("yyMMddHHmmss");
                        req.TransDesc = data.BenDescription;

                        this.callingPartner = PVCB_PARTNER;
                        var benInfo = pvcb.DepositAsync(req, auth.ACCESS_TOKEN).Result;
                        this.callingPartner = null;
                        if (IsNotNull(benInfo) && benInfo.IsSuccess)
                        {
                            this.ProcessTranReq(data, treatment, transaction, benInfo.RefNum, benInfo.Message, ref tranReq);
                            this.ProcessTransaction(tranReq, transaction, true, true);

                            resultData = tranReq;
                            result = true;
                        }
                        else
                        {
                            // vCong 62522: trước đây đưa nguyên văn mô tả của ngân hàng, không nói lỗi ở đâu
                            if (!IsNotNull(benInfo))
                            {
                                IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(IntegrationHttpError.NoResponse(PVCB_PARTNER, "chuyển tiền hoàn trả"), PVCB_PARTNER, null, this.BankFailHeadline()));
                            }
                            else if (String.IsNullOrWhiteSpace(benInfo.Message) && (benInfo.HttpStatus < 200 || benInfo.HttpStatus >= 300))
                            {
                                IntegrationErrorUtil.Add(param, IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PVCB_PARTNER, url, benInfo.HttpStatus, null, benInfo.RawBody), PVCB_PARTNER, null, this.BankFailHeadline()));
                            }
                            else
                            {
                                this.AddBankPartnerError(PVCB_PARTNER, string.Format("Mã {0}: {1}{2}", benInfo.Code, benInfo.Message, benInfo.HttpStatus >= 300 ? " (HTTP " + benInfo.HttpStatus + ")" : ""));
                            }
                            LogSystem.Warn("PVCB Deposit that bai. " + (IsNotNull(benInfo) ? ("Code=" + benInfo.Code + ", Message=" + benInfo.Message) : "benInfo null"));
                            return false;
                        }
                        #endregion
                    }
                    else
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangThatBai);
                        LogSystem.Error("BankCode khong duoc ho tro: " + data.BankCode);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                if (this.callingPartner != null)
                {
                    // vCong 62522: lỗi khi đang gọi ngân hàng (mất mạng, timeout, chữ ký phản hồi, dữ liệu bị thư viện ngân hàng từ chối...)
                    this.AddBankException(this.callingPartner, ex);
                }
                this.Rollback();
                result = false;
            }

            return result;
        }

        /// <summary>vCong 62522: "Mã ...: mô tả" từ phản hồi lỗi MB BankHub.</summary>
        private static string FormatBankHubError<T>(BaseApiResponse<T> resp) where T : class
        {
            if (resp == null) return null;
            string code = !String.IsNullOrWhiteSpace(resp.errorCode) ? resp.errorCode
                : (!String.IsNullOrWhiteSpace(resp.soaErrorCode) ? resp.soaErrorCode : resp.status.ToString());
            string desc = resp.GetErrorDescription();
            if (String.IsNullOrWhiteSpace(desc) && resp.IsSuccess())
            {
                desc = "phản hồi không có dữ liệu giao dịch";
            }
            return String.IsNullOrWhiteSpace(desc) ? "Mã " + code : string.Format("Mã {0}: {1}", code, desc);
        }

        private void ProcessTransaction(HIS_TRANS_REQ tranReq, HIS_TRANSACTION transaction, bool is_actice = false, bool toTransferPayForm = false)
        {
            if (IsNotNull(transaction) && tranReq != null)
            {
                //Luu trang thai truoc khi update de rollback
                HIS_TRANSACTION raw = DAOWorker.HisTransactionDAO.GetById(transaction.ID, new HisTransactionSO());
                if (raw != null)
                {
                    this.beforeUpdateHisTransactions.Add(raw);
                }

                transaction.TRANS_REQ_ID = tranReq.ID;
                transaction.IS_ACTIVE = is_actice ? Constant.IS_TRUE : Constant.IS_FALSE;
                //Chuyen sang hinh thuc chuyen khoan (CK) khi hoan tien qua chuyen khoan
                if (toTransferPayForm)
                {
                    transaction.PAY_FORM_ID = IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__CK;
                }
                if (!DAOWorker.HisTransactionDAO.Update(transaction))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransaction_CapNhatThatBai);
                    throw new Exception("Cap nhat thong tin TRANS_REQ_ID cho bang HIS_TRANSACTION that bai. Rollback du lieu");
                }
            }
        }

        private void ProcessTranReq(TransReqCreateSDO sdo, HIS_TREATMENT treatment, HIS_TRANSACTION transaction, string refNo, string bankMessage, ref HIS_TRANS_REQ tranReq)
        {
            tranReq = new HIS_TRANS_REQ();

            if (sdo.TransReqType == (long)TransReqTypeOption.BY_REPAY_BY_TRANSACTION)
            {
                tranReq.AMOUNT = HisTransReqUtil.RoundAmount(transaction.AMOUNT);
            }
            else if (sdo.TransReqType == (long)TransReqTypeOption.BY_REPAY_REQ)
            {
                tranReq.AMOUNT = HisTransReqUtil.RoundAmount(sdo.Amount ?? 0);
            }

            tranReq.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST;
            tranReq.REQUEST_ROOM_ID = sdo.RequestRoomId;
            tranReq.TRANS_REQ_TYPE = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_REPAY_BY_TRANSACTION;
            tranReq.TREATMENT_ID = sdo.TreatmentId;
            tranReq.BANK = sdo.BankCode;
            tranReq.BEN_ACCOUNT = sdo.BenAccount;
            tranReq.BEN_ACCOUNT_NAME = sdo.BenAccountName;
            tranReq.BEN_BANK_CODE = sdo.BenBankCode;
            //tranReq.ba = sdo.BenDescription;
            tranReq.BANK_REF_NO = refNo;
            tranReq.BANK_QUERY_STATUS = TransactionStatus.PENDING_APPROVAL;
            tranReq.BANK_MESSAGE = bankMessage;

            if (treatment != null)
            {
                tranReq.TDL_TREATMENT_CODE = treatment.TREATMENT_CODE;
                tranReq.TDL_PATIENT_CODE = treatment.TDL_PATIENT_CODE;
                tranReq.TDL_PATIENT_NAME = treatment.TDL_PATIENT_NAME;
            }
            if (tranReq != null && !this.hisTransReqCreate.Create(tranReq))
            {
                throw new Exception("Tao du lieu HIS_TRANS_REQ that bai. Rollback du lieu. Ket thuc nghiep vu");
            }
        }

        private void Rollback()
        {
            try
            {
                if (IsNotNullOrEmpty(this.beforeUpdateHisTransactions))
                {
                    if (!DAOWorker.HisTransactionDAO.UpdateList(this.beforeUpdateHisTransactions))
                    {
                        LogSystem.Warn("Rollback du lieu HisTransaction that bai, can kiem tra lai."
                            + LogUtil.TraceData("HisTransactions", this.beforeUpdateHisTransactions));
                    }
                }
                this.hisTransReqCreate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
