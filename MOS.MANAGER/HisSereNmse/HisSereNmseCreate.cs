using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereNmse
{
    partial class HisSereNmseCreate : BusinessBase
    {
		private List<HIS_SERE_NMSE> recentHisSereNmses = new List<HIS_SERE_NMSE>();
		
        internal HisSereNmseCreate()
            : base()
        {

        }

        internal HisSereNmseCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SERE_NMSE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSereNmseCheck checker = new HisSereNmseCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisSereNmseDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereNmse_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSereNmse that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisSereNmses.Add(data);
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
		
		internal bool CreateList(List<HIS_SERE_NMSE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSereNmseCheck checker = new HisSereNmseCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisSereNmseDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereNmse_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSereNmse that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisSereNmses.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisSereNmses))
            {
                if (!DAOWorker.HisSereNmseDAO.TruncateList(this.recentHisSereNmses))
                {
                    LogSystem.Warn("Rollback du lieu HisSereNmse that bai, can kiem tra lai." + LogUtil.TraceData("recentHisSereNmses", this.recentHisSereNmses));
                }
				this.recentHisSereNmses = null;
            }
        }
    }
}
