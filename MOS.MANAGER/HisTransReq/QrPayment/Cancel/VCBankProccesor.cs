using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.VCB;
using MOS.SDO;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransReq.QrPayment.Cancel
{
    /// <summary>
    /// Huy ma QR Vietcombank.
    ///   - Chuan Acquirer Hub (cau hinh VCBInfo co PartnerCode): goi API 3.5 /cancelinvoice.
    ///   - Chuan VCB cu: chua tich hop huy phia ngan hang, chi cap nhat trang thai phia HIS (giu nhu truoc).
    /// </summary>
    class VCBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("Vietcombank");
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangHuyMaQRThatBai;

        internal VCBankProccesor(CommonParam param)
            : base(param)
        {
        }

        /// <summary>vCong 62522: lớp gọi API (VCBApiClient) đã đưa thông báo có nguồn lỗi vào param chưa.</summary>
        private bool HasIntegrationMessage()
        {
            return param.Messages != null && param.Messages.Any(o => IntegrationErrorMessage.IsBuilt(o));
        }

        private void AddMessageCode(MOS.LibraryMessage.Message.Enum en)
        {
            if (param.MessageCodes == null) param.MessageCodes = new List<string>();
            string code = en.ToString();
            if (!param.MessageCodes.Contains(code)) param.MessageCodes.Add(code);
        }

        /// <summary>
        /// Luong thu ngan bam huy tren man hinh QR (client goi api/HisTransReq/QrPaymentCancel).
        /// </summary>
        internal bool Run(QrPaymentCancelSDO tdo, HIS_TRANS_REQ hisTransReq)
        {
            if (!IsNotNull(tdo) || tdo.Bank != BankUtil.BANK_VCB_STR)
            {
                return true;
            }
            return this.Run(hisTransReq, this.GetConfig(tdo));
        }

        /// <summary>
        /// Luong client goi api/HisTransReq/Update chuyen YCTT sang Huy; backend goi ngan hang
        /// trong tien trinh nen (HisTransReqUpdateExistCode.ThreadProcessCallBank).
        /// </summary>
        internal bool Run(HIS_TRANS_REQ hisTransReq)
        {
            return this.Run(hisTransReq, HisTransReqCFG.CONFIG_VCB_INFO);
        }

        private bool Run(HIS_TRANS_REQ hisTransReq, HisTransReqCFG.VCBConfigInfo cfg)
        {
            bool result = true;
            try
            {
                if (!VCBUtil.IsAcqHub(cfg))
                {
                    LogSystem.Info("VCB huy QR: cau hinh khong phai chuan ACQHUB, khong goi ngan hang. HIS_TRANS_REQ.ID=" + (hisTransReq != null ? hisTransReq.ID.ToString() : "null"));
                    return true;
                }

                //Chua sinh QR (chua co paymentRef) thi khong can goi ngan hang
                if (!IsNotNull(hisTransReq) || string.IsNullOrWhiteSpace(hisTransReq.BANK_TRANS_CODE))
                {
                    LogSystem.Info("VCB huy QR: YCTT chua co paymentRef (chua sinh QR) nen bo qua goi ngan hang. HIS_TRANS_REQ.ID="
                        + (IsNotNull(hisTransReq) ? hisTransReq.ID.ToString() : "null"));
                    return true;
                }

                if (!VCBUtil.IsConnectionConfigured() || string.IsNullOrWhiteSpace(BankUtil.VCBAcqUrlCancelInvoice))
                {
                    IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhKetNoiNganHang, PARTNER,
                        "Thiếu cấu hình kết nối Vietcombank ACQHUB trên máy chủ HIS (khóa MOS.MANAGER.Vietcombank.BaseURI, UrlToken, ClientId, ClientSecret, AcqHub.ChecksumKey, AcqHub.UrlInitialize, AcqHub.UrlCancelInvoice trong Web.config)");
                    LogSystem.Error("VCB huy QR: thieu cau hinh ket noi (MOS.MANAGER.Vietcombank.AcqHub.UrlCancelInvoice ...)");
                    return false;
                }

                VCBAcqCancelInvoiceTDO request = this.MakeData(hisTransReq, cfg);
                VCBAcqCancelInvoiceResultTDO response = null;
                VCBApiClient client = new VCBApiClient(param);
                if (!client.CancelInvoice(request, ref response) || !IsNotNull(response))
                {
                    // vCong 62522: nêu rõ nguồn lỗi (mã HTTP, mã lỗi Vietcombank, không kết nối được...)
                    string callError = this.HasIntegrationMessage() ? null
                        : MOS.MANAGER.HisTransReq.CheckQrStatus.VCBankProccesor.BuildClientError(client, response, BankUtil.VCBAcqUrlCancelInvoice, MessageUtil.GetMessage(MSG, param.LanguageCode));
                    if (!string.IsNullOrWhiteSpace(callError))
                    {
                        IntegrationErrorUtil.Add(param, callError);
                        this.AddMessageCode(MSG);
                    }
                    LogSystem.Error(string.Format("VCB huy QR: goi API cancelinvoice that bai. http={0} TRANS_REQ_CODE={1}", client.LastHttpCode, hisTransReq.TRANS_REQ_CODE));
                    return false;
                }

                if (response.code != BankUtil.VCB_ACQ_CODE_SUCCESS || response.success != true)
                {
                    //VCB tu choi huy (vi du hoa don da thanh toan) -> KHONG dat YCTT ve trang thai Huy
                    IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, MOS.MANAGER.HisTransReq.CheckQrStatus.VCBankProccesor.FormatCode(response)
                        + (response.success.HasValue ? " (success=" + response.success.Value.ToString().ToLower() + ")" : ""));
                    LogSystem.Error(string.Format("VCB huy QR: ngan hang tu choi huy. TRANS_REQ_CODE={0} code={1} message={2} subCode={3} subMessage={4} success={5}",
                        hisTransReq.TRANS_REQ_CODE, response.code, response.message, response.subCode, response.subMessage, response.success));
                    return false;
                }

                if (!string.IsNullOrWhiteSpace(response.checksum))
                {
                    string expected = VCBUtil.MakeChecksum(BankUtil.VCBAcqChecksumKey, response.code, response.message, request.requestId,
                        response.success.HasValue ? response.success.Value.ToString() : "", response.idQrCode);
                    if (!VCBUtil.IsChecksumMatch(expected, response.checksum))
                    {
                        //Ngan hang da xac nhan huy thanh cong nen chi canh bao, van cap nhat trang thai Huy phia HIS
                        LogSystem.Warn(string.Format("VCB huy QR: checksum phan hoi khong khop. TRANS_REQ_CODE={0} checksum={1} tinh lai={2}",
                            hisTransReq.TRANS_REQ_CODE, response.checksum, expected));
                    }
                }

                LogSystem.Info("VCB huy QR thanh cong. TRANS_REQ_CODE=" + hisTransReq.TRANS_REQ_CODE + " idQrCode=" + response.idQrCode);
            }
            catch (Exception ex)
            {
                param.HasException = true;
                LogSystem.Error(ex);
                // vCong 62522: trước đây không báo gì
                if (!this.HasIntegrationMessage())
                {
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex);
                }
                result = false;
            }
            return result;
        }

        private HisTransReqCFG.VCBConfigInfo GetConfig(QrPaymentCancelSDO tdo)
        {
            HisTransReqCFG.VCBConfigInfo cfg = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(tdo.BankConfig))
                {
                    cfg = Newtonsoft.Json.JsonConvert.DeserializeObject<HisTransReqCFG.VCBConfigInfo>(tdo.BankConfig);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
            }
            return VCBUtil.IsAcqHub(cfg) ? cfg : HisTransReqCFG.CONFIG_VCB_INFO;
        }

        /// <summary>
        /// checksum = MD5(requestId|mid|tid|partnerCode|billNumber|amount|paymentRef|checksumKey) theo mo ta muc 3.5.1.
        /// Luu y: code mau trong tai lieu khong co partnerCode -> can VCB xac nhan khi kiem thu.
        /// </summary>
        private VCBAcqCancelInvoiceTDO MakeData(HIS_TRANS_REQ hisTransReq, HisTransReqCFG.VCBConfigInfo cfg)
        {
            VCBAcqCancelInvoiceTDO request = new VCBAcqCancelInvoiceTDO();
            request.mid = !string.IsNullOrWhiteSpace(hisTransReq.MERCHANT_CODE) ? hisTransReq.MERCHANT_CODE : cfg.MID;
            request.tid = !string.IsNullOrWhiteSpace(hisTransReq.TERMINAL_ID) ? hisTransReq.TERMINAL_ID : cfg.TID;
            request.partnerCode = cfg.PartnerCode;
            request.billNumber = hisTransReq.TRANS_REQ_CODE;
            request.amount = VCBUtil.RoundAmount(hisTransReq.AMOUNT);
            request.paymentRef = hisTransReq.BANK_TRANS_CODE;
            request.requestId = Guid.NewGuid().ToString("N");
            request.auditData = VCBUtil.MakeAuditData(cfg);
            request.checksum = VCBUtil.MakeChecksum(BankUtil.VCBAcqChecksumKey,
                request.requestId, request.mid, request.tid, request.partnerCode, request.billNumber,
                VCBUtil.FormatAmount(request.amount), request.paymentRef);
            return request;
        }
    }
}
