using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.MANAGER.HisTransReq.VCB;
using MOS.TDO;
using System;
using System.Linq;

namespace MOS.MANAGER.HisTransReq.CheckQrStatus
{
    /// <summary>
    /// Chu dong truy van tinh trang hoa don Vietcombank ACQHUB khi thu ngan bam "Kiem tra trang thai"
    /// (muc 3.8 /inquiry). Luoi an toan khi khong nhan duoc bao co (muc 3.4).
    /// </summary>
    class VCBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("Vietcombank");
        private const string HEADLINE = "Kiểm tra trạng thái giao dịch Vietcombank thất bại";

        internal VCBankProccesor(CommonParam param)
            : base(param)
        {
        }

        /// <summary>vCong 62522: đưa thông báo đã phân loại nguồn lỗi vào param (bỏ qua nếu lớp gọi API đã báo).</summary>
        private void Report(string message)
        {
            if (param.Messages == null || !param.Messages.Any(o => IntegrationErrorMessage.IsBuilt(o)))
            {
                IntegrationErrorUtil.Add(param, message);
            }
        }

        /// <summary>
        /// vCong 62522: dựng thông báo có nguồn lỗi khi gọi VCB ACQHUB thất bại (ưu tiên mã lỗi VCB trả về, sau đó tới
        /// lỗi VCBApiClient ghi lại, cuối cùng suy ra từ mã HTTP). Trả null nếu VCBApiClient đã tự báo vào param (lấy token thất bại).
        /// Dùng chung cho các luồng gọi VCB ACQHUB (tra cứu, hủy hóa đơn).
        /// </summary>
        internal static string BuildClientError(VCBApiClient client, VCBAcqBaseResultTDO response, string url, string headline)
        {
            if (client != null && client.LastErrorReported)
            {
                return null;
            }
            if (response != null && !string.IsNullOrWhiteSpace(response.code) && response.code != BankUtil.VCB_ACQ_CODE_SUCCESS)
            {
                return IntegrationErrorMessage.PartnerError(PARTNER, FormatCode(response), headline);
            }
            if (client != null && client.LastError != null)
            {
                return IntegrationErrorMessage.FromException(client.LastError, PARTNER, null, headline);
            }
            int http = client != null ? client.LastHttpCode : 0;
            if (http == 0)
            {
                return IntegrationErrorMessage.Build(ErrorSource.Connection, PARTNER, headline + ": không nhận được phản hồi từ Vietcombank",
                    "lỗi kết nối/timeout hoặc lấy token thất bại - xem log máy chủ 'VCB ACQHUB' cùng thời điểm");
            }
            if (http < 200 || http >= 300)
            {
                return IntegrationErrorMessage.FromException(IntegrationHttpError.FromStatus(PARTNER, url, http, null, response != null ? FormatCode(response) : null), PARTNER, null, headline);
            }
            return IntegrationErrorMessage.FromException(IntegrationHttpError.ParseError(PARTNER, url, "(xem log máy chủ 'VCB ACQHUB response')", null), PARTNER, null, headline);
        }

        /// <summary>"Mã code: message (subCode: subMessage)" theo phản hồi VCB ACQHUB.</summary>
        internal static string FormatCode(VCBAcqBaseResultTDO response)
        {
            if (response == null) return null;
            string s = string.Format("Mã {0}: {1}", response.code, response.message);
            if (!string.IsNullOrWhiteSpace(response.subCode) || !string.IsNullOrWhiteSpace(response.subMessage))
            {
                s += string.Format(" ({0}: {1})", response.subCode, response.subMessage);
            }
            return s;
        }

        /// <summary>
        /// Goi /inquiry va luu ket qua vao nhom cot BANK_QUERY_*. Khong doi trang thai YCTT o day.
        /// </summary>
        internal bool Run(HIS_TRANS_REQ tranReq, ref HIS_TRANS_REQ dataUpdate, ref VCBAcqInquiryResultTDO response)
        {
            try
            {
                if (!IsNotNull(tranReq))
                {
                    LogSystem.Error("VCB kiem tra trang thai: khong co thong tin yeu cau thanh toan");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(tranReq.BANK_TRANS_CODE))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongHopLe, param.LanguageCode);
                    LogSystem.Error("VCB kiem tra trang thai: YCTT chua co paymentRef (BANK_TRANS_CODE), co the QR chua duoc sinh. HIS_TRANS_REQ.ID=" + tranReq.ID);
                    return false;
                }

                HisTransReqCFG.VCBConfigInfo cfg = HisTransReqCFG.CONFIG_VCB_INFO;
                if (!VCBUtil.IsAcqHub(cfg) || !VCBUtil.IsConnectionConfigured() || string.IsNullOrWhiteSpace(BankUtil.VCBAcqUrlInquiry))
                {
                    IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhKetNoiNganHang, PARTNER,
                        "Thiếu cấu hình kết nối Vietcombank ACQHUB (PartnerCode trong cấu hình HIS.Desktop.Plugins.PaymentQrCode.VCBInfo; khóa MOS.MANAGER.Vietcombank.BaseURI, UrlToken, ClientId, ClientSecret, AcqHub.ChecksumKey, AcqHub.UrlInitialize, AcqHub.UrlInquiry trong Web.config)");
                    LogSystem.Error("VCB kiem tra trang thai: thieu cau hinh ACQHUB (PartnerCode trong VCBInfo, MOS.MANAGER.Vietcombank.AcqHub.UrlInquiry ...)");
                    return false;
                }

                VCBAcqInquiryTDO request = MakeInquiryData(tranReq.TRANS_REQ_CODE, tranReq.BANK_TRANS_CODE, tranReq.AMOUNT, tranReq.MERCHANT_CODE, tranReq.TERMINAL_ID, cfg);
                VCBApiClient client = new VCBApiClient(param);
                if (!client.Inquiry(request, ref response) || !IsNotNull(response))
                {
                    // vCong 62522: trước đây báo nhầm "Gọi ngân hàng sinh mã QR thất bại"
                    this.Report(BuildClientError(client, response, BankUtil.VCBAcqUrlInquiry, HEADLINE));
                    LogSystem.Error(string.Format("VCB kiem tra trang thai: goi API inquiry that bai. http={0} TRANS_REQ_CODE={1}", client.LastHttpCode, tranReq.TRANS_REQ_CODE));
                    return false;
                }

                LogSystem.Info(string.Format("VCB kiem tra trang thai: TRANS_REQ_CODE={0} code={1} payStatus={2} payDesc={3} payRef={4} amount={5}",
                    tranReq.TRANS_REQ_CODE, response.code, response.payStatus, response.payDesc, response.payRef, response.amount));

                if (response.code != BankUtil.VCB_ACQ_CODE_SUCCESS)
                {
                    IntegrationErrorUtil.SetPartnerError(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongHopLe, PARTNER, FormatCode(response));
                    LogSystem.Error(string.Format("VCB kiem tra trang thai: VCB tra loi. code={0} message={1} subCode={2} subMessage={3}",
                        response.code, response.message, response.subCode, response.subMessage));
                    return false;
                }

                string verifyError = null;
                bool checksumError = false;
                if (!VerifyResponse(request, response, ref verifyError, ref checksumError))
                {
                    // vCong 62522: trước đây trả thất bại không kèm thông báo
                    this.Report(IntegrationErrorMessage.Build(checksumError ? ErrorSource.Config : ErrorSource.Partner, PARTNER,
                        HEADLINE + (checksumError
                            ? ": chữ ký (checksum) trên phản hồi của Vietcombank không khớp khóa checksum cấu hình trên máy chủ HIS (khóa MOS.MANAGER.Vietcombank.AcqHub.ChecksumKey)"
                            : ": phản hồi tra cứu của Vietcombank không khớp yêu cầu thanh toán"), verifyError));
                    return false;
                }

                tranReq.BANK_QUERY_STATUS = VCBUtil.IsPayStatusSuccess(response.payStatus) ? BankUtil.Success : BankUtil.Fail;
                tranReq.BANK_QUERY_AMOUNT = response.amount;
                tranReq.BANK_QUERY_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
                tranReq.BANK_QUERY_RESPONSE = VCBUtil.Truncate(Newtonsoft.Json.JsonConvert.SerializeObject(response), 3900);

                dataUpdate = tranReq;
                return true;
            }
            catch (Exception ex)
            {
                param.HasException = true;
                LogSystem.Error(ex);
                this.Report(IntegrationErrorMessage.FromException(ex, PARTNER, null, HEADLINE));
                return false;
            }
        }

        /// <summary>
        /// checksum = MD5(requestId|mid|tid|partnerCode|billNumber|paymentRef|amount|payType|checksumKey)
        /// </summary>
        internal static VCBAcqInquiryTDO MakeInquiryData(string billNumber, string paymentRef, decimal amount, string mid, string tid, HisTransReqCFG.VCBConfigInfo cfg)
        {
            VCBAcqInquiryTDO request = new VCBAcqInquiryTDO();
            request.mid = !string.IsNullOrWhiteSpace(mid) ? mid : cfg.MID;
            request.tid = !string.IsNullOrWhiteSpace(tid) ? tid : cfg.TID;
            request.partnerCode = cfg.PartnerCode;
            request.billNumber = billNumber;
            request.paymentRef = paymentRef;
            request.amount = VCBUtil.RoundAmount(amount);
            request.payType = BankUtil.VCB_ACQ_PAY_TYPE_QR;
            request.requestId = Guid.NewGuid().ToString("N");
            request.auditData = VCBUtil.MakeAuditData(cfg);
            request.checksum = VCBUtil.MakeChecksum(BankUtil.VCBAcqChecksumKey,
                request.requestId, request.mid, request.tid, request.partnerCode, request.billNumber,
                request.paymentRef, VCBUtil.FormatAmount(request.amount), request.payType);
            return request;
        }

        /// <summary>
        /// Doi chieu checksum (code|message|payRef|requestId|checksumKey) va billNumber/payRef tra ve.
        /// </summary>
        internal static bool VerifyResponse(VCBAcqInquiryTDO request, VCBAcqInquiryResultTDO response)
        {
            string reason = null;
            bool checksumError = false;
            return VerifyResponse(request, response, ref reason, ref checksumError);
        }

        /// <summary>
        /// Như VerifyResponse(request, response), kèm mô tả sai khác (vCong 62522) để báo cho người dùng.
        /// checksumError = true khi sai checksum (thường do khóa checksum cấu hình lệch với ngân hàng).
        /// </summary>
        internal static bool VerifyResponse(VCBAcqInquiryTDO request, VCBAcqInquiryResultTDO response, ref string reason, ref bool checksumError)
        {
            reason = null;
            checksumError = false;
            if (!string.IsNullOrWhiteSpace(response.checksum))
            {
                string expected = VCBUtil.MakeChecksum(BankUtil.VCBAcqChecksumKey, response.code, response.message, response.payRef, request.requestId);
                string expectedByResponseId = VCBUtil.MakeChecksum(BankUtil.VCBAcqChecksumKey, response.code, response.message, response.payRef, response.requestId);
                if (!VCBUtil.IsChecksumMatch(expected, response.checksum) && !VCBUtil.IsChecksumMatch(expectedByResponseId, response.checksum))
                {
                    LogSystem.Error(string.Format("VCB inquiry: checksum phan hoi khong hop le. billNumber={0} checksum={1} tinh lai={2}",
                        request.billNumber, response.checksum, expected));
                    reason = string.Format("Mã hóa đơn {0}: checksum ngân hàng gửi {1}", request.billNumber, response.checksum);
                    checksumError = true;
                    return false;
                }
            }
            else
            {
                LogSystem.Warn("VCB inquiry: phan hoi khong co checksum. billNumber=" + request.billNumber);
            }

            if (!string.IsNullOrWhiteSpace(response.billNumber) && response.billNumber != request.billNumber)
            {
                LogSystem.Error(string.Format("VCB inquiry: billNumber khong khop. HIS='{0}', VCB='{1}'", request.billNumber, response.billNumber));
                reason = string.Format("Mã hóa đơn HIS: {0}, Vietcombank trả về: {1}", request.billNumber, response.billNumber);
                return false;
            }
            if (!string.IsNullOrWhiteSpace(response.payRef) && response.payRef != request.paymentRef)
            {
                LogSystem.Error(string.Format("VCB inquiry: payRef khong khop. HIS='{0}', VCB='{1}'", request.paymentRef, response.payRef));
                reason = string.Format("Mã thanh toán (paymentRef) HIS: {0}, Vietcombank trả về: {1}", request.paymentRef, response.payRef);
                return false;
            }
            return true;
        }
    }
}
