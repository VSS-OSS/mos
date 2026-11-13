using MOS.BankHub.Helpers;
using MOS.BankHub.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.BankHub.Services
{
    /// <summary>
    /// Service gọi các API chuyển tiền đơn trên BankHub (MB Bank).
    /// Bao gồm:
    ///   1. Lấy tên người thụ hưởng  (GetBenName)
    ///   2. Tạo giao dịch chuyển tiền đơn (MakeTransfer)
    ///   3. Truy vấn kết quả giao dịch    (QueryTransferResult)
    /// </summary>
    public class BankHubService
    {
        private readonly BankHubConfig _config;

        /// <summary>
        /// Khởi tạo BankHubService
        /// </summary>
        /// <param name="config">Cấu hình kết nối (BaseUrl, AccessToken, Timeout)</param>
        public BankHubService(BankHubConfig config)
        {
            if (config == null)
                throw new ArgumentNullException("config", "BankHubConfig không được null");

            if (string.IsNullOrEmpty(config.BaseUrl))
                throw new ArgumentException("BaseUrl không được rỗng", "config");

            if (string.IsNullOrEmpty(config.AccessToken))
                throw new ArgumentException("AccessToken không được rỗng", "config");

            _config = config;
        }

        // =============================================
        // 1. API LẤY TÊN NGƯỜI THỤ HƯỞNG
        // =============================================

        /// <summary>
        /// Lấy tên người thụ hưởng trong MB và qua Napas.
        /// POST /bank-hub/money-transfer/v1.0/get-ben-name
        /// </summary>
        /// <param name="request">Thông tin tài khoản cần tra cứu</param>
        /// <param name="transactionId">UUID/GUID để check trùng giao dịch (khuyến nghị UUID)</param>
        /// <param name="clientMessageId">Id giao dịch từ client (optional, khuyến nghị UUID)</param>
        /// <returns>Tên tài khoản thụ hưởng</returns>
        /// <exception cref="ArgumentNullException">Khi request null</exception>
        /// <exception cref="ArgumentException">Khi thiếu tham số bắt buộc</exception>
        /// <exception cref="BankHubException">Khi lỗi kết nối HTTP</exception>
        public GetBenNameResponse GetBenName(
            GetBenNameRequest request,
            string transactionId,
            string clientMessageId = null)
        {
            if (request == null)
                throw new ArgumentNullException("request");

            ValidateRequired("accountNumber", request.accountNumber);
            ValidateRequired("accountType", request.accountType);
            ValidateRequired("bankCode", request.bankCode);
            ValidateRequired("transactionId", transactionId);

            string url = _config.GetBenNameUrl();
            string body = JsonHelper.Serialize(request);
            string responseJson = HttpHelper.PostJson(url, body, _config, transactionId, clientMessageId);

            Inventec.Common.Logging.LogSystem.Info("responseJson: " + responseJson);
            return Deserialize<GetBenNameResponse>(responseJson);
        }

        /// <summary>
        /// Overload tiện lợi - tự tạo transactionId bằng Guid
        /// </summary>
        public GetBenNameResponse GetBenName(GetBenNameRequest request)
        {
            return GetBenName(request, Guid.NewGuid().ToString());
        }

        // =============================================
        // 2. API TẠO GIAO DỊCH CHUYỂN TIỀN ĐƠN
        // =============================================

        /// <summary>
        /// Tạo giao dịch chuyển tiền đơn trong và ngoài MB đến số tài khoản.
        /// POST /bank-hub/money-transfer/v1.0/make-transfer
        /// </summary>
        /// <param name="request">Thông tin giao dịch chuyển tiền</param>
        /// <param name="transactionId">UUID/GUID để check trùng giao dịch (khuyến nghị UUID)</param>
        /// <param name="clientMessageId">Id giao dịch từ client (optional, khuyến nghị UUID)</param>
        /// <returns>Kết quả tạo giao dịch bao gồm refNo, fee, transType...</returns>
        /// <exception cref="ArgumentNullException">Khi request null</exception>
        /// <exception cref="ArgumentException">Khi thiếu tham số bắt buộc hoặc vượt maxlength</exception>
        /// <exception cref="BankHubException">Khi lỗi kết nối HTTP</exception>
        public MakeTransferResponse MakeTransfer(
            MakeTransferRequest request,
            string transactionId,
            string clientMessageId = null)
        {
            if (request == null)
                throw new ArgumentNullException("request");

            ValidateRequired("sourceAccount", request.sourceAccount);
            ValidateMaxLength("sourceAccount", request.sourceAccount, 34);

            if (request.amount <= 0)
                throw new ArgumentException("amount phải lớn hơn 0");
            if (request.amount > 99999999999999L)
                throw new ArgumentException("amount vượt quá giá trị tối đa (99,999,999,999,999)");

            ValidateRequired("benBankCode", request.benBankCode);
            ValidateRequired("benAccount", request.benAccount);
            ValidateMaxLength("benAccount", request.benAccount, 34);
            ValidateRequired("benName", request.benName);
            ValidateMaxLength("benName", request.benName, 140);
            ValidateRequired("benAccountType", request.benAccountType);
            ValidateRequired("description", request.description);
            ValidateMaxLength("description", request.description, 200);

            if (request.feeType != 1 && request.feeType != 2)
                throw new ArgumentException("feeType phải là 1 (người chuyển) hoặc 2 (người nhận)");

            if (!string.IsNullOrEmpty(request.transType))
            {
                if (request.transType != "FAST" &&
                    request.transType != "INHOUSE" &&
                    request.transType != "IBPS")
                {
                    throw new ArgumentException("transType phải là FAST, INHOUSE hoặc IBPS");
                }
            }

            ValidateRequired("transactionId", transactionId);

            string url = _config.MakeTransferUrl();
            string body = JsonHelper.Serialize(request);
            string responseJson = HttpHelper.PostJson(url, body, _config, transactionId, clientMessageId);

            return Deserialize<MakeTransferResponse>(responseJson);
        }

        /// <summary>
        /// Overload tiện lợi - tự tạo transactionId bằng Guid
        /// </summary>
        public MakeTransferResponse MakeTransfer(MakeTransferRequest request)
        {
            return MakeTransfer(request, Guid.NewGuid().ToString());
        }

        // =============================================
        // 3. API TRUY VẤN KẾT QUẢ GIAO DỊCH
        // =============================================

        /// <summary>
        /// Truy vấn kết quả giao dịch chuyển khoản đơn theo refNo.
        /// POST /bank-hub/money-transfer/v1.0/query-result-transfer
        /// </summary>
        /// <param name="request">Số tham chiếu giao dịch (refNo từ MakeTransfer)</param>
        /// <param name="transactionId">UUID/GUID để check trùng giao dịch</param>
        /// <param name="clientMessageId">Id giao dịch từ client (optional)</param>
        /// <returns>Trạng thái và chi tiết giao dịch</returns>
        public QueryTransferResultResponse QueryTransferResult(
            QueryTransferResultRequest request,
            string transactionId,
            string clientMessageId = null)
        {
            if (request == null)
                throw new ArgumentNullException("request");

            ValidateRequired("refNo", request.refNo);
            ValidateRequired("transactionId", transactionId);
            Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("QueryTransferResult: ", request));

            string url = _config.QueryResultUrl();
            string body = JsonHelper.Serialize(request);
            string responseJson = HttpHelper.PostJson(url, body, _config, transactionId, clientMessageId);
            Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("responseJson: ", responseJson));
            return Deserialize<QueryTransferResultResponse>(responseJson);
        }

        /// <summary>
        /// Overload tiện lợi - truy vấn chỉ cần refNo, tự tạo transactionId
        /// </summary>
        public QueryTransferResultResponse QueryTransferResult(string refNo)
        {
            return QueryTransferResult(
                new QueryTransferResultRequest { refNo = refNo },
                Guid.NewGuid().ToString());
        }

        // =============================================
        // PRIVATE HELPERS
        // =============================================

        private T Deserialize<T>(string json) where T : class
        {
            try
            {
                return JsonHelper.Deserialize<T>(json);
            }
            catch (Exception ex)
            {
                throw new BankHubException(
                    "Không thể parse response JSON từ BankHub API. Response: " + json, ex);
            }
        }

        private void ValidateRequired(string fieldName, string value)
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException(string.Format("Trường '{0}' là bắt buộc và không được rỗng", fieldName));
        }

        private void ValidateMaxLength(string fieldName, string value, int maxLength)
        {
            if (value != null && value.Length > maxLength)
                throw new ArgumentException(
                    string.Format("Trường '{0}' vượt quá {1} ký tự (hiện tại: {2} ký tự)",
                        fieldName, maxLength, value.Length));
        }
    }
}
