using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCustomerSourceDt
{
    partial class HisCustomerSourceDtCreate : BusinessBase
    {
		private List<HIS_CUSTOMER_SOURCE_DT> recentHisCustomerSourceDts = new List<HIS_CUSTOMER_SOURCE_DT>();
		
        internal HisCustomerSourceDtCreate()
            : base()
        {

        }

        internal HisCustomerSourceDtCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_CUSTOMER_SOURCE_DT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisCustomerSourceDtCheck checker = new HisCustomerSourceDtCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisCustomerSourceDtDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisCustomerSourceDt_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisCustomerSourceDt that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisCustomerSourceDts.Add(data);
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
		
		internal bool CreateList(List<HIS_CUSTOMER_SOURCE_DT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisCustomerSourceDtCheck checker = new HisCustomerSourceDtCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisCustomerSourceDtDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisCustomerSourceDt_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisCustomerSourceDt that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisCustomerSourceDts.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisCustomerSourceDts))
            {
                if (!DAOWorker.HisCustomerSourceDtDAO.TruncateList(this.recentHisCustomerSourceDts))
                {
                    LogSystem.Warn("Rollback du lieu HisCustomerSourceDt that bai, can kiem tra lai." + LogUtil.TraceData("recentHisCustomerSourceDts", this.recentHisCustomerSourceDts));
                }
				this.recentHisCustomerSourceDts = null;
            }
        }
    }
}
