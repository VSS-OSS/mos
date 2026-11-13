using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsMapping
{
    partial class HisMimsMappingCreate : BusinessBase
    {
		private List<HIS_MIMS_MAPPING> recentHisMimsMappings = new List<HIS_MIMS_MAPPING>();
		
        internal HisMimsMappingCreate()
            : base()
        {

        }

        internal HisMimsMappingCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_MIMS_MAPPING data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisMimsMappingCheck checker = new HisMimsMappingCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisMimsMappingDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsMapping_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisMimsMapping that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisMimsMappings.Add(data);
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
		
		internal bool CreateList(List<HIS_MIMS_MAPPING> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMimsMappingCheck checker = new HisMimsMappingCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisMimsMappingDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsMapping_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisMimsMapping that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisMimsMappings.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisMimsMappings))
            {
                if (!DAOWorker.HisMimsMappingDAO.TruncateList(this.recentHisMimsMappings))
                {
                    LogSystem.Warn("Rollback du lieu HisMimsMapping that bai, can kiem tra lai." + LogUtil.TraceData("recentHisMimsMappings", this.recentHisMimsMappings));
                }
				this.recentHisMimsMappings = null;
            }
        }
    }
}
