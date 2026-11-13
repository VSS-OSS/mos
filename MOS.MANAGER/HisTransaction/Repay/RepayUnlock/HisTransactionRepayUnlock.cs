using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryBillTwoBook;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisAccountBook;
using MOS.MANAGER.HisDepartmentTran;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisPatient.UpdateInfo;
using MOS.MANAGER.HisPatientBankAccount;
using MOS.MANAGER.HisPayForm;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisServiceType;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatment.Lock;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransaction.Repay.RepayUnlock
{
    class HisTransactionRepayUnlock : BusinessBase
    {
        private List<HIS_TRANSACTION> lstRecentTransaction = new List<HIS_TRANSACTION>();
        private HisTransactionUpdate hisTransactionUpdate;
        internal HisTransactionRepayUnlock(CommonParam param)
            : base(param)
        {
            this.hisTransactionUpdate = new HisTransactionUpdate(param);
        }

        internal bool Run(TransactionRepayUnlockSDO data, ref HIS_TRANSACTION resultData, bool checkWorkplace = true)
        {
            bool result = false;
            try
            {
                bool valid = true;
                WorkPlaceSDO workPlace = null;
                HIS_TRANSACTION transaction = null;
                HisTransactionRepayUnlockCheck checker = new HisTransactionRepayUnlockCheck(param);
                valid = valid && IsNotNull(data);
                valid = valid && checker.IsValidData(data);
                if (checkWorkplace)
                {
                    valid = valid && this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace);
                }
                valid = valid && checker.VerifyTransaction(data, ref transaction);
                valid = valid && checker.VerifyPaymentInquire(transaction);

                if (valid)
                {
                    this.ProcessTransaction(transaction);
                    resultData = transaction;
                    result = true;

                    new EventLogGenerator(EventLog.Enum.HisTransaction_MoKhoaGiaoDichHoanUng).TreatmentCode(transaction.TDL_TREATMENT_CODE).TransactionCode(transaction.TRANSACTION_CODE).Run();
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

            transaction.UNLOCK_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
            if (transaction.BEFORE_UL_CASHIER_LOGINNAME == null)
            {
                transaction.BEFORE_UL_CASHIER_LOGINNAME = transaction.CASHIER_LOGINNAME;
                transaction.BEFORE_UL_CASHIER_ROOM_ID = transaction.CASHIER_ROOM_ID;
                transaction.BEFORE_UL_CASHIER_USERNAME = transaction.CASHIER_USERNAME;
            }
            transaction.IS_ACTIVE = Constant.IS_TRUE;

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
                        LogSystem.Warn("Rollback du lieu HisTransaction that bai, can kiem tra lai." + LogUtil.TraceData("HisTransactions", this.lstRecentTransaction));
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
