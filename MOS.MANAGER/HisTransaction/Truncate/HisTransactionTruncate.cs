using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisBillFund;
using MOS.MANAGER.HisBillGoods;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisExpMest.Common;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisSereServDebt;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisSeseBillRepay;
using MOS.MANAGER.HisSeseDepoRepay;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisVaccination;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.LibraryBug;
using MOS.LibraryEventLog;
using MOS.LibraryMessage;

namespace MOS.MANAGER.HisTransaction.Truncate
{
    class HisTransactionTruncate : BusinessBase
    {
        internal HisTransactionTruncate()
            : base()
        {

        }

        internal HisTransactionTruncate(CommonParam paramDelete)
            : base(paramDelete)
        {
            
        }

        /// <summary>
        /// Huy giao dich
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool Run(HisTransactionDeleteSDO data)
        {
            bool result = false;
            try
            {
                bool flag = true;
                V_HIS_CASHIER_ROOM cashierRoom = null;
                HIS_TRANSACTION data2 = null;
                HIS_TREATMENT data3 = null;
                V_HIS_ACCOUNT_BOOK accountBook = null;
                List<HIS_SERE_SERV_DEPOSIT> hisSereServDeposits = null;
                HisTransactionCheck hisTransactionCheck = new HisTransactionCheck(base.param);
                HisTransactionTruncateCheck hisTransactionTruncateCheck = new HisTransactionTruncateCheck(base.param);
                HisTreatmentCheck hisTreatmentCheck = new HisTreatmentCheck(base.param);
                flag = flag && hisTransactionTruncateCheck.VerifyRequireField(data) && hisTransactionTruncateCheck.HasPermission(data.RequestRoomId, ref cashierRoom) && hisTransactionCheck.VerifyId(data.TransactionId, ref data2) && hisTransactionCheck.IsNotCollect(data2) && hisTransactionCheck.IsUnLock(data2) && hisTransactionCheck.IsUnCancel(data2) && hisTransactionCheck.HasNotFinancePeriod(data2) && hisTransactionCheck.HasNoNationalCode(data2) && hisTransactionCheck.HasNoDeptId(data2) && hisTransactionCheck.IsNotHasTigCode(data2) && hisTransactionCheck.IsUnlockAccountBook(data2.ACCOUNT_BOOK_ID, ref accountBook) && hisTransactionCheck.IsNotGenTransactionNumOrder(accountBook);
                if (data2.TREATMENT_ID.HasValue && !data2.SALE_TYPE_ID.HasValue && data2.TRANSACTION_TYPE_ID != 4)
                {
                    flag = flag && hisTreatmentCheck.IsUnLock(data2.TREATMENT_ID.Value, ref data3) && hisTreatmentCheck.IsUnTemporaryLock(data3) && hisTreatmentCheck.HasNoHeinApproval(data2.TREATMENT_ID.Value) && hisTreatmentCheck.IsUnLockHein(data3) && hisTransactionCheck.IsAlowCancelDeposit(data2, ref hisSereServDeposits);
                }
                if (flag && hisTransactionTruncateCheck.CheckSeseBillRepay(data2))
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    ProcessBillFund(data2, ref sqls);
                    ProcessSereServBill(data2, ref sqls, ref sqlParams);
                    ProcessSereServDeposit(data2, hisSereServDeposits, ref sqls);
                    ProcessSereServDept(data2, ref sqls, ref sqlParams);
                    ProcessDeptGoods(data2, ref sqls, ref sqlParams);
                    ProcessDebt(data2, ref sqls);
                    ProcessSeseDepoRepay(data2, ref sqls);
                    ProcessSeseBillRepay(data2, ref sqls);
                    ProcessSaleExpMest(data2, ref sqls, ref sqlParams);
                    ProcessVaccination(data2, ref sqls);
                    ProcessDepositReq(data2, ref sqls);
                    ProcessBillGoods(data2, ref sqls, ref sqlParams);
                    ProcessTransaction(data2, ref sqls, ref sqlParams);
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("sqls faild. sqls: " + sqls.ToString());
                    }
                    result = true;
                    HisTransactionLog.LogDelete(data, data2, accountBook, EventLog.Enum.HisTransaction_XoaGiaoDich);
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

        private void ProcessDebt(HIS_TRANSACTION raw, ref List<string> sqls)
        {
            if (raw.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT
                && raw.IS_DEBT_COLLECTION == Constant.IS_TRUE)
            {
                List<HIS_TRANSACTION> debts = new HisTransactionGet().GetByDebtBillId(raw.ID);
                if (IsNotNullOrEmpty(debts))
                {
                    HisTransactionCheck checker = new HisTransactionCheck(param);
                    if (!checker.IsUnLock(debts))
                    {
                        throw new Exception("debts islock");
                    }
                    sqls.Add(DAOWorker.SqlDAO.AddInClause(debts.Select(s => s.ID).ToList(), "UPDATE HIS_TRANSACTION SET DEBT_BILL_ID = NULL WHERE %IN_CLAUSE%", "ID"));
                }
            }
        }

        private void ProcessTransaction(HIS_TRANSACTION raw, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            sqls.Add("DELETE HIS_TRANSACTION WHERE ID = :" + SqlBind.AddP(sqlParams, raw.ID));
        }

        private void ProcessBillFund(HIS_TRANSACTION raw, ref List<string> sqls)
        {
            if (raw.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT)
            {
                HisBillFundFilterQuery fundFilter = new HisBillFundFilterQuery();
                fundFilter.BILL_ID = raw.ID;
                List<HIS_BILL_FUND> billFunds = new HisBillFundGet().Get(fundFilter);
                if (IsNotNullOrEmpty(billFunds))
                {
                    HisBillFundCheck fundChecker = new HisBillFundCheck(param);
                    if (!fundChecker.IsUnLock(billFunds))
                    {
                        throw new Exception("billFunds is lock");
                    }
                    sqls.Add(DAOWorker.SqlDAO.AddInClause(billFunds.Select(s => s.ID).ToList(), "DELETE HIS_BILL_FUND WHERE %IN_CLAUSE%", "ID"));
                }
            }
        }

        private void ProcessSereServBill(HIS_TRANSACTION data, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            if (data.TRANSACTION_TYPE_ID != 3 || !data.TREATMENT_ID.HasValue)
            {
                return;
            }
            List<V_HIS_SERE_SERV_BILL> viewByBillId = new HisSereServBillGet().GetViewByBillId(data.ID);
            if (!IsNotNullOrEmpty(viewByBillId))
            {
                return;
            }
            List<long> list = (from o in viewByBillId
                where o.SERVICE_REQ_ID.HasValue && o.TDL_SERVICE_REQ_TYPE_ID == 6 && o.AMOUNT > 0m
                select o.SERVICE_REQ_ID.Value).ToList();
            if (IsNotNullOrEmpty(list))
            {
                HisExpMestFilterQuery hisExpMestFilterQuery = new HisExpMestFilterQuery();
                hisExpMestFilterQuery.SERVICE_REQ_IDs = list;
                hisExpMestFilterQuery.EXP_MEST_STT_ID = 5L;
                List<HIS_EXP_MEST> list2 = new HisExpMestGet().Get(hisExpMestFilterQuery);
                if (IsNotNullOrEmpty(list2))
                {
                    List<string> values = list2.Select((HIS_EXP_MEST o) => o.EXP_MEST_CODE).ToList();
                    string text = string.Join(",", values);
                    MessageUtil.SetMessage(base.param, Message.Enum.HisBill_BenhNhanDaLinhThuoc, text);
                    throw new Exception("Benh nhan da linh thuoc, khong cho phep huy hoa don neu chua thu hoi het");
                }
            }
            if (!new HisSereServCheck(base.param).HasNoInvoice(viewByBillId.Select((V_HIS_SERE_SERV_BILL s) => s.SERE_SERV_ID).ToList()))
            {
                throw new Exception("Rollback du lieu. ket thuc nghiep vu");
            }
            Mapper.CreateMap<V_HIS_SERE_SERV_BILL, HIS_SERE_SERV_BILL>();
            List<HIS_SERE_SERV_BILL> listData = Mapper.Map<List<HIS_SERE_SERV_BILL>>(viewByBillId);
            if (!new HisSereServBillCheck(base.param).IsUnLock(listData))
            {
                throw new Exception("HisSereServBillCheck.IsUnLock. ket thuc nghiep vu");
            }
            string item = "DELETE HIS_SERE_SERV_BILL WHERE BILL_ID = :" + SqlBind.AddP(sqlParams, data.ID);
            sqls.Add(item);
        }

        private void ProcessSereServDeposit(HIS_TRANSACTION data, List<HIS_SERE_SERV_DEPOSIT> sereServDeposits, ref List<string> sqls)
        {
            if (data.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU || !IsNotNullOrEmpty(sereServDeposits))
                return;

            HisSereServDepositCheck ssDepositChecker = new HisSereServDepositCheck(param);
            if (!ssDepositChecker.IsUnLock(sereServDeposits))
            {
                throw new Exception("HisSereServDepositCheck.IsUnLock");
            }
            sqls.Add(DAOWorker.SqlDAO.AddInClause(sereServDeposits.Select(s => s.ID).ToList(), "DELETE HIS_SERE_SERV_DEPOSIT WHERE %IN_CLAUSE%", "ID"));
        }

        private void ProcessSeseDepoRepay(HIS_TRANSACTION data, ref List<string> sqls)
        {
            if (data.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU)
                return;
            List<HIS_SESE_DEPO_REPAY> seseDepoRepays = new HisSeseDepoRepayGet().GetByRepayId(data.ID);
            if (IsNotNullOrEmpty(seseDepoRepays))
            {
                //get view de lay sereServId check trang thang dang thuc hien
                List<V_HIS_SESE_DEPO_REPAY> views = new HisSeseDepoRepayGet().GetViewByRepayId(data.ID);
                List<long> sereServIds = views.Select(s => s.SERE_SERV_ID).Distinct().ToList();
                List<HIS_SERE_SERV> hisSereServs = new HisSereServGet(param).GetByIds(sereServIds);

                //Neu dich vu o trang thai khong thuc hien thi khong cho huy hoan ung, nguoi dung phai tich thuc hien thi moi cho phep huy
                if (!new HisSereServCheck().HasExecute(hisSereServs))
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSereServ_DichVuKhongThucHienKhongChoPhepHuyHoanUng);
                    throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                }

                HisSeseDepoRepayCheck ssDepoRepayChecker = new HisSeseDepoRepayCheck(param);
                if (!ssDepoRepayChecker.IsUnLock(seseDepoRepays))
                {
                    throw new Exception("HisSereServDepositCheck.IsUnLock");
                }
                sqls.Add(DAOWorker.SqlDAO.AddInClause(seseDepoRepays.Select(s => s.ID).ToList(), "DELETE HIS_SESE_DEPO_REPAY WHERE %IN_CLAUSE%", "ID"));
            }
        }

        /// <summary>
        /// Xoa lien ket hoan ung theo dich vu thanh toan (HIS_SESE_BILL_REPAY) truoc khi xoa giao dich hoan ung.
        /// Da kiem tra o CheckSeseBillRepay
        /// </summary>
        private void ProcessSeseBillRepay(HIS_TRANSACTION data, ref List<string> sqls)
        {
            if (data.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU)
                return;
            List<HIS_SESE_BILL_REPAY> seseBillRepays = new HisSeseBillRepayGet().GetByRepayId(data.ID);
            if (IsNotNullOrEmpty(seseBillRepays))
            {
                sqls.Add(DAOWorker.SqlDAO.AddInClause(seseBillRepays.Select(s => s.ID).ToList(), "DELETE HIS_SESE_BILL_REPAY WHERE %IN_CLAUSE%", "ID"));
            }
        }

        private void ProcessSereServDept(HIS_TRANSACTION data, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            if (data.TRANSACTION_TYPE_ID == 4 && (data.DEBT_TYPE == 1 || data.DEBT_TYPE == 2))
            {
                sqls.Add("DELETE HIS_SERE_SERV_DEBT WHERE DEBT_ID = :" + SqlBind.AddP(sqlParams, data.ID));
            }
        }

        private void ProcessDeptGoods(HIS_TRANSACTION data, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            if (data.TRANSACTION_TYPE_ID == 4 && data.DEBT_TYPE == 3)
            {
                sqls.Add("DELETE HIS_DEBT_GOODS WHERE DEBT_ID = :" + SqlBind.AddP(sqlParams, data.ID));
            }
        }

        private void ProcessSaleExpMest(HIS_TRANSACTION data, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            if (data.TRANSACTION_TYPE_ID == 3 && data.SALE_TYPE_ID == 1)
            {
                List<HIS_EXP_MEST> byBillId = new HisExpMestGet().GetByBillId(data.ID);
                if (!IsNotNullOrEmpty(byBillId))
                {
                    BugUtil.SetBugCode(base.param, Bug.Enum.KXDDDuLieuCanXuLy);
                    throw new Exception("Xoa giao dich thanh toan xuat ban, nhung khong lay duoc phieu xuat ban tuong ung");
                }
                if (HisExpMestCFG.EXPORT_SALE_MUST_BILL && !HisExpMestCFG.DONOT_ALLOW_UNEXPORT_SALE_WHEN_HAS_TRANSACTION)
                {
                    List<string> list = (from s in byBillId
                        where s.EXP_MEST_STT_ID == 5
                        select s.EXP_MEST_CODE).ToList();
                    if (IsNotNullOrEmpty(list))
                    {
                        MessageUtil.SetMessage(base.param, Message.Enum.HisTransaction_PhieuXuatBanChuaHuyThucXuat, string.Join(",", list));
                        throw new Exception("Phieu xuat ban chua xoa thuc xuat. Khong cho phep xoa giao dich");
                    }
                }
                HisExpMestCheck hisExpMestCheck = new HisExpMestCheck(base.param);
                if (!hisExpMestCheck.IsUnlock(byBillId))
                {
                    throw new Exception("HisExpMestCheck.IsUnLock");
                }
                sqls.Add(DAOWorker.SqlDAO.AddInClause(byBillId.Select((HIS_EXP_MEST s) => s.ID).ToList(), "UPDATE HIS_EXP_MEST SET BILL_ID = NULL WHERE %IN_CLAUSE%", "ID"));
            }
            else if (data.TRANSACTION_TYPE_ID == 4 && data.DEBT_TYPE == 3)
            {
                sqls.Add("UPDATE HIS_EXP_MEST SET DEBT_ID = NULL WHERE DEBT_ID = :" + SqlBind.AddP(sqlParams, data.ID));
            }
        }

        private void ProcessVaccination(HIS_TRANSACTION data, ref List<string> sqls)
        {
            if (data.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT
                && data.SALE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SALE_TYPE.ID__SALE_VACCIN)
            {
                List<HIS_VACCINATION> vaccinations = new HisVaccinationGet().GetByBillId(data.ID);
                if (IsNotNullOrEmpty(vaccinations))
                {
                    HisVaccinationCheck vaccChecker = new HisVaccinationCheck(param);
                    if (!vaccChecker.IsUnLock(vaccinations))
                    {
                        throw new Exception("HisVaccinationCheck.IsUnLock");
                    }
                    sqls.Add(DAOWorker.SqlDAO.AddInClause(vaccinations.Select(s => s.ID).ToList(), "UPDATE HIS_VACCINATION SET BILL_ID = NULL WHERE %IN_CLAUSE%", "ID"));
                }
                else
                {
                    LogSystem.Warn("Xoa giao dich thanh toan vaccin, nhung khong lay duoc yeu cau tiem vaccin nao tuong ung");
                }
            }
        }

        private void ProcessBillGoods(HIS_TRANSACTION data, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            if (data.TRANSACTION_TYPE_ID == 3 && (data.SALE_TYPE_ID == 2 || data.SALE_TYPE_ID == 1))
            {
                string item = "DELETE FROM HIS_BILL_GOODS WHERE BILL_ID = :" + SqlBind.AddP(sqlParams, data.ID) + " ";
                sqls.Add(item);
            }
        }

        private void ProcessDepositReq(HIS_TRANSACTION data, ref List<string> sqls)
        {
            if (data.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU)
                return;
            List<HIS_DEPOSIT_REQ> depositReqs = new HisDepositReqGet().GetByDepositId(data.ID);
            if (IsNotNullOrEmpty(depositReqs))
            {
                HisDepositReqCheck depositReqChecker = new HisDepositReqCheck(param);
                if (!depositReqChecker.IsUnLock(depositReqs))
                {
                    throw new Exception("HisDepositReqCheck.IsUnLock");
                }
                sqls.Add(DAOWorker.SqlDAO.AddInClause(depositReqs.Select(s => s.ID).ToList(), "UPDATE HIS_DEPOSIT_REQ SET DEPOSIT_ID = NULL WHERE %IN_CLAUSE%", "ID"));
            }
        }

    }
}
