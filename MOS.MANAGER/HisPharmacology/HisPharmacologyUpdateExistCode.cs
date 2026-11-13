using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisPharmacology
{
    partial class HisPharmacologyUpdate : BusinessBase
    {
		private List<HIS_PHARMACOLOGY> beforeUpdateHisPharmacologys = new List<HIS_PHARMACOLOGY>();
		
        internal HisPharmacologyUpdate()
            : base()
        {

        }

        internal HisPharmacologyUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_PHARMACOLOGY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisPharmacologyCheck checker = new HisPharmacologyCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_PHARMACOLOGY raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.PHARMACOLOGY_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisPharmacologyDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPharmacology_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisPharmacology that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisPharmacologys.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_PHARMACOLOGY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisPharmacologyCheck checker = new HisPharmacologyCheck(param);
                List<HIS_PHARMACOLOGY> listRaw = new List<HIS_PHARMACOLOGY>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.PHARMACOLOGY_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisPharmacologyDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisPharmacology_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisPharmacology that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisPharmacologys.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisPharmacologys))
            {
                if (!DAOWorker.HisPharmacologyDAO.UpdateList(this.beforeUpdateHisPharmacologys))
                {
                    LogSystem.Warn("Rollback du lieu HisPharmacology that bai, can kiem tra lai." + LogUtil.TraceData("HisPharmacologys", this.beforeUpdateHisPharmacologys));
                }
				this.beforeUpdateHisPharmacologys = null;
            }
        }
    }
}
