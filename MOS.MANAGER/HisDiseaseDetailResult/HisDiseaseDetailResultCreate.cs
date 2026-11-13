using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDiseaseDetailResult
{
    partial class HisDiseaseDetailResultCreate : BusinessBase
    {
		private List<HIS_DISEASE_DETAIL_RESULT> recentHisDiseaseDetailResults = new List<HIS_DISEASE_DETAIL_RESULT>();
		
        internal HisDiseaseDetailResultCreate()
            : base()
        {

        }

        internal HisDiseaseDetailResultCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_DISEASE_DETAIL_RESULT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDiseaseDetailResultCheck checker = new HisDiseaseDetailResultCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisDiseaseDetailResultDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDiseaseDetailResult_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisDiseaseDetailResult that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisDiseaseDetailResults.Add(data);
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
		
		internal bool CreateList(List<HIS_DISEASE_DETAIL_RESULT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisDiseaseDetailResultCheck checker = new HisDiseaseDetailResultCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisDiseaseDetailResultDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDiseaseDetailResult_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisDiseaseDetailResult that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisDiseaseDetailResults.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisDiseaseDetailResults))
            {
                if (!DAOWorker.HisDiseaseDetailResultDAO.TruncateList(this.recentHisDiseaseDetailResults))
                {
                    LogSystem.Warn("Rollback du lieu HisDiseaseDetailResult that bai, can kiem tra lai." + LogUtil.TraceData("recentHisDiseaseDetailResults", this.recentHisDiseaseDetailResults));
                }
				this.recentHisDiseaseDetailResults = null;
            }
        }
    }
}
