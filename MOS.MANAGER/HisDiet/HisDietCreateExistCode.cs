using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDiet
{
    partial class HisDietCreate : BusinessBase
    {
		private List<HIS_DIET> recentHisDiets = new List<HIS_DIET>();
		
        internal HisDietCreate()
            : base()
        {

        }

        internal HisDietCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_DIET data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDietCheck checker = new HisDietCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.DIET_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisDietDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDiet_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisDiet that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisDiets.Add(data);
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
            if (IsNotNullOrEmpty(this.recentHisDiets))
            {
                if (!DAOWorker.HisDietDAO.TruncateList(this.recentHisDiets))
                {
                    LogSystem.Warn("Rollback du lieu HisDiet that bai, can kiem tra lai." + LogUtil.TraceData("recentHisDiets", this.recentHisDiets));
                }
				this.recentHisDiets = null;
            }
        }
    }
}
