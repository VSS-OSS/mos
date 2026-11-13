using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisAncillaryServPaty
{
    partial class HisAncillaryServPatyUpdate : BusinessBase
    {
		private List<HIS_ANCILLARY_SERV_PATY> beforeUpdateHisAncillaryServPatys = new List<HIS_ANCILLARY_SERV_PATY>();
		
        internal HisAncillaryServPatyUpdate()
            : base()
        {

        }

        internal HisAncillaryServPatyUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_ANCILLARY_SERV_PATY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisAncillaryServPatyCheck checker = new HisAncillaryServPatyCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_ANCILLARY_SERV_PATY raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.ANCILLARY_SERV_PATY_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisAncillaryServPatyDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAncillaryServPaty_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisAncillaryServPaty that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisAncillaryServPatys.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_ANCILLARY_SERV_PATY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisAncillaryServPatyCheck checker = new HisAncillaryServPatyCheck(param);
                List<HIS_ANCILLARY_SERV_PATY> listRaw = new List<HIS_ANCILLARY_SERV_PATY>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.ANCILLARY_SERV_PATY_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisAncillaryServPatyDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAncillaryServPaty_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisAncillaryServPaty that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisAncillaryServPatys.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisAncillaryServPatys))
            {
                if (!DAOWorker.HisAncillaryServPatyDAO.UpdateList(this.beforeUpdateHisAncillaryServPatys))
                {
                    LogSystem.Warn("Rollback du lieu HisAncillaryServPaty that bai, can kiem tra lai." + LogUtil.TraceData("HisAncillaryServPatys", this.beforeUpdateHisAncillaryServPatys));
                }
				this.beforeUpdateHisAncillaryServPatys = null;
            }
        }
    }
}
