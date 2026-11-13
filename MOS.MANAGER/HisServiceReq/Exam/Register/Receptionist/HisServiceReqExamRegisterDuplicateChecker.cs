using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.Exam.Register.Receptionist
{
    /// <summary>
    /// Canh bao khi luu tiep don ma nguoi benh da co dot tiep don khac trong cung ngay lich.
    /// Chi canh bao, khong chan vinh vien: nhan vien xac nhan thi luu binh thuong
    /// </summary>
    class HisServiceReqExamRegisterDuplicateChecker : BusinessBase
    {
        internal HisServiceReqExamRegisterDuplicateChecker()
            : base()
        {

        }

        internal HisServiceReqExamRegisterDuplicateChecker(CommonParam param)
            : base(param)
        {

        }

        /// <summary>
        /// Tra ve true neu duoc phep luu tiep, false neu phai dung lai de nhan vien xac nhan
        /// </summary>
        internal bool IsAllowRegister(HisServiceReqExamRegisterSDO data)
        {
            try
            {
                //1. Key tat -> thoat som, luu nhu hien tai
                if (!HisTreatmentCFG.IS_WARN_DUPLICATE_RECEPTION_IN_DAY)
                {
                    return true;
                }

                //2. Khong gui co (client chua ho tro) hoac da xac nhan -> bo qua kiem tra
                if (data == null
                    || !data.IsConfirmDuplicateReception.HasValue
                    || data.IsConfirmDuplicateReception.Value)
                {
                    return true;
                }

                //3. Xac dinh nguoi benh cua dot dang luu
                List<long> patientIds = this.ResolvePatientIds(data);
                if (patientIds == null || patientIds.Count <= 0)
                {
                    //Khong xac dinh duoc khoa nao -> bo qua kiem tra, luu nhu hien tai
                    return true;
                }

                //4. Tim dot dieu tri khac cua cung nguoi benh, vao vien trong ngay lich hien tai
                HIS_TREATMENT duplicate = this.GetDuplicateTreatmentInDay(patientIds, data);
                if (duplicate == null)
                {
                    return true;
                }

                //5. Co dot trung -> khong luu, tra ve canh bao kem ma dieu tri, thoi diem va phong kham
                this.SetWarningMessage(duplicate);
                return false;
            }
            catch (Exception ex)
            {
                //Day chi la buoc CANH BAO. Loi noi bo cua buoc nay khong duoc bien thanh
                //that bai luu tiep don (se tra ve loi khong co thong bao cho nguoi dung),
                //nen chi ghi log va cho luu nhu luong hien tai
                LogSystem.Error(ex);
                return true;
            }
        }

        /// <summary>
        /// Xac dinh nguoi benh: theo ma ho so khi da co; chua co ho so thi theo so CCCD,
        /// khong co thi theo so CMND
        /// </summary>
        private List<long> ResolvePatientIds(HisServiceReqExamRegisterSDO data)
        {
            if (data.HisPatientProfile == null || data.HisPatientProfile.HisPatient == null)
            {
                return null;
            }

            HIS_PATIENT patient = data.HisPatientProfile.HisPatient;

            //Da co ho so -> dung ngay ma ho so
            if (patient.ID > 0)
            {
                return new List<long>() { patient.ID };
            }

            //Chua co ho so -> tra theo so CCCD truoc; tra khong ra thi tra tiep theo so CMND
            List<long> byCccd = this.ResolvePatientIdsByNumber(patient.CCCD_NUMBER, true);
            if (byCccd != null && byCccd.Count > 0)
            {
                return byCccd;
            }

            return this.ResolvePatientIdsByNumber(patient.CMND_NUMBER, false);
        }

        /// <summary>
        /// Tra ho so nguoi benh theo mot so giay to. isCccd quyet dinh so nay duoc doi chieu
        /// voi cot CCCD_NUMBER hay CMND_NUMBER, tranh truong hop so CMND cua nguoi nay
        /// trung voi so CCCD cua nguoi khac (HisPatientGet tra ca hai cot)
        /// </summary>
        private List<long> ResolvePatientIdsByNumber(string number, bool isCccd)
        {
            if (string.IsNullOrWhiteSpace(number))
            {
                return null;
            }

            string identificationNumber = number.Trim();

            List<HIS_PATIENT> patients = new HisPatientGet(param)
                .GetByIdentificationNumbers(new List<string>() { identificationNumber });

            if (patients == null || patients.Count <= 0)
            {
                return null;
            }

            //Chi giu ho so trung dung cot giay to dang tra
            List<HIS_PATIENT> matched = patients
                .Where(o => isCccd
                    ? identificationNumber.Equals(o.CCCD_NUMBER)
                    : identificationNumber.Equals(o.CMND_NUMBER))
                .ToList();

            //Nhieu ho so cung so giay to deu duoc xem la cung mot nguoi, nen phai lay TAT CA
            //lam khoa tim dot trung; chi lay mot ho so se bo sot dot tiep don ghi vao ho so khac
            return matched.Select(o => o.ID).Distinct().ToList();
        }

        /// <summary>
        /// Tim dot dieu tri KHAC cua cung nguoi benh, co thoi diem vao vien nam trong ngay lich
        /// hien tai, con hieu luc va chua bi huy. Lay dot gan nhat trong so do
        /// </summary>
        private HIS_TREATMENT GetDuplicateTreatmentInDay(List<long> patientIds, HisServiceReqExamRegisterSDO data)
        {
            DateTime now = DateTime.Now;
            long inTimeFrom = Convert.ToInt64(now.ToString("yyyyMMdd") + "000000");
            long inTimeTo = Convert.ToInt64(now.ToString("yyyyMMdd") + "235959");

            //Filter chi ho tro PATIENT_ID vo huong; danh sach gan nhu luon co 1 phan tu
            //(chi nhieu hon khi mot nguoi co nhieu ho so cung so giay to)
            List<HIS_TREATMENT> treatments = new List<HIS_TREATMENT>();
            foreach (long patientId in patientIds)
            {
                HisTreatmentFilterQuery filter = new HisTreatmentFilterQuery();
                filter.PATIENT_ID = patientId;
                filter.IN_TIME_FROM = inTimeFrom;
                filter.IN_TIME_TO = inTimeTo;

                List<HIS_TREATMENT> found = new HisTreatmentGet(param).Get(filter);
                if (found != null && found.Count > 0)
                {
                    treatments.AddRange(found);
                }
            }

            if (treatments.Count <= 0)
            {
                return null;
            }

            //Loai dot dang duoc sua lai chinh no (truong hop client gui kem ho so dieu tri da co)
            long currentTreatmentId = (data.HisPatientProfile != null && data.HisPatientProfile.HisTreatment != null)
                ? data.HisPatientProfile.HisTreatment.ID
                : 0;

            //Chi loai dot da bi huy. KHONG loc theo IS_ACTIVE: tren HIS_TREATMENT, IS_ACTIVE = 0
            //co nghia la "Khoa vien phi" chu khong phai ban ghi bi vo hieu. Dot da khoa vien phi
            //van la mot lan tiep don that trong ngay nen phai tinh vao canh bao
            return treatments
                .Where(o => o.ID != currentTreatmentId
                    && o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE)
                .OrderByDescending(o => o.IN_TIME)
                .ThenByDescending(o => o.ID)
                .FirstOrDefault();
        }

        /// <summary>
        /// Dung thong bao canh bao kem thoi diem tiep don, phong kham va ma dieu tri cua dot truoc
        /// </summary>
        private void SetWarningMessage(HIS_TREATMENT duplicate)
        {
            //Thoi diem hien thi dang dd/MM/yyyy HH:mm
            string inTime = "";
            DateTime? inTimeValue = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(duplicate.IN_TIME);
            if (inTimeValue.HasValue)
            {
                inTime = inTimeValue.Value.ToString("dd/MM/yyyy HH:mm");
            }

            //Phong kham dau tien cua dot truoc.
            //HisExecuteRoomCFG.DATA co the null (GetView tra null khi loi DB) nen phai kiem tra
            string roomName = "";
            List<V_HIS_EXECUTE_ROOM> executeRooms = HisExecuteRoomCFG.DATA;
            if (duplicate.TDL_FIRST_EXAM_ROOM_ID.HasValue && executeRooms != null)
            {
                V_HIS_EXECUTE_ROOM executeRoom = executeRooms
                    .Where(o => o.ROOM_ID == duplicate.TDL_FIRST_EXAM_ROOM_ID.Value)
                    .FirstOrDefault();
                if (executeRoom != null)
                {
                    roomName = executeRoom.EXECUTE_ROOM_NAME ?? "";
                }
            }

            MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTreatment_DaTiepDonTrongNgayXacNhanTiepTuc,
                inTime,
                roomName ?? "",
                duplicate.TREATMENT_CODE ?? "");

            LogSystem.Warn("Nguoi benh da co dot tiep don trong ngay."
                + Inventec.Common.Logging.LogUtil.TraceData("duplicateTreatmentId", duplicate.ID)
                + Inventec.Common.Logging.LogUtil.TraceData("treatmentCode", duplicate.TREATMENT_CODE));
        }
    }
}
