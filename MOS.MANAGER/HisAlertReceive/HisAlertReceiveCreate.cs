using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAlertReceive
{
    partial class HisAlertReceiveCreate : BusinessBase
    {
		private List<HIS_ALERT_RECEIVE> recentHisAlertReceives = new List<HIS_ALERT_RECEIVE>();
		
        internal HisAlertReceiveCreate()
            : base()
        {

        }

        internal HisAlertReceiveCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_ALERT_RECEIVE data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisAlertReceiveCheck checker = new HisAlertReceiveCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisAlertReceiveDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAlertReceive_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisAlertReceive that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisAlertReceives.Add(data);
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
		
		internal bool CreateList(List<HIS_ALERT_RECEIVE> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisAlertReceiveCheck checker = new HisAlertReceiveCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisAlertReceiveDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAlertReceive_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisAlertReceive that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisAlertReceives.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisAlertReceives))
            {
                if (!DAOWorker.HisAlertReceiveDAO.TruncateList(this.recentHisAlertReceives))
                {
                    LogSystem.Warn("Rollback du lieu HisAlertReceive that bai, can kiem tra lai." + LogUtil.TraceData("recentHisAlertReceives", this.recentHisAlertReceives));
                }
				this.recentHisAlertReceives = null;
            }
        }
    }
}
