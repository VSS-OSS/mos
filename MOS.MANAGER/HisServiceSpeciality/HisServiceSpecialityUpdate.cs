using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceSpeciality
{
    partial class HisServiceSpecialityUpdate : BusinessBase
    {
		private List<HIS_SERVICE_SPECIALITY> beforeUpdateHisServiceSpecialitys = new List<HIS_SERVICE_SPECIALITY>();

        internal HisServiceSpecialityUpdate()
            : base()
        {

        }

        internal HisServiceSpecialityUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_SERVICE_SPECIALITY data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisServiceSpecialityCheck checker = new HisServiceSpecialityCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_SERVICE_SPECIALITY raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.VerifyDuplicate(new List<HIS_SERVICE_SPECIALITY> { data });
                if (valid)
                {
					if (!DAOWorker.HisServiceSpecialityDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceSpeciality_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisServiceSpeciality that bai." + LogUtil.TraceData("data", data));
                    }
					this.beforeUpdateHisServiceSpecialitys.Add(raw);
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

        internal bool UpdateList(List<HIS_SERVICE_SPECIALITY> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisServiceSpecialityCheck checker = new HisServiceSpecialityCheck(param);
                List<HIS_SERVICE_SPECIALITY> listRaw = new List<HIS_SERVICE_SPECIALITY>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                valid = valid && checker.VerifyDuplicate(listData);
                if (valid)
                {
					if (!DAOWorker.HisServiceSpecialityDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisServiceSpeciality_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisServiceSpeciality that bai." + LogUtil.TraceData("listData", listData));
                    }

					this.beforeUpdateHisServiceSpecialitys.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisServiceSpecialitys))
            {
                if (!DAOWorker.HisServiceSpecialityDAO.UpdateList(this.beforeUpdateHisServiceSpecialitys))
                {
                    LogSystem.Warn("Rollback du lieu HisServiceSpeciality that bai, can kiem tra lai." + LogUtil.TraceData("HisServiceSpecialitys", this.beforeUpdateHisServiceSpecialitys));
                }
				this.beforeUpdateHisServiceSpecialitys = null;
            }
        }
    }
}
