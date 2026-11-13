using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAppointment
{
    partial class HisAppointmentCreate : BusinessBase
    {
		private List<HIS_APPOINTMENT> recentHisAppointments = new List<HIS_APPOINTMENT>();
		
        internal HisAppointmentCreate()
            : base()
        {

        }

        internal HisAppointmentCreate(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Create(HIS_APPOINTMENT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisAppointmentCheck checker = new HisAppointmentCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                valid = valid && checker.ExistsCode(data.APPOINTMENT_CODE, null);
                if (valid)
                {
					if (!DAOWorker.HisAppointmentDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAppointment_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisAppointment that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisAppointments.Add(data);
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
            if (IsNotNullOrEmpty(this.recentHisAppointments))
            {
                if (!DAOWorker.HisAppointmentDAO.TruncateList(this.recentHisAppointments))
                {
                    LogSystem.Warn("Rollback du lieu HisAppointment that bai, can kiem tra lai." + LogUtil.TraceData("recentHisAppointments", this.recentHisAppointments));
                }
				this.recentHisAppointments = null;
            }
        }
    }
}
