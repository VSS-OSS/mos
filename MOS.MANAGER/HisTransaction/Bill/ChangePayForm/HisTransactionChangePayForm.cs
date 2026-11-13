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

namespace MOS.MANAGER.HisTransaction.Bill.ChangePayForm
{
    class HisTransactionChangePayForm : BusinessBase
    {
        private List<HIS_TRANSACTION> lstRecentTransaction;
        private HisTransactionUpdate hisTransactionUpdate;
        internal HisTransactionChangePayForm(CommonParam param)
            : base(param)
        {
            this.hisTransactionUpdate = new HisTransactionUpdate(param);
        }

        internal bool Run(TransactionChangePayFormSDO data, ref List<HIS_TRANSACTION> resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                WorkPlaceSDO workPlace = null;
                List<HIS_TRANSACTION> lstTransaction = null;
                HisTransactionChangePayFormCheck checker = new HisTransactionChangePayFormCheck(param);
                valid = valid && IsNotNull(data);
                valid = valid && checker.IsValidData(data);
                valid = valid && this.HasWorkPlaceInfo(data.RequestRoomId.Value, ref workPlace);
                valid = valid && checker.VerifyTransaction(data, ref lstTransaction);
                valid = valid && checker.VerifyTransReq(lstTransaction);
                if (valid)
                {
                    this.ProcessTransaction(data, lstTransaction);
                    this.ProcessUnLock(data, lstTransaction);
                    resultData = new List<HIS_TRANSACTION>();
                    resultData = lstTransaction;
                    result = true;

                    new EventLogGenerator(EventLog.Enum.HisTransaction_DoiHinhThucGIaoDich, this.GenerateEventLog(this.lstRecentTransaction, lstTransaction)).Run();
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

        private void ProcessUnLock(TransactionChangePayFormSDO data, List<HIS_TRANSACTION> lstHisTransaction)
        {
            try
            {
                if (data.IsNeedUnlock)
                {
                    List<string> lstSql = new List<string>();
                    List<object> paramSql = new List<object>();

                    foreach (var item in lstHisTransaction)
                    {
                        if (item.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT)
                        {
                            paramSql.Add(item.ID);
                            lstSql.Add("UPDATE HIS_SERE_SERV_DEPOSIT SET IS_ACTIVE = 1 WHERE DEPOSIT_ID = :param" + paramSql.Count);
                        }
                        if (item.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU)
                        {
                            paramSql.Add(item.ID);
                            lstSql.Add("UPDATE HIS_SESE_DEPO_REPAY SET IS_ACTIVE = 1 WHERE REPAY_ID = :param" + paramSql.Count);
                        }
                        if (item.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT && !item.SALE_TYPE_ID.HasValue)
                        {
                            paramSql.Add(item.ID);
                            lstSql.Add("UPDATE HIS_SERE_SERV_BILL SET IS_ACTIVE = 1 WHERE BILL_ID = :param" + paramSql.Count);
                        }
                        if (item.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT && item.SALE_TYPE_ID.HasValue)
                        {
                            paramSql.Add(item.ID);
                            lstSql.Add("UPDATE HIS_BILL_GOODS SET IS_ACTIVE = 1 WHERE BILL_ID = :param" + paramSql.Count);
                        }
                    }

                    if (IsNotNullOrEmpty(lstSql) && !DAOWorker.SqlDAO.Execute(lstSql, paramSql.ToArray()))
                    {
                        throw new Exception("Cap nhat SQL: " + String.Join("; ", lstSql));
                    }

                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                //resultData = null;
                //result = false;
            }
            
        }

        private void ProcessTransaction(TransactionChangePayFormSDO data, List<HIS_TRANSACTION> lstHisTransaction)
        {
            Mapper.CreateMap<HIS_TRANSACTION, HIS_TRANSACTION>();
            lstRecentTransaction = Mapper.Map<List<HIS_TRANSACTION>>(lstHisTransaction);
            foreach (var item in lstHisTransaction)
            {
                item.PAY_FORM_ID = data.PayFormId;
                item.TRANS_REQ_ID = null;
                if (data.IsNeedUnlock) item.IS_ACTIVE = Constant.IS_TRUE;
            }

            if (!DAOWorker.HisTransactionDAO.UpdateList(lstHisTransaction))
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransaction_CapNhatThatBai);
                throw new Exception("Cap nhat thong tin HisTransaction that bai." + LogUtil.TraceData("listData", lstHisTransaction));
            }
        }

        private string GenerateEventLog(List<HIS_TRANSACTION> oldLstHisTransaction, List<HIS_TRANSACTION> newLstHisTransaction)
        {
            string log = "";
            try
            {
                if (IsNotNullOrEmpty(oldLstHisTransaction) && IsNotNullOrEmpty(newLstHisTransaction))
                {
                    List<string> logs = new List<string>();
                    foreach (var old in oldLstHisTransaction)
                    {
                        HIS_TRANSACTION newTransaction = newLstHisTransaction.FirstOrDefault(o => o.ID == old.ID);
                        string s = String.Format("{0}: {1}. {2}: {3}", SimpleEventKey.TREATMENT_CODE, old.TDL_TREATMENT_CODE, SimpleEventKey.TRANSACTION_CODE, old.TRANSACTION_CODE);
                        if (newTransaction != null)
                        {
                            HIS_PAY_FORM oldPayForm = new HisPayFormGet().GetById(old.PAY_FORM_ID);
                            HIS_PAY_FORM newPayForm = new HisPayFormGet().GetById(newTransaction.PAY_FORM_ID);
                            s = String.Format("{0}. Hình thức: {1} => {2}. Trạng thái: {3} => {4}", s, oldPayForm != null ? oldPayForm.PAY_FORM_NAME : "", newPayForm != null ? newPayForm.PAY_FORM_NAME : "", IsActiveName(old.IS_ACTIVE), IsActiveName(newTransaction.IS_ACTIVE));
                        }

                        logs.Add(s);
                    }
                    log = String.Join(". ", logs);
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                log = "";
            }
            return log;
        }

        private string IsActiveName(short? isActive)
        {
            string name = "";
            try
            {
                if (isActive == Constant.IS_TRUE)
                {
                    name = "mở khóa";
                }
                else
                    name = "khóa";
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return name;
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
