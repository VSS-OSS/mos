using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisCurrency
{
    partial class HisCurrencyUpdate : BusinessBase
    {
		private List<HIS_CURRENCY> beforeUpdateHisCurrencys = new List<HIS_CURRENCY>();
		
        internal HisCurrencyUpdate()
            : base()
        {

        }

        internal HisCurrencyUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_CURRENCY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisCurrencyCheck checker = new HisCurrencyCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_CURRENCY raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.CURRENCY_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisCurrencyDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisCurrency_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisCurrency that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisCurrencys.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_CURRENCY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisCurrencyCheck checker = new HisCurrencyCheck(param);
                List<HIS_CURRENCY> listRaw = new List<HIS_CURRENCY>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.CURRENCY_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisCurrencyDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisCurrency_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisCurrency that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisCurrencys.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisCurrencys))
            {
                if (!DAOWorker.HisCurrencyDAO.UpdateList(this.beforeUpdateHisCurrencys))
                {
                    LogSystem.Warn("Rollback du lieu HisCurrency that bai, can kiem tra lai." + LogUtil.TraceData("HisCurrencys", this.beforeUpdateHisCurrencys));
                }
				this.beforeUpdateHisCurrencys = null;
            }
        }
    }
}
