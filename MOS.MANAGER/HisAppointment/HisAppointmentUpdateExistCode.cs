using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisAppointment
{
    partial class HisAppointmentUpdate : BusinessBase
    {
		private List<HIS_APPOINTMENT> beforeUpdateHisAppointments = new List<HIS_APPOINTMENT>();
		
        internal HisAppointmentUpdate()
            : base()
        {

        }

        internal HisAppointmentUpdate(CommonParam paramUpdate)
            : base(paramUpdate)
        {

        }

        internal bool Update(HIS_APPOINTMENT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisAppointmentCheck checker = new HisAppointmentCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                HIS_APPOINTMENT raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.ExistsCode(data.APPOINTMENT_CODE, data.ID);
                if (valid)
                {
					if (!DAOWorker.HisAppointmentDAO.Update(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAppointment_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisAppointment that bai." + LogUtil.TraceData("data", data));
                    }
					
					this.beforeUpdateHisAppointments.Add(raw);
                    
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

        internal bool UpdateList(List<HIS_APPOINTMENT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisAppointmentCheck checker = new HisAppointmentCheck(param);
                List<HIS_APPOINTMENT> listRaw = new List<HIS_APPOINTMENT>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                    valid = valid && checker.ExistsCode(data.APPOINTMENT_CODE, data.ID);
                }
                if (valid)
                {
					if (!DAOWorker.HisAppointmentDAO.UpdateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAppointment_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisAppointment that bai." + LogUtil.TraceData("listData", listData));
                    }
					this.beforeUpdateHisAppointments.AddRange(listRaw);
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
            if (IsNotNullOrEmpty(this.beforeUpdateHisAppointments))
            {
                if (!DAOWorker.HisAppointmentDAO.UpdateList(this.beforeUpdateHisAppointments))
                {
                    LogSystem.Warn("Rollback du lieu HisAppointment that bai, can kiem tra lai." + LogUtil.TraceData("HisAppointments", this.beforeUpdateHisAppointments));
                }
				this.beforeUpdateHisAppointments = null;
            }
        }
    }
}
