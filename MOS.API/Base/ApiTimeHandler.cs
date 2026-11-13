using Inventec.Common.Logging;
using System;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Routing;

namespace MOS.API.Base
{
    /// <summary>
    /// Đo thời gian xử lý của TẤT CẢ api (gồm cả thời gian serialize dữ liệu trả về client).
    /// Chỉ ghi log những request chậm hơn ngưỡng cấu hình, ghi ra file riêng Logs\LogTime.txt
    /// để không lẫn với LogSystem.txt.
    ///
    /// Cấu hình trong Web.config (appSettings):
    ///   MOS.API.LogTime.Enable          1 = bật, 0 = tắt (mặc định 1)
    ///   MOS.API.LogTime.SlowSeconds     ngưỡng chậm, tính bằng GIÂY, cho phép số thập phân (mặc định 3)
    ///   MOS.API.LogTime.LogQueryString  1 = ghi kèm query string, 0 = chỉ ghi đường dẫn (mặc định 0)
    ///   MOS.API.LogTime.ResponseHeader  1 = trả thời gian xử lý về client qua header X-Api-Time-Ms (mặc định 0)
    /// </summary>
    public class ApiTimeHandler : DelegatingHandler
    {
        //Đọc cấu hình một lần: sửa Web.config thì IIS tự recycle app pool nên không cần đọc lại mỗi request
        private static readonly bool enable = ReadBool("MOS.API.LogTime.Enable", true);
        private static readonly bool logQueryString = ReadBool("MOS.API.LogTime.LogQueryString", false);
        private static readonly bool responseHeader = ReadBool("MOS.API.LogTime.ResponseHeader", false);
        private static readonly long slowMilliseconds = ReadSlowMilliseconds();

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (!enable)
            {
                return await base.SendAsync(request, cancellationToken);
            }

            Stopwatch watch = Stopwatch.StartNew();
            HttpResponseMessage response = null;
            try
            {
                response = await base.SendAsync(request, cancellationToken);
                return response;
            }
            finally
            {
                watch.Stop();
                try
                {
                    if (response != null && responseHeader)
                    {
                        response.Headers.TryAddWithoutValidation("X-Api-Time-Ms",
                            watch.ElapsedMilliseconds.ToString(CultureInfo.InvariantCulture));
                    }

                    if (watch.ElapsedMilliseconds >= slowMilliseconds)
                    {
                        WriteSlowLog(request, response, watch.ElapsedMilliseconds);
                    }
                }
                catch (Exception ex)
                {
                    //Việc ghi log không được phép làm hỏng request
                    LogSystem.Warn(ex);
                }
            }
        }

        /// <summary>
        /// Ghi một dòng log cho request chậm. Định dạng dạng key=value để dễ grep và dễ đổ ra Excel.
        /// </summary>
        private static void WriteSlowLog(HttpRequestMessage request, HttpResponseMessage response, long elapsedMilliseconds)
        {
            string controller = string.Empty;
            string action = string.Empty;
            IHttpRouteData routeData = request.GetRouteData();
            if (routeData != null)
            {
                object value;
                if (routeData.Values.TryGetValue("controller", out value) && value != null)
                {
                    controller = value.ToString();
                }
                if (routeData.Values.TryGetValue("action", out value) && value != null)
                {
                    action = value.ToString();
                }
            }

            //Token có thể đã hết hiệu lực hoặc ngữ cảnh không còn, không để việc lấy tên đăng nhập chặn log
            string loginName = string.Empty;
            try
            {
                loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
            }
            catch
            {
            }

            string status = response != null
                ? ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture)
                : "no-response";

            string bytes = string.Empty;
            if (response != null && response.Content != null && response.Content.Headers.ContentLength.HasValue)
            {
                bytes = response.Content.Headers.ContentLength.Value.ToString(CultureInfo.InvariantCulture);
            }

            //Query string của MOS thường chứa param base64 có dữ liệu bệnh nhân => mặc định không ghi
            string url = logQueryString ? request.RequestUri.PathAndQuery : request.RequestUri.AbsolutePath;

            LogTime.Warn(string.Format(CultureInfo.InvariantCulture,
                "SLOW seconds={0:0.000} ms={1} method={2} url={3} controller={4} action={5} status={6} bytes={7} user={8}",
                elapsedMilliseconds / 1000d,
                elapsedMilliseconds,
                request.Method.Method,
                url,
                controller,
                action,
                status,
                bytes,
                loginName));
        }

        private static bool ReadBool(string key, bool defaultValue)
        {
            string value = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrWhiteSpace(value))
            {
                return defaultValue;
            }
            value = value.Trim();
            return value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Đọc ngưỡng chậm theo GIÂY từ cấu hình rồi đổi sang miligiây.
        /// </summary>
        private static long ReadSlowMilliseconds()
        {
            const double defaultSeconds = 3d;
            double seconds = defaultSeconds;

            string value = ConfigurationManager.AppSettings["MOS.API.LogTime.SlowSeconds"];
            if (!string.IsNullOrWhiteSpace(value))
            {
                //Chuẩn hóa dấu thập phân về "." để cấu hình "2,5" hay "2.5" đều đọc đúng
                //trên máy chủ đặt locale vi-VN
                double parsed;
                if (double.TryParse(value.Trim().Replace(',', '.'), NumberStyles.Float,
                        CultureInfo.InvariantCulture, out parsed) && parsed > 0)
                {
                    seconds = parsed;
                }
                else
                {
                    LogSystem.Warn("MOS.API.LogTime.SlowSeconds không hợp lệ: " + value
                        + ". Dùng mặc định " + defaultSeconds + " giây.");
                }
            }

            return (long)(seconds * 1000d);
        }
    }
}
