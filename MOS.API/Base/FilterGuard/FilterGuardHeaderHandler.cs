using Inventec.Common.Logging;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace MOS.API.Base.FilterGuard
{
    /// <summary>
    /// Gắn header <c>X-MOS-Filter-Guard</c> cho các request bị guard đánh dấu là thiếu điều kiện lọc.
    ///
    ///   X-MOS-Filter-Guard: warn      - mode Warn: vẫn trả dữ liệu như cũ, chỉ báo để client biết mà sửa
    ///   X-MOS-Filter-Guard: blocked   - mode Enforce: đã chặn, Data trả về là danh sách rỗng
    ///
    /// Đặt ở message handler chứ không ở ActionFilter vì khi action trả về IHttpActionResult thì tại
    /// thời điểm OnActionExecuted response CHƯA được tạo. Handler bọc cả pipeline nên đọc lại được
    /// <c>Request.Properties</c> mà <see cref="ApiParamFilter"/> đã ghi ở lượt đi.
    /// </summary>
    public class FilterGuardHeaderHandler : DelegatingHandler
    {
        /// <summary>
        /// Chạy tiếp pipeline rồi gắn header nếu request đã bị guard đánh dấu.
        /// </summary>
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
            try
            {
                object value;
                if (response != null
                    && request.Properties.TryGetValue(GetFilterGuard.RequestPropertyKey, out value))
                {
                    GuardResult result = value as GuardResult;
                    if (result != null && result.NoFilter)
                    {
                        response.Headers.TryAddWithoutValidation(
                            GetFilterGuard.ResponseHeaderName,
                            result.Blocked ? "blocked" : "warn");
                    }
                }
            }
            catch (Exception ex)
            {
                //Gắn header lỗi thì bỏ qua, không được phép làm hỏng response
                LogSystem.Warn(ex);
            }
            return response;
        }
    }
}
