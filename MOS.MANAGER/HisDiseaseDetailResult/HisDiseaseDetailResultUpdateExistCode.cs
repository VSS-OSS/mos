using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisDiseaseDetailResult
{
    partial class HisDiseaseDetailResultUpdate : BusinessBase
    {
		private List<HIS_DISEASE_DETAIL_RESULT> beforeUpdateHisDiseaseDetailResults = new List<HIS_DISEASE_DETAIL_RESULT>();
		
        internal HisDiseaseDetailResultUpdate()
            : base()
        {

        }

        internal HisDiseaseDetailResultUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_DISEASE_DETAIL_RESULT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDiseaseDetailResultCheck checker = new HisDiseaseDetailResultCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_DISEASE_DETAIL_RESULT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.DISEASE_DETAIL_RESULT_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisDiseaseDetailResultDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDiseaseDetailResult_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisDiseaseDetailResult that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisDiseaseDetailResults.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_DISEASE_DETAIL_RESULT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisDiseaseDetailResultCheck checker = new HisDiseaseDetailResultCheck(param);
                List<HIS_DISEASE_DETAIL_RESULT> listRaw = new List<HIS_DISEASE_DETAIL_RESULT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.DISEASE_DETAIL_RESULT_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisDiseaseDetailResultDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDiseaseDetailResult_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisDiseaseDetailResult that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisDiseaseDetailResults.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisDiseaseDetailResults))
            {
                if (!DAOWorker.HisDiseaseDetailResultDAO.UpdateList(this.beforeUpdateHisDiseaseDetailResults))
                {
                    LogSystem.Warn("Rollback du lieu HisDiseaseDetailResult that bai, can kiem tra lai." + LogUtil.TraceData("HisDiseaseDetailResults", this.beforeUpdateHisDiseaseDetailResults));
                }
				this.beforeUpdateHisDiseaseDetailResults = null;
            }
        }
    }
}
