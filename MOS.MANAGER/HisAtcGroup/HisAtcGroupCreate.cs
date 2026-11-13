using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAtcGroup
{
    partial class HisAtcGroupCreate : BusinessBase
    {
		private List<HIS_ATC_GROUP> recentHisAtcGroups = new List<HIS_ATC_GROUP>();
		
        internal HisAtcGroupCreate()
            : base()
        {

        }

        internal HisAtcGroupCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_ATC_GROUP data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisAtcGroupCheck checker = new HisAtcGroupCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.ATC_GROUP_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisAtcGroupDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAtcGroup_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisAtcGroup that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisAtcGroups.Add(data);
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
		
		internal bool CreateList(List<HIS_ATC_GROUP> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisAtcGroupCheck checker = new HisAtcGroupCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.ATC_GROUP_CODE, null);
                }
                if (valid)
                {
                    if (!DAOWorker.HisAtcGroupDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAtcGroup_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisAtcGroup that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisAtcGroups.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisAtcGroups))
            {
                if (!DAOWorker.HisAtcGroupDAO.TruncateList(this.recentHisAtcGroups))
                {
                    LogSystem.Warn("Rollback du lieu HisAtcGroup that bai, can kiem tra lai." + LogUtil.TraceData("recentHisAtcGroups", this.recentHisAtcGroups));
                }
				this.recentHisAtcGroups = null;
            }
        }
    }
}
