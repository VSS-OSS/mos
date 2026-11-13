using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisEcdsDiseaseCase
{
    partial class HisEcdsDiseaseCaseUpdate : BusinessBase
    {
		private List<HIS_ECDS_DISEASE_CASE> beforeUpdateHisEcdsDiseaseCases = new List<HIS_ECDS_DISEASE_CASE>();
		
        internal HisEcdsDiseaseCaseUpdate()
            : base()
        {

        }

        internal HisEcdsDiseaseCaseUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_ECDS_DISEASE_CASE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisEcdsDiseaseCaseCheck checker = new HisEcdsDiseaseCaseCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_ECDS_DISEASE_CASE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.ECDS_DISEASE_CASE_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisEcdsDiseaseCaseDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisEcdsDiseaseCase_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisEcdsDiseaseCase that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisEcdsDiseaseCases.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_ECDS_DISEASE_CASE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisEcdsDiseaseCaseCheck checker = new HisEcdsDiseaseCaseCheck(param);
                List<HIS_ECDS_DISEASE_CASE> listRaw = new List<HIS_ECDS_DISEASE_CASE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.ECDS_DISEASE_CASE_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisEcdsDiseaseCaseDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisEcdsDiseaseCase_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisEcdsDiseaseCase that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisEcdsDiseaseCases.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisEcdsDiseaseCases))
            {
                if (!DAOWorker.HisEcdsDiseaseCaseDAO.UpdateList(this.beforeUpdateHisEcdsDiseaseCases))
                {
                    LogSystem.Warn("Rollback du lieu HisEcdsDiseaseCase that bai, can kiem tra lai." + LogUtil.TraceData("HisEcdsDiseaseCases", this.beforeUpdateHisEcdsDiseaseCases));
                }
				this.beforeUpdateHisEcdsDiseaseCases = null;
            }
        }
    }
}
