using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsAllergyMapping
{
    partial class HisMimsAllergyMappingCreate : BusinessBase
    {
		private List<HIS_MIMS_ALLERGY_MAPPING> recentHisMimsAllergyMappings = new List<HIS_MIMS_ALLERGY_MAPPING>();
		
        internal HisMimsAllergyMappingCreate()
            : base()
        {

        }

        internal HisMimsAllergyMappingCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_MIMS_ALLERGY_MAPPING data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisMimsAllergyMappingCheck checker = new HisMimsAllergyMappingCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisMimsAllergyMappingDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsAllergyMapping_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisMimsAllergyMapping that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisMimsAllergyMappings.Add(data);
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
		
		internal bool CreateList(List<HIS_MIMS_ALLERGY_MAPPING> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisMimsAllergyMappingCheck checker = new HisMimsAllergyMappingCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisMimsAllergyMappingDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisMimsAllergyMapping_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisMimsAllergyMapping that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisMimsAllergyMappings.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisMimsAllergyMappings))
            {
                if (!DAOWorker.HisMimsAllergyMappingDAO.TruncateList(this.recentHisMimsAllergyMappings))
                {
                    LogSystem.Warn("Rollback du lieu HisMimsAllergyMapping that bai, can kiem tra lai." + LogUtil.TraceData("recentHisMimsAllergyMappings", this.recentHisMimsAllergyMappings));
                }
				this.recentHisMimsAllergyMappings = null;
            }
        }
    }
}
