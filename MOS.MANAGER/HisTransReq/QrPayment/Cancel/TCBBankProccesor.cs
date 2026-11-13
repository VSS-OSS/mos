using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.HisTransReq.TCB;
using MOS.SDO;
using MOS.TDO;
using System;
using System.Linq;

namespace MOS.MANAGER.HisTransReq.QrPayment.Cancel
{
    /// <summary>
    /// Huy ma QR Techcombank (API 4.4 Cancel transaction).
    ///
    /// Luu y nghiep vu (BR-13): neu TCB tra ve 4000010 (Transaction not allow cancel) nghia la
    /// giao dich DA PHAT SINH TIEN. Khi do KHONG duoc dat YCTT ve trang thai Huy.
    /// </summary>
    class TCBBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("Techcombank");
        private const MOS.LibraryMessage.Message.Enum MSG = MOS.LibraryMessage.Message.Enum.HisTransReq_GoiNganHangHuyMaQRThatBai;

        internal TCBBankProccesor(CommonParam param)
            : base(param)
        {
        }

        /// <summary>vCong 62522: lớp gọi API (TCBApiClient) đã đưa thông báo có nguồn lỗi vào param chưa.</summary>
        private bool HasIntegrationMessage()
        {
            return param.Messages != null && param.Messages.Any(o => IntegrationErrorMessage.IsBuilt(o));
        }

        /// <summary>
        /// Luong thu ngan bam huy tren man hinh QR (client goi api/HisTransReq/QrPaymentCancel).
        /// </summary>
        internal bool Run(QrPaymentCancelSDO tdo, HIS_TRANS_REQ transReq)
        {
            if (!IsNotNull(tdo) || tdo.Bank != BankUtil.BANK_TCB_STR)
            {
                return true;
            }
            return this.Run(transReq);
        }

        /// <summary>
        /// Huy ma QR ben Techcombank chi tu thong tin HIS_TRANS_REQ.
        ///
        /// Dung cho ca hai luong:
        ///   - Client goi thang api/HisTransReq/QrPaymentCancel.
        ///   - Client goi api/HisTransReq/Update de chuyen trang thai sang Huy; backend phat hien
        ///     va goi ngan hang trong tien trinh nen (HisTransReqUpdate.ThreadProcessCallBank),
        ///     giong cach da lam cho PVCB va VPBank.
        ///
        /// API cancel cua TCB chi can transaction_log_id nen khong phu thuoc BankConfig.
        /// </summary>
        internal bool Run(HIS_TRANS_REQ transReq)
        {
            try
            {
                //Chua sinh QR thi khong can goi ngan hang, chi cap nhat trang thai phia HIS
                if (!IsNotNull(transReq) || string.IsNullOrWhiteSpace(transReq.REQUEST_ID))
                {
                    LogSystem.Info("TCB huy QR: YCTT chua co transaction_log_id (chua sinh QR) nen bo qua goi ngan hang. HIS_TRANS_REQ.ID="
                        + (IsNotNull(transReq) ? transReq.ID.ToString() : "null"));
                    return true;
                }

                if (!TCBUtil.IsConnectionConfigured())
                {
                    IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhKetNoiNganHang, PARTNER,
                        "Thiếu cấu hình kết nối Techcombank trên máy chủ HIS (khóa MOS.MANAGER.TCB.BaseURI, ClientId, ClientSecret, PrivateKeyPath, PublicKeyPath trong Web.config, file khóa PEM phải tồn tại)");
                    LogSystem.Error("TCB huy QR: thieu cau hinh ket noi");
                    return false;
                }

                TCBCancelRequestTDO request = new TCBCancelRequestTDO
                {
                    transaction_log_id = transReq.REQUEST_ID,
                    //QrPaymentCancelSDO hien chua co truong ly do huy. Neu sau nay bo sung thi truyen vao day.
                    cancel_reason = TCBUtil.Truncate("Huy yeu cau thanh toan tren HIS", BankUtil.TCB_CANCEL_REASON_MAX_LENGTH)
                };

                TCBCancelResultTDO cancelResult = null;
                TCBApiClient client = new TCBApiClient(param);
                Inventec.Common.Logging.LogSystem.Info("TCB Call CANCEL QR Response TCBInitRequestTDO" + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => request), request));

                if (!client.Cancel(request, ref cancelResult))
                {
                    if (client.LastMetaCode == BankUtil.TCB_CODE_NOT_ALLOW_CANCEL)
                    {
                        //Giao dich da co tien vao -> khong duoc huy
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_GiaoDichDaThanhToanThanhCong, param.LanguageCode);
                        LogSystem.Error(string.Format(
                            "TCB huy QR: ngan hang tu choi huy (4000010) - giao dich da phat sinh tien. Can kiem tra trang thai. TRANS_REQ_CODE={0}, transaction_log_id={1}",
                            transReq.TRANS_REQ_CODE, transReq.REQUEST_ID));
                        return false;
                    }

                    if (client.LastMetaCode == BankUtil.TCB_CODE_MERCHANT_NOT_SUPPORT_CANCEL)
                    {
                        //Merchant khong duoc TCB bat tinh nang huy QR. Day la gioi han cau hinh phia
                        //ngan hang, HIS khong the khac phuc bang code. Van cho phep HIS huy YCTT cua minh,
                        //nhung ma QR se CON HIEU LUC ben TCB cho den khi het han theo order_duration.
                        LogSystem.Warn(string.Format(
                            "TCB huy QR: merchant KHONG duoc bat tinh nang huy QR (4002104). "
                            + "HIS van huy yeu cau thanh toan, nhung ma QR con song ben ngan hang den khi het han - "
                            + "benh nhan quet ma cu van co the chuyen tien. "
                            + "Can de nghi TCB bat chuc nang huy cho merchant. TRANS_REQ_CODE={0}, transaction_log_id={1}",
                            transReq.TRANS_REQ_CODE, transReq.REQUEST_ID));
                        return true;
                    }

                    if (client.LastMetaCode == BankUtil.TCB_CODE_TRANS_NOT_FOUND)
                    {
                        //Ngan hang khong con giao dich -> coi nhu da huy, cho phep HIS dong YCTT
                        LogSystem.Warn(string.Format(
                            "TCB huy QR: ngan hang bao khong tim thay giao dich (4040002), coi nhu da huy. TRANS_REQ_CODE={0}, transaction_log_id={1}",
                            transReq.TRANS_REQ_CODE, transReq.REQUEST_ID));
                        return true;
                    }

                    // vCong 62522: nêu rõ nguồn lỗi (mã lỗi Techcombank hoặc không nhận được phản hồi hợp lệ)
                    if (!client.LastErrorReported && !this.HasIntegrationMessage())
                    {
                        if (client.LastError != null)
                        {
                            IntegrationErrorUtil.SetException(param, MSG, TCBApiClient.PARTNER, client.LastError);
                        }
                        else if (client.LastMetaCode != 0 && client.LastMetaCode != BankUtil.TCB_CODE_SUCCESS)
                        {
                            IntegrationErrorUtil.SetPartnerError(param, MSG, PARTNER, string.Format("Mã {0}: {1}", client.LastMetaCode, client.LastMetaMessage));
                        }
                        else if (client.LastMetaCode == BankUtil.TCB_CODE_SUCCESS)
                        {
                            IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Partner, PARTNER,
                                "Techcombank báo thành công nhưng thiếu dữ liệu, chữ ký không hợp lệ hoặc không giải mã được (xem log máy chủ 'TCB:' cùng thời điểm)");
                        }
                        else
                        {
                            IntegrationErrorUtil.SetMessage(param, MSG, ErrorSource.Connection, PARTNER,
                                "Không nhận được phản hồi hợp lệ từ Techcombank: lỗi kết nối/timeout, bị chặn IP, lấy token thất bại hoặc phản hồi không đọc được (xem log máy chủ 'TCB:' cùng thời điểm)");
                        }
                    }
                    LogSystem.Error(string.Format(
                        "TCB huy QR: goi API Cancel that bai. code={0} message={1} TRANS_REQ_CODE={2}",
                        client.LastMetaCode, client.LastMetaMessage, transReq.TRANS_REQ_CODE));
                    return false;
                }

                LogSystem.Info(string.Format("TCB huy QR thanh cong. TRANS_REQ_CODE={0}, transaction_log_id={1}",
                    transReq.TRANS_REQ_CODE, transReq.REQUEST_ID));
                return true;
            }
            catch (Exception ex)
            {
                param.HasException = true;
                // vCong 62522: trước đây báo nhầm "Gọi ngân hàng sinh mã QR thất bại"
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
