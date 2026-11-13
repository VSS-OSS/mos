using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCurrency
{
    partial class HisCurrencyCreate : BusinessBase
    {
		private List<HIS_CURRENCY> recentHisCurrencys = new List<HIS_CURRENCY>();
		
        internal HisCurrencyCreate()
            : base()
        {

        }

        internal HisCurrencyCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_CURRENCY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisCurrencyCheck checker = new HisCurrencyCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisCurrencyDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisCurrency_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisCurrency that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisCurrencys.Add(data);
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
		
		internal bool CreateList(List<HIS_CURRENCY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisCurrencyCheck checker = new HisCurrencyCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisCurrencyDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisCurrency_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisCurrency that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisCurrencys.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisCurrencys))
            {
                if (!DAOWorker.HisCurrencyDAO.TruncateList(this.recentHisCurrencys))
                {
                    LogSystem.Warn("Rollback du lieu HisCurrency that bai, can kiem tra lai." + LogUtil.TraceData("recentHisCurrencys", this.recentHisCurrencys));
                }
				this.recentHisCurrencys = null;
            }
        }
    }
}
