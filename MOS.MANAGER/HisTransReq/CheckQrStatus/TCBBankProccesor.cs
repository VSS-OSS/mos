using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.MANAGER.HisTransReq.TCB;
using MOS.TDO;
using System;
using System.Linq;

namespace MOS.MANAGER.HisTransReq.CheckQrStatus
{
    /// <summary>
    /// Chu dong truy van trang thai giao dich Techcombank khi thu ngan bam "Kiem tra trang thai"
    /// (API 4.5 Inquiry transaction).
    ///
    /// Day la luoi an toan bat buoc: callback la HTTP mot chieu, co the mat do mang/firewall.
    /// </summary>
    class TCBBankProccesor : BusinessBase
    {
        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Bank("Techcombank");
        private const string HEADLINE = "Kiểm tra trạng thái giao dịch Techcombank thất bại";

        internal TCBBankProccesor(CommonParam param)
            : base(param)
        {
        }

        /// <summary>vCong 62522: lớp gọi API (TCBApiClient) đã đưa thông báo có nguồn lỗi vào param chưa.</summary>
        private bool HasIntegrationMessage()
        {
            return param.Messages != null && param.Messages.Any(o => IntegrationErrorMessage.IsBuilt(o));
        }

        /// <summary>vCong 62522: đưa thông báo đã phân loại nguồn lỗi vào param (bỏ qua nếu đã có).</summary>
        private void Report(string message)
        {
            if (!this.HasIntegrationMessage())
            {
                IntegrationErrorUtil.Add(param, message);
            }
        }

        internal bool Run(HIS_TRANS_REQ tranReq, ref HIS_TRANS_REQ dataUpdate, ref TCBInquiryResultTDO response)
        {
            try
            {
                if (!IsNotNull(tranReq))
                {
                    LogSystem.Error("TCB kiem tra trang thai: khong co thong tin yeu cau thanh toan");
                    return false;
                }

                if (string.IsNullOrWhiteSpace(tranReq.REQUEST_ID))
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongHopLe, param.LanguageCode);
                    LogSystem.Error("TCB kiem tra trang thai: YCTT thieu REQUEST_ID (transaction_log_id), co the QR chua duoc sinh. HIS_TRANS_REQ.ID=" + tranReq.ID);
                    return false;
                }

                if (!TCBUtil.IsConnectionConfigured())
                {
                    IntegrationErrorUtil.SetConfigError(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhKetNoiNganHang, PARTNER,
                        "Thiếu cấu hình kết nối Techcombank trên máy chủ HIS (khóa MOS.MANAGER.TCB.BaseURI, ClientId, ClientSecret, PrivateKeyPath, PublicKeyPath trong Web.config, file khóa PEM phải tồn tại)");
                    LogSystem.Error("TCB kiem tra trang thai: thieu cau hinh ket noi");
                    return false;
                }

                TCBInquiryRequestTDO request = new TCBInquiryRequestTDO
                {
                    transaction_log_id = tranReq.REQUEST_ID
                };

                TCBApiClient client = new TCBApiClient(param);
                if (!client.Inquiry(request, ref response) || !IsNotNull(response))
                {
                    // vCong 62522: trước đây báo nhầm "Gọi ngân hàng sinh mã QR thất bại"
                    if (client.LastErrorReported)
                    {
                        // TCBApiClient đã tự báo (lấy token thất bại)
                    }
                    else if (client.LastError != null)
                    {
                        this.Report(IntegrationErrorMessage.FromException(client.LastError, TCBApiClient.PARTNER, null, HEADLINE));
                    }
                    else if (client.LastMetaCode != 0 && client.LastMetaCode != BankUtil.TCB_CODE_SUCCESS)
                    {
                        this.Report(IntegrationErrorMessage.PartnerError(PARTNER, string.Format("Mã {0}: {1}", client.LastMetaCode, client.LastMetaMessage), HEADLINE));
                    }
                    else if (client.LastMetaCode == BankUtil.TCB_CODE_SUCCESS)
                    {
                        this.Report(IntegrationErrorMessage.Build(ErrorSource.Partner, PARTNER, HEADLINE + ": Techcombank báo thành công nhưng thiếu dữ liệu, chữ ký không hợp lệ hoặc không giải mã được",
                            "xem log máy chủ 'TCB:' cùng thời điểm"));
                    }
                    else
                    {
                        this.Report(IntegrationErrorMessage.Build(ErrorSource.Connection, PARTNER, HEADLINE + ": không nhận được phản hồi hợp lệ từ Techcombank",
                            "lỗi kết nối/timeout, bị chặn IP, lấy token thất bại hoặc phản hồi không đọc được - xem log máy chủ 'TCB:' cùng thời điểm"));
                    }
                    LogSystem.Error(string.Format(
                        "TCB kiem tra trang thai: goi API Inquiry that bai. code={0} message={1} TRANS_REQ_CODE={2}",
                        client.LastMetaCode, client.LastMetaMessage, tranReq.TRANS_REQ_CODE));
                    return false;
                }

                LogSystem.Info(string.Format(
                    "TCB kiem tra trang thai: TRANS_REQ_CODE={0} status={1} tcb_status={2} ft_id={3} accounted_amount={4}",
                    tranReq.TRANS_REQ_CODE, response.transaction_status, response.tcb_transaction_status,
                    response.ft_id, response.accounted_amount));

                //Doi chieu order_id tra ve de chac chan dung giao dich
                if (!string.IsNullOrWhiteSpace(response.merchant_order_id)
                    && !string.IsNullOrWhiteSpace(tranReq.ORDER_CODE)
                    && response.merchant_order_id != tranReq.ORDER_CODE)
                {
                    LogSystem.Error(string.Format(
                        "TCB kiem tra trang thai: merchant_order_id khong khop. HIS='{0}', TCB='{1}'",
                        tranReq.ORDER_CODE, response.merchant_order_id));
                    this.Report(IntegrationErrorMessage.Build(ErrorSource.Partner, PARTNER, HEADLINE + ": mã đơn hàng Techcombank trả về không khớp yêu cầu thanh toán",
                        string.Format("HIS: {0}, Techcombank: {1}", tranReq.ORDER_CODE, response.merchant_order_id)));
                    return false;
                }

                //Luu ket qua truy van de tra soat, khong doi trang thai YCTT o day
                tranReq.BANK_QUERY_STATUS = response.transaction_status == BankUtil.TCB_STATUS_SUCCESS
                    ? BankUtil.Success
                    : BankUtil.Fail;
                tranReq.BANK_QUERY_AMOUNT = response.accounted_amount;
                tranReq.BANK_QUERY_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
                tranReq.BANK_QUERY_RESPONSE = TCBUtil.Truncate(Newtonsoft.Json.JsonConvert.SerializeObject(response), 3900);

                if (!string.IsNullOrWhiteSpace(response.ft_id))
                {
                    tranReq.BANK_TRANS_CODE = response.ft_id;
                }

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
    }
}
