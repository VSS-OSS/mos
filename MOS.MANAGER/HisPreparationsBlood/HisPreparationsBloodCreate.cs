using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPreparationsBlood
{
    partial class HisPreparationsBloodCreate : BusinessBase
    {
		private List<HIS_PREPARATIONS_BLOOD> recentHisPreparationsBloods = new List<HIS_PREPARATIONS_BLOOD>();
		
        internal HisPreparationsBloodCreate()
            : base()
        {

        }

        internal HisPreparationsBloodCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_PREPARATIONS_BLOOD data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPreparationsBloodCheck checker = new HisPreparationsBloodCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.PREPARATIONS_BLOOD_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisPreparationsBloodDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPreparationsBlood_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisPreparationsBlood that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisPreparationsBloods.Add(data);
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
		
		internal bool CreateList(List<HIS_PREPARATIONS_BLOOD> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPreparationsBloodCheck checker = new HisPreparationsBloodCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.PREPARATIONS_BLOOD_CODE, null);
                }
                if (valid)
                {
                    if (!DAOWorker.HisPreparationsBloodDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPreparationsBlood_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisPreparationsBlood that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisPreparationsBloods.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisPreparationsBloods))
            {
                if (!DAOWorker.HisPreparationsBloodDAO.TruncateList(this.recentHisPreparationsBloods))
                {
                    LogSystem.Warn("Rollback du lieu HisPreparationsBlood that bai, can kiem tra lai." + LogUtil.TraceData("recentHisPreparationsBloods", this.recentHisPreparationsBloods));
                }
				this.recentHisPreparationsBloods = null;
            }
        }
    }
}
