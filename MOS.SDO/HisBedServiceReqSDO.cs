using System.Collections.Generic;

namespace MOS.SDO
{
    public class HisBedServiceSDO
    {
        //Thong tin cac y/c dich vu chi tiet (la cac dich vu chi tiet can thuc hien vd: xet nghiem men gan, ...)
        public List<ServiceReqDetailSDO> ServiceReqDetails { get; set; }
        public long? ParentId { get; set; }
        public long InstructionTime { get; set; }
        public long? Priority { get; set; }
        public long BedLogId { get; set; }
        public short? IsNotRequireFee { get; set; }
        public string Description { get; set; }
        public string RequestLoginname { get; set; }
        public string RequestUsename { get; set; }
        public long? UseTime { get; set; }//Khong bat buoc
    }

    public class HisBedServiceReqSDO
    {
        public long TreatmentId { get; set; }
        public long RequestRoomId { get; set; }
        public List<HisBedServiceSDO> BedServices { get; set; }

        /// <summary>
        /// Nguoi dung da xac nhan ke them cho ho so da co hoa don thanh toan hay chua.
        /// Null hoac false la chua xac nhan - Backend giu lai thao tac va tra canh bao.
        /// Chi co tac dung khi bat khoa MOS.HIS_TREATMENT.PAY_BEFORE_FINISH_OPTION.
        /// Xem PTTK_TBD_Thanh_Toan_Vien_Phi_Truoc_Ket_Thuc_Dieu_Tri.
        /// </summary>
        public bool? IsConfirmAddAfterBill { get; set; }
    }
}
