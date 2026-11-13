using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.HisTransReq.MBB;
using MOS.SDO;
using MOS.TDO;
using System;
using System.Linq;

namespace MOS.MANAGER.HisTransReq.QrPayment.Cancel
{
    /// <summary>
    /// Huy ma QR MBBank (API DeleteQR - MB VietQR API Specification v1.15 muc 1.16).
    ///
    /// Luu y nghiep vu: neu MB tra ve 4320 (QRCode Id paid) nghia la ma QR DA DUOC THANH TOAN.
    /// Khi do KHONG duoc dat YCTT ve trang thai Huy.
    /// </summary>
    class MBBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("MB Bank");
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangHuyMaQRThatBai;

        internal MBBankProccesor(CommonParam param)
            : base(param)
        {
        }

        /// <summary>vCong 62522: lớp gọi API (MBBVietQrApiClient) đã đưa thông báo có nguồn lỗi vào param chưa.</summary>
        private bool HasIntegrationMessage()
        {
            return param.Messages != null && param.Messages.Any(o => IntegrationErrorMessage.IsBuilt(o));
        }

        /// <summary>
        /// vCong 62522: MBBVietQrApiClient chỉ cho biết mã HTTP gần nhất -> suy ra nguồn lỗi.
        /// </summary>
        private Exception MakeCallError(MBBVietQrApiClient client, string url, string action)
        {
            int http = client != null ? client.LastHttpStatus : 0;
            if (http == 0)
            {
                return IntegrationHttpError.NoResponse(PARTNER, action);
            }
            if (http < 200 || http >= 300)
            {
                return IntegrationHttpError.FromStatus(PARTNER, url, http, null, null);
            }
            return new IntegrationException(ErrorSource.Partner, PARTNER,
                string.Format("MB Bank ({0}) trả về HTTP {1} nhưng nội dung rỗng hoặc không đúng định dạng (xem log máy chủ 'MBB VietQR' cùng thời điểm)", url, http));
        }

        /// <summary>
        /// Luong thu ngan tat man hinh QR (client goi api/HisTransReq/QrPaymentCancel).
        /// </summary>
        internal bool Run(QrPaymentCancelSDO tdo, HIS_TRANS_REQ transReq)
        {
            if (!IsNotNull(tdo) || tdo.Bank != BankUtil.BANK_MBB_STR)
            {
                return true;
            }
            return this.Run(transReq);
        }

        /// <summary>
        /// Huy ma QR ben MBBank chi tu thong tin HIS_TRANS_REQ.
        ///
        /// Dung cho ca hai luong:
        ///   - Client goi thang api/HisTransReq/QrPaymentCancel.
        ///   - Client goi api/HisTransReq/Update de chuyen trang thai sang Huy; backend goi ngan hang
        ///     trong tien trinh nen (HisTransReqUpdate.ThreadProcessCallBank).
        ///
        /// qrCode lay tu QR_TEXT (= qr_info MB tra ve luc sinh ma). Chi khi QR_TEXT rong moi dung
        /// referenceLabelCode = ORDER_CODE (= order_reference luc sinh ma).
        /// </summary>
        internal bool Run(HIS_TRANS_REQ transReq)
        {
            try
            {
                //Chua sinh QR thi khong can goi ngan hang, chi cap nhat trang thai phia HIS
                if (!IsNotNull(transReq) || (string.IsNullOrWhiteSpace(transReq.QR_TEXT) && string.IsNullOrWhiteSpace(transReq.ORDER_CODE)))
                {
                    LogSystem.Info("MBB huy QR: YCTT chua co QR_TEXT/ORDER_CODE (chua sinh QR) nen bo qua goi ngan hang. HIS_TRANS_REQ.ID="
                        + (IsNotNull(transReq) ? transReq.ID.ToString() : "null"));
                    return true;
                }

                if (!MBBVietQrApiClient.IsConnectionConfigured())
                {
                    IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhKetNoiNganHang, PARTNER,
                        "Thiếu cấu hình kết nối hủy mã QR MB Bank trên máy chủ HIS (khóa MOS.MANAGER.MBbank.BaseURI, TokenUser, TokenPass, ApiUsername, ApiSecretKey trong Web.config)");
                    LogSystem.Error("MBB huy QR: thieu cau hinh ket noi (MOS.MANAGER.MBbank.BaseURI/TokenUser/TokenPass/ApiUsername/ApiSecretKey)");
                    return false;
                }

                //Chi gui MOT truong de tranh MB kiem tra cheo bi lech
                MBBDeleteQrRequestTDO request = new MBBDeleteQrRequestTDO();
                if (!string.IsNullOrWhiteSpace(transReq.QR_TEXT))
                {
                    request.qrCode = transReq.QR_TEXT;
                }
                else
                {
                    request.referenceLabelCode = transReq.ORDER_CODE;
                }

                MBBDeleteQrResultTDO deleteResult = null;
                MBBVietQrApiClient client = new MBBVietQrApiClient(param);
                if (!client.DeleteQr(request, transReq.TRANS_REQ_CODE, ref deleteResult))
                {
                    if (client.IsTokenFailed)
                    {
                        // vCong 62522: 400/401/403 = tài khoản lấy token cấu hình sai; còn lại theo lỗi client ghi lại (kết nối, phía ngân hàng...)
                        if (!this.HasIntegrationMessage())
                        {
                            Exception tokenError = client.LastError ?? this.MakeCallError(client, !string.IsNullOrWhiteSpace(BankUtil.MBBUrlToken) ? BankUtil.MBBUrlToken : BankUtil.MBB_URL_TOKEN_DEFAULT, "lấy token");
                            IntegrationException known = tokenError as IntegrationException;
                            if (known != null && (known.StatusCode == 400 || known.StatusCode == 401 || known.StatusCode == 403))
                            {
                                IntegrationErrorUtil.SetLoginError(param, LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, PARTNER, known.Message);
                            }
                            else
                            {
                                IntegrationErrorUtil.SetException(param, LibraryMessage.Message.Enum.HisTransReq_LayTokenThatBai, PARTNER, tokenError);
                            }
                        }
                        LogSystem.Error("MBB huy QR: lay token that bai. TRANS_REQ_CODE=" + transReq.TRANS_REQ_CODE);
                        return false;
                    }
                    if (!this.HasIntegrationMessage())
                    {
                        IntegrationErrorUtil.SetException(param, MSG, PARTNER, client.LastError
                            ?? this.MakeCallError(client, !string.IsNullOrWhiteSpace(BankUtil.MBBUrlDeleteQr) ? BankUtil.MBBUrlDeleteQr : BankUtil.MBB_URL_DELETE_QR_DEFAULT, "hủy mã QR"));
                    }
                    LogSystem.Error(string.Format("MBB huy QR: goi API DeleteQR that bai. StatusCode={0}, TRANS_REQ_CODE={1}",
                        client.LastHttpStatus, transReq.TRANS_REQ_CODE));
                    return false;
                }

                if (MBBVietQrApiClient.IsDeleteSuccess(deleteResult))
                {
                    LogSystem.Info(string.Format("MBB huy QR thanh cong. TRANS_REQ_CODE={0}, ORDER_CODE={1}",
                        transReq.TRANS_REQ_CODE, transReq.ORDER_CODE));
                    return true;
                }

                if (client.LastErrorCode == BankUtil.MBB_DELETE_QR__PAID)
                {
                    //Ma QR da duoc thanh toan -> khong duoc huy
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_GiaoDichDaThanhToanThanhCong, param.LanguageCode);
                    LogSystem.Error(string.Format(
                        "MBB huy QR: ngan hang tu choi huy (4320) - ma QR da duoc thanh toan. Can kiem tra trang thai. TRANS_REQ_CODE={0}, ORDER_CODE={1}",
                        transReq.TRANS_REQ_CODE, transReq.ORDER_CODE));
                    return false;
                }

                if (client.LastErrorCode == BankUtil.MBB_DELETE_QR__NOT_FOUND)
                {
                    //Ngan hang khong con ma QR -> coi nhu da huy, cho phep HIS dong YCTT
                    LogSystem.Warn(string.Format(
                        "MBB huy QR: ngan hang bao khong tim thay ma QR (4319), coi nhu da huy. TRANS_REQ_CODE={0}, ORDER_CODE={1}",
                        transReq.TRANS_REQ_CODE, transReq.ORDER_CODE));
                    return true;
                }

                // vCong 62522: nêu rõ MB Bank từ chối hủy (mã + mô tả của ngân hàng)
                if (!this.HasIntegrationMessage())
                {
                    IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, string.Format("Mã {0}: {1}{2}", client.LastErrorCode, client.LastErrorDesc,
                        client.LastHttpStatus >= 300 ? " (HTTP " + client.LastHttpStatus + ")" : ""));
                }
                LogSystem.Error(string.Format(
                    "MBB huy QR: ngan hang khong huy duoc ma QR. errorCode={0} errorDesc={1} TRANS_REQ_CODE={2}",
                    client.LastErrorCode, client.LastErrorDesc, transReq.TRANS_REQ_CODE));
                return false;
            }
            catch (Exception ex)
            {
                param.HasException = true;
                if (!this.HasIntegrationMessage())
                {
                    IntegrationErrorUtil.SetException(param, MSG, PARTNER, ex);
                }
                LogSystem.Error(ex);
                return false;
            }
        }
    }
}
