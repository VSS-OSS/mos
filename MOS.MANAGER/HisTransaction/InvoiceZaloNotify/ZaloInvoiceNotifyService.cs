using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Integration.ZaloSms;
using MOS.Integration.ZaloSms.Gateway;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.ZaloGateway;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransaction.InvoiceZaloNotify
{
    /// <summary>
    /// Gửi tin Zalo ZNS thông báo hóa đơn điện tử cho bệnh nhân.
    /// Dùng lại thư viện MOS.Integration.ZaloSms (OneSMS/FNS/Zenify theo MOS.SMS.ZALO_ENABLE, chọn qua ZaloGatewayProvider).
    /// </summary>
    internal class ZaloInvoiceNotifyService : BusinessBase
    {
        private const string TEMPLATE_KEY_INVOICE = "INVOICE_NOTIFY";

        internal ZaloInvoiceNotifyService() : base() { }
        internal ZaloInvoiceNotifyService(CommonParam param) : base(param) { }

        internal SendInvoiceZaloResultSDO Send(SendInvoiceZaloSDO data)
        {
            SendInvoiceZaloResultSDO result = new SendInvoiceZaloResultSDO();
            IZaloMessageGateway gateway = null;
            try
            {
                int zaloMode = ZaloGatewayProvider.Mode;
                if (!ZaloGatewayProvider.IsEnabled(zaloMode))
                {
                    LogSystem.Warn("ZaloInvoiceNotifyService: ZALO_MODE=" + zaloMode + " (off). Skip.");
                    return Fail(result, "ZALO_OFF", "Tính năng gửi Zalo chưa được bật");
                }

                string credentialErrorCode, credentialErrorMessage;
                if (!ZaloGatewayProvider.TryValidateCredentials(zaloMode, out credentialErrorCode, out credentialErrorMessage))
                    return Fail(result, credentialErrorCode, credentialErrorMessage);

                string templateId = !string.IsNullOrWhiteSpace(data.TemplateId)
                    ? data.TemplateId
                    : SmsCFG.GetTemplateIdsKey(TEMPLATE_KEY_INVOICE);
                if (string.IsNullOrWhiteSpace(templateId))
                    return Fail(result, "MISSING_TEMPLATE", "Thiếu cấu hình template Zalo hóa đơn");

                if (data.TreatmentId <= 0)
                    return Fail(result, "NOT_FOUND", "Thiếu thông tin hồ sơ điều trị");

                HisTreatmentViewFilterQuery filter = new HisTreatmentViewFilterQuery();
                filter.IDs = new List<long> { data.TreatmentId };
                V_HIS_TREATMENT treatment = (new HisTreatmentGet().GetView(filter) ?? new List<V_HIS_TREATMENT>()).FirstOrDefault();
                if (treatment == null)
                    return Fail(result, "NOT_FOUND", "Không tìm thấy hồ sơ điều trị");

                string phone = !string.IsNullOrWhiteSpace(data.PhoneNumber)
                    ? data.PhoneNumber
                    : PickFirstNonEmpty(
                        treatment.TDL_PATIENT_MOBILE,           // ưu tiên di động bệnh nhân
                        treatment.TDL_PATIENT_PHONE,
                        treatment.TDL_PATIENT_RELATIVE_MOBILE,
                        treatment.TDL_PATIENT_RELATIVE_PHONE);
                if (string.IsNullOrWhiteSpace(phone))
                    return Fail(result, "MISSING_PHONE", "Bệnh nhân không có số điện thoại");
                result.Phone = phone;

                // Giá trị theo logical key. Chỉ các param được map trong MOS.SMS.ZALO_TEMPLATE_PARAMS mới được gửi.
                Dictionary<string, string> available = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                available["ho_ten"] = treatment.TDL_PATIENT_NAME ?? "";
                available["ma_dieu_tri"] = treatment.TREATMENT_CODE ?? "";
                available["ma_tra_cuu"] = data.TransactionCode ?? "";
                if (!string.IsNullOrWhiteSpace(data.LookupUrl))
                    available["link_tra_cuu"] = data.LookupUrl;

                ZaloGatewayProvider.WarnIfMissingParamMapping(zaloMode, SmsCFG.ZALO_TEMPLATE_PARAMS_INVOICE, "MOS.SMS.ZALO_TEMPLATE_PARAMS.INVOICE");
                Dictionary<string, string> templateData = BuildTemplateData(available);

                gateway = ZaloGatewayProvider.Create(zaloMode);
                SendMessageRequest req = new SendMessageRequest();
                req.PhoneNumber = phone;
                req.TemplateId = templateId;
                req.MessageType = MessageType.Zns;
                req.UseUnicode = true;
                req.TemplateData = templateData;

                SendMessageResponse resp = gateway.SendMessageAsync(req).Result;
                if (resp != null && resp.Success)
                {
                    result.IsSuccess = true;
                    LogSystem.Info(string.Format("ZaloInvoiceNotify OK. treatmentId={0}, phone={1}, msgId={2}", data.TreatmentId, phone, resp.Id));
                }
                else
                {
                    Fail(result, resp != null ? resp.ErrorCode : "NO_RESPONSE",
                                 resp != null ? resp.ErrorMessage : "Không nhận được phản hồi từ gateway");
                    LogSystem.Error(string.Format("ZaloInvoiceNotify FAIL. treatmentId={0}, code={1}, msg={2}",
                        data.TreatmentId, result.ErrorCode, result.ErrorMessage));
                }
            }
            catch (AggregateException agg)
            {
                Exception inner = agg.InnerException ?? agg;
                Fail(result, "EXCEPTION", inner.Message);
                LogSystem.Error("ZaloInvoiceNotifyService exception", inner);
            }
            catch (Exception ex)
            {
                Fail(result, "EXCEPTION", ex.Message);
                LogSystem.Error(ex);
            }
            finally
            {
                IDisposable disposable = gateway as IDisposable;
                if (disposable != null) disposable.Dispose();
            }
            return result;
        }

        private static SendInvoiceZaloResultSDO Fail(SendInvoiceZaloResultSDO r, string code, string msg)
        {
            r.IsSuccess = false;
            r.ErrorCode = code;
            r.ErrorMessage = msg;
            return r;
        }

        // Param mặc định gửi cho template hóa đơn khi CHƯA cấu hình MOS.SMS.ZALO_TEMPLATE_PARAMS.INVOICE.
        // Chỉ gửi đúng các param của mẫu (không gửi thừa để tránh sai schema ZNS).
        private static readonly string[] DEFAULT_INVOICE_KEYS = new string[] { "ho_ten", "ma_dieu_tri", "ma_tra_cuu" };

        private static Dictionary<string, string> BuildTemplateData(Dictionary<string, string> available)
        {
            Dictionary<string, string> templateData = new Dictionary<string, string>();
            // Dùng map RIÊNG của hóa đơn — KHÔNG dùng chung MOS.SMS.ZALO_TEMPLATE_PARAMS (đó là của tái khám).
            Dictionary<string, string> mapping = SmsCFG.ZALO_TEMPLATE_PARAMS_INVOICE;
            if (mapping != null && mapping.Count > 0)
            {
                // Có cấu hình: gửi đúng các param được map (logical => tên param thật của template hóa đơn).
                foreach (var kv in mapping)
                {
                    string val;
                    available.TryGetValue(kv.Key, out val);
                    templateData[kv.Value] = val ?? "";
                }
            }
            else
            {
                // Chưa cấu hình: gửi mặc định 3 param theo tên logical (khớp mẫu 604700), không gửi param thừa.
                foreach (var key in DEFAULT_INVOICE_KEYS)
                {
                    string val;
                    available.TryGetValue(key, out val);
                    templateData[key] = val ?? "";
                }
            }
            return templateData;
        }

        private static string PickFirstNonEmpty(params string[] candidates)
        {
            if (candidates == null) return null;
            foreach (var c in candidates)
                if (!string.IsNullOrWhiteSpace(c)) return c.Trim();
            return null;
        }
    }
}
