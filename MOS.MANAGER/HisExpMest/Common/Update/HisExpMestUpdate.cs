using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisMediStock;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisExpMest.Common.Update
{
    partial class HisExpMestUpdate : BusinessBase
    {
        private List<HIS_EXP_MEST> beforeUpdateHisExpMests = new List<HIS_EXP_MEST>();
        private List<HIS_EXP_MEST> beforeUpdateKeepPaymentInfos = new List<HIS_EXP_MEST>();

        /// <summary>
        /// Cac cot thong tin thanh toan do nghiep vu thu tien/chot no gan bang SQL rieng.
        /// Nghiep vu sua phieu khong duoc ghi de cac cot nay (tranh ghi de BILL_ID ve NULL khi thu tien dong thoi)
        /// </summary>
        private static readonly List<string> PAYMENT_INFO_FIELDS = new List<string>() { "BILL_ID", "DEBT_ID", "CASHIER_LOGINNAME", "CASHIER_USERNAME" };

        internal HisExpMestUpdate()
            : base()
        {

        }

        internal HisExpMestUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_EXP_MEST data, HIS_EXP_MEST beforeUpdate)
        {
            return this.UpdateList(new List<HIS_EXP_MEST>() { data }, new List<HIS_EXP_MEST>() { beforeUpdate });
        }

        internal bool UpdateList(List<HIS_EXP_MEST> listData, List<HIS_EXP_MEST> beforeUpdates)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisExpMestCheck checker = new HisExpMestCheck(param);
                HisMediStockCheck mediStockChecker = new HisMediStockCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                foreach (var beforeUpdate in beforeUpdates)
                {
                    valid = valid && checker.IsUnlock(beforeUpdate);
                    valid = valid && checker.HasNoNationalCode(beforeUpdate);
                    valid = valid && mediStockChecker.IsUnLockCache(beforeUpdate.MEDI_STOCK_ID);
                }
                if (valid)
                {
                    if (!DAOWorker.HisExpMestDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisExpMest_ThemMoiThatBai);
                        throw new Exception("Sua thong tin HisExpMest that bai." + LogUtil.TraceData("listData", listData));
                    }
                    result = true;
                    this.beforeUpdateHisExpMests.AddRange(beforeUpdates);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Cap nhat phieu xuat nhung giu nguyen thong tin thanh toan dang co trong DB (BILL_ID, DEBT_ID, CASHIER_LOGINNAME, CASHIER_USERNAME)
        /// </summary>
        internal bool UpdateKeepPaymentInfo(HIS_EXP_MEST data, HIS_EXP_MEST beforeUpdate)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNull(data) && IsNotNull(beforeUpdate);
                HisExpMestCheck checker = new HisExpMestCheck(param);
                HisMediStockCheck mediStockChecker = new HisMediStockCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.IsUnlock(beforeUpdate);
                valid = valid && checker.HasNoNationalCode(beforeUpdate);
                valid = valid && mediStockChecker.IsUnLockCache(beforeUpdate.MEDI_STOCK_ID);
                if (valid)
                {
                    if (!DAOWorker.HisExpMestDAO.UpdateList(new List<HIS_EXP_MEST>() { data }, PAYMENT_INFO_FIELDS))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisExpMest_CapNhatThatBai);
                        throw new Exception("Sua thong tin HisExpMest that bai." + LogUtil.TraceData("data", data));
                    }
                    result = true;
                    this.beforeUpdateKeepPaymentInfos.Add(beforeUpdate);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }

            return result;
        }

        internal void RollbackData()
        {
            if (IsNotNullOrEmpty(this.beforeUpdateHisExpMests))
            {
                if (!DAOWorker.HisExpMestDAO.UpdateList(this.beforeUpdateHisExpMests))
                {
                    LogSystem.Warn("Rollback du lieu HisExpMest that bai, can kiem tra lai." + LogUtil.TraceData("beforeUpdateHisExpMests", this.beforeUpdateHisExpMests));
                }
            }
            if (IsNotNullOrEmpty(this.beforeUpdateKeepPaymentInfos))
            {
                if (!DAOWorker.HisExpMestDAO.UpdateList(this.beforeUpdateKeepPaymentInfos, PAYMENT_INFO_FIELDS))
                {
                    LogSystem.Warn("Rollback du lieu HisExpMest that bai, can kiem tra lai." + LogUtil.TraceData("beforeUpdateKeepPaymentInfos", this.beforeUpdateKeepPaymentInfos));
                }
            }
        }
    }
}
