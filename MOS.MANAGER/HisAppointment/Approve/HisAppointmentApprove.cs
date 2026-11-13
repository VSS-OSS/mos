using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisServiceReq.Exam.Register;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisAppointment.Approve
{
    /// <summary>
    /// Duyet kham lich hen tren man Danh sach dat lich kham (vCong 62017):
    /// tao ho so + y lenh kham dung phong, dung STT da dat (dung lai dong cap so cua lich hen),
    /// roi chuyen lich hen sang da tiep don va gan TREATMENT_ID.
    /// </summary>
    class HisAppointmentApprove : BusinessBase
    {
        private HisServiceReqExamRegister hisServiceReqExamRegister;

        internal HisAppointmentApprove()
            : base()
        {
            this.Init();
        }

        internal HisAppointmentApprove(CommonParam paramUpdate)
            : base(paramUpdate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisServiceReqExamRegister = new HisServiceReqExamRegister(param);
        }

        internal bool Run(HisAppointmentApproveSDO data, ref HIS_APPOINTMENT resultData)
        {
            bool result = false;
            bool isRegistered = false;
            try
            {
                bool valid = true;
                HIS_APPOINTMENT raw = null;
                HisAppointmentCheck checker = new HisAppointmentCheck(param);
                HisAppointmentApproveCheck approveChecker = new HisAppointmentApproveCheck(param);
                valid = valid && approveChecker.VerifyData(data);
                valid = valid && checker.VerifyId(data.AppointmentId, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && approveChecker.IsValidAppointment(raw);
                if (!valid)
                {
                    return false;
                }

                HIS_PATIENT patient = this.MakePatient(data, raw);
                if (patient == null)
                {
                    return false;
                }

                HisServiceReqExamRegisterSDO registerSdo = this.MakeRegisterSdo(data, raw, patient);
                HisServiceReqExamRegisterResultSDO registerResult = null;
                HIS_TREATMENT treatment = null;
                WorkPlaceSDO workPlace = null;
                if (!this.hisServiceReqExamRegister.Create(registerSdo, false, true, ref registerResult, ref treatment, ref workPlace))
                {
                    throw new Exception("Tiep don tu lich hen that bai. Ket thuc nghiep vu");
                }
                isRegistered = true;

                HIS_PATIENT registeredPatient = registerResult.HisPatientProfile.HisPatient;
                //Dieu kien STATUS = 0 chan 2 nguoi cung duyet mot lich
                string sql = "UPDATE HIS_APPOINTMENT SET STATUS = :param0, TREATMENT_ID = :param1, PATIENT_ID = :param2 WHERE ID = :param3 AND STATUS = :param4";
                if (!DAOWorker.SqlDAO.Execute(sql, HisAppointmentCFG.HIS_APPOINTMENT_STT_HANDLE, treatment.ID, registeredPatient.ID, raw.ID, HisAppointmentCFG.HIS_APPOINTMENT_STT_REQUEST))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.HisAppointment_CapNhatThatBai);
                    throw new Exception("Cap nhat trang thai lich hen sau khi tiep don that bai." + LogUtil.TraceData("raw", raw));
                }

                raw.STATUS = HisAppointmentCFG.HIS_APPOINTMENT_STT_HANDLE;
                raw.TREATMENT_ID = treatment.ID;
                raw.PATIENT_ID = registeredPatient.ID;
                resultData = raw;
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                if (isRegistered)
                {
                    this.hisServiceReqExamRegister.RollbackData();
                }
                result = false;
            }
            return result;
        }

        /// <summary>Benh nhan cu (FE tim duoc hoac DatLichHen tim theo CCCD) hoac tao moi tu thong tin lich hen.</summary>
        private HIS_PATIENT MakePatient(HisAppointmentApproveSDO data, HIS_APPOINTMENT raw)
        {
            long? patientId = data.PatientId.HasValue && data.PatientId.Value > 0 ? data.PatientId : raw.PATIENT_ID;
            if (patientId.HasValue && patientId.Value > 0)
            {
                HIS_PATIENT old = new HisPatientGet(param).GetById(patientId.Value);
                if (old == null)
                {
                    param.Messages.Add("Không tìm thấy bệnh nhân cũ (ID " + patientId.Value + ")");
                    return null;
                }
                //Chi bo sung thong tin con trong, khong ghi de ho so cu
                if (String.IsNullOrWhiteSpace(old.CCCD_NUMBER) && !String.IsNullOrWhiteSpace(raw.CCCD_NUMBER) && raw.CCCD_NUMBER.Length == 12)
                {
                    old.CCCD_NUMBER = raw.CCCD_NUMBER;
                }
                if (String.IsNullOrWhiteSpace(old.PHONE)) old.PHONE = raw.PHONE;
                if (String.IsNullOrWhiteSpace(old.MOBILE)) old.MOBILE = raw.MOBILE;
                if (String.IsNullOrWhiteSpace(old.EMAIL)) old.EMAIL = raw.EMAIL;
                return old;
            }

            HIS_PATIENT patient = new HIS_PATIENT();
            patient.FIRST_NAME = raw.FIRST_NAME;
            patient.LAST_NAME = raw.LAST_NAME;
            patient.DOB = raw.DOB;
            patient.IS_HAS_NOT_DAY_DOB = raw.IS_HAS_NOT_DAY_DOB;
            patient.GENDER_ID = raw.GENDER_ID;
            patient.ADDRESS = raw.ADDRESS;
            patient.PROVINCE_CODE = raw.PROVINCE_CODE;
            patient.PROVINCE_NAME = raw.PROVINCE_NAME;
            patient.DISTRICT_CODE = raw.DISTRICT_CODE;
            patient.DISTRICT_NAME = raw.DISTRICT_NAME;
            patient.COMMUNE_CODE = raw.COMMUNE_CODE;
            patient.COMMUNE_NAME = raw.COMMUNE_NAME;
            patient.PHONE = raw.PHONE;
            patient.MOBILE = raw.MOBILE;
            patient.EMAIL = raw.EMAIL;
            patient.ETHNIC_CODE = raw.ETHNIC_CODE;
            patient.ETHNIC_NAME = raw.ETHNIC_NAME;
            patient.CAREER_ID = raw.CAREER_ID;
            patient.CAREER_CODE = raw.CAREER_CODE;
            patient.CAREER_NAME = raw.CAREER_NAME;
            if (!String.IsNullOrWhiteSpace(raw.CCCD_NUMBER))
            {
                if (raw.CCCD_NUMBER.Length == 9)
                    patient.CMND_NUMBER = raw.CCCD_NUMBER;
                else
                    patient.CCCD_NUMBER = raw.CCCD_NUMBER;
            }
            return patient;
        }

        private HisServiceReqExamRegisterSDO MakeRegisterSdo(HisAppointmentApproveSDO data, HIS_APPOINTMENT raw, HIS_PATIENT patient)
        {
            long now = Inventec.Common.DateTime.Get.Now().Value;
            V_HIS_ROOM examRoom = HisRoomCFG.DATA.First(o => o.ID == raw.EXAM_ROOM_ID.Value);

            //The BHYT FE da kiem tra tren cong; thu phi thi chi can doi tuong
            HIS_PATIENT_TYPE_ALTER alter = data.HisPatientTypeAlter ?? new HIS_PATIENT_TYPE_ALTER();
            alter.ID = 0;
            alter.PATIENT_TYPE_ID = data.PatientTypeId;
            alter.TREATMENT_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM;
            alter.LOG_TIME = now;
            alter.EXECUTE_ROOM_ID = data.RequestRoomId;

            HisPatientProfileSDO profile = new HisPatientProfileSDO();
            profile.HisPatient = patient;
            profile.HisPatientTypeAlter = alter;
            profile.HisTreatment = new HIS_TREATMENT();
            profile.TreatmentTime = now;
            profile.RequestRoomId = data.RequestRoomId;
            profile.DepartmentId = examRoom.DEPARTMENT_ID;

            //Dung lai dong cap so cua lich hen: luong tiep don goi ConfirmHold, dong HOLD_EXPIRE_TIME null coi la hop le
            ServiceReqDetailSDO detail = new ServiceReqDetailSDO();
            detail.ServiceId = raw.EXAM_SERVICE_ID.Value;
            detail.RoomId = raw.EXAM_ROOM_ID.Value;
            detail.PatientTypeId = data.PatientTypeId;
            detail.Amount = 1;
            detail.NumOrderIssueId = raw.NUM_ORDER_ISSUE_ID;
            detail.NumOrder = raw.NUM_ORDER_ISSUE_ID.HasValue ? raw.NUM_ORDER : null;

            HisServiceReqExamRegisterSDO sdo = new HisServiceReqExamRegisterSDO();
            sdo.HisPatientProfile = profile;
            sdo.RequestRoomId = data.RequestRoomId;
            sdo.InstructionTime = now;
            sdo.InstructionTimes = new List<long> { now };
            sdo.ServiceReqDetails = new List<ServiceReqDetailSDO> { detail };
            return sdo;
        }
    }
}
