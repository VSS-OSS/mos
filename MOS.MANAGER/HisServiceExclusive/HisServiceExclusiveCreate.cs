using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceExclusive
{
    partial class HisServiceExclusiveCreate : BusinessBase
    {
		private List<HIS_SERVICE_EXCLUSIVE> recentHisServiceExclusives = new List<HIS_SERVICE_EXCLUSIVE>();
		
        internal HisServiceExclusiveCreate()
            : base()
        {

        }

        internal HisServiceExclusiveCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SERVICE_EXCLUSIVE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisServiceExclusiveCheck checker = new HisServiceExclusiveCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.VerifyExclusivePair(data);
                if (valid)
                {
					if (!DAOWorker.HisServiceExclusiveDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceExclusive_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisServiceExclusive that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisServiceExclusives.Add(data);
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
		
		internal bool CreateList(List<HIS_SERVICE_EXCLUSIVE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisServiceExclusiveCheck checker = new HisServiceExclusiveCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                valid = valid && checker.VerifyExclusivePairs(listData);
                if (valid)
                {
                    if (!DAOWorker.HisServiceExclusiveDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceExclusive_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisServiceExclusive that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisServiceExclusives.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisServiceExclusives))
            {
                if (!DAOWorker.HisServiceExclusiveDAO.TruncateList(this.recentHisServiceExclusives))
                {
                    LogSystem.Warn("Rollback du lieu HisServiceExclusive that bai, can kiem tra lai." + LogUtil.TraceData("recentHisServiceExclusives", this.recentHisServiceExclusives));
                }
				this.recentHisServiceExclusives = null;
            }
        }
    }
}
