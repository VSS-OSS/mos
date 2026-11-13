using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace MOS.SDO
{
    public class HisServiceReqExamUpdateSDO
    {
        public long Id { get; set; }
        public long RequestRoomId { get; set; }

        //Dau hieu sinh ton
        public HIS_DHST HisDhst { get; set; }

        //Thong tin ICD
        public string IcdText { get; set; }
        public string IcdName { get; set; }
        public string IcdCode { get; set; }
        public string IcdCauseCode { get; set; }
        public string IcdCauseName { get; set; }
        public string IcdSubCode { get; set; }

        //Thong tin ICD YHCT
        public string TraditionalIcdCode { get; set; }
        public string TraditionalIcdName { get; set; }
        public string TraditionalIcdSubCode { get; set; }
        public string TraditionalIcdText { get; set; }

        //Thong tin xu ly kham
        public long? SickDay { get; set; }
        public string HospitalizationReason { get; set; }

        public string PartExamDigestion { get; set; }
        public string PartExamDermatology { get; set; }
        public string FullExam { get; set; }
        public string PartExam { get; set; }
        public string PartExamCirculation { get; set; }
        public string PartExamEnt { get; set; }
        public string PartExamEye { get; set; }
        public string PartExamKidneyUrology { get; set; }
        public string PartExamMental { get; set; }
        public string PartExamNutrition { get; set; }
        public string PartExamMotion { get; set; }
        public string PartExamObstetric { get; set; }
        public string PartExamMuscleBone { get; set; }
        public string PartExamNeurological { get; set; }
        public string PartExamOend { get; set; }
        public string PartExamRespiratory { get; set; }
        public string PartExamStomatology { get; set; }
        public string PathologicalHistory { get; set; }
        public string PathologicalHistoryFamily { get; set; }
        public string PathologicalProcess { get; set; }
        public string ProvisionalDiagnosis { get; set; }
        public long? FinishTime { get; set; }
        public string Conclusion { get; set; }
        public string Advise { get; set; }

        //Thong tin xu ly kham mat
        public string PartExamEyeTensionRight { get; set; }
        public string PartExamEyeTensionLeft { get; set; }
        public string PartExamEyeSightRight { get; set; }
        public string PartExamEyeSightLeft { get; set; }
        public string PartExamEyeSightGlassRight { get; set; }
        public string PartExamEyeSightGlassLeft { get; set; }
        public long? PartExamHorizontalSight { get; set; }
        public long? PartExamVerticalSight { get; set; }
        public long? PartExamEyeBlindColor { get; set; }
        public string PartExamHoleGlassLeft { get; set; }
        public string PartExamHoleGlassRight { get; set; }

        public string PartExamEyeTension { get; set; }
        public short? PartExamEyeStPlus { get; set; }
        public short? PartExamEyeStMinus { get; set; }
        public string PartExamEyeCountFinger { get; set; }
        public string PartEyeGlassOldSphLeft { get; set; }
        public string PartEyeGlassOldSphRight { get; set; }
        public string PartEyeGlassOldCylLeft { get; set; }
        public string PartEyeGlassOldCylRight { get; set; }
        public string PartEyeGlassOldAxeLeft { get; set; }
        public string PartEyeGlassOldAxeRight { get; set; }
        public string PartEyesightGlassOldLeft { get; set; }
        public string PartEyesightGlassOldRight { get; set; }
        public string PartEyeGlassOldKcdtLeft { get; set; }
        public string PartEyeGlassOldKcdtRight { get; set; }
        public string PartEyeGlassOldAddLeft { get; set; }
        public string PartEyeGlassOldAddRight { get; set; }
        public string PartEyeGlassSphLeft { get; set; }
        public string PartEyeGlassSphRight { get; set; }
        public string PartEyeGlassCylLeft { get; set; }
        public string PartEyeGlassCylRight { get; set; }
        public string PartEyeGlassAxeLeft { get; set; }
        public string PartEyeGlassAxeRight { get; set; }
        public string PartEyeGlassKcdtLeft { get; set; }
        public string PartEyeGlassKcdtRight { get; set; }
        public string PartEyeGlassAddLeft { get; set; }
        public string PartEyeGlassAddRight { get; set; }

        //Xu ly kham tai mui hong
        public string PartExamEar { get; set; }
        public string PartExamNose { get; set; }
        public string PartExamThroat { get; set; }

        //Kham tai
        public string PartExamEarRightNormal { get; set; }
        public string PartExamEarRightWhisper { get; set; }
        public string PartExamEarLeftNormal { get; set; }
        public string PartExamEarLeftWhisper { get; set; }

        //Kham hong
        public string PartExamUpperJaw { get; set; }
        public string PartExamLowerJaw { get; set; }

        public string NextTreaIntrCode { get; set; }
        public string NextTreaIntrName { get; set; }

        public string Note { get; set; }
        public string Subclinical { get; set; }
        public string TreatmentInstruction { get; set; }
        public bool IsFinish { get; set; } //Xu tri co thuc hien ket thuc y/c kham hay khong

        //Kham suc khoe (tich hop pm nhan su)
        public long? HealthExamRankId { get; set; }

        //Truong ho benh
        public long? PatientCaseId { get; set; }

        //Thong tin Chong chi dinh
        public List<long> ContraindicationIds { get; set; }


        //Thong tin hen kham lai luc xu tri kham them hoac xu tri ket thuc kham
        public long? AppointmentTime { get; set; }
        public string AppointmentDesc { get; set; }

        public long? AppointmentExamRoomId { get; set; } //id phong kham duoc nhap luc ket thuc hen kham
        public long? AppointmentExamServiceId { get; set; } //Dich vu kham khi "hen kham"

        public string NotePatient { get; set; } 

        public long? StartTime { get; set; }


        //Gio thu may cua benh
        public long SickHour { get; set; }
        //Tien su ban than co lien quan den tinh trang benh
        public short? IsHistoryRelated { get; set; }
        // Tien su gia dinh co lien quan den tinh trang benh
        public short? IsHistoryFamilyRelated { get; set; }
        // Tien su di ung co lien quan den tinh trang benh
        public short? IsHistoryAllergyRelated { get; set; }
        // Tien su di ung
        public string HistoryAllergy { get; set; }
        // Kham toan than co bat thuong
        public short? IsFullExamAbnormal { get; set; }
        // Kham phan khoa co bat thuong 
        public short? IsPartExamAbnormal { get; set; }
        // Da xu ly (thuoc, cham soc...)
        public string ExecutedServices { get; set; }
        // Y kien bac si chuyen khoa
        public string SpecialistNote { get; set; }

        public bool IS_REQUEST_SKIN_CARE { get; set; }

        //Thong tin CCCD/Passport
        public string CccdNumber { get; set; }
        public long? CccdDate { get; set; }
        public string PassportNumber { get; set; }
        public long? PassportDate { get; set; }

        //Phan loai cap cuu
        public long? EmergencyClassifyId1 { get; set; }

        //Thong tin ket thuc dieu tri, trong truong hop xu ly kem ket thuc dieu tri
        public HisTreatmentFinishSDO TreatmentFinishSDO { get; set; }
        //Thong tin kham them
        public HisServiceReqExamAdditionSDO ExamAdditionSDO { get; set; }
        //Thong tin nhap vien
        public HisDepartmentTranHospitalizeSDO HospitalizeSDO { get; set; }
    }
}
