using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidMetyAdjust
{
    partial class HisBidMetyAdjustCreate : BusinessBase
    {
		private List<HIS_BID_METY_ADJUST> recentHisBidMetyAdjusts = new List<HIS_BID_METY_ADJUST>();
		
        internal HisBidMetyAdjustCreate()
            : base()
        {

        }

        internal HisBidMetyAdjustCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_BID_METY_ADJUST data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBidMetyAdjustCheck checker = new HisBidMetyAdjustCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisBidMetyAdjustDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBidMetyAdjust_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisBidMetyAdjust that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisBidMetyAdjusts.Add(data);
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
		
		internal bool CreateList(List<HIS_BID_METY_ADJUST> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisBidMetyAdjustCheck checker = new HisBidMetyAdjustCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisBidMetyAdjustDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBidMetyAdjust_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisBidMetyAdjust that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisBidMetyAdjusts.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisBidMetyAdjusts))
            {
                if (!DAOWorker.HisBidMetyAdjustDAO.TruncateList(this.recentHisBidMetyAdjusts))
                {
                    LogSystem.Warn("Rollback du lieu HisBidMetyAdjust that bai, can kiem tra lai." + LogUtil.TraceData("recentHisBidMetyAdjusts", this.recentHisBidMetyAdjusts));
                }
				this.recentHisBidMetyAdjusts = null;
            }
        }
    }
}
