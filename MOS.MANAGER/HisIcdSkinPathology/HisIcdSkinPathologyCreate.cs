using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisIcdSkinPathology
{
    partial class HisIcdSkinPathologyCreate : BusinessBase
    {
		private List<HIS_ICD_SKIN_PATHOLOGY> recentHisIcdSkinPathologys = new List<HIS_ICD_SKIN_PATHOLOGY>();
		
        internal HisIcdSkinPathologyCreate()
            : base()
        {

        }

        internal HisIcdSkinPathologyCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_ICD_SKIN_PATHOLOGY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisIcdSkinPathologyCheck checker = new HisIcdSkinPathologyCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisIcdSkinPathologyDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisIcdSkinPathology_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisIcdSkinPathology that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisIcdSkinPathologys.Add(data);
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
		
		internal bool CreateList(List<HIS_ICD_SKIN_PATHOLOGY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisIcdSkinPathologyCheck checker = new HisIcdSkinPathologyCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisIcdSkinPathologyDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisIcdSkinPathology_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisIcdSkinPathology that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisIcdSkinPathologys.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisIcdSkinPathologys))
            {
                if (!DAOWorker.HisIcdSkinPathologyDAO.TruncateList(this.recentHisIcdSkinPathologys))
                {
                    LogSystem.Warn("Rollback du lieu HisIcdSkinPathology that bai, can kiem tra lai." + LogUtil.TraceData("recentHisIcdSkinPathologys", this.recentHisIcdSkinPathologys));
                }
				this.recentHisIcdSkinPathologys = null;
            }
        }
    }
}
