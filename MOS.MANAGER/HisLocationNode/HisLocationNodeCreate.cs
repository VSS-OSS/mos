using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisLocationNode
{
    partial class HisLocationNodeCreate : BusinessBase
    {
		private List<HIS_LOCATION_NODE> recentHisLocationNodes = new List<HIS_LOCATION_NODE>();
		
        internal HisLocationNodeCreate()
            : base()
        {

        }

        internal HisLocationNodeCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_LOCATION_NODE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisLocationNodeCheck checker = new HisLocationNodeCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisLocationNodeDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisLocationNode_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisLocationNode that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisLocationNodes.Add(data);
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
		
		internal bool CreateList(List<HIS_LOCATION_NODE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisLocationNodeCheck checker = new HisLocationNodeCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisLocationNodeDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisLocationNode_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisLocationNode that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisLocationNodes.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisLocationNodes))
            {
                if (!DAOWorker.HisLocationNodeDAO.TruncateList(this.recentHisLocationNodes))
                {
                    LogSystem.Warn("Rollback du lieu HisLocationNode that bai, can kiem tra lai." + LogUtil.TraceData("recentHisLocationNodes", this.recentHisLocationNodes));
                }
				this.recentHisLocationNodes = null;
            }
        }
    }
}
