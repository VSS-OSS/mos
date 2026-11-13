using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSeseBillRepay
{
    partial class HisSeseBillRepayUpdate : BusinessBase
    {
        private List<HIS_SESE_BILL_REPAY> beforeUpdateHisSeseBillRepays = new List<HIS_SESE_BILL_REPAY>();

        internal HisSeseBillRepayUpdate()
            : base()
        {

        }

        internal HisSeseBillRepayUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SESE_BILL_REPAY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSeseBillRepayCheck checker = new HisSeseBillRepayCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_SESE_BILL_REPAY raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    this.beforeUpdateHisSeseBillRepays.Add(raw);
                    if (!DAOWorker.HisSeseBillRepayDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSeseBillRepay_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSeseBillRepay that bai." + LogUtil.TraceData("data", data));
                    }

                    result = true;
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

        internal bool UpdateList(List<HIS_SESE_BILL_REPAY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSeseBillRepayCheck checker = new HisSeseBillRepayCheck(param);
                List<HIS_SESE_BILL_REPAY> listRaw = new List<HIS_SESE_BILL_REPAY>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    this.beforeUpdateHisSeseBillRepays.AddRange(listRaw);
                    if (!DAOWorker.HisSeseBillRepayDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSeseBillRepay_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSeseBillRepay that bai." + LogUtil.TraceData("listData", listData));
                    }
                    result = true;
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

        internal bool UpdateList(List<HIS_SESE_BILL_REPAY> listData, List<HIS_SESE_BILL_REPAY> listBefore)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSeseBillRepayCheck checker = new HisSeseBillRepayCheck(param);
                valid = valid && checker.IsUnLock(listBefore);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    this.beforeUpdateHisSeseBillRepays.AddRange(listBefore);
                    if (!DAOWorker.HisSeseBillRepayDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSeseBillRepay_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSeseBillRepay that bai." + LogUtil.TraceData("listData", listData));
                    }
                    result = true;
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisSeseBillRepays))
            {
                if (!DAOWorker.HisSeseBillRepayDAO.UpdateList(this.beforeUpdateHisSeseBillRepays))
                {
                    LogSystem.Warn("Rollback du lieu HisSeseBillRepay that bai, can kiem tra lai." + LogUtil.TraceData("HisSeseBillRepays", this.beforeUpdateHisSeseBillRepays));
                }
            }
        }
    }
}
