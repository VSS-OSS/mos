using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisProductInfo
{
    partial class HisProductInfoCreate : BusinessBase
    {
		private List<HIS_PRODUCT_INFO> recentHisProductInfos = new List<HIS_PRODUCT_INFO>();
		
        internal HisProductInfoCreate()
            : base()
        {

        }

        internal HisProductInfoCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_PRODUCT_INFO data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisProductInfoCheck checker = new HisProductInfoCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisProductInfoDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisProductInfo_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisProductInfo that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisProductInfos.Add(data);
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
		
		internal bool CreateList(List<HIS_PRODUCT_INFO> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisProductInfoCheck checker = new HisProductInfoCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisProductInfoDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisProductInfo_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisProductInfo that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisProductInfos.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisProductInfos))
            {
                if (!DAOWorker.HisProductInfoDAO.TruncateList(this.recentHisProductInfos))
                {
                    LogSystem.Warn("Rollback du lieu HisProductInfo that bai, can kiem tra lai." + LogUtil.TraceData("recentHisProductInfos", this.recentHisProductInfos));
                }
				this.recentHisProductInfos = null;
            }
        }
    }
}
