using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCustomerSource
{
    partial class HisCustomerSourceCreate : BusinessBase
    {
		private List<HIS_CUSTOMER_SOURCE> recentHisCustomerSources = new List<HIS_CUSTOMER_SOURCE>();
		
        internal HisCustomerSourceCreate()
            : base()
        {

        }

        internal HisCustomerSourceCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_CUSTOMER_SOURCE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisCustomerSourceCheck checker = new HisCustomerSourceCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.CUSTOMER_SOURCE_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisCustomerSourceDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisCustomerSource_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisCustomerSource that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisCustomerSources.Add(data);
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
            if (IsNotNullOrEmpty(this.recentHisCustomerSources))
            {
                if (!DAOWorker.HisCustomerSourceDAO.TruncateList(this.recentHisCustomerSources))
                {
                    LogSystem.Warn("Rollback du lieu HisCustomerSource that bai, can kiem tra lai." + LogUtil.TraceData("recentHisCustomerSources", this.recentHisCustomerSources));
                }
				this.recentHisCustomerSources = null;
            }
        }
    }
}
