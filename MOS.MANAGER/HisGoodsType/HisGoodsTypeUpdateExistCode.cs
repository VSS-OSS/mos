using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisGoodsType
{
    partial class HisGoodsTypeUpdate : BusinessBase
    {
		private List<HIS_GOODS_TYPE> beforeUpdateHisGoodsTypes = new List<HIS_GOODS_TYPE>();
		
        internal HisGoodsTypeUpdate()
            : base()
        {

        }

        internal HisGoodsTypeUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_GOODS_TYPE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisGoodsTypeCheck checker = new HisGoodsTypeCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_GOODS_TYPE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.GOODS_TYPE_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisGoodsTypeDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisGoodsType_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisGoodsType that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisGoodsTypes.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_GOODS_TYPE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisGoodsTypeCheck checker = new HisGoodsTypeCheck(param);
                List<HIS_GOODS_TYPE> listRaw = new List<HIS_GOODS_TYPE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.GOODS_TYPE_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisGoodsTypeDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisGoodsType_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisGoodsType that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisGoodsTypes.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisGoodsTypes))
            {
                if (!DAOWorker.HisGoodsTypeDAO.UpdateList(this.beforeUpdateHisGoodsTypes))
                {
                    LogSystem.Warn("Rollback du lieu HisGoodsType that bai, can kiem tra lai." + LogUtil.TraceData("HisGoodsTypes", this.beforeUpdateHisGoodsTypes));
                }
				this.beforeUpdateHisGoodsTypes = null;
            }
        }
    }
}
