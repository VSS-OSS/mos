using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSurgQuotaDetail
{
    partial class HisSurgQuotaDetailUpdate : BusinessBase
    {
		private List<HIS_SURG_QUOTA_DETAIL> beforeUpdateHisSurgQuotaDetails = new List<HIS_SURG_QUOTA_DETAIL>();
		
        internal HisSurgQuotaDetailUpdate()
            : base()
        {

        }

        internal HisSurgQuotaDetailUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SURG_QUOTA_DETAIL data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSurgQuotaDetailCheck checker = new HisSurgQuotaDetailCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_SURG_QUOTA_DETAIL raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.SURG_QUOTA_DETAIL_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisSurgQuotaDetailDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSurgQuotaDetail_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSurgQuotaDetail that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisSurgQuotaDetails.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_SURG_QUOTA_DETAIL> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSurgQuotaDetailCheck checker = new HisSurgQuotaDetailCheck(param);
                List<HIS_SURG_QUOTA_DETAIL> listRaw = new List<HIS_SURG_QUOTA_DETAIL>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.SURG_QUOTA_DETAIL_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisSurgQuotaDetailDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSurgQuotaDetail_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisSurgQuotaDetail that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisSurgQuotaDetails.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisSurgQuotaDetails))
            {
                if (!DAOWorker.HisSurgQuotaDetailDAO.UpdateList(this.beforeUpdateHisSurgQuotaDetails))
                {
                    LogSystem.Warn("Rollback du lieu HisSurgQuotaDetail that bai, can kiem tra lai." + LogUtil.TraceData("HisSurgQuotaDetails", this.beforeUpdateHisSurgQuotaDetails));
                }
				this.beforeUpdateHisSurgQuotaDetails = null;
            }
        }
    }
}
