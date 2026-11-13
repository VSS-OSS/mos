using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskSytHcmM2
{
    partial class HisKskSytHcmM2Create : BusinessBase
    {
		private List<HIS_KSK_SYT_HCM_M2> recentHisKskSytHcmM2s = new List<HIS_KSK_SYT_HCM_M2>();
		
        internal HisKskSytHcmM2Create()
            : base()
        {

        }

        internal HisKskSytHcmM2Create(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_KSK_SYT_HCM_M2 data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisKskSytHcmM2Check checker = new HisKskSytHcmM2Check(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.IsValidKskUnderEighteen(data.KSK_UNDER_EIGHTEEN_ID);
                valid = valid && checker.IsNotExistsByKskUnderEighteen(new List<long> { data.KSK_UNDER_EIGHTEEN_ID });
                if (valid)
                {
					if (!DAOWorker.HisKskSytHcmM2DAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskSytHcmM2_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskSytHcmM2 that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisKskSytHcmM2s.Add(data);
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
		
		internal bool CreateList(List<HIS_KSK_SYT_HCM_M2> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisKskSytHcmM2Check checker = new HisKskSytHcmM2Check(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.IsValidKskUnderEighteen(data.KSK_UNDER_EIGHTEEN_ID);
                }
                valid = valid && checker.IsNotExistsByKskUnderEighteen(listData.Select(o => o.KSK_UNDER_EIGHTEEN_ID).ToList());
                if (valid)
                {
                    if (!DAOWorker.HisKskSytHcmM2DAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisKskSytHcmM2_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisKskSytHcmM2 that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisKskSytHcmM2s.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisKskSytHcmM2s))
            {
                if (!DAOWorker.HisKskSytHcmM2DAO.TruncateList(this.recentHisKskSytHcmM2s))
                {
                    LogSystem.Warn("Rollback du lieu HisKskSytHcmM2 that bai, can kiem tra lai." + LogUtil.TraceData("recentHisKskSytHcmM2s", this.recentHisKskSytHcmM2s));
                }
				this.recentHisKskSytHcmM2s = null;
            }
        }
    }
}
