using MOS.EFMODEL.DataModels;

namespace MOS.SDO
{
    public class HisDepartmentTranHospitalizeSDO
    {
        public long TreatmentId { get; set; }
        public long DepartmentId { get; set; }
        public long Time { get; set; }
        public long TreatmentTypeId { get; set; }
        public long? BedRoomId { get; set; }
        public long RequestRoomId { get; set; }
        public string IcdCode { get; set; }
        public string IcdName { get; set; }
        public string TraditionalIcdCode { get; set; }
        public string TraditionalIcdName { get; set; }
        public string TraditionalIcdSubCode { get; set; }
        public string TraditionalIcdText { get; set; }
        public string IcdText { get; set; }
        public string IcdSubCode { get; set; }
        public bool IsEmergency { get; set; }
        public string RelativeName { get; set; }
        public string RelativePhone { get; set; }
        public string RelativeAddress { get; set; }
        public long? CareerId { get; set; }
        public string InHospitalizationReasonCode { get; set; } //Mã lý do nhập viện
        public string InHospitalizationReasonName { get; set; } //lý do nhập viện
        public bool IsCAPD { get; set; } // Bệnh nhân điều trị lọc máu màng bụng

        //Phan loai cap cuu
        public long? EmergencyClassifyId2 { get; set; }

        //Sinh lai so vao vien moi thay the so vao vien cu
        public bool IsGenerateNewInCode { get; set; }

        //Ma doi tuong KCB (BHYT) do nguoi dung xac nhan tren man hinh nhap vien.
        //Null/rong => giu nguyen ma dang co tren ho so (hanh vi cu, client cu khong gui truong nay).
        public string HeinPatientTypeCode { get; set; }
    }
}
