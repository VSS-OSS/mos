using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.YttDeposit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YTT.SDO;

namespace MOS.MANAGER.HisServiceReq.Exam.Register.Epayment
{
    class EpaymentProcessor : BusinessBase
    {
        internal EpaymentProcessor(CommonParam param)
            : base(param)
        {
        }

        internal void Run(HIS_TREATMENT treatment, List<V_HIS_TRANSACTION> transactions, ref List<V_HIS_TRANSACTION> collectedTransactions)
        {
            try
            {
                string theBranchCode = null;
                HIS_CARD hisCard = null;
                decimal? cardBalance = new HisPatientBalance().GetCardBalance(treatment.PATIENT_ID, ref theBranchCode, ref hisCard);
                if (!cardBalance.HasValue)
                {
                    return;
                }
                decimal? num = cardBalance;
                if ((num.GetValueOrDefault() <= 0m) & num.HasValue)
                {
                    return;
                }
                List<V_HIS_TRANSACTION> list = MaximizePaymentAmount(cardBalance.Value, transactions);
                if (!IsNotNullOrEmpty(list) || hisCard == null || string.IsNullOrWhiteSpace(hisCard.SERVICE_CODE))
                {
                    return;
                }
                decimal d = list.Sum((V_HIS_TRANSACTION o) => o.AMOUNT);
                long amount = (long)Math.Round(d, 0);
                YttHisDepositResultSDO yttResult = new YttDepositCreate(base.param).Create(amount, hisCard.SERVICE_CODE, theBranchCode);
                if (yttResult == null || !(yttResult.ResultCode == "00"))
                {
                    return;
                }
                List<long> elements = list.Select((V_HIS_TRANSACTION o) => o.ID).Distinct().ToList();
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                string query = "UPDATE HIS_TRANSACTION SET PAY_FORM_ID = :" + SqlBind.AddP(dictionary, 4L) + ", TIG_TRANSACTION_CODE = :" + SqlBind.AddP(dictionary, yttResult.TransactionCode) + ", TIG_TRANSACTION_TIME = :" + SqlBind.AddP(dictionary, yttResult.TransactionTime) + ", CARD_ID = :" + SqlBind.AddP(dictionary, hisCard.ID) + ", TDL_CARD_CODE = :" + SqlBind.AddP(dictionary, hisCard.CARD_CODE) + ", TDL_BANK_CARD_CODE = :" + SqlBind.AddP(dictionary, hisCard.BANK_CARD_CODE) + "  WHERE %IN_CLAUSE%";
                query = DAOWorker.SqlDAO.AddInClause(elements, query, "ID");
                if (!DAOWorker.SqlDAO.Execute(query, dictionary))
                {
                    LogSystem.Warn("Cap nhat hinh thuc (pay_form_id) cua giao dich that bai");
                    return;
                }
                list.ForEach(delegate(V_HIS_TRANSACTION o)
                {
                    o.PAY_FORM_ID = 4L;
                    o.TIG_TRANSACTION_CODE = yttResult.TransactionCode;
                    o.TIG_TRANSACTION_TIME = yttResult.TransactionTime;
                    o.CARD_ID = hisCard.ID;
                    o.TDL_BANK_CARD_CODE = hisCard.BANK_CARD_CODE;
                    o.TDL_CARD_CODE = hisCard.CARD_CODE;
                });
                collectedTransactions = list;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
            }
        }

        private List<V_HIS_TRANSACTION> MaximizePaymentAmount(decimal balance, List<V_HIS_TRANSACTION> sereServs)
        {
            List<V_HIS_TRANSACTION> forPaymentsDeposits = null;
            try
            {
                if (sereServs != null && sereServs.Count > 0 && balance > 0)
                {
                    //Thanh toan theo tung giao dich
                    //Chi lay ra cac giao dich so tien nho hon so du tai khoan cua BN de xu ly
                    List<RequestPrice> requestPrices = sereServs
                        .Select(t => new RequestPrice
                        {
                            Id = t.ID,
                            TotalPatientPrice = t.AMOUNT
                        })
                        .Where(o => o.TotalPatientPrice > 0 && o.TotalPatientPrice <= balance)
                        .ToList();

                    if (requestPrices != null && requestPrices.Count > 0)
                    {
                        List<RequestPrice> forPayments = HisServiceReqUtil.SelectMaxList(requestPrices, balance);
                        forPaymentsDeposits = sereServs
                            .Where(o => forPayments != null
                                && forPayments.Exists(t => t.Id == o.ID)).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return forPaymentsDeposits;
        }
    }
}
