using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidForm
{
    partial class HisBidFormCreate : BusinessBase
    {
		private List<HIS_BID_FORM> recentHisBidForms = new List<HIS_BID_FORM>();
		
        internal HisBidFormCreate()
            : base()
        {

        }

        internal HisBidFormCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_BID_FORM data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisBidFormCheck checker = new HisBidFormCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisBidFormDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBidForm_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisBidForm that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisBidForms.Add(data);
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
		
		internal bool CreateList(List<HIS_BID_FORM> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisBidFormCheck checker = new HisBidFormCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisBidFormDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBidForm_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisBidForm that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisBidForms.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisBidForms))
            {
                if (!DAOWorker.HisBidFormDAO.TruncateList(this.recentHisBidForms))
                {
                    LogSystem.Warn("Rollback du lieu HisBidForm that bai, can kiem tra lai." + LogUtil.TraceData("recentHisBidForms", this.recentHisBidForms));
                }
				this.recentHisBidForms = null;
            }
        }
    }
}
