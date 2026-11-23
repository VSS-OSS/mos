using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisBillFund;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisTreatment;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisExpMest;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisSeseDepoRepay;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisExpMest.Common.Update;
using MOS.SDO;
using MOS.MANAGER.HisFinancePeriod;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.LibraryEventLog;
using MOS.MANAGER.HisVaccination;
using MOS.MANAGER.HisFundAllocation;

namespace MOS.MANAGER.HisTransaction.Uncancel
{
    public class HisTransactionUncancel : BusinessBase
    {
        private HisSereServDepositUpdate hisSereServDepositUpdate;
        private HisSeseDepoRepayUpdate hisSeseDepoRepayUpdate;
        private HisExpMestUpdate hisExpMestUpdate;
        private HisVaccinationUpdate hisVaccinationUpdate;
        private List<HIS_TRANSACTION> beforeUpdateHisTransactions = new List<HIS_TRANSACTION>();

        internal HisTransactionUncancel()
            : base()
        {
            this.Init();
        }

        internal HisTransactionUncancel(CommonParam paramDelete)
            : base(paramDelete)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisSereServDepositUpdate = new HisSereServDepositUpdate(param);
            this.hisSeseDepoRepayUpdate = new HisSeseDepoRepayUpdate(param);
            this.hisExpMestUpdate = new HisExpMestUpdate(param);
            this.hisVaccinationUpdate = new HisVaccinationUpdate(param);
        }

        /// <summary>
        /// Huy giao dich
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool Run(HisTransactionUncancelSDO data, ref HIS_TRANSACTION resultData)
        {
            bool result = false;
            try
            {
                bool flag = true;
                V_HIS_CASHIER_ROOM cashierRoom = null;
                HIS_TRANSACTION transaction = null;
                List<HIS_TRANSACTION> replaceTransactions = null;
                HIS_TREATMENT data2 = null;
                V_HIS_ACCOUNT_BOOK accountBook = null;
                List<HIS_SERE_SERV_DEPOSIT> sereServDeposits = null;
                List<HIS_SERE_SERV_BILL> sereServBills = null;
                List<HIS_SESE_DEPO_REPAY> seseDepoRepays = null;
                List<HIS_EXP_MEST> expMests = null;
                List<HIS_SERE_SERV> sereServs = null;
                HisTransactionCheck hisTransactionCheck = new HisTransactionCheck(base.param);
                HisTransactionUncancelCheck hisTransactionUncancelCheck = new HisTransactionUncancelCheck(base.param);
                HisTreatmentCheck hisTreatmentCheck = new HisTreatmentCheck(base.param);
                flag = flag && hisTransactionCheck.HasPermission(data.RequestRoomId, ref cashierRoom) && hisTransactionUncancelCheck.IsAllow(data, cashierRoom, ref transaction) && hisTransactionCheck.HasNoReplaceTransaction(transaction.ID, ref replaceTransactions) && hisTransactionUncancelCheck.IsValidBill(transaction, ref sereServBills, ref sereServs) && hisTransactionUncancelCheck.IsValidDeposit(transaction, ref sereServDeposits, ref sereServs) && hisTransactionUncancelCheck.IsValidRepay(transaction, ref seseDepoRepays) && hisTransactionUncancelCheck.IsNotSeseBillRepay(transaction) && hisTransactionUncancelCheck.IsValidExpMest(transaction, ref expMests) && hisTransactionCheck.IsNotCollect(transaction);
                int dELETE_TRANSACTION_ON_QR_CANCEL = HisTransReqCFG.DELETE_TRANSACTION_ON_QR_CANCEL;
                if ((dELETE_TRANSACTION_ON_QR_CANCEL != 1 && dELETE_TRANSACTION_ON_QR_CANCEL != 2) || !transaction.TRANS_REQ_ID.HasValue)
                {
                    flag = flag && hisTransactionCheck.IsUnLock(transaction);
                }
                flag = flag && hisTransactionCheck.HasNotFinancePeriod(transaction) && hisTransactionCheck.HasNoNationalCode(transaction) && hisTransactionCheck.IsUnlockAccountBook(transaction.ACCOUNT_BOOK_ID, ref accountBook);
                if (transaction.TREATMENT_ID.HasValue && !transaction.SALE_TYPE_ID.HasValue)
                {
                    if (transaction.TRANSACTION_TYPE_ID != 4)
                    {
                        flag = flag && hisTreatmentCheck.IsUnLock(transaction.TREATMENT_ID.Value, ref data2) && hisTreatmentCheck.IsUnTemporaryLock(data2) && hisTreatmentCheck.HasNoHeinApproval(transaction.TREATMENT_ID.Value) && hisTreatmentCheck.IsUnLockHein(data2);
                    }
                    if (transaction.TRANSACTION_TYPE_ID == 3)
                    {
                        flag = flag && new HisFundAllocationBillCheck(base.param).IsAllowUncancel(transaction);
                    }
                }
                if (flag)
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    ProcessTransaction(transaction, ref sqls, ref sqlParams);
                    ProcessSereServBill(sereServBills, ref sqls);
                    ProcessSereServDeposit(sereServDeposits, ref sqls);
                    ProcessSeseDepoRepay(seseDepoRepays, ref sqls);
                    ProcessExpMest(transaction, expMests, ref sqls, ref sqlParams);
                    if (IsNotNullOrEmpty(sqls) && DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        transaction.IS_CANCEL = null;
                        transaction.CANCEL_REASON = null;
                        transaction.CANCEL_CASHIER_ROOM_ID = null;
                        transaction.CANCEL_LOGINNAME = null;
                        transaction.CANCEL_USERNAME = null;
                        transaction.CANCEL_TIME = null;
                        resultData = transaction;
                        result = true;
                        new EventLogGenerator(EventLog.Enum.HisTransaction_KhoiPhucGiaoDich).TransactionCode(transaction.TRANSACTION_CODE).Run();
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                result = false;
            }
            return result;
        }

        private void ProcessExpMest(HIS_TRANSACTION transaction, List<HIS_EXP_MEST> hisExpMests, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            if (IsNotNullOrEmpty(hisExpMests))
            {
                //IN-list ID noi bo giu inline qua AddInClause
                List<long> ids = hisExpMests.Select(o => o.ID).ToList();
                string sql = DAOWorker.SqlDAO.AddInClause(ids, "UPDATE HIS_EXP_MEST SET BILL_ID = :" + SqlBind.AddP(sqlParams, transaction.ID)
                    + ", CASHIER_LOGINNAME = :" + SqlBind.AddP(sqlParams, transaction.CASHIER_LOGINNAME)
                    + ", CASHIER_USERNAME = :" + SqlBind.AddP(sqlParams, transaction.CASHIER_USERNAME)
                    + " WHERE %IN_CLAUSE% ", "ID");
                sqls.Add(sql);
            }
        }

        private void ProcessSeseDepoRepay(List<HIS_SESE_DEPO_REPAY> hisSeseDepoRepays, ref List<string> sqls)
        {
            if (IsNotNullOrEmpty(hisSeseDepoRepays))
            {
                List<long> ids = hisSeseDepoRepays.Select(o => o.ID).ToList();
                string sql = DAOWorker.SqlDAO.AddInClause(ids, "UPDATE HIS_SESE_DEPO_REPAY SET IS_CANCEL = NULL WHERE %IN_CLAUSE% ", "ID");
                sqls.Add(sql);
            }
        }

        private void ProcessSereServBill(List<HIS_SERE_SERV_BILL> sereServBills, ref List<string> sqls)
        {
            if (IsNotNullOrEmpty(sereServBills))
            {
                List<long> ids = sereServBills.Select(o => o.ID).ToList();
                string sql = DAOWorker.SqlDAO.AddInClause(ids, "UPDATE HIS_SERE_SERV_BILL SET IS_CANCEL = NULL WHERE %IN_CLAUSE% ", "ID");
                sqls.Add(sql);
            }
        }

        private void ProcessSereServDeposit(List<HIS_SERE_SERV_DEPOSIT> sereServDeposits, ref List<string> sqls)
        {
            if (IsNotNullOrEmpty(sereServDeposits))
            {
                List<long> ids = sereServDeposits.Select(o => o.ID).ToList();
                string sql = DAOWorker.SqlDAO.AddInClause(ids, "UPDATE HIS_SERE_SERV_DEPOSIT SET IS_CANCEL = NULL WHERE %IN_CLAUSE% ", "ID");
                sqls.Add(sql);
            }
        }

        private void ProcessTransaction(HIS_TRANSACTION transaction, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            string item = "UPDATE HIS_TRANSACTION SET IS_CANCEL = NULL, CANCEL_REASON = NULL, CANCEL_CASHIER_ROOM_ID = NULL, CANCEL_LOGINNAME = NULL, CANCEL_USERNAME = NULL, CANCEL_TIME = NULL WHERE ID = :" + SqlBind.AddP(sqlParams, transaction.ID) + " ";
            sqls.Add(item);
        }
    }
}
