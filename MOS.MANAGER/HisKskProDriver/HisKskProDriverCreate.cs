using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskProDriver
{
    partial class HisKskProDriverCreate : BusinessBase
    {
		private List<HIS_KSK_PRO_DRIVER> recentHisKskProDrivers = new List<HIS_KSK_PRO_DRIVER>();
		
        internal HisKskProDriverCreate()
            : base()
        {

        }

        internal HisKskProDriverCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_KSK_PRO_DRIVER data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskProDriverCheck checker = new HisKskProDriverCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisKskProDriverDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskProDriver_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskProDriver that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisKskProDrivers.Add(data);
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
		
		internal bool CreateList(List<HIS_KSK_PRO_DRIVER> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskProDriverCheck checker = new HisKskProDriverCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisKskProDriverDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskProDriver_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskProDriver that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisKskProDrivers.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisKskProDrivers))
            {
                if (!DAOWorker.HisKskProDriverDAO.TruncateList(this.recentHisKskProDrivers))
                {
                    LogSystem.Warn("Rollback du lieu HisKskProDriver that bai, can kiem tra lai." + LogUtil.TraceData("recentHisKskProDrivers", this.recentHisKskProDrivers));
                }
				this.recentHisKskProDrivers = null;
            }
        }
    }
}
