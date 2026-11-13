using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceDefaultPaty
{
    partial class HisServiceDefaultPatyCreate : BusinessBase
    {
		private List<HIS_SERVICE_DEFAULT_PATY> recentHisServiceDefaultPatys = new List<HIS_SERVICE_DEFAULT_PATY>();
		
        internal HisServiceDefaultPatyCreate()
            : base()
        {

        }

        internal HisServiceDefaultPatyCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SERVICE_DEFAULT_PATY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisServiceDefaultPatyCheck checker = new HisServiceDefaultPatyCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisServiceDefaultPatyDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceDefaultPaty_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisServiceDefaultPaty that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisServiceDefaultPatys.Add(data);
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
		
		internal bool CreateList(List<HIS_SERVICE_DEFAULT_PATY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisServiceDefaultPatyCheck checker = new HisServiceDefaultPatyCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisServiceDefaultPatyDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceDefaultPaty_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisServiceDefaultPaty that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisServiceDefaultPatys.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisServiceDefaultPatys))
            {
                if (!DAOWorker.HisServiceDefaultPatyDAO.TruncateList(this.recentHisServiceDefaultPatys))
                {
                    LogSystem.Warn("Rollback du lieu HisServiceDefaultPaty that bai, can kiem tra lai." + LogUtil.TraceData("recentHisServiceDefaultPatys", this.recentHisServiceDefaultPatys));
                }
				this.recentHisServiceDefaultPatys = null;
            }
        }
    }
}
