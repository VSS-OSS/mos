using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBltyPreparations
{
    partial class HisBltyPreparationsCreate : BusinessBase
    {
		private List<HIS_BLTY_PREPARATIONS> recentHisBltyPreparationss = new List<HIS_BLTY_PREPARATIONS>();
		
        internal HisBltyPreparationsCreate()
            : base()
        {

        }

        internal HisBltyPreparationsCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_BLTY_PREPARATIONS data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBltyPreparationsCheck checker = new HisBltyPreparationsCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisBltyPreparationsDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBltyPreparations_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisBltyPreparations that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisBltyPreparationss.Add(data);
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
		
		internal bool CreateList(List<HIS_BLTY_PREPARATIONS> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisBltyPreparationsCheck checker = new HisBltyPreparationsCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisBltyPreparationsDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBltyPreparations_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisBltyPreparations that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisBltyPreparationss.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisBltyPreparationss))
            {
                if (!DAOWorker.HisBltyPreparationsDAO.TruncateList(this.recentHisBltyPreparationss))
                {
                    LogSystem.Warn("Rollback du lieu HisBltyPreparations that bai, can kiem tra lai." + LogUtil.TraceData("recentHisBltyPreparationss", this.recentHisBltyPreparationss));
                }
				this.recentHisBltyPreparationss = null;
            }
        }
    }
}
