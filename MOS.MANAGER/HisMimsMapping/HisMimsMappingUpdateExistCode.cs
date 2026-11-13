using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisMimsMapping
{
    partial class HisMimsMappingUpdate : BusinessBase
    {
		private List<HIS_MIMS_MAPPING> beforeUpdateHisMimsMappings = new List<HIS_MIMS_MAPPING>();
		
        internal HisMimsMappingUpdate()
            : base()
        {

        }

        internal HisMimsMappingUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_MIMS_MAPPING data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisMimsMappingCheck checker = new HisMimsMappingCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_MIMS_MAPPING raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.MIMS_MAPPING_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisMimsMappingDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsMapping_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisMimsMapping that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisMimsMappings.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_MIMS_MAPPING> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMimsMappingCheck checker = new HisMimsMappingCheck(param);
                List<HIS_MIMS_MAPPING> listRaw = new List<HIS_MIMS_MAPPING>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.MIMS_MAPPING_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisMimsMappingDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsMapping_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisMimsMapping that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisMimsMappings.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisMimsMappings))
            {
                if (!DAOWorker.HisMimsMappingDAO.UpdateList(this.beforeUpdateHisMimsMappings))
                {
                    LogSystem.Warn("Rollback du lieu HisMimsMapping that bai, can kiem tra lai." + LogUtil.TraceData("HisMimsMappings", this.beforeUpdateHisMimsMappings));
                }
				this.beforeUpdateHisMimsMappings = null;
            }
        }
    }
}
