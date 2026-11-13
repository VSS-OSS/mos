using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisCareerTitle
{
    partial class HisCareerTitleUpdate : BusinessBase
    {
		private List<HIS_CAREER_TITLE> beforeUpdateHisCareerTitles = new List<HIS_CAREER_TITLE>();
		
        internal HisCareerTitleUpdate()
            : base()
        {

        }

        internal HisCareerTitleUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_CAREER_TITLE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisCareerTitleCheck checker = new HisCareerTitleCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_CAREER_TITLE raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.CAREER_TITLE_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisCareerTitleDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisCareerTitle_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisCareerTitle that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisCareerTitles.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_CAREER_TITLE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisCareerTitleCheck checker = new HisCareerTitleCheck(param);
                List<HIS_CAREER_TITLE> listRaw = new List<HIS_CAREER_TITLE>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.CAREER_TITLE_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisCareerTitleDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisCareerTitle_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisCareerTitle that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisCareerTitles.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisCareerTitles))
            {
                if (!DAOWorker.HisCareerTitleDAO.UpdateList(this.beforeUpdateHisCareerTitles))
                {
                    LogSystem.Warn("Rollback du lieu HisCareerTitle that bai, can kiem tra lai." + LogUtil.TraceData("HisCareerTitles", this.beforeUpdateHisCareerTitles));
                }
				this.beforeUpdateHisCareerTitles = null;
            }
        }
    }
}
