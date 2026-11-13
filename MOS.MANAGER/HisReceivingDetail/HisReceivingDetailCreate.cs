using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisReceivingDetail
{
    partial class HisReceivingDetailCreate : BusinessBase
    {
		private List<HIS_RECEIVING_DETAIL> recentHisReceivingDetails = new List<HIS_RECEIVING_DETAIL>();
		
        internal HisReceivingDetailCreate()
            : base()
        {

        }

        internal HisReceivingDetailCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_RECEIVING_DETAIL data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisReceivingDetailCheck checker = new HisReceivingDetailCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
					if (!DAOWorker.HisReceivingDetailDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisReceivingDetail_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisReceivingDetail that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisReceivingDetails.Add(data);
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
		
		internal bool CreateList(List<HIS_RECEIVING_DETAIL> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisReceivingDetailCheck checker = new HisReceivingDetailCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisReceivingDetailDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisReceivingDetail_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisReceivingDetail that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisReceivingDetails.AddRange(listData);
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
            if (IsNotNullOrEmpty(this.recentHisReceivingDetails))
            {
                if (!DAOWorker.HisReceivingDetailDAO.TruncateList(this.recentHisReceivingDetails))
                {
                    LogSystem.Warn("Rollback du lieu HisReceivingDetail that bai, can kiem tra lai." + LogUtil.TraceData("recentHisReceivingDetails", this.recentHisReceivingDetails));
                }
				this.recentHisReceivingDetails = null;
            }
        }
    }
}
