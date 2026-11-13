using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Base.IntegrationError;
using MOS.MANAGER.HisBranch;
using MOS.MANAGER.HisCancelReason;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YTT.SDO;

namespace MOS.MANAGER.HisTransaction.Cancel.Epayment
{
    class HisTransactionCancelEpaymentProccessor: BusinessBase
    {
        public const string SUCCESS = "00";
        internal HisTransactionCancelEpaymentProccessor()
            : base()
        {

        }

        internal HisTransactionCancelEpaymentProccessor(CommonParam param)
            : base(param)
        {

        }

        /// <summary>
        /// Xu ly nghiep vu lien quan den hủy giao dịch qua hệ thống thẻ mà không cần cài đặt phần mềm The.desktop
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool Run(HisTransactionCancelSDO data, HIS_TRANSACTION raw, V_HIS_CASHIER_ROOM cashierRoom)
        {
            bool calling = false;
            try
            {
                HIS_BRANCH branch = new HisBranchGet().GetById(cashierRoom.BRANCH_ID);
                string hashKey = ConfigurationManager.AppSettings["Inventec.The.HashKey"];

                YttVoidHisCancelSDO input = new YttVoidHisCancelSDO();
                input.Amount = long.Parse(Math.Round(raw.AMOUNT, 0).ToString());
                input.VoidTransCode = raw.TIG_TRANSACTION_CODE;
                input.BranchCode = branch != null ? branch.THE_BRANCH_CODE : "";
                input.ClientTraceCode = Guid.NewGuid().ToString();
                if (data.CancelReasonId != null)
                {
                    HIS_CANCEL_REASON cancelReason = new HisCancelReasonGet().GetById(data.CancelReasonId.Value);
                    input.Reason = cancelReason != null ? cancelReason.CANCEL_REASON_NAME : "";
                }
                else
                {
                    input.Reason = data.CancelReason;
                }

                string dataHash = String.Join("|", new List<string>() { input.Amount.ToString(), input.BranchCode, input.Reason, input.VoidTransCode, input.ClientTraceCode });

                input.CheckSum = Inventec.Common.HashUtil.HashProcessor.HashSHA256(dataHash, hashKey);
                int messageCountBefore = param.Messages != null ? param.Messages.Count : 0;
                calling = true;
                YttVoidHisCancelResultSDO result = MOS.ApiConsumerManager.ApiConsumerStore.YttConsumer.Post<YttVoidHisCancelResultSDO>(true, "api/YttVoid/HisCancel", param, input);
                calling = false;
                if (result != null && result.ResultCode == SUCCESS)
                {
                    raw.TIG_VOID_CODE = result.TransCode;
                    raw.TIG_VOID_TIME = result.TransTime;
                }
                else if (result == null || result.ResultCode != SUCCESS)
                {
                    string yttResultCode = result != null ? result.ResultCode : "";
                    string yttResultDesc = result != null ? result.ResultDesc : "";

                    // vCong 62522: nêu rõ lỗi do hệ thống thẻ trả về hay không kết nối được (trước đây: "Giao dịch hệ thống thẻ thất bại ( - )")
                    if (result != null)
                    {
                        this.AddCardError(IntegrationErrorMessage.PartnerError(PARTNER, string.Format("Mã {0}: {1}", yttResultCode, yttResultDesc), HEADLINE));
                    }
                    else
                    {
                        // Lỗi hệ thống thẻ trả về (nếu có) đã được thư viện gọi API đưa nguyên văn vào param -> gom vào phần "Chi tiết"
                        List<string> rawMessages = param.Messages != null && param.Messages.Count > messageCountBefore
                            ? param.Messages.Skip(messageCountBefore).Where(o => !string.IsNullOrWhiteSpace(o) && !IntegrationErrorMessage.IsBuilt(o)).ToList()
                            : new List<string>();
                        string partnerMessages = rawMessages.Count > 0 ? string.Join("; ", rawMessages) : null;
                        foreach (string m in rawMessages)
                        {
                            param.Messages.Remove(m);
                        }
                        this.AddCardError(!string.IsNullOrWhiteSpace(partnerMessages)
                            ? IntegrationErrorMessage.PartnerError(PARTNER, partnerMessages, HEADLINE)
                            : IntegrationErrorMessage.Build(ErrorSource.Connection, PARTNER, HEADLINE + ": không nhận được phản hồi từ hệ thống thẻ (YTT)",
                                "kiểm tra địa chỉ Inventec.YttConsumer.Base.Uri trong cấu hình máy chủ HIS và dịch vụ hệ thống thẻ đang hoạt động"));
                    }
                    return false;
                }

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                if (calling)
                {
                    // vCong 62522: lỗi khi gọi hệ thống thẻ (mất mạng, timeout...) trước đây không báo gì
                    this.AddCardError(IntegrationErrorMessage.FromException(ex, PARTNER, null, HEADLINE));
                }
                return false;
            }
            return true;
        }

        private static readonly IntegrationPartner PARTNER = IntegrationPartner.Other("hệ thống thẻ (YTT)");
        private const string HEADLINE = "Hủy giao dịch trên hệ thống thẻ thất bại";

        /// <summary>
        /// vCong 62522: thông báo có nguồn lỗi; vẫn ghi MessageCode HisTransaction_GiaoDichHeThongTheThatBai
        /// (câu của enum có tham số {0} - {1} nên không dùng thẳng IntegrationErrorUtil).
        /// </summary>
        private void AddCardError(string message)
        {
            IntegrationErrorUtil.Add(param, message);
            if (param.MessageCodes == null) param.MessageCodes = new List<string>();
            string code = MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichHeThongTheThatBai.ToString();
            if (!param.MessageCodes.Contains(code)) param.MessageCodes.Add(code);
        }

    }
}
