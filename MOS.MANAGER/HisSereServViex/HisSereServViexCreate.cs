using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereServViex
{
    partial class HisSereServViexCreate : BusinessBase
    {
		private List<HIS_SERE_SERV_VIEX> recentHisSereServViexs = new List<HIS_SERE_SERV_VIEX>();
		
        internal HisSereServViexCreate()
            : base()
        {

        }

        internal HisSereServViexCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SERE_SERV_VIEX data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSereServViexCheck checker = new HisSereServViexCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisSereServViexDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServViex_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSereServViex that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisSereServViexs.Add(data);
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
		
		internal bool CreateList(List<HIS_SERE_SERV_VIEX> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSereServViexCheck checker = new HisSereServViexCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisSereServViexDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServViex_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSereServViex that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisSereServViexs.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisSereServViexs))
            {
                if (!DAOWorker.HisSereServViexDAO.TruncateList(this.recentHisSereServViexs))
                {
                    LogSystem.Warn("Rollback du lieu HisSereServViex that bai, can kiem tra lai." + LogUtil.TraceData("recentHisSereServViexs", this.recentHisSereServViexs));
                }
				this.recentHisSereServViexs = null;
            }
        }
    }
}
