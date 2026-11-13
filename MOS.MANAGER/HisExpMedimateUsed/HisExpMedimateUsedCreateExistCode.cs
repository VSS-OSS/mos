using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisExpMedimateUsed
{
    partial class HisExpMedimateUsedCreate : BusinessBase
    {
		private List<HIS_EXP_MEDIMATE_USED> recentHisExpMedimateUseds = new List<HIS_EXP_MEDIMATE_USED>();
		
        internal HisExpMedimateUsedCreate()
            : base()
        {

        }

        internal HisExpMedimateUsedCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_EXP_MEDIMATE_USED data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisExpMedimateUsedCheck checker = new HisExpMedimateUsedCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.EXP_MEDIMATE_USED_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisExpMedimateUsedDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisExpMedimateUsed_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisExpMedimateUsed that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisExpMedimateUseds.Add(data);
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
            if (IsNotNullOrEmpty(this.recentHisExpMedimateUseds))
            {
                if (!DAOWorker.HisExpMedimateUsedDAO.TruncateList(this.recentHisExpMedimateUseds))
                {
                    LogSystem.Warn("Rollback du lieu HisExpMedimateUsed that bai, can kiem tra lai." + LogUtil.TraceData("recentHisExpMedimateUseds", this.recentHisExpMedimateUseds));
                }
				this.recentHisExpMedimateUseds = null;
            }
        }
    }
}
