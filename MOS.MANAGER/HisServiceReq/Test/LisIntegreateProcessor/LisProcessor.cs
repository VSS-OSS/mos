using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base.IntegrationError;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Test.LisIntegreateProcessor
{
    class LisProcessor
    {
        public static bool RequestOrder(CommonParam param, OrderData data, ref List<string> messages)
        {
            ILisProcessor processor = LisFactory.GetProcessor(param);
            if (processor != null)
            {
                return processor.RequestOrder(data, ref messages);
            }
            return false;
        }

        public static bool DeleteOrder(CommonParam param, OrderData data, ref List<string> messages)
        {
            ILisProcessor processor = LisFactory.GetProcessor(param);
            if (processor != null)
            {
                return processor.DeleteOrder(data, ref messages);
            }
            return false;
        }

        public static bool UpdatePatientInfo(CommonParam param, HIS_PATIENT data, ref List<string> messages)
        {
            ILisProcessor processor = LisFactory.GetProcessor(param);
            if (processor != null)
            {
                return processor.UpdatePatientInfo(data, ref messages);
            }
            return false;
        }
    }

    /// <summary>
    /// vCong 62522: dựng thông báo lỗi đã phân loại nguồn khi MOS gọi hệ thống xét nghiệm (LIS Inventec, LIS Roche, LIS Labconn...).
    /// Dùng chung cho các lớp gửi chỉ định/hủy chỉ định/sinh barcode/cập nhật thông tin bệnh nhân sang LIS.
    /// </summary>
    internal static class LisIntegrationErrorHelper
    {
        internal static IntegrationPartner LisInventec
        {
            get { return IntegrationPartner.Lis("LIS Inventec"); }
        }

        internal static IntegrationPartner LisRoche
        {
            get { return IntegrationPartner.Lis("LIS Roche"); }
        }

        internal static IntegrationPartner LisLabconn
        {
            get { return IntegrationPartner.Lis("LIS Labconn"); }
        }

        /// <summary>Ghép địa chỉ gốc với đường dẫn API để hiện trong thông báo.</summary>
        internal static string JoinUrl(string baseUri, string api)
        {
            if (String.IsNullOrWhiteSpace(baseUri)) return api;
            if (String.IsNullOrWhiteSpace(api)) return baseUri;
            return baseUri.TrimEnd('/') + "/" + api.TrimStart('/');
        }

        /// <summary>
        /// Exception khi gọi API qua ApiConsumer (Inventec.Common.WebApiClient) → exception đã gắn nguồn lỗi.
        /// ApiConsumer ném ApiException chỉ mang mã HTTP (không kèm nội dung) nên lấy mã từ StatusCode;
        /// lỗi mạng/timeout/SSL, dữ liệu trả về sai định dạng... để IntegrationHttpError.WrapCall phân loại.
        /// </summary>
        internal static Exception WrapApiCall(Exception ex, IntegrationPartner partner, string url)
        {
            Inventec.Common.WebApiClient.ApiException apiEx = IntegrationErrorClassifier.Flatten(ex)
                .OfType<Inventec.Common.WebApiClient.ApiException>()
                .FirstOrDefault();
            if (apiEx != null)
            {
                return IntegrationHttpError.FromStatus(partner, url, (int)apiEx.StatusCode, apiEx.StatusCode.ToString(), null);
            }
            return IntegrationHttpError.WrapCall(ex, partner, url);
        }

        /// <summary>Thông báo đầy đủ cho lỗi phát sinh trong lúc gọi API của LIS.</summary>
        internal static string FromCallException(Exception ex, IntegrationPartner partner, string url, string headline)
        {
            return IntegrationErrorMessage.FromException(WrapApiCall(ex, partner, url), partner, null, headline);
        }

        /// <summary>
        /// Thông báo khi API của LIS (chuẩn ApiResultObject) trả về không thành công:
        /// null → không nhận được phản hồi; có Param.Messages/BugCodes → nguyên văn lỗi phía LIS.
        /// </summary>
        internal static string FromApiResult<T>(ApiResultObject<T> ro, IntegrationPartner partner, string headline)
        {
            if (ro == null)
            {
                return NoResponse(partner, headline);
            }
            string apiMessage = GetApiMessage(ro.Param);
            if (String.IsNullOrWhiteSpace(apiMessage))
            {
                return IntegrationErrorMessage.Build(ErrorSource.Partner, partner, headline,
                    IntegrationErrorMessage.GetName(partner) + " báo xử lý không thành công nhưng không trả về mô tả lỗi");
            }
            return IntegrationErrorMessage.PartnerError(partner, apiMessage, headline);
        }

        /// <summary>Không nhận được phản hồi (kết quả null) từ LIS.</summary>
        internal static string NoResponse(IntegrationPartner partner, string headline)
        {
            string summary = "Không nhận được phản hồi từ " + IntegrationErrorMessage.GetName(partner);
            return IntegrationErrorMessage.Build(ErrorSource.Connection, partner,
                String.IsNullOrWhiteSpace(headline) ? summary : headline.Trim().TrimEnd('.') + ": " + summary, null);
        }

        /// <summary>Nối nội dung lỗi LIS trả về (Param.Messages + mã lỗi BugCodes) thành 1 chuỗi để đưa vào phần "Chi tiết".</summary>
        internal static string GetApiMessage(CommonParam lisParam)
        {
            if (lisParam == null) return null;
            string msg = lisParam.Messages != null
                ? String.Join("; ", lisParam.Messages.Where(o => !String.IsNullOrWhiteSpace(o)).Distinct())
                : "";
            if (lisParam.BugCodes != null)
            {
                List<string> codes = lisParam.BugCodes.Where(o => !String.IsNullOrWhiteSpace(o)).Distinct().ToList();
                if (codes.Count > 0)
                {
                    string codeText = "Mã lỗi " + String.Join(", ", codes);
                    msg = String.IsNullOrWhiteSpace(msg) ? codeText : msg + " (" + codeText + ")";
                }
            }
            return msg;
        }
    }
}
