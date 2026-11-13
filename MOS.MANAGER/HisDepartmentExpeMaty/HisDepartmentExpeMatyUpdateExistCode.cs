using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisDepartmentExpeMaty
{
    partial class HisDepartmentExpeMatyUpdate : BusinessBase
    {
		private List<HIS_DEPARTMENT_EXPE_MATY> beforeUpdateHisDepartmentExpeMatys = new List<HIS_DEPARTMENT_EXPE_MATY>();
		
        internal HisDepartmentExpeMatyUpdate()
            : base()
        {

        }

        internal HisDepartmentExpeMatyUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_DEPARTMENT_EXPE_MATY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDepartmentExpeMatyCheck checker = new HisDepartmentExpeMatyCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_DEPARTMENT_EXPE_MATY raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.DEPARTMENT_EXPE_MATY_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisDepartmentExpeMatyDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDepartmentExpeMaty_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisDepartmentExpeMaty that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisDepartmentExpeMatys.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_DEPARTMENT_EXPE_MATY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisDepartmentExpeMatyCheck checker = new HisDepartmentExpeMatyCheck(param);
                List<HIS_DEPARTMENT_EXPE_MATY> listRaw = new List<HIS_DEPARTMENT_EXPE_MATY>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.DEPARTMENT_EXPE_MATY_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisDepartmentExpeMatyDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDepartmentExpeMaty_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisDepartmentExpeMaty that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisDepartmentExpeMatys.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisDepartmentExpeMatys))
            {
                if (!DAOWorker.HisDepartmentExpeMatyDAO.UpdateList(this.beforeUpdateHisDepartmentExpeMatys))
                {
                    LogSystem.Warn("Rollback du lieu HisDepartmentExpeMaty that bai, can kiem tra lai." + LogUtil.TraceData("HisDepartmentExpeMatys", this.beforeUpdateHisDepartmentExpeMatys));
                }
				this.beforeUpdateHisDepartmentExpeMatys = null;
            }
        }
    }
}
