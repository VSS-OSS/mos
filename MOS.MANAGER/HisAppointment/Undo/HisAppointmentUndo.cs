using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisAppointment.Undo
{
    partial class HisAppointmentUndo: BusinessBase
    {
        private HIS_APPOINTMENT before = new HIS_APPOINTMENT();
		
        internal HisAppointmentUndo()
            : base()
        {
            this.Init();
        }

        internal HisAppointmentUndo(CommonParam paramUpdate)
            : base(paramUpdate)
        {
            this.Init();
        }

        private void Init()
        {
        }

        internal bool Run(long id, ref HIS_APPOINTMENT resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisAppointmentCheck checker = new HisAppointmentCheck(param);
                HIS_APPOINTMENT raw = null;
                valid = valid && checker.VerifyId(id, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    Mapper.CreateMap<HIS_APPOINTMENT, HIS_APPOINTMENT>();
                    before = Mapper.Map<HIS_APPOINTMENT>(raw);

                    string sql = "UPDATE HIS_APPOINTMENT SET STATUS = NULL, CANCEL_REASON = NULL WHERE ID = :param1";
                    if (!DAOWorker.SqlDAO.Execute(sql, raw.ID))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAppointment_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisAppointment that bai." + LogUtil.TraceData("data", raw));
                    }
                    resultData = raw;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                result = false;
            }
            return result;
        }

        private void Rollback()
        {
            try
            {
                if (this.before != null)
                {
                    if (!DAOWorker.HisAppointmentDAO.Update(this.before))
                    {
                        throw new Exception("Cap nhat thong tin HisAppointment that bai. Rollback that bai" + LogUtil.TraceData("data", this.before));
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
