using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisTransaction.Update;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransaction.Repay.RepayLock
{
    class HisTransactionRepayLock : BusinessBase
    {
        private List<HIS_TRANSACTION> lstRecentTransaction = new List<HIS_TRANSACTION>();
        private HisTransactionUpdate hisTransactionUpdate;

        internal HisTransactionRepayLock(CommonParam param)
            : base(param)
        {
            this.hisTransactionUpdate = new HisTransactionUpdate(param);
        }

        internal bool Run(long id, ref HIS_TRANSACTION resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TRANSACTION transaction = null;
                HisTransactionRepayLockCheck checker = new HisTransactionRepayLockCheck(param);
                valid = valid && IsGreaterThanZero(id);
                valid = valid && checker.VerifyTransaction(id, ref transaction);

                if (valid)
                {
                    this.ProcessTransaction(transaction);
                    resultData = transaction;
                    result = true;

                    new EventLogGenerator(EventLog.Enum.HisTransaction_KhoaGiaoDichHoanUng)
                        .TreatmentCode(transaction.TDL_TREATMENT_CODE)
                        .TransactionCode(transaction.TRANSACTION_CODE)
                        .Run();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                resultData = null;
                result = false;
            }
            return result;
        }

        private void ProcessTransaction(HIS_TRANSACTION transaction)
        {
            Mapper.CreateMap<HIS_TRANSACTION, HIS_TRANSACTION>();
            var recent = Mapper.Map<HIS_TRANSACTION>(transaction);
            lstRecentTransaction.Add(recent);

            transaction.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__FALSE;
            transaction.UNLOCK_TIME = null;

            if (transaction.BEFORE_UL_CASHIER_ROOM_ID != null)
            {
                transaction.CASHIER_ROOM_ID = transaction.BEFORE_UL_CASHIER_ROOM_ID ?? 0;
            }
            if (transaction.BEFORE_UL_CASHIER_LOGINNAME != null)
            {
                transaction.CASHIER_LOGINNAME = transaction.BEFORE_UL_CASHIER_LOGINNAME;
            }
            if (transaction.BEFORE_UL_CASHIER_USERNAME != null)
            {
                transaction.CASHIER_USERNAME = transaction.BEFORE_UL_CASHIER_USERNAME;
            }

            transaction.BEFORE_UL_CASHIER_ROOM_ID = null;
            transaction.BEFORE_UL_CASHIER_LOGINNAME = null;
            transaction.BEFORE_UL_CASHIER_USERNAME = null;

            if (!DAOWorker.HisTransactionDAO.Update(transaction))
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransaction_CapNhatThatBai);
                throw new Exception("Cap nhat thong tin HisTransaction that bai." + LogUtil.TraceData("Data", transaction));
            }
        }

        private void Rollback()
        {
            try
            {
                if (IsNotNullOrEmpty(lstRecentTransaction))
                {
                    if (!new HisTransactionUpdate(param).UpdateList(this.lstRecentTransaction))
                    {
                        LogSystem.Warn("Rollback du lieu HisTransaction that bai, can kiem tra lai."
                            + LogUtil.TraceData("HisTransactions", this.lstRecentTransaction));
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
