using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisConsultationReg
{
    partial class HisConsultationRegUpdate : BusinessBase
    {
		private List<HIS_CONSULTATION_REG> beforeUpdateHisConsultationRegs = new List<HIS_CONSULTATION_REG>();
		
        internal HisConsultationRegUpdate()
            : base()
        {

        }

        internal HisConsultationRegUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_CONSULTATION_REG data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisConsultationRegCheck checker = new HisConsultationRegCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_CONSULTATION_REG raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.CONSULTATION_REG_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisConsultationRegDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisConsultationReg_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisConsultationReg that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisConsultationRegs.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_CONSULTATION_REG> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisConsultationRegCheck checker = new HisConsultationRegCheck(param);
                List<HIS_CONSULTATION_REG> listRaw = new List<HIS_CONSULTATION_REG>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.CONSULTATION_REG_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisConsultationRegDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisConsultationReg_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisConsultationReg that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisConsultationRegs.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisConsultationRegs))
            {
                if (!DAOWorker.HisConsultationRegDAO.UpdateList(this.beforeUpdateHisConsultationRegs))
                {
                    LogSystem.Warn("Rollback du lieu HisConsultationReg that bai, can kiem tra lai." + LogUtil.TraceData("HisConsultationRegs", this.beforeUpdateHisConsultationRegs));
                }
				this.beforeUpdateHisConsultationRegs = null;
            }
        }
    }
}
