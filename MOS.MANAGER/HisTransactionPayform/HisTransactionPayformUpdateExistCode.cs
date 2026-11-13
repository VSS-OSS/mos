using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransactionPayform
{
    partial class HisTransactionPayformUpdate : BusinessBase
    {
		private List<HIS_TRANSACTION_PAYFORM> beforeUpdateHisTransactionPayforms = new List<HIS_TRANSACTION_PAYFORM>();
		
        internal HisTransactionPayformUpdate()
            : base()
        {

        }

        internal HisTransactionPayformUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_TRANSACTION_PAYFORM data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTransactionPayformCheck checker = new HisTransactionPayformCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_TRANSACTION_PAYFORM raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.TRANSACTION_PAYFORM_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisTransactionPayformDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransactionPayform_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTransactionPayform that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisTransactionPayforms.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_TRANSACTION_PAYFORM> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisTransactionPayformCheck checker = new HisTransactionPayformCheck(param);
                List<HIS_TRANSACTION_PAYFORM> listRaw = new List<HIS_TRANSACTION_PAYFORM>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.TRANSACTION_PAYFORM_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisTransactionPayformDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransactionPayform_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisTransactionPayform that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisTransactionPayforms.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisTransactionPayforms))
            {
                if (!DAOWorker.HisTransactionPayformDAO.UpdateList(this.beforeUpdateHisTransactionPayforms))
                {
                    LogSystem.Warn("Rollback du lieu HisTransactionPayform that bai, can kiem tra lai." + LogUtil.TraceData("HisTransactionPayforms", this.beforeUpdateHisTransactionPayforms));
                }
				this.beforeUpdateHisTransactionPayforms = null;
            }
        }
    }
}
