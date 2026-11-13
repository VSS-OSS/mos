using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDepartmentExpeMaty
{
    partial class HisDepartmentExpeMatyCreate : BusinessBase
    {
		private List<HIS_DEPARTMENT_EXPE_MATY> recentHisDepartmentExpeMatys = new List<HIS_DEPARTMENT_EXPE_MATY>();
		
        internal HisDepartmentExpeMatyCreate()
            : base()
        {

        }

        internal HisDepartmentExpeMatyCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_DEPARTMENT_EXPE_MATY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDepartmentExpeMatyCheck checker = new HisDepartmentExpeMatyCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.DEPARTMENT_EXPE_MATY_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisDepartmentExpeMatyDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDepartmentExpeMaty_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisDepartmentExpeMaty that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisDepartmentExpeMatys.Add(data);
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
            if (IsNotNullOrEmpty(this.recentHisDepartmentExpeMatys))
            {
                if (!DAOWorker.HisDepartmentExpeMatyDAO.TruncateList(this.recentHisDepartmentExpeMatys))
                {
                    LogSystem.Warn("Rollback du lieu HisDepartmentExpeMaty that bai, can kiem tra lai." + LogUtil.TraceData("recentHisDepartmentExpeMatys", this.recentHisDepartmentExpeMatys));
                }
				this.recentHisDepartmentExpeMatys = null;
            }
        }
    }
}
