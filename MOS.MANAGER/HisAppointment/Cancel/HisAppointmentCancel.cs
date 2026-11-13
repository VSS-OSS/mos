using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisAppointment.Cancel
{
    class HisAppointmentCancel: BusinessBase
    {
        private HIS_APPOINTMENT before = new HIS_APPOINTMENT();
        internal HisAppointmentCancel()
            : base()
        {
            this.Init();
        }

        internal HisAppointmentCancel(CommonParam paramUpdate)
            : base(paramUpdate)
        {
            this.Init();
        }

        private void Init()
        {
            
        }

        internal bool Run(AppointmentCancelSDO data, ref HIS_APPOINTMENT resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_APPOINTMENT raw = null;
                HisAppointmentCheck checker = new HisAppointmentCheck(param);
                HisAppointmentCancelCheck cancelChecker = new HisAppointmentCancelCheck(param);
                valid = valid && cancelChecker.VerifyData(data);
                valid = valid && checker.VerifyId(data.Id, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    Mapper.CreateMap<HIS_APPOINTMENT, HIS_APPOINTMENT>();
                    before = Mapper.Map<HIS_APPOINTMENT>(raw);

                    string sql = "UPDATE HIS_APPOINTMENT SET STATUS = 2, CANCEL_REASON = :param1 WHERE ID = :param2";
                    if (!DAOWorker.SqlDAO.Execute(sql, data.CancelReason, raw.ID))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisAppointment_CapNhatThatBai);
                        throw new Exception("Cap nhat thong tin HisAppointment that bai." + LogUtil.TraceData("data", raw));
                    }
                    //Lich chua tiep don dang giu so (dat qua iHanoi - viec 62017): tra so de nguoi khac dat duoc.
                    //Lich da tiep don thi so thuoc y lenh, khong dung toi
                    if (raw.STATUS == Config.HisAppointmentCFG.HIS_APPOINTMENT_STT_REQUEST && raw.NUM_ORDER_ISSUE_ID.HasValue)
                    {
                        new MOS.MANAGER.HisNumOrderIssue.HisNumOrderIssueHoldUtil(param).ReleaseIssueOfAppointment(raw.NUM_ORDER_ISSUE_ID.Value);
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
