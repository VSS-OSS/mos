using System.Collections.Generic;

namespace MOS.SDO
{
    public class HisServiceReqSDO
    {
        public long? NumOrder { get; set; }
        public long? Id { get; set; }
        public long? ParentServiceReqId { get; set; }
        public string IcdText { get; set; }
        public string IcdCode { get; set; }
        public string IcdName { get; set; }
        public string IcdCauseCode { get; set; }

        public string TraditionalIcdCode { get; set; }
        public string TraditionalIcdName { get; set; }
        public string TraditionalIcdSubCode { get; set; }
        public string TraditionalIcdText { get; set; }

        public string IcdCauseName { get; set; }
        public string IcdSubCode { get; set; }
        public string ProvisionalDiagnosis { get; set; }
        public string Description { get; set; }
        public long TreatmentId { get; set; }
        public long? TrackingId { get; set; }
        public long RequestRoomId { get; set; }
        public string RequestLoginName { get; set; }
        public string RequestUserName { get; set; }
        public string ConsultantLoginName { get; set; }
        public string ConsultantUserName { get; set; }
        public long? KidneyShift { get; set; }
        public long? MachineId { get; set; }
        public long? ExpMestTemplateId { get; set; }
        public bool IsKidney { get; set; }
        public long? AssignTimeTo { get; set; }
        public long? KidneyType { get; set; }
        public long? PackageId { get; set; }

        /// <summary>
        /// Nguoi dung da xac nhan ke them cho ho so da co hoa don thanh toan hay chua.
        /// Null hoac false la chua xac nhan - Backend giu lai thao tac va tra canh bao.
        /// Chi co tac dung khi bat khoa MOS.HIS_TREATMENT.PAY_BEFORE_FINISH_OPTION.
        /// Xem PTTK_TBD_Thanh_Toan_Vien_Phi_Truoc_Ket_Thuc_Dieu_Tri.
        /// </summary>
        public bool? IsConfirmAddAfterBill { get; set; }
    }
}
