using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisInteractionReason
{
    partial class HisInteractionReasonCreate : BusinessBase
    {
		private List<HIS_INTERACTION_REASON> recentHisInteractionReasons = new List<HIS_INTERACTION_REASON>();
		
        internal HisInteractionReasonCreate()
            : base()
        {

        }

        internal HisInteractionReasonCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_INTERACTION_REASON data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisInteractionReasonCheck checker = new HisInteractionReasonCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.INTERACTION_REASON_CODE, null);
                valid = valid && checker.ExistsName(data.INTERACTION_REASON_NAME, null);
                if (valid)
                {
					if (!DAOWorker.HisInteractionReasonDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisInteractionReason_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisInteractionReason that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisInteractionReasons.Add(data);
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
		
		internal bool CreateList(List<HIS_INTERACTION_REASON> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisInteractionReasonCheck checker = new HisInteractionReasonCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.INTERACTION_REASON_CODE, null);
                    valid = valid && checker.ExistsName(data.INTERACTION_REASON_NAME, null);
                }
                if (valid)
                {
                    if (!DAOWorker.HisInteractionReasonDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisInteractionReason_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisInteractionReason that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisInteractionReasons.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisInteractionReasons))
            {
                if (!DAOWorker.HisInteractionReasonDAO.TruncateList(this.recentHisInteractionReasons))
                {
                    LogSystem.Warn("Rollback du lieu HisInteractionReason that bai, can kiem tra lai." + LogUtil.TraceData("recentHisInteractionReasons", this.recentHisInteractionReasons));
                }
				this.recentHisInteractionReasons = null;
            }
        }
    }
}
