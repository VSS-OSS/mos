using Inventec.Common.Logging;
using Inventec.Core;
using MOS.Integration.ZaloSms;
using MOS.Integration.ZaloSms.Gateway;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.ZaloGateway;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatment.AppointmentZaloReminder
{
    /// <summary>
    /// Lookup Zalo templates from the gateway that the current configuration points to.
    /// Used by the FE template-picker popup before sending appointment reminders.
    /// FE chỉ đọc param.Messages (không đọc HasException) và chỉ hiện Messages khi danh sách rỗng,
    /// nên mọi trường hợp không có mẫu đều phải trả danh sách rỗng kèm câu thông báo trong param.Messages.
    /// </summary>
    internal class GetZaloTemplatesProcessor : BusinessBase
    {
        internal GetZaloTemplatesProcessor() : base() { }
        internal GetZaloTemplatesProcessor(CommonParam param) : base(param) { }

        internal List<ZaloTemplateItemSDO> Run()
        {
            List<ZaloTemplateItemSDO> result = new List<ZaloTemplateItemSDO>();

            int zaloMode = ZaloGatewayProvider.Mode;
            if (!ZaloGatewayProvider.IsEnabled(zaloMode))
            {
                param.HasException = true;
                param.Messages.Add("Tính năng gửi Zalo nhắc tái khám chưa được bật");
                return result;
            }

            string credentialErrorCode, credentialErrorMessage;
            if (!ZaloGatewayProvider.TryValidateCredentials(zaloMode, out credentialErrorCode, out credentialErrorMessage))
            {
                param.HasException = true;
                param.Messages.Add(credentialErrorMessage);
                return result;
            }

            IZaloMessageGateway gateway = null;
            try
            {
                gateway = ZaloGatewayProvider.Create(zaloMode);
                GetTemplatesResponse resp = gateway.GetTemplatesAsync(null).Result;
                if (resp != null && resp.Templates != null)
                {
                    foreach (var t in resp.Templates)
                    {
                        result.Add(new ZaloTemplateItemSDO
                        {
                            // Zenify: mã mẫu dạng chuỗi (TemplateCode); OneSMS/FNS: mã số (TemplateId).
                            TemplateId = !string.IsNullOrWhiteSpace(t.TemplateCode) ? t.TemplateCode : t.TemplateId.ToString(),
                            TemplateName = t.Content,
                            Status = "ENABLE",
                            Quality = t.Quality ?? "",
                            PreviewContent = t.Param
                        });
                    }
                }

                if (result.Count == 0)
                {
                    string message = resp != null && !string.IsNullOrWhiteSpace(resp.Message)
                        ? resp.Message
                        : "Không lấy được danh sách mẫu tin Zalo từ " + ZaloGatewayProvider.GatewayName(zaloMode);
                    LogSystem.Warn("GetZaloTemplatesProcessor: " + message);
                    param.Messages.Add(message);
                }
            }
            catch (AggregateException agg)
            {
                Exception inner = agg.InnerException ?? agg;
                LogSystem.Error("GetZaloTemplatesProcessor", inner);
                param.HasException = true;
                param.Messages.Add(inner.Message);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                param.Messages.Add(ex.Message);
            }
            finally
            {
                IDisposable disposable = gateway as IDisposable;
                if (disposable != null) disposable.Dispose();
            }

            return result;
        }
    }
}
