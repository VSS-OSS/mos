using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisProductInfo
{
    partial class HisProductInfoUpdate : BusinessBase
    {
		private List<HIS_PRODUCT_INFO> beforeUpdateHisProductInfos = new List<HIS_PRODUCT_INFO>();
		
        internal HisProductInfoUpdate()
            : base()
        {

        }

        internal HisProductInfoUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_PRODUCT_INFO data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisProductInfoCheck checker = new HisProductInfoCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_PRODUCT_INFO raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.PRODUCT_INFO_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisProductInfoDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisProductInfo_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisProductInfo that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisProductInfos.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_PRODUCT_INFO> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisProductInfoCheck checker = new HisProductInfoCheck(param);
                List<HIS_PRODUCT_INFO> listRaw = new List<HIS_PRODUCT_INFO>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.PRODUCT_INFO_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisProductInfoDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisProductInfo_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisProductInfo that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisProductInfos.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisProductInfos))
            {
                if (!DAOWorker.HisProductInfoDAO.UpdateList(this.beforeUpdateHisProductInfos))
                {
                    LogSystem.Warn("Rollback du lieu HisProductInfo that bai, can kiem tra lai." + LogUtil.TraceData("HisProductInfos", this.beforeUpdateHisProductInfos));
                }
				this.beforeUpdateHisProductInfos = null;
            }
        }
    }
}
