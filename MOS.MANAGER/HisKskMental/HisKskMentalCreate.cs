using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskMental
{
    partial class HisKskMentalCreate : BusinessBase
    {
		private List<HIS_KSK_MENTAL> recentHisKskMentals = new List<HIS_KSK_MENTAL>();
		
        internal HisKskMentalCreate()
            : base()
        {

        }

        internal HisKskMentalCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_KSK_MENTAL data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskMentalCheck checker = new HisKskMentalCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisKskMentalDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskMental_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskMental that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisKskMentals.Add(data);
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
		
		internal bool CreateList(List<HIS_KSK_MENTAL> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskMentalCheck checker = new HisKskMentalCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisKskMentalDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskMental_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskMental that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisKskMentals.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisKskMentals))
            {
                if (!DAOWorker.HisKskMentalDAO.TruncateList(this.recentHisKskMentals))
                {
                    LogSystem.Warn("Rollback du lieu HisKskMental that bai, can kiem tra lai." + LogUtil.TraceData("recentHisKskMentals", this.recentHisKskMentals));
                }
				this.recentHisKskMentals = null;
            }
        }
    }
}
