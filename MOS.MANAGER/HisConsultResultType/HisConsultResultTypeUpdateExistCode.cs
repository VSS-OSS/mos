using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisConsultResultType
{
    partial class HisConsultResultTypeUpdate : BusinessBase
    {
		private List<HIS_CONSULT_RESULT_TYPE> beforeUpdateHisConsultResultTypes = new List<HIS_CONSULT_RESULT_TYPE>();
		
        internal HisConsultResultTypeUpdate()
            : base()
        {

        }

        internal HisConsultResultTypeUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_CONSULT_RESULT_TYPE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisConsultResultTypeCheck checker = new HisConsultResultTypeCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_CONSULT_RESULT_TYPE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.CONSULT_RESULT_TYPE_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisConsultResultTypeDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisConsultResultType_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisConsultResultType that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisConsultResultTypes.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_CONSULT_RESULT_TYPE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisConsultResultTypeCheck checker = new HisConsultResultTypeCheck(param);
                List<HIS_CONSULT_RESULT_TYPE> listRaw = new List<HIS_CONSULT_RESULT_TYPE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.CONSULT_RESULT_TYPE_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisConsultResultTypeDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisConsultResultType_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisConsultResultType that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisConsultResultTypes.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisConsultResultTypes))
            {
                if (!DAOWorker.HisConsultResultTypeDAO.UpdateList(this.beforeUpdateHisConsultResultTypes))
                {
                    LogSystem.Warn("Rollback du lieu HisConsultResultType that bai, can kiem tra lai." + LogUtil.TraceData("HisConsultResultTypes", this.beforeUpdateHisConsultResultTypes));
                }
				this.beforeUpdateHisConsultResultTypes = null;
            }
        }
    }
}
