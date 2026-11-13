using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCareLevel
{
    partial class HisCareLevelCreate : BusinessBase
    {
		private List<HIS_CARE_LEVEL> recentHisCareLevels = new List<HIS_CARE_LEVEL>();
		
        internal HisCareLevelCreate()
            : base()
        {

        }

        internal HisCareLevelCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_CARE_LEVEL data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisCareLevelCheck checker = new HisCareLevelCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.CARE_LEVEL_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisCareLevelDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisCareLevel_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisCareLevel that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisCareLevels.Add(data);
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
            if (IsNotNullOrEmpty(this.recentHisCareLevels))
            {
                if (!DAOWorker.HisCareLevelDAO.TruncateList(this.recentHisCareLevels))
                {
                    LogSystem.Warn("Rollback du lieu HisCareLevel that bai, can kiem tra lai." + LogUtil.TraceData("recentHisCareLevels", this.recentHisCareLevels));
                }
				this.recentHisCareLevels = null;
            }
        }
    }
}
