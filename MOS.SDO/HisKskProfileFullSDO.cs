using MOS.EFMODEL.DataModels;
using System.Collections.Generic;

namespace MOS.SDO
{
    /// <summary>
    /// Du lieu tong hop ho so suc khoe ca nhan (QD 831), neo theo y lenh (SERVICE_REQ_ID)
    /// hoac ho so dieu tri (TREATMENT_ID) - KHONG neo thang theo benh nhan.
    /// Dung cho hien thi va ket xuat (in). Xem HisKskProfileController.GetFull.
    /// </summary>
    public class HisKskProfileFullSDO
    {
        /// <summary>Thong tin hanh chinh: benh nhan (suy tu y lenh) + ho so KSK (HIS_KSK_PROFILE).</summary>
        public HisKskProfilePatientInfoSDO PatientInfo { get; set; }

        /// <summary>Lich su kham: moi lan kham = HIS_KSK_GENERAL + HIS_DHST + checklist HIS_DISEASE_DETAIL_RESULT.</summary>
        public List<HisKskProfileExamSDO> ExamHistory { get; set; }

        /// <summary>Tien su tiem chung: danh sach HIS_HEALTH_VACCINATION (neo theo y lenh SERVICE_REQ_ID).</summary>
        public List<HIS_HEALTH_VACCINATION> Vaccination { get; set; }

        /// <summary>Moi quan he / tien su gia dinh: danh sach HIS_KSK_RELATION (neo theo ho so KSK - KSK_PROFILE_ID cua PatientInfo.Profiles).</summary>
        public List<HIS_KSK_RELATION> Relations { get; set; }
    }

    /// <summary>Thong tin hanh chinh benh nhan + ho so KSK.</summary>
    public class HisKskProfilePatientInfoSDO
    {
        /// <summary>Benh nhan suy ra tu y lenh (SERVICE_REQ.TDL_PATIENT_ID).</summary>
        public HIS_PATIENT Patient { get; set; }

        /// <summary>Ho so KSK neo theo y lenh / ho so dieu tri; co the rong neu chua tao.</summary>
        public List<HIS_KSK_PROFILE> Profiles { get; set; }
    }

    /// <summary>Mot lan kham KSK: ban ghi tong quat + sinh ton + cac dong checklist tuong ung.</summary>
    public class HisKskProfileExamSDO
    {
        public HIS_KSK_GENERAL HisKskGeneral { get; set; }

        /// <summary>Dau hieu sinh ton lay theo HIS_KSK_GENERAL.DHST_ID; co the null.</summary>
        public HIS_DHST HisDhst { get; set; }

        /// <summary>Ket qua checklist yeu to nguy co / benh tat / di ung / khuyet tat / tien su (theo KSK_GENERAL_ID).</summary>
        public List<HIS_DISEASE_DETAIL_RESULT> HisDiseaseDetailResults { get; set; }

        /// <summary>Tien su tiem chung nhap trong lan kham nay: HIS_HEALTH_VACCINATION (neo theo SERVICE_REQ_ID). Dung khi ghi (SaveExam); doc tong hop nam o HisKskProfileFullSDO.Vaccination.</summary>
        public List<HIS_HEALTH_VACCINATION> HisHealthVaccinations { get; set; }

        /// <summary>Ghi chu chi dan. Khi SaveExam se luu vao CA HAI: HIS_SERVICE_REQ.TDL_INSTRUCTION_NOTE va HIS_KSK_PROFILE.INTRUCTION_NOTE (upsert profile theo TDL_PATIENT_CODE). null = bo qua khong ghi; "" = xoa noi dung.</summary>
        public string IntructionNote { get; set; }

        /// <summary>
        /// Ho so suc khoe ca nhan (HIS_KSK_PROFILE). Khi SaveExam co gui: upsert theo ID (ID &gt; 0 -> Update, &lt;= 0 -> tim theo TDL_PATIENT_CODE, co thi Update / chua co thi Create) va dung LAM ho so neo cho HIS_KSK_RELATION.
        /// Cac cot neo (PATIENT_ID/TDL_PATIENT_CODE/SERVICE_REQ_ID/TREATMENT_ID) neu bo trong se tu suy tu y lenh. Neu IntructionNote != null thi ghi de INTRUCTION_NOTE cua ho so.
        /// null = khong gui -> giu hanh vi cu (tu ensure ho so theo ma BN). Sau khi luu, field nay mang ID da sinh.
        /// </summary>
        public HIS_KSK_PROFILE HisKskProfile { get; set; }

        /// <summary>Moi quan he / tien su gia dinh: HIS_KSK_RELATION. Khi SaveExam se upsert theo ID va neo KSK_PROFILE_ID vao ho so KSK cua benh nhan (tu dong tao ho so neu chua co). null/rong = bo qua khong ghi.</summary>
        public List<HIS_KSK_RELATION> HisKskRelations { get; set; }
    }
}
