using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.VCB;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace MOS.MANAGER.HisTransReq.QrPayment.Generate
{
    /// <summary>
    /// Sinh ma QR dong Vietcombank theo chuan Acquirer Hub (muc 3.3 /initialize).
    ///
    /// billNumber = HIS_TRANS_REQ.TRANS_REQ_CODE (unique, la khoa doi soat voi VCB).
    /// paymentRef VCB tra ve duoc luu vao HIS_TRANS_REQ.BANK_TRANS_CODE de doi chieu khi nhan bao co (muc 3.4),
    /// truy van (muc 3.8) va huy (muc 3.5).
    /// </summary>
    class VCBAcqHubProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = VCBApiClient.PARTNER;
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangSinhMaQRThatBai;
        private bool errorReported = false;

        internal VCBAcqHubProccesor(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(QrPaymentGenerateTDO tdo, HIS_TRANS_REQ hisTransReq, HisTransReqCFG.VCBConfigInfo vcbBankConfig, HIS_BRANCH branch, ref HIS_TRANS_REQ updateTransReq)
        {
            bool result = false;
            try
            {
                if (!VCBUtil.IsConnectionConfigured())
                {
                    List<string> missing = new List<string>();
                    if (string.IsNullOrWhiteSpace(BankUtil.VCBBaseURI)) missing.Add("MOS.MANAGER.Vietcombank.BaseURI");
                    if (string.IsNullOrWhiteSpace(BankUtil.VCBUrlToken)) missing.Add("MOS.MANAGER.Vietcombank.UrlToken");
                    if (string.IsNullOrWhiteSpace(BankUtil.VCBClientId)) missing.Add("MOS.MANAGER.Vietcombank.ClientId");
                    if (string.IsNullOrWhiteSpace(BankUtil.VCBClientSecret)) missing.Add("MOS.MANAGER.Vietcombank.ClientSecret");
                    if (string.IsNullOrWhiteSpace(BankUtil.VCBAcqChecksumKey)) missing.Add("MOS.MANAGER.Vietcombank.AcqHub.ChecksumKey");
                    if (string.IsNullOrWhiteSpace(BankUtil.VCBAcqUrlInitialize)) missing.Add("MOS.MANAGER.Vietcombank.AcqHub.UrlInitialize");
                    IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhKetNoiNganHang, PARTNER,
                        "Chưa khai báo trong web.config của MOS (máy chủ HIS) các khóa: " + string.Join(", ", missing));
                    this.errorReported = true;
                    LogSystem.Error("VCB ACQHUB: thieu cau hinh ket noi (MOS.MANAGER.Vietcombank.BaseURI/UrlToken/ClientId/ClientSecret, MOS.MANAGER.Vietcombank.AcqHub.UrlInitialize/ChecksumKey)");
                    return false;
                }

                VCBAcqInitializeTDO request = this.MakeData(hisTransReq, vcbBankConfig, branch);
                VCBAcqInitializeResultTDO response = null;
                VCBApiClient client = new VCBApiClient(param);
                if (!client.Initialize(request, ref response) || !IsNotNull(response))
                {
                    //vCong 62522: client giu ly do (HTTP, ket noi, phan hoi sai dinh dang); loi lay token thi client da tu bao
                    if (!client.LastErrorReported)
                    {
                        IntegrationErrorUtil.SetException(param, MSG, PARTNER, client.LastError ?? IntegrationHttpError.NoResponse(PARTNER, "sinh mã QR"));
                    }
                    this.errorReported = true;
                    LogSystem.Error(string.Format("VCB ACQHUB: goi API initialize that bai. http={0} TRANS_REQ_CODE={1} code={2} message={3}",
                        client.LastHttpCode, hisTransReq.TRANS_REQ_CODE, response != null ? response.code : null, response != null ? response.message : null));
                    return false;
                }

                if (response.code != BankUtil.VCB_ACQ_CODE_SUCCESS || string.IsNullOrWhiteSpace(response.qrPayload))
                {
                    this.SetResponseError(response);
                    this.errorReported = true;
                    LogSystem.Error(string.Format("VCB ACQHUB: sinh ma QR that bai. TRANS_REQ_CODE={0} code={1} message={2} subCode={3} subMessage={4}",
                        hisTransReq.TRANS_REQ_CODE, response.code, response.message, response.subCode, response.subMessage));
                    return false;
                }

                if (!this.VerifyResponseChecksum(request, response))
                {
                    IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Config, PARTNER,
                        "Checksum trên phản hồi của Vietcombank không khớp khóa cấu hình trên máy chủ HIS (MOS.MANAGER.Vietcombank.AcqHub.ChecksumKey)");
                    this.errorReported = true;
                    return false;
                }

                updateTransReq = this.MakeTransReq(tdo, request, response, hisTransReq);
                result = true;
            }
            catch (Exception ex)
            {
                param.HasException = true;
                LogSystem.Error(ex);
                if (!this.errorReported)
                {
                    //vCong 62522: truoc day loi o nhanh nay khong bao gi
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex);
                }
                result = false;
            }
            return result;
        }

        /// <summary>vCong 62522: VCB tra ma loi (muc 6) hoac bao thanh cong ma khong co qrPayload.</summary>
        private void SetResponseError(VCBAcqInitializeResultTDO response)
        {
            string apiMessage = string.Format("Mã {0}: {1}{2}", response.code, response.message,
                !string.IsNullOrWhiteSpace(response.subCode) || !string.IsNullOrWhiteSpace(response.subMessage)
                    ? string.Format(" (mã phụ {0}: {1})", response.subCode, response.subMessage) : "");
            if (response.code == BankUtil.VCB_ACQ_CODE_SUCCESS)
            {
                IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER, "Ngân hàng báo thành công nhưng không trả về mã QR (qrPayload). " + apiMessage);
            }
            else if (response.code == BankUtil.VCB_ACQ_CODE_INVALID_CONFIG)
            {
                IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Config, PARTNER,
                    "Vietcombank báo cấu hình merchant không hợp lệ: kiểm tra MID, TID, PartnerCode trong cấu hình QR của phòng (QR_CONFIG_JSON). " + apiMessage);
            }
            else if (response.code == BankUtil.VCB_ACQ_CODE_INVALID_CHECKSUM)
            {
                IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Config, PARTNER,
                    "Vietcombank báo sai checksum: khóa MOS.MANAGER.Vietcombank.AcqHub.ChecksumKey trong web.config của MOS không khớp khóa ngân hàng cấp. " + apiMessage);
            }
            else
            {
                IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, apiMessage);
            }
        }

        private VCBAcqInitializeTDO MakeData(HIS_TRANS_REQ hisTransReq, HisTransReqCFG.VCBConfigInfo cfg, HIS_BRANCH branch)
        {
            VCBAcqInitializeTDO request = new VCBAcqInitializeTDO();
            request.mid = cfg.MID;
            request.tid = cfg.TID;
            request.partnerCode = cfg.PartnerCode;
            request.billNumber = hisTransReq.TRANS_REQ_CODE;
            request.amount = VCBUtil.RoundAmount(hisTransReq.AMOUNT);
            //Co mau TransContent thi dung mau, khong co hoac ket qua rong thi giu nhu cu (BillInfo / "TT Benh vien")
            string billInfo = null;
            if (!string.IsNullOrWhiteSpace(cfg.TransContent))
                billInfo = TransContentUtil.Build(cfg.TransContent, hisTransReq, branch, BankUtil.VCB_ACQ_BILL_INFO_MAX_LENGTH);
            request.billInfo = !string.IsNullOrWhiteSpace(billInfo) ? VCBUtil.NormalizeBillInfo(billInfo) : VCBUtil.NormalizeBillInfo(!string.IsNullOrWhiteSpace(cfg.BillInfo) ? cfg.BillInfo : BankUtil.VCB_BILL_INFO);
            request.payType = BankUtil.VCB_ACQ_PAY_TYPE_QR;
            request.expDate = this.GetExpDate(cfg);
            request.requestId = Guid.NewGuid().ToString("N");
            request.redirect = new VCBAcqUrlCallbackTDO() { success = "", failure = "" };
            request.ipn = new VCBAcqUrlCallbackTDO() { success = "", failure = "" };
            request.auditData = VCBUtil.MakeAuditData(cfg);
            request.checksum = VCBUtil.MakeChecksum(BankUtil.VCBAcqChecksumKey,
                request.requestId, request.mid, request.tid, request.billNumber, request.billInfo,
                VCBUtil.FormatAmount(request.amount), request.expDate);
            return request;
        }

        /// <summary>Thoi han thanh toan yyyyMMddHHmm. Khong cau hinh thi de trong (VCB mac dinh 30 ngay).</summary>
        private string GetExpDate(HisTransReqCFG.VCBConfigInfo cfg)
        {
            int minutes;
            if (!string.IsNullOrWhiteSpace(cfg.ExpMinutes) && int.TryParse(cfg.ExpMinutes.Trim(), out minutes) && minutes > 0)
            {
                return DateTime.Now.AddMinutes(minutes).ToString("yyyyMMddHHmm");
            }
            return "";
        }

        /// <summary>
        /// checksum = MD5(code|message|qrPayload|requestId|paymentRef|checksumKey).
        /// Ban tin mau 3.3.4.2 khong co checksum nen chi chan khi VCB co gui checksum ma sai.
        /// </summary>
        private bool VerifyResponseChecksum(VCBAcqInitializeTDO request, VCBAcqInitializeResultTDO response)
        {
            if (string.IsNullOrWhiteSpace(response.checksum))
            {
                LogSystem.Warn("VCB ACQHUB: phan hoi initialize khong co checksum. TRANS_REQ_CODE=" + request.billNumber);
                return true;
            }

            string byRequestId = VCBUtil.MakeChecksum(BankUtil.VCBAcqChecksumKey, response.code, response.message, response.qrPayload, request.requestId, response.paymentRef);
            if (VCBUtil.IsChecksumMatch(byRequestId, response.checksum))
            {
                return true;
            }

            //Tai lieu khong ro requestId trong cong thuc la cua request hay response -> chap nhan ca hai
            string byResponseId = VCBUtil.MakeChecksum(BankUtil.VCBAcqChecksumKey, response.code, response.message, response.qrPayload, response.requestId, response.paymentRef);
            if (VCBUtil.IsChecksumMatch(byResponseId, response.checksum))
            {
                return true;
            }

            LogSystem.Error(string.Format("VCB ACQHUB: checksum phan hoi initialize khong hop le. TRANS_REQ_CODE={0} checksum={1} tinh lai={2}",
                request.billNumber, response.checksum, byRequestId));
            return false;
        }

        private HIS_TRANS_REQ MakeTransReq(QrPaymentGenerateTDO tdo, VCBAcqInitializeTDO request, VCBAcqInitializeResultTDO response, HIS_TRANS_REQ hisTransReq)
        {
            HIS_TRANS_REQ req = hisTransReq;
            req.QR_TEXT = response.qrPayload;
            req.BANK = tdo.Bank;
            req.BANK_TRANS_CODE = response.paymentRef;
            req.REQUEST_ID = request.requestId;
            req.ORDER_CODE = request.billNumber;
            req.MERCHANT_CODE = request.mid;
            req.TERMINAL_ID = request.tid;
            req.QR_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);

            DateTime expDate;
            if (!string.IsNullOrWhiteSpace(request.expDate)
                && DateTime.TryParseExact(request.expDate, "yyyyMMddHHmm", CultureInfo.InvariantCulture, DateTimeStyles.None, out expDate))
            {
                req.EXPIRED_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(expDate);
            }
            return req;
        }
    }
}
