using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSurgQuotaDetail
{
    partial class HisSurgQuotaDetailCreate : BusinessBase
    {
		private List<HIS_SURG_QUOTA_DETAIL> recentHisSurgQuotaDetails = new List<HIS_SURG_QUOTA_DETAIL>();
		
        internal HisSurgQuotaDetailCreate()
            : base()
        {

        }

        internal HisSurgQuotaDetailCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_SURG_QUOTA_DETAIL data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSurgQuotaDetailCheck checker = new HisSurgQuotaDetailCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistedValid(data);
                if (valid)
                {
					if (!DAOWorker.HisSurgQuotaDetailDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSurgQuotaDetail_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSurgQuotaDetail that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisSurgQuotaDetails.Add(data);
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
		
		internal bool CreateList(List<HIS_SURG_QUOTA_DETAIL> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSurgQuotaDetailCheck checker = new HisSurgQuotaDetailCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistedValid(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisSurgQuotaDetailDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSurgQuotaDetail_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSurgQuotaDetail that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisSurgQuotaDetails.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisSurgQuotaDetails))
            {
                if (!DAOWorker.HisSurgQuotaDetailDAO.TruncateList(this.recentHisSurgQuotaDetails))
                {
                    LogSystem.Warn("Rollback du lieu HisSurgQuotaDetail that bai, can kiem tra lai." + LogUtil.TraceData("recentHisSurgQuotaDetails", this.recentHisSurgQuotaDetails));
                }
				this.recentHisSurgQuotaDetails = null;
            }
        }
    }
}
