using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisMimsAllergyMapping
{
    partial class HisMimsAllergyMappingUpdate : BusinessBase
    {
		private List<HIS_MIMS_ALLERGY_MAPPING> beforeUpdateHisMimsAllergyMappings = new List<HIS_MIMS_ALLERGY_MAPPING>();
		
        internal HisMimsAllergyMappingUpdate()
            : base()
        {

        }

        internal HisMimsAllergyMappingUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_MIMS_ALLERGY_MAPPING data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisMimsAllergyMappingCheck checker = new HisMimsAllergyMappingCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_MIMS_ALLERGY_MAPPING raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.MIMS_ALLERGY_MAPPING_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisMimsAllergyMappingDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsAllergyMapping_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisMimsAllergyMapping that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisMimsAllergyMappings.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_MIMS_ALLERGY_MAPPING> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMimsAllergyMappingCheck checker = new HisMimsAllergyMappingCheck(param);
                List<HIS_MIMS_ALLERGY_MAPPING> listRaw = new List<HIS_MIMS_ALLERGY_MAPPING>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.MIMS_ALLERGY_MAPPING_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisMimsAllergyMappingDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsAllergyMapping_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisMimsAllergyMapping that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisMimsAllergyMappings.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisMimsAllergyMappings))
            {
                if (!DAOWorker.HisMimsAllergyMappingDAO.UpdateList(this.beforeUpdateHisMimsAllergyMappings))
                {
                    LogSystem.Warn("Rollback du lieu HisMimsAllergyMapping that bai, can kiem tra lai." + LogUtil.TraceData("HisMimsAllergyMappings", this.beforeUpdateHisMimsAllergyMappings));
                }
				this.beforeUpdateHisMimsAllergyMappings = null;
            }
        }
    }
}
