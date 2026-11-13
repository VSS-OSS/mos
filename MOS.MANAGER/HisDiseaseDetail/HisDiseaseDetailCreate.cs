using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDiseaseDetail
{
    partial class HisDiseaseDetailCreate : BusinessBase
    {
		private List<HIS_DISEASE_DETAIL> recentHisDiseaseDetails = new List<HIS_DISEASE_DETAIL>();
		
        internal HisDiseaseDetailCreate()
            : base()
        {

        }

        internal HisDiseaseDetailCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_DISEASE_DETAIL data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDiseaseDetailCheck checker = new HisDiseaseDetailCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisDiseaseDetailDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDiseaseDetail_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisDiseaseDetail that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisDiseaseDetails.Add(data);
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
		
		internal bool CreateList(List<HIS_DISEASE_DETAIL> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisDiseaseDetailCheck checker = new HisDiseaseDetailCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisDiseaseDetailDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDiseaseDetail_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisDiseaseDetail that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisDiseaseDetails.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisDiseaseDetails))
            {
                if (!DAOWorker.HisDiseaseDetailDAO.TruncateList(this.recentHisDiseaseDetails))
                {
                    LogSystem.Warn("Rollback du lieu HisDiseaseDetail that bai, can kiem tra lai." + LogUtil.TraceData("recentHisDiseaseDetails", this.recentHisDiseaseDetails));
                }
				this.recentHisDiseaseDetails = null;
            }
        }
    }
}
