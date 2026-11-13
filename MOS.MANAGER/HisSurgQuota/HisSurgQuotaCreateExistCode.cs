using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSurgQuota
{
    partial class HisSurgQuotaCreate : BusinessBase
    {
		private List<HIS_SURG_QUOTA> recentHisSurgQuotas = new List<HIS_SURG_QUOTA>();
		
        internal HisSurgQuotaCreate()
            : base()
        {

        }

        internal HisSurgQuotaCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SURG_QUOTA data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSurgQuotaCheck checker = new HisSurgQuotaCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.SURG_QUOTA_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisSurgQuotaDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSurgQuota_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSurgQuota that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisSurgQuotas.Add(data);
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
            if (IsNotNullOrEmpty(this.recentHisSurgQuotas))
            {
                if (!DAOWorker.HisSurgQuotaDAO.TruncateList(this.recentHisSurgQuotas))
                {
                    LogSystem.Warn("Rollback du lieu HisSurgQuota that bai, can kiem tra lai." + LogUtil.TraceData("recentHisSurgQuotas", this.recentHisSurgQuotas));
                }
				this.recentHisSurgQuotas = null;
            }
        }
    }
}
