using AutoMapper;
using HIS.ERXConnect;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDhst;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq.Common.Update;
using MOS.MANAGER.HisServiceReqMety;
using MOS.MANAGER.HisTreatment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.QrPayment.AutoQueryOrder
{
    public class HisTransReqAutoQueryOrder : BusinessBase
    {
        private static bool IsRunning;
        public HisTransReqAutoQueryOrder()
            : base()
        {

        }

        public HisTransReqAutoQueryOrder(CommonParam param)
            : base(param)
        {

        }

        private const string QUERY_ORDER_SQL = "SELECT DISTINCT(REQ.ID), REQ.BANK, REQ.ORDER_CODE, REQ.MERCHANT_CODE, REQ.VIR_QR_DATE, REQ.REQUEST_ID, REQ.TRANS_REQ_CODE, REQ.AMOUNT, REQ.TERMINAL_ID, TRAN.BANK_TRANSACTION_CODE FROM HIS_TRANSACTION TRAN JOIN HIS_TRANS_REQ REQ ON TRAN.TRANS_REQ_ID = REQ.ID WHERE TRAN.TRANSACTION_DATE >= {0} AND TRAN.PAY_FORM_ID = {1} AND TRAN.BANK_TRANSACTION_CODE IS NOT NULL AND TRAN.BANK_TRANSACTION_TIME <= {2} AND REQ.BANK = '{3}' AND REQ.ORDER_CODE IS NOT NULL AND REQ.BANK_QUERY_TIME IS NULL";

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

                RunForBank(BankUtil.BANK_MBB_STR);
                RunForBank(BankUtil.BANK_TCB_STR);
                if (MOS.MANAGER.HisTransReq.VCB.VCBUtil.IsAcqHub(MOS.MANAGER.Config.HisTransReqCFG.CONFIG_VCB_INFO))
                {
                    RunForBank(BankUtil.BANK_VCB_STR);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }

            IsRunning = false;
        }

        /// <summary>
        /// Doi soat cho 1 ngan hang. Boc try/catch rieng de loi cua ngan hang nay
        /// khong lam dung vong doi soat cua ngan hang khac.
        /// </summary>
        private void RunForBank(string bank)
        {
            try
            {
                string sql = string.Format(QUERY_ORDER_SQL,
                    Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now.Date.AddDays(-3)),
                    IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__QR,
                    Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now.AddMinutes(-5)),
                    bank);

                List<QueryOrderModel> lstOrder = MANAGER.Base.DAOWorker.SqlDAO.GetSql<QueryOrderModel>(sql);

                if (!IsNotNullOrEmpty(lstOrder))
                {
                    return;
                }

                string commit = "COMMIT";
                foreach (var item in lstOrder)
                {
                    string updateTransReqSql = "";

                    bool ok;
                    if (bank == BankUtil.BANK_TCB_STR)
                    {
                        ok = new TCBBankProccesor(param).Run(item, ref updateTransReqSql);
                    }
                    else if (bank == BankUtil.BANK_VCB_STR)
                    {
                        ok = new VCBankProccesor(param).Run(item, ref updateTransReqSql);
                    }
                    else
                    {
                        ok = new MBBankProccesor(param).Run(item, ref updateTransReqSql);
                    }

                    if (!ok || string.IsNullOrWhiteSpace(updateTransReqSql))
                    {
                        continue;
                    }

                    List<string> sqls = new List<string>();
                    sqls.Add(updateTransReqSql);
                    sqls.Add(commit);
                    if (!DAOWorker.SqlDAO.Execute(sqls))
                    {
                        Inventec.Common.Logging.LogSystem.Error("Cap nhat that bai updateTransReqSql: " + updateTransReqSql);
                        continue;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error("Loi doi soat ngan hang " + bank);
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }

    public class QueryOrderModel
    {
        public long ID { get; set; }
        public string BANK { get; set; }
        public string ORDER_CODE { get; set; }
        public string MERCHANT_CODE { get; set; }
        public long? VIR_QR_DATE { get; set; }
        public string BANK_TRANSACTION_CODE { get; set; }

        /// <summary>transaction_log_id cua TCB. Cac ngan hang khac khong dung truong nay.</summary>
        public string REQUEST_ID { get; set; }

        /// <summary>billNumber, so tien, ma diem thu gui sang VCB khi truy van (muc 3.8). Cac ngan hang khac khong dung.</summary>
        public string TRANS_REQ_CODE { get; set; }
        public decimal? AMOUNT { get; set; }
        public string TERMINAL_ID { get; set; }
    }
}
