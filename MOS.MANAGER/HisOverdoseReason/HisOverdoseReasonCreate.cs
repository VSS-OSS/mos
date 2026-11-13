using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisOverdoseReason
{
    partial class HisOverdoseReasonCreate : BusinessBase
    {
		private List<HIS_OVERDOSE_REASON> recentHisOverdoseReasons = new List<HIS_OVERDOSE_REASON>();
		
        internal HisOverdoseReasonCreate()
            : base()
        {

        }

        internal HisOverdoseReasonCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_OVERDOSE_REASON data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisOverdoseReasonCheck checker = new HisOverdoseReasonCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.OVERDOSE_REASON_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisOverdoseReasonDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisOverdoseReason_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisOverdoseReason that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisOverdoseReasons.Add(data);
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
		
		internal bool CreateList(List<HIS_OVERDOSE_REASON> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisOverdoseReasonCheck checker = new HisOverdoseReasonCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.OVERDOSE_REASON_CODE, null);
                }
                if (valid)
                {
                    if (!DAOWorker.HisOverdoseReasonDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisOverdoseReason_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisOverdoseReason that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisOverdoseReasons.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisOverdoseReasons))
            {
                if (!DAOWorker.HisOverdoseReasonDAO.TruncateList(this.recentHisOverdoseReasons))
                {
                    LogSystem.Warn("Rollback du lieu HisOverdoseReason that bai, can kiem tra lai." + LogUtil.TraceData("recentHisOverdoseReasons", this.recentHisOverdoseReasons));
                }
				this.recentHisOverdoseReasons = null;
            }
        }
    }
}
