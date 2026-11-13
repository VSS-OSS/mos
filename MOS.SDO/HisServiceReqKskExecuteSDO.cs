using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.SDO
{
    public class HisServiceReqKskExecuteSDO
    {
        public long ServiceReqId { get; set; }
        public bool isFinish { get; set; }

        public long RequestRoomId { get; set; }

        public string ConclusionClinical { get; set; }
        public string ConclusionSubclinical { get; set; }
        public string OccupationalDisease { get; set; }
        public string ConclusionConsultation { get; set; }
        public string ProvisionalDiagnosis { get; set; }
        public string ExamConclusion { get; set; }
        public string Conclusion { get; set; }

        public HisKskGeneralSDO KskGeneral { get; set; }
        public HisKskOccupationalSDO KskOccupational { get; set; }
    }

    public class HisKskGeneralSDO
    {
        public HIS_DHST HisDhst { get; set; }

        public string ExamCirculation { get; set; }
        public long? ExamCirculationRank { get; set; }
        public string ExamDermatology { get; set; }
        public long? ExamDermatologyRank { get; set; }
        public string ExamDigestion { get; set; }
        public long? ExamDigestionRank { get; set; }
        public string ExamEnt { get; set; }
        public long? ExamEntRank { get; set; }
        public string ExamEye { get; set; }
        public long? ExamEyeRank { get; set; }
        public string ExamKidneyUrology { get; set; }
        public long? ExamKidneyUrologyRank { get; set; }
        public string ExamMental { get; set; }
        public long? ExamMentalRank { get; set; }
        public string ExamMuscleBone { get; set; }
        public long? ExamMuscleBoneRank { get; set; }
        public string ExamNeurological { get; set; }
        public long? ExamNeurologicalRank { get; set; }
        public string ExamOend { get; set; }
        public long? ExamOendRank { get; set; }
        public string ExamRespiratory { get; set; }
        public long? ExamRespiratoryRank { get; set; }
        public string ExamStomatology { get; set; }
        public long? ExamStomatologyRank { get; set; }
        public string ExamSurgery { get; set; }
        public long? ExamSurgeryRank { get; set; }

        public string ExamObstetric { get; set; }
        public long? ExamObstetricRank { get; set; }
        public string ExamOccupationalTherapy { get; set; }
        public long? ExamOccupationalTherapyRank { get; set; }
        public string ExamTraditional { get; set; }
        public long? ExamTraditionalRank { get; set; }
        public string ExamNutrion { get; set; }
        public long? ExamNutrionRank { get; set; }

        public string NoteBiochemical { get; set; }
        public string NoteBlood { get; set; }
        public string NoteProstase { get; set; }
        public string NoteSupersonic { get; set; }
        public string NoteXray { get; set; }

        public long? HealthExamRankId { get; set; }
        public string Diseases { get; set; }
        public string TreatmentInstruction { get; set; }

        public string NoteDiim { get; set; }
        public string NoteTestUrine { get; set; }
        public string NoteTestOther { get; set; }

        public long? ConclusionTime { get; set; }
        public string ConcluderUserName { get; set; }
        public string ConcluderLoginName { get; set; }
        public string HeinMediOrgCode { get; set; }

        /// <summary>
        /// Số tuổi bắt đầu kinh nguyệt
        /// </summary>
        public long? MenstrualStartAge { get; set; }

        /// <summary>
        /// Tính chất kinh nguyệt (1: Đều, 0: Không đều)
        /// </summary>
        public short? MenstrualNature { get; set; }

        /// <summary>
        /// Đau bụng kinh (1: Có đau, 0: Không đau)
        /// </summary>
        public short? MenstrualAbdominalPains { get; set; }

        /// <summary>
        /// Chu kỳ kinh nguyệt từ (ngày)
        /// </summary>
        public long? MenstrualCycleFrom { get; set; }

        /// <summary>
        /// Chu kỳ kinh nguyệt đến (ngày)
        /// </summary>
        public long? MenstrualCycleTo { get; set; }

        /// <summary>
        /// Lượng kinh nguyệt từ
        /// </summary>
        public long? MenstrualAmountFrom { get; set; }

        /// <summary>
        /// Lượng kinh nguyệt đến
        /// </summary>
        public long? MenstrualAmountTo { get; set; }

        /// <summary>
        /// Tình trạng hôn nhân (1: Đã lập gia đình, 0: Chưa)
        /// </summary>
        public short? IsMarried { get; set; }

        /// <summary>
        /// Số lần mang thai
        /// </summary>
        public short? Pregnancy { get; set; }

        /// <summary>
        /// Số lần sinh non
        /// </summary>
        public short? Abortus { get; set; }

        /// <summary>
        /// Số lần nạo phá thai
        /// </summary>
        public short? Recurrent { get; set; }

        /// <summary>
        /// Số con còn sống
        /// </summary>
        public short? Alive { get; set; }

        /// <summary>
        /// Số lần phẫu thuật
        /// </summary>
        public short? NumberOfSurgeries { get; set; }

        /// <summary>
        /// Ghi chú phẫu thuật
        /// </summary>
        public string NoteSurgical { get; set; }

        /// <summary>
        /// Chưa từng phẫu thuật (1: Chưa mổ)
        /// </summary>
        public short? IsNotSurgery { get; set; }

        /// <summary>
        /// Đang áp dụng biện pháp tránh thai (1: Có, 0: Không)
        /// </summary>
        public short? IsUsingContraceptives { get; set; }

        /// <summary>
        /// Ghi chú biện pháp tránh thai
        /// </summary>
        public string NoteContraceptives { get; set; }

        /// <summary>
        /// Thông tin liên hệ
        /// </summary>
        public string Contact { get; set; }

        /// <summary>
        /// Tiền sử bệnh tật
        /// </summary>
        public string PathologicalHistory { get; set; }

        /// <summary>
        /// Phân loại thể lực (DHST_RANK - HIS_KSK_GENERAL)
        /// </summary>
        public int? DhstRank { get; set; }

        /// <summary>
        /// Thị lực không kính mắt trái
        /// </summary>
        public string ExamEyesightLeft { get; set; }

        /// <summary>
        /// Thị lực không kính mắt phải
        /// </summary>
        public string ExamEyesightRight { get; set; }

        /// <summary>
        /// Thị lực có kính mắt trái
        /// </summary>
        public string ExamEyesightGlassLeft { get; set; }

        /// <summary>
        /// Thị lực có kính mắt phải
        /// </summary>
        public string ExamEyesightGlassRight { get; set; }

        /// <summary>
        /// Tai phải – nghe nói thường
        /// </summary>
        public string ExamEntRightNormal { get; set; }

        /// <summary>
        /// Tai phải – nghe nói thầm
        /// </summary>
        public string ExamEntRightWhisper { get; set; }

        /// <summary>
        /// Tai trái – nghe nói thường
        /// </summary>
        public string ExamEntLeftNormal { get; set; }

        /// <summary>
        /// Tai trái – nghe nói thầm
        /// </summary>
        public string ExamEntLeftWhisper { get; set; }

        /// <summary>
        /// Khám răng hàm trên
        /// </summary>
        public string ExamStomatologyUpper { get; set; }

        /// <summary>
        /// Khám răng hàm dưới
        /// </summary>
        public string ExamStomatologyLower { get; set; }

        /// <summary>
        /// Kết quả khám cận lâm sàng (CLS)
        /// </summary>
        public string ResultSubclinical { get; set; }

        /// <summary>
        /// Đánh giá kết quả cận lâm sàng (CLS)
        /// </summary>
        public string NoteSubclinical { get; set; }
    }

    public class HisKskOccupationalSDO
    {
        public HIS_DHST HisDhst { get; set; }

        public string ExamCapillary { get; set; }
        public long? ExamCapillaryRank { get; set; }
        public string ExamCardiovascular { get; set; }
        public long? ExamCardiovascularRank { get; set; }
        public string ExamCirculation { get; set; }
        public long? ExamCirculationRank { get; set; }
        public string ExamDermatology { get; set; }
        public long? ExamDermatologyRank { get; set; }
        public string ExamDigestion { get; set; }
        public long? ExamDigestionRank { get; set; }
        public string ExamEnt { get; set; }
        public long? ExamEntRank { get; set; }
        public string ExamEye { get; set; }
        public long? ExamEyeRank { get; set; }
        public string ExamHematopoietic { get; set; }
        public long? ExamHematopoieticRank { get; set; }
        public string ExamKidneyUrology { get; set; }
        public long? ExamKidneyUrologyRank { get; set; }
        public string ExamLymphNodes { get; set; }
        public long? ExamLymphNodesRank { get; set; }
        public string ExamMental { get; set; }
        public long? ExamMentalRank { get; set; }
        public string ExamMotion { get; set; }
        public long? ExamMotionRank { get; set; }
        public string ExamMucosa { get; set; }
        public long? ExamMucosaRank { get; set; }
        public string ExamMuscleBone { get; set; }
        public long? ExamMuscleBoneRank { get; set; }
        public string ExamNail { get; set; }
        public long? ExamNailRank { get; set; }
        public string ExamNeurological { get; set; }
        public long? ExamNeurologicalRank { get; set; }
        public string ExamOend { get; set; }
        public long? ExamOendRank { get; set; }
        public string ExamRespiratory { get; set; }
        public long? ExamRespiratoryRank { get; set; }
        public string ExamStomatology { get; set; }
        public long? ExamStomatologyRank { get; set; }
        public string ExamSurgery { get; set; }
        public long? ExamSurgeryRank { get; set; }

        public string Conclusion { get; set; }
        public string Diseases { get; set; }
        public long? HealthExamRankId { get; set; }
        public string TreatmentInstruction { get; set; }
    }

    public class KskExecuteResultSDO
    {
        public V_HIS_SERVICE_REQ HisServiceReq { get; set; }
        public HIS_KSK_GENERAL HisKskGeneral { get; set; }
        public HIS_KSK_OCCUPATIONAL HisKskOccupational { get; set; }
    }
}
