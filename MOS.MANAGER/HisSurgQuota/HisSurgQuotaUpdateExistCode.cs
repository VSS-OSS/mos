using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSurgQuota
{
    partial class HisSurgQuotaUpdate : BusinessBase
    {
		private List<HIS_SURG_QUOTA> beforeUpdateHisSurgQuotas = new List<HIS_SURG_QUOTA>();
		
        internal HisSurgQuotaUpdate()
            : base()
        {

        }

        internal HisSurgQuotaUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SURG_QUOTA data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSurgQuotaCheck checker = new HisSurgQuotaCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_SURG_QUOTA raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.SURG_QUOTA_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisSurgQuotaDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSurgQuota_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSurgQuota that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisSurgQuotas.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_SURG_QUOTA> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSurgQuotaCheck checker = new HisSurgQuotaCheck(param);
                List<HIS_SURG_QUOTA> listRaw = new List<HIS_SURG_QUOTA>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.SURG_QUOTA_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisSurgQuotaDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSurgQuota_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSurgQuota that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisSurgQuotas.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisSurgQuotas))
            {
                if (!DAOWorker.HisSurgQuotaDAO.UpdateList(this.beforeUpdateHisSurgQuotas))
                {
                    LogSystem.Warn("Rollback du lieu HisSurgQuota that bai, can kiem tra lai." + LogUtil.TraceData("HisSurgQuotas", this.beforeUpdateHisSurgQuotas));
                }
				this.beforeUpdateHisSurgQuotas = null;
            }
        }
    }
}
