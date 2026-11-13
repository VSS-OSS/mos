using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisDiseaseDetail
{
    partial class HisDiseaseDetailUpdate : BusinessBase
    {
		private List<HIS_DISEASE_DETAIL> beforeUpdateHisDiseaseDetails = new List<HIS_DISEASE_DETAIL>();
		
        internal HisDiseaseDetailUpdate()
            : base()
        {

        }

        internal HisDiseaseDetailUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_DISEASE_DETAIL data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisDiseaseDetailCheck checker = new HisDiseaseDetailCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_DISEASE_DETAIL raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.DISEASE_DETAIL_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisDiseaseDetailDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDiseaseDetail_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisDiseaseDetail that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisDiseaseDetails.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_DISEASE_DETAIL> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisDiseaseDetailCheck checker = new HisDiseaseDetailCheck(param);
                List<HIS_DISEASE_DETAIL> listRaw = new List<HIS_DISEASE_DETAIL>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.DISEASE_DETAIL_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisDiseaseDetailDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisDiseaseDetail_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisDiseaseDetail that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisDiseaseDetails.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisDiseaseDetails))
            {
                if (!DAOWorker.HisDiseaseDetailDAO.UpdateList(this.beforeUpdateHisDiseaseDetails))
                {
                    LogSystem.Warn("Rollback du lieu HisDiseaseDetail that bai, can kiem tra lai." + LogUtil.TraceData("HisDiseaseDetails", this.beforeUpdateHisDiseaseDetails));
                }
				this.beforeUpdateHisDiseaseDetails = null;
            }
        }
    }
}
