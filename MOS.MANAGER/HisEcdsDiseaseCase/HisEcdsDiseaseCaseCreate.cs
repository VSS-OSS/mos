using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisEcdsDiseaseCase
{
    partial class HisEcdsDiseaseCaseCreate : BusinessBase
    {
		private List<HIS_ECDS_DISEASE_CASE> recentHisEcdsDiseaseCases = new List<HIS_ECDS_DISEASE_CASE>();
		
        internal HisEcdsDiseaseCaseCreate()
            : base()
        {

        }

        internal HisEcdsDiseaseCaseCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_ECDS_DISEASE_CASE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisEcdsDiseaseCaseCheck checker = new HisEcdsDiseaseCaseCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisEcdsDiseaseCaseDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisEcdsDiseaseCase_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisEcdsDiseaseCase that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisEcdsDiseaseCases.Add(data);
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
		
		internal bool CreateList(List<HIS_ECDS_DISEASE_CASE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisEcdsDiseaseCaseCheck checker = new HisEcdsDiseaseCaseCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisEcdsDiseaseCaseDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisEcdsDiseaseCase_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisEcdsDiseaseCase that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisEcdsDiseaseCases.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisEcdsDiseaseCases))
            {
                if (!DAOWorker.HisEcdsDiseaseCaseDAO.TruncateList(this.recentHisEcdsDiseaseCases))
                {
                    LogSystem.Warn("Rollback du lieu HisEcdsDiseaseCase that bai, can kiem tra lai." + LogUtil.TraceData("recentHisEcdsDiseaseCases", this.recentHisEcdsDiseaseCases));
                }
				this.recentHisEcdsDiseaseCases = null;
            }
        }
    }
}
