using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Token.ResourceSystem;
using MOS.BankHub;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBankOauth;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.HisTransaction.Repay.RepayUnlock;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.CheckRepay
{
    class HisTransReqCheckRepay : BusinessBase
    {
        private HisTransReqUpdate hisTransReqUpdate;

        internal HisTransReqCheckRepay(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTransReqUpdate = new HisTransReqUpdate(param);
        }


        internal bool CheckStatus(List<long> ids)
        {
            try
            {
                List<HIS_BANK_OAUTH> auths = new List<HIS_BANK_OAUTH>();
                List<HIS_TRANS_REQ> tranReqs = new List<HIS_TRANS_REQ>();
                List<HIS_TRANSACTION> transactions = new List<HIS_TRANSACTION>();

                HisTransReqCheck reqChecker = new HisTransReqCheck(param);
                HisBankOauthCheck oauthCheck = new HisBankOauthCheck(param);

                bool valid = true;
                valid = valid && IsNotNullOrEmpty(ids);
                valid = valid && reqChecker.VerifyIds(ids, tranReqs);
                valid = valid && oauthCheck.CheckExpiry(auths);

                if (valid)
                {
                    HisTransactionFilterQuery transFilter = new HisTransactionFilterQuery();
                    transFilter.TRANS_REQ_IDs = tranReqs.Select(s => s.ID).ToList();
                    transFilter.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU;
                    transFilter.IS_CANCEL = false;
                    transactions = new HisTransactionGet().Get(transFilter);

                    foreach (var tranReq in tranReqs)
                    {
                        //không có thông tin ngân hàng thì bỏ qua
                        if (string.IsNullOrWhiteSpace(tranReq.BANK))
                        {
                            continue;
                        }

                        //không có giao dịch thì bỏ qua
                        List<HIS_TRANSACTION> trans = IsNotNullOrEmpty(transactions) ? transactions.Where(o => o.TRANS_REQ_ID == tranReq.ID).ToList() : null;
                        if (!IsNotNullOrEmpty(trans))
                        {
                            continue;
                        }

                        //token hết hạn thì bỏ qua
                        HIS_BANK_OAUTH auth = auths.Where(o => o.BANK_CODE == tranReq.BANK).OrderByDescending(o => o.ACCESS_TOKEN_EXPIRY ?? 0).ThenByDescending(o => o.ID).First();
                        if (!IsNotNull(auth) || String.IsNullOrWhiteSpace(auth.ACCESS_TOKEN) || auth.ACCESS_TOKEN_EXPIRY < Inventec.Common.DateTime.Get.Now())
                        {
                            continue;
                        }

                        //đã hoàn thành thì bỏ qua
                        if (tranReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED || tranReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED)
                        {
                            continue;
                        }

                        //không phải hoàn tiền thì bỏ qua
                        if (tranReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_REPAY_BY_TRANSACTION || tranReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_REPAY_REQ)
                        {
                            continue;
                        }

                        string url = "";
                        //không có cấu hình địa chỉ thì bỏ qua
                        if (reqChecker.ValidBankRepayConfig(tranReq.BANK, ref url))
                        {
                            if (tranReq.BANK == BankUtil.BANK_MBB_STR)
                            {
                                processMBBank(tranReq, url, auth, trans);
                            }
                            else
                            {
                                continue;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
            return true;
        }

        private void processMBBank(HIS_TRANS_REQ tranReq, string url, HIS_BANK_OAUTH auth, List<HIS_TRANSACTION> trans)
        {
            try
            {
                //gọi thư viện gửi sang bank
                // Khởi tạo
                var client = new BankHubApiClient(url, auth.ACCESS_TOKEN);

                // 3. Truy vấn kết quả
                var result = client != null ? client.QueryTransferResult(tranReq.BANK_REF_NO) : null;
                if (result != null && result.IsSuccess() && result.data != null)
                {
                    if (result.data.transactionStatus == MOS.BankHub.Models.TransactionStatus.SUCCESS)
                    {
                        //Dong bo thoi gian giao dich tu bank (executionDate "dd/MM/yyyy HH:mm:ss" -> long YYYYMMDDHHMMSS)
                        long? bankTxnTime = ParseBankExecutionDate(result.data.executionDate);

                        //thành công thì cập nhật mở khóa giao dịch
                        foreach (var item in trans)
                        {
                            CommonParam tranParam = new CommonParam();
                            HIS_TRANSACTION u = null;
                            TransactionRepayUnlockSDO unlockSdo = new TransactionRepayUnlockSDO();
                            unlockSdo.TransactionId = item.ID;
                            if (!new HisTransactionRepayUnlock(tranParam).Run(unlockSdo, ref u, false))
                            {
                                Inventec.Common.Logging.LogSystem.Error("Mở khóa giao dịch thất bại");
                                Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => tranParam), tranParam));
                                continue;
                            }

                            //Sync thoi gian bank tra ve
                            if (u != null && bankTxnTime.HasValue && bankTxnTime.Value > 0)
                            {
                                u.BANK_TRANSACTION_TIME = bankTxnTime.Value;
                                if (HisTransReqCFG.IS_SYNC_TRANSACTION_TIME_FROM_BANK_REFUND)
                                {
                                    u.TRANSACTION_TIME = bankTxnTime.Value;
                                }
                                if (!DAOWorker.HisTransactionDAO.Update(u))
                                {
                                    Inventec.Common.Logging.LogSystem.Error("Cap nhat BANK_TRANSACTION_TIME that bai. TransactionId: " + item.ID);
                                }
                            }
                            else if (u != null)
                            {
                                Inventec.Common.Logging.LogSystem.Warn("Bank tra SUCCESS nhung thieu/khong parse duoc executionDate. TransactionId: " + item.ID + ", executionDate: " + (result.data.executionDate ?? "(null)"));
                            }
                        }
                        tranReq.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED;
                        tranReq.BANK_JSON_DATA = Newtonsoft.Json.JsonConvert.SerializeObject(result.data);
                        tranReq.BANK_MESSAGE = result.data.result != null ? result.data.result.message : "";
                    }

                    tranReq.BANK_QUERY_STATUS = result.data.transactionStatus;
                    if (!hisTransReqUpdate.Update(tranReq))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Sua du lieu HIS_TRANS_REQ that bai. Rollback du lieu. Ket thuc nghiep vu");
                        Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => tranReq), tranReq));
                    }
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => result), result));
                    // vCong 62522: API trả kết quả theo lô (luôn true) nên chỉ ghi log đã phân loại nguồn lỗi, không đưa vào param
                    Inventec.Common.Logging.LogSystem.Error(MOS.MANAGER.Base.IntegrationError.IntegrationErrorMessage.TagText(
                        result == null ? MOS.MANAGER.Base.IntegrationError.ErrorSource.Connection : MOS.MANAGER.Base.IntegrationError.ErrorSource.Partner, MBB_PARTNER,
                        string.Format("Truy vấn kết quả hoàn tiền MB Bank thất bại (TRANS_REQ_CODE={0}, BANK_REF_NO={1}): {2}", tranReq.TRANS_REQ_CODE, tranReq.BANK_REF_NO,
                            result == null ? "không nhận được phản hồi" : string.Format("Mã {0}: {1}", !string.IsNullOrWhiteSpace(result.errorCode) ? result.errorCode : result.status.ToString(), result.GetErrorDescription()))));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                Inventec.Common.Logging.LogSystem.Error(MOS.MANAGER.Base.IntegrationError.IntegrationErrorMessage.TagException(ex, MBB_PARTNER)
                    + " TRANS_REQ_CODE=" + (tranReq != null ? tranReq.TRANS_REQ_CODE : ""));
            }
        }

        private static readonly MOS.MANAGER.Base.IntegrationError.IntegrationPartner MBB_PARTNER = MOS.MANAGER.Base.IntegrationError.IntegrationPartner.Bank("MB Bank");

        private void Rollback()
        {
            try
            {
                this.hisTransReqUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Convert chuoi thoi gian bank tra ve ("dd/MM/yyyy HH:mm:ss") sang long YYYYMMDDHHMMSS.
        /// Tra null neu chuoi rong hoac sai format.
        /// </summary>
        private long? ParseBankExecutionDate(string executionDate)
        {
            if (string.IsNullOrWhiteSpace(executionDate))
            {
                return null;
            }
            try
            {
                string[] formats = new[]
                {
                    "dd/MM/yyyy HH:mm:ss",
                    "dd/MM/yyyy hh:mm:ss",
                    "dd/MM/yyyy H:mm:ss",
                    "d/M/yyyy HH:mm:ss"
                };
                DateTime dt;
                if (DateTime.TryParseExact(executionDate.Trim(), formats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out dt))
                {
                    return Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(dt);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Loi parse executionDate: " + executionDate, ex);
            }
            return null;
        }
    }
}
