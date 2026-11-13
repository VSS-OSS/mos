using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.SDO;
using System;
using System.Linq;

namespace MOS.MANAGER.HisAppointment.Approve
{
    /// <summary>
    /// Kiem tra truoc khi Duyet kham lich hen (vCong 62017).
    /// Thong bao ghi thang vao param.Messages de man hinh hien dung ly do.
    /// </summary>
    class HisAppointmentApproveCheck : BusinessBase
    {
        internal HisAppointmentApproveCheck()
            : base()
        {
        }

        internal HisAppointmentApproveCheck(CommonParam paramCheck)
            : base(paramCheck)
        {
        }

        internal bool VerifyData(HisAppointmentApproveSDO data)
        {
            if (data == null || data.AppointmentId <= 0 || data.RequestRoomId <= 0 || data.PatientTypeId <= 0)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn("Duyet kham: thieu AppointmentId/RequestRoomId/PatientTypeId" + LogUtil.TraceData("data", data));
                return false;
            }
            if (!HisPatientTypeCFG.DATA.Exists(o => o.ID == data.PatientTypeId))
            {
                return this.Fail("Đối tượng bệnh nhân không hợp lệ");
            }
            if (data.PatientTypeId == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT
                && (data.HisPatientTypeAlter == null || String.IsNullOrWhiteSpace(data.HisPatientTypeAlter.HEIN_CARD_NUMBER)))
            {
                return this.Fail("Duyệt khám đối tượng BHYT phải có thông tin thẻ đã kiểm tra");
            }
            return true;
        }

        internal bool IsValidAppointment(HIS_APPOINTMENT raw)
        {
            if (raw.STATUS != HisAppointmentCFG.HIS_APPOINTMENT_STT_REQUEST)
            {
                return this.Fail(raw.STATUS == HisAppointmentCFG.HIS_APPOINTMENT_STT_CANCLE
                    ? "Lịch hẹn đã hủy, không duyệt khám được"
                    : "Lịch hẹn đã được tiếp đón");
            }
            if (!raw.EXAM_SERVICE_ID.HasValue || !raw.EXAM_ROOM_ID.HasValue)
            {
                return this.Fail("Lịch hẹn chưa có dịch vụ khám hoặc phòng khám");
            }
            //Mac dinh Buoc 0: chi duyet dung ngay hen
            long today = Inventec.Common.DateTime.Get.StartDay(Inventec.Common.DateTime.Get.Now().Value).Value;
            if (raw.APPOINTMENT_DATE != today)
            {
                return this.Fail("Chỉ duyệt khám đúng ngày hẹn " + Inventec.Common.DateTime.Convert.TimeNumberToDateString(raw.APPOINTMENT_DATE));
            }
            if (!HisRoomCFG.DATA.Exists(o => o.ID == raw.EXAM_ROOM_ID.Value && o.IS_ACTIVE == UTILITY.Constant.IS_TRUE))
            {
                return this.Fail("Phòng khám của lịch hẹn không còn hoạt động");
            }
            return true;
        }

        private bool Fail(string message)
        {
            if (!param.Messages.Contains(message))
            {
                param.Messages.Add(message);
            }
            return false;
        }
    }
}
