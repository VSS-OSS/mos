using MOS.BankHub.Models;
using MOS.BankHub.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.BankHub
{
    /// <summary>
    /// <para>
    /// Entry point chính của thư viện BankHubClient.
    /// Cung cấp các phương thức gọi API chuyển tiền đơn trên MB BankHub.
    /// </para>
    ///
    /// <para><b>Khởi tạo nhanh (Sandbox):</b></para>
    /// <code>
    /// var client = new BankHubClient("your_access_token");
    /// </code>
    ///
    /// <para><b>Khởi tạo với cấu hình đầy đủ:</b></para>
    /// <code>
    /// var config = BankHubConfig.Sandbox("your_access_token");
    /// var client = new BankHubClient(config);
    /// </code>
    ///
    /// <para><b>Luồng nghiệp vụ chuyển tiền:</b></para>
    /// <code>
    /// // Bước 1: Lấy tên người thụ hưởng (khuyến nghị)
    /// var benInfo = client.GetBenName("0001564104383", "ACCOUNT", "MB");
    ///
    /// // Bước 2: Tạo giao dịch
    /// var transfer = client.MakeTransfer(request);
    ///
    /// // Bước 3: Truy vấn kết quả
    /// var result = client.QueryTransferResult(transfer.data.refNo);
    /// </code>
    /// </summary>
    public class BankHubApiClient
    {
        private readonly BankHubService _service;

        /// <summary>
        /// Khởi tạo với access token - dùng môi trường Sandbox mặc định
        /// </summary>
        /// <param name="accessToken">Bearer access token từ API xác thực OAuth</param>
        public BankHubApiClient(string baseUrl, string accessToken)
        {
            if (string.IsNullOrEmpty(accessToken))
                throw new ArgumentNullException("accessToken");

            _service = new BankHubService(BankHubConfig.Custom(baseUrl, accessToken));
        }

        /// <summary>
        /// Khởi tạo với cấu hình đầy đủ
        /// </summary>
        /// <param name="config">Cấu hình kết nối BankHub</param>
        public BankHubApiClient(BankHubConfig config)
        {
            _service = new BankHubService(config);
        }

        // =============================================
        // API 1: LẤY TÊN NGƯỜI THỤ HƯỞNG
        // =============================================

        /// <summary>
        /// Lấy tên người thụ hưởng từ MB hoặc Napas.
        /// </summary>
        /// <param name="accountNumber">Số tài khoản cần tra</param>
        /// <param name="accountType">Loại: ACCOUNT (tài khoản)</param>
        /// <param name="bankCode">Mã ngân hàng (VD: MB, VCB, DAB...)</param>
        /// <param name="transactionId">UUID để check trùng. Mặc định: tự tạo Guid</param>
        /// <param name="clientMessageId">Id client (optional)</param>
        public GetBenNameResponse GetBenName(
            string accountNumber,
            string accountType,
            string bankCode,
            string transactionId = null,
            string clientMessageId = null)
        {
            var request = new GetBenNameRequest
            {
                accountNumber = accountNumber,
                accountType = accountType,
                bankCode = bankCode
            };

            string txnId = string.IsNullOrEmpty(transactionId) ? Guid.NewGuid().ToString() : transactionId;
            string msgId = string.IsNullOrEmpty(clientMessageId) ? Guid.NewGuid().ToString() : clientMessageId;
            return _service.GetBenName(request, txnId, msgId);
        }

        /// <summary>
        /// Lấy tên người thụ hưởng với request object đầy đủ
        /// </summary>
        public GetBenNameResponse GetBenName(
            GetBenNameRequest request,
            string transactionId = null,
            string clientMessageId = null)
        {
            string txnId = string.IsNullOrEmpty(transactionId) ? Guid.NewGuid().ToString() : transactionId;
            string msgId = string.IsNullOrEmpty(clientMessageId) ? Guid.NewGuid().ToString() : clientMessageId;
            return _service.GetBenName(request, txnId, msgId);
        }

        // =============================================
        // API 2: TẠO GIAO DỊCH CHUYỂN TIỀN ĐƠN
        // =============================================

        /// <summary>
        /// Tạo giao dịch chuyển tiền đơn trong và ngoài MB.
        /// </summary>
        /// <param name="request">Thông tin giao dịch (sourceAccount, amount, benAccount, v.v.)</param>
        /// <param name="transactionId">UUID để check trùng. Mặc định: tự tạo Guid</param>
        /// <param name="clientMessageId">Id client (optional)</param>
        /// <returns>Kết quả bao gồm refNo (dùng để query), fee, transType</returns>
        public MakeTransferResponse MakeTransfer(
            MakeTransferRequest request,
            string transactionId = null,
            string clientMessageId = null)
        {
            string txnId = string.IsNullOrEmpty(transactionId) ? Guid.NewGuid().ToString() : transactionId;
            string msgId = string.IsNullOrEmpty(clientMessageId) ? Guid.NewGuid().ToString() : clientMessageId;
            return _service.MakeTransfer(request, txnId, msgId);
        }

        // =============================================
        // API 3: TRUY VẤN KẾT QUẢ GIAO DỊCH
        // =============================================

        /// <summary>
        /// Truy vấn kết quả giao dịch chuyển tiền theo refNo.
        /// </summary>
        /// <param name="refNo">Số tham chiếu từ kết quả MakeTransfer (data.refNo)</param>
        /// <param name="transactionId">UUID để check trùng. Mặc định: tự tạo Guid</param>
        /// <param name="clientMessageId">Id client (optional)</param>
        /// <returns>Trạng thái giao dịch: SUCCESS/FAIL/PENDING_APPROVAL/...</returns>
        public QueryTransferResultResponse QueryTransferResult(
            string refNo,
            string transactionId = null,
            string clientMessageId = null)
        {
            var request = new QueryTransferResultRequest { refNo = refNo };
            string txnId = string.IsNullOrEmpty(transactionId) ? Guid.NewGuid().ToString() : transactionId;
            string msgId = string.IsNullOrEmpty(clientMessageId) ? Guid.NewGuid().ToString() : clientMessageId;
            return _service.QueryTransferResult(request, txnId, msgId);
        }

        /// <summary>
        /// Truy vấn kết quả với request object
        /// </summary>
        public QueryTransferResultResponse QueryTransferResult(
            QueryTransferResultRequest request,
            string transactionId = null,
            string clientMessageId = null)
        {
            string txnId = string.IsNullOrEmpty(transactionId) ? Guid.NewGuid().ToString() : transactionId;
            string msgId = string.IsNullOrEmpty(clientMessageId) ? Guid.NewGuid().ToString() : clientMessageId;
            return _service.QueryTransferResult(request, txnId, msgId);
        }
    }
}
