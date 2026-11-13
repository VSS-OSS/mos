using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidMatyAdjust
{
    partial class HisBidMatyAdjustCreate : BusinessBase
    {
		private List<HIS_BID_MATY_ADJUST> recentHisBidMatyAdjusts = new List<HIS_BID_MATY_ADJUST>();
		
        internal HisBidMatyAdjustCreate()
            : base()
        {

        }

        internal HisBidMatyAdjustCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_BID_MATY_ADJUST data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBidMatyAdjustCheck checker = new HisBidMatyAdjustCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisBidMatyAdjustDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBidMatyAdjust_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisBidMatyAdjust that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisBidMatyAdjusts.Add(data);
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
		
		internal bool CreateList(List<HIS_BID_MATY_ADJUST> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisBidMatyAdjustCheck checker = new HisBidMatyAdjustCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisBidMatyAdjustDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBidMatyAdjust_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisBidMatyAdjust that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisBidMatyAdjusts.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisBidMatyAdjusts))
            {
                if (!DAOWorker.HisBidMatyAdjustDAO.TruncateList(this.recentHisBidMatyAdjusts))
                {
                    LogSystem.Warn("Rollback du lieu HisBidMatyAdjust that bai, can kiem tra lai." + LogUtil.TraceData("recentHisBidMatyAdjusts", this.recentHisBidMatyAdjusts));
                }
				this.recentHisBidMatyAdjusts = null;
            }
        }
    }
}
