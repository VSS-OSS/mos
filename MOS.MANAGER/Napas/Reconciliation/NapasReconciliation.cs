using Inventec.Common.DateTime;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisReceivingDetail;
using MOS.MANAGER.HisReceivingReport;
using MOS.MANAGER.Napas.NotifyBill;
using MOS.TDO;
using Newtonsoft.Json;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Napas.Reconciliation
{
    public class NapasReconciliation : BusinessBase
    {
        public NapasReconciliation() : base() {}
        public NapasReconciliation(CommonParam param) : base(param) {}
        internal NapasReconciliationResponseTDO Run(NapasReconciliationRequestTDO data)
        {
            NapasReconciliationResponseTDO result = new NapasReconciliationResponseTDO();
            try
            {
                Inventec.Common.Logging.LogSystem.Info("[Reconciliation Request] " + JsonConvert.SerializeObject(data));
                bool valid = true;
                NapasReconciliationCheck check = new NapasReconciliationCheck(param);
                string messageCode = null;
                string messageName = null;
                valid = valid && check.VerifySignature(data.payload, data.header.Signature, ref messageCode, ref messageName);
                Inventec.Common.Logging.LogSystem.Info(string.Format("[VerifySignature] valid={0}, code={1}, name={2}", valid, messageCode, messageName));
                if (!valid)
                {
                    result.code = BankUtil.STATUS_CODE_FAIL;
                    result.message = "Chữ ký số không hợp lệ.";
                    Inventec.Common.Logging.LogSystem.Info("[Reconciliation Response] " + JsonConvert.SerializeObject(result));
                    return result;
                }

                DateTime dt;
                long? beginDate = DateTime.TryParse(data.payload.beginDate, out dt)
                    ? (long?)long.Parse(dt.ToString("yyyyMMddHHmmss"))
                    : null;

                long? endDate = DateTime.TryParse(data.payload.endDate, out dt)
                    ? (long?)long.Parse(dt.ToString("yyyyMMddHHmmss"))
                    : null;

                long? creationDateTime = DateTime.TryParse(data.payload.creationDateTime, out dt)
                    ? (long?)long.Parse(dt.ToString("yyyyMMddHHmmss"))
                    : null;

                HIS_RECEIVING_REPORT report = new HIS_RECEIVING_REPORT()
                {
                    BEGIN_DATE = beginDate,
                    END_DATE = endDate,
                    RECEIVING_REPORT = data.payload.receivingReport,
                    REPORT_ID = data.payload.reportId,
                    CREATION_DATETIME = creationDateTime,
                    PAGE_NUMBER = data.payload.pageNumber,
                    TOTAL_PAGE = data.payload.totalPage
                };

                Inventec.Common.Logging.LogSystem.Info("[Reconciliation Report] " + JsonConvert.SerializeObject(report));
                var createResult = new HisReceivingReportManager(param).Create(report);
                Inventec.Common.Logging.LogSystem.Info(string.Format("[Create Report Result] {0}", JsonConvert.SerializeObject(createResult)));
                if (createResult == null || !createResult.Success || createResult.Data == null)
                {
                    result.code = "ERROR_DB_REPORT";
                    result.message = "Không thể lưu báo cáo reconciliation.";
                    Inventec.Common.Logging.LogSystem.Info("[Reconciliation Response] " + JsonConvert.SerializeObject(result));
                    return result;
                }
                long reportId = createResult.Data.ID;
                if (data.payload != null && data.payload.tranxDetail != null)
                {
                    foreach (var item in data.payload.tranxDetail)
                    {
                        long transDateTime;
                        long? parsedTransDateTime = long.TryParse(item.transDateTime, out transDateTime) ? (long?)transDateTime : null;

                        HIS_RECEIVING_DETAIL detail = new HIS_RECEIVING_DETAIL()
                        {
                            RECEIVING_DETAIL_CODE = item.id,
                            TRANS_DATETIME = parsedTransDateTime,
                            AMOUNT = Inventec.Common.TypeConvert.Parse.ToDecimal(item.amount),
                            ISSUE_BANK = item.issueBank,
                            STATUS = item.status,
                            BENEFICIARY_BANK = item.beneficiaryBank,
                            REAL_MERCHANT_ACCOUNT = item.realMerchantAccount,
                            MCC = item.mcc,
                            REF_ID = item.refId,
                            CREDIT_TRACE = item.creditTrace,
                            CREDIT_REFERENCE_NUMBER = item.creditReferenceNumber,
                            RESERVE_INFO = item.reserveInfo,
                            RECEIVING_REPORT_ID = reportId
                        };
                        Inventec.Common.Logging.LogSystem.Info("[Reconciliation Detail Raw] " + JsonConvert.SerializeObject(item));
                        Inventec.Common.Logging.LogSystem.Info("[Reconciliation Detail Entity] " + JsonConvert.SerializeObject(detail));
                        var detailResult = new HisReceivingDetailManager(param).Create(detail);
                        Inventec.Common.Logging.LogSystem.Info(string.Format("[Create Detail Result] {0}", JsonConvert.SerializeObject(detailResult)));
                        if (param.HasException) break;
                    }
                }
                if (param.HasException)
                {
                    result.code = "ERROR_DB_DETAIL";
                    result.message = "Lỗi khi lưu chi tiết reconciliation.";
                }
                else
                {
                    result.code = "SUCCESS";
                    result.message = "Đối soát thành công.";
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result.code = "EXCEPTION";
                result.message = "Lỗi hệ thống: " + ex.Message;
            }
            Inventec.Common.Logging.LogSystem.Info("[Reconciliation Response] " + JsonConvert.SerializeObject(result));
            return result;
        }
    }
}
