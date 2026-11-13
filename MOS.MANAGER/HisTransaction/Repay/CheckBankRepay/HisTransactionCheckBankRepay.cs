using AutoMapper;
using HIS.ERXConnect;
using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Token.ResourceSystem;
using MOS.BankHub;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBankOauth;
using MOS.MANAGER.HisDhst;
using MOS.MANAGER.HisPatientBankAccount;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq.Common.Update;
using MOS.MANAGER.HisServiceReqMety;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.HisTransaction.Repay.RepayUnlock;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransaction.Repay.CheckBankRepay
{
    public class HisTransactionCheckBankRepay : BusinessBase
    {
        private static bool IsRunning;
        public HisTransactionCheckBankRepay()
            : base()
        {

        }

        public HisTransactionCheckBankRepay(CommonParam param)
            : base(param)
        {

        }

        public void Run()
        {
            try
            {
                if (IsRunning)
                {
                    LogSystem.Info("Tien trinh dang duoc chay khong cho phep khoi tao tien trinh khac");
                    return;
                }

                IsRunning = true;

                HisTransactionFilterQuery filter = new HisTransactionFilterQuery();
                filter.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU;
                filter.IS_ACTIVE = Constant.IS_FALSE;
                filter.HAS_BANK_TRANSACTION_CODE = true;
                filter.TRANSACTION_TIME_FROM = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now.Date.AddDays(-3));
                var lstHisTransaction = new HisTransactionGet().Get(filter);

                if (IsNotNullOrEmpty(lstHisTransaction))
                {
                    HisTransReqCFG.ConfigBIDVInfo configBIDVInfo = MOS.MANAGER.Config.HisTransReqCFG.CONFIG_BIDV_INFO;
                    if (!IsNotNull(configBIDVInfo) ||
                        (string.IsNullOrWhiteSpace(configBIDVInfo.MerchantCode) ||
                        string.IsNullOrWhiteSpace(configBIDVInfo.TerminalLabel) ||
                        string.IsNullOrWhiteSpace(configBIDVInfo.Channel)))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                        return;
                    }

                    PaymentInquireBody body = new PaymentInquireBody();
                    body.listPaymentId = string.Join(",", lstHisTransaction.Select(o => o.BANK_TRANSACTION_CODE).ToList());
                    List<PaymentInquireResponse> response = new List<PaymentInquireResponse>();
                    OpenCommonRequest<PaymentInquireBody> data = new OpenCommonRequest<PaymentInquireBody>();
                    data.body = body;
                    //BIDVProcessor processor = new BIDVProcessor(new CommonParam());

                    //if (!processor.PaymentInquire(data, configBIDVInfo, ref response))
                    //{
                    //    Inventec.Common.Logging.LogSystem.Error("Yeu cau hoan tien that bai");
                    //    return;
                    //}

                    //if (IsNotNullOrEmpty(response) && response.Any(o => o.stateCode == processor.PaymentStatusCodeSuccess))
                    //{
                    //    var lstSS = lstHisTransaction.Where(o => response.Any(r => r.stateCode == processor.PaymentStatusCodeSuccess && o.BANK_TRANSACTION_CODE == r.msgId)).ToList();
                    //    foreach (var item in lstSS)
                    //    {
                    //        item.IS_ACTIVE = Constant.IS_TRUE;
                    //        //item.TRANSACTION_TIME = TransactionTime;
                    //    }
                    //}
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            IsRunning = false;
        }

        public bool CheckStatus(List<long> ids)
        {
            try
            {
                List<HIS_TRANSACTION> transactions = new List<HIS_TRANSACTION>();

                HisTransactionCheck checker = new HisTransactionCheck(param);
                HisBankOauthCheck oauthCheck = new HisBankOauthCheck(param);
                HisTransReqCheck reqChecker = new HisTransReqCheck(param);
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(ids);
                valid = valid && checker.VerifyIds(ids, transactions);
                valid = valid && transactions.Exists(o => o.TRANS_REQ_ID.HasValue);
                if (valid)
                {
                    transactions = transactions.Where(o => o.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU && o.TRANS_REQ_ID.HasValue && o.IS_CANCEL != Constant.IS_TRUE).ToList();
                    if (!IsNotNullOrEmpty(transactions))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                        return false;
                    }

                    List<long> transReqIds = transactions.Select(s => s.TRANS_REQ_ID ?? 0).Distinct().ToList();

                    HisTransReqFilterQuery transFilter = new HisTransReqFilterQuery();
                    transFilter.IDs = transReqIds;
                    List<HIS_TRANS_REQ> transReqs = new HisTransReqGet().Get(transFilter);
                    foreach (var tranReq in transReqs)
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

                        //đã thất bại hoặc hủy thì bỏ qua
                        if (tranReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED || tranReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL)
                        {
                            continue;
                        }

                        //không phải hoàn tiền thì bỏ qua
                        if (tranReq.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_REPAY_BY_TRANSACTION && tranReq.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_REPAY_REQ)
                        {
                            continue;
                        }

                        string url = "";
                        //không có cấu hình địa chỉ thì bỏ qua
                        if (reqChecker.ValidBankRepayConfig(tranReq.BANK, ref url))
                        {
                            if (tranReq.BANK == BankUtil.BANK_MBB_STR)
                            {
                                List<HIS_BANK_OAUTH> auths = new List<HIS_BANK_OAUTH>();

                                valid = valid && oauthCheck.CheckExpiry(auths);

                                //token hết hạn thì bỏ qua
                                HIS_BANK_OAUTH auth = auths.Where(o => o.BANK_CODE == tranReq.BANK).OrderByDescending(o => o.ACCESS_TOKEN_EXPIRY ?? 0).ThenByDescending(o => o.ID).FirstOrDefault();
                                if (!IsNotNull(auth) || String.IsNullOrWhiteSpace(auth.ACCESS_TOKEN) || auth.ACCESS_TOKEN_EXPIRY < Inventec.Common.DateTime.Get.Now())
                                {
                                    continue;
                                }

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

        private void processMBBank(HIS_TRANS_REQ tranReq, string url, HIS_BANK_OAUTH auth, List<HIS_TRANSACTION> trans)
        {
            try
            {
                //gọi thư viện gửi sang bank
                // Khởi tạo
                var client = new BankHubApiClient(url, auth.ACCESS_TOKEN);

                // 3. Truy vấn kết quả
                var result = client != null ? client.QueryTransferResult(tranReq.BANK_REF_NO) : null;
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("responseData: ", result));

                if (result != null && result.IsSuccess() && result.data != null)
                {
                    if (result.data.transactionStatus == MOS.BankHub.Models.TransactionStatus.SUCCESS)
                    {
                        //thành công thì cập nhật mở khóa giao dịch và chuyển sang hình thức chuyển khoản
                        List<string> lstSql = new List<string>();
                        List<object> paramSql = new List<object>();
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

                            //chuyển sang hình thức chuyển khoản
                            if (u != null)
                            {
                                //Dong bo thoi gian giao dich tu bank (executionDate "dd/MM/yyyy HH:mm:ss" -> long YYYYMMDDHHMMSS)
                                long? bankTxnTime = ParseBankExecutionDate(result.data.executionDate);
                                if (bankTxnTime.HasValue && bankTxnTime.Value > 0)
                                {
                                    u.BANK_TRANSACTION_TIME = bankTxnTime.Value;
                                    if (HisTransReqCFG.IS_SYNC_TRANSACTION_TIME_FROM_BANK_REFUND)
                                    {
                                        u.TRANSACTION_TIME = bankTxnTime.Value;
                                    }
                                }
                                else
                                {
                                    Inventec.Common.Logging.LogSystem.Warn("Bank tra SUCCESS nhung thieu/khong parse duoc executionDate. TransactionId: " + item.ID + ", executionDate: " + (result.data.executionDate ?? "(null)"));
                                }

                                u.PAY_FORM_ID = IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__CK;
                                u.TRANS_REQ_ID = null;
                                if (!DAOWorker.HisTransactionDAO.Update(u))
                                {
                                    Inventec.Common.Logging.LogSystem.Error("Cập nhật hình thức chuyển khoản thất bại. TransactionId: " + item.ID);
                                }
                            }

                            //kích hoạt lại HIS_SESE_DEPO_REPAY
                            paramSql.Add(item.ID);
                            lstSql.Add("UPDATE HIS_SESE_DEPO_REPAY SET IS_ACTIVE = 1 WHERE REPAY_ID = :param" + paramSql.Count);
                        }

                        if (IsNotNullOrEmpty(lstSql) && !DAOWorker.SqlDAO.Execute(lstSql, paramSql.ToArray()))
                        {
                            Inventec.Common.Logging.LogSystem.Error("Kích hoạt HIS_SESE_DEPO_REPAY thất bại. " + String.Join("; ", lstSql));
                        }

                        //cập nhật thông tin yêu cầu giao dịch
                        tranReq.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED;
                        tranReq.BANK_JSON_DATA = Newtonsoft.Json.JsonConvert.SerializeObject(result.data);
                        tranReq.BANK_MESSAGE = result.data.result != null ? result.data.result.message : "";
                    }
                    else if (result.data.transactionStatus == MOS.BankHub.Models.TransactionStatus.REJECTED
                        || result.data.transactionStatus == MOS.BankHub.Models.TransactionStatus.FAIL
                        || result.data.transactionStatus == MOS.BankHub.Models.TransactionStatus.TIMEOUT
                        || result.data.transactionStatus == MOS.BankHub.Models.TransactionStatus.EXPIRED)
                    {
                        //thất bại thì cập nhật trạng thái FAILED
                        tranReq.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        tranReq.BANK_JSON_DATA = Newtonsoft.Json.JsonConvert.SerializeObject(result.data);
                        tranReq.BANK_MESSAGE = result.data.result != null ? result.data.result.message : "";
                    }
                    //PENDING_APPROVAL, UNKNOWN: chỉ cập nhật BANK_QUERY_STATUS, chờ lần check sau

                    tranReq.BANK_QUERY_STATUS = result.data.transactionStatus;
                    if (!new HisTransReqUpdate().Update(tranReq))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Sua du lieu HIS_TRANS_REQ that bai. Rollback du lieu. Ket thuc nghiep vu");
                        Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => tranReq), tranReq));
                    }
                }
                else
                {
                    Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => result), result));
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
