using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCareerTitle
{
    partial class HisCareerTitleCreate : BusinessBase
    {
		private List<HIS_CAREER_TITLE> recentHisCareerTitles = new List<HIS_CAREER_TITLE>();
		
        internal HisCareerTitleCreate()
            : base()
        {

        }

        internal HisCareerTitleCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_CAREER_TITLE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisCareerTitleCheck checker = new HisCareerTitleCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.CAREER_TITLE_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisCareerTitleDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisCareerTitle_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisCareerTitle that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisCareerTitles.Add(data);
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
		
		internal bool CreateList(List<HIS_CAREER_TITLE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisCareerTitleCheck checker = new HisCareerTitleCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.CAREER_TITLE_CODE, null);
                }
                if (valid)
                {
                    if (!DAOWorker.HisCareerTitleDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisCareerTitle_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisCareerTitle that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisCareerTitles.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisCareerTitles))
            {
                if (!DAOWorker.HisCareerTitleDAO.TruncateList(this.recentHisCareerTitles))
                {
                    LogSystem.Warn("Rollback du lieu HisCareerTitle that bai, can kiem tra lai." + LogUtil.TraceData("recentHisCareerTitles", this.recentHisCareerTitles));
                }
				this.recentHisCareerTitles = null;
            }
        }
    }
}
