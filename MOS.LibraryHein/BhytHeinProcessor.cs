using Inventec.Common.Logging;
using MOS.LibraryHein.Bhyt.HeinJoin5Year;
using MOS.LibraryHein.Bhyt.HeinLevel;
using MOS.LibraryHein.Bhyt.HeinLiveArea;
using MOS.LibraryHein.Bhyt.HeinObject;
using MOS.LibraryHein.Bhyt.HeinPaid6Month;
using MOS.LibraryHein.Bhyt.HeinRatio;
using MOS.LibraryHein.Bhyt.HeinRightRoute;
using MOS.LibraryHein.Bhyt.HeinTreatmentType;
using MOS.LibraryHein.Bhyt.HeinUpToStandard;
using MOS.LibraryHein.Common;
using MOS.UTILITY;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.LibraryHein.Bhyt
{
    public class BhytHeinProcessor
    {
        private decimal baseSalary;
        private decimal secondStentPaidRatio;
        private decimal thirdStentPaidRatio;
        private decimal fourthStentPaidRatio;

        private decimal minTotal;
        private decimal maxTotalPackage;
        private bool noConstraintRoomWithMaterialPackage;
        private List<string> noLimitHighHeinServicePrefixs;
        private List<string> noLimitMaterialMedicinePrefixs;
        private List<string> acceptedMediOrgCodes;//Cac ma KCB ma vien chap nhan la dung tuyen. De phuc vu kiem tra dung tuyen trong truong hop cap cuu, hen kham, gioi thieu. Do trong cac truong hop nay neu trai tuyen thi he thong van dang luu loai la "dung tuyen"
        private bool isNoLimitSecondStentForSpecials;

        //Co ap he so 50% cho KCB NGOAI TRU (KHAM) + TRAI TUYEN hay khong. MAC DINH LA KHONG AP DUNG.
        //Xem mo ta day du tai property IsApplyOutpatientOverRoutePaidRatio.
        private bool isApplyOutpatientOverRoutePaidRatio = false;

        //He so 50% cua KCB NGOAI TRU trai tuyen. De rieng, KHONG dung secondStentPaidRatio vi do la
        //tham so cau hinh danh cho stent thu 2, vien co the thiet lap khac 0.5 -> sai tien cong kham.
        private const decimal OUTPATIENT_OVER_ROUTE_PAID_RATIO = 0.5m;

        /// <summary>
        /// CÓ ÁP HỆ SỐ 50% CHO DỊCH VỤ KHÁM (NGOẠI TRÚ) CỦA BỆNH NHÂN TRÁI TUYẾN HAY KHÔNG.
        ///
        /// <para>Giá trị truyền vào:</para>
        /// <para>
        /// • false = KHÔNG áp dụng (GIÁ TRỊ MẶC ĐỊNH). Tỉ lệ hưởng lấy đúng theo bảng cấu hình mức hưởng
        ///   (bảng mức hưởng tương ứng thời điểm chỉ định). BHYT chi trả = tỉ lệ hưởng x thành tiền.
        ///   Chọn giá trị này nếu bảng cấu hình mức hưởng của viện ĐÃ tính sẵn phần 50% (mã 4 = 40%,
        ///   mã 3 = 47,5%, mã 1/2/5 = 50%) - khi đó nếu bật lên sẽ bị nhân 50% hai lần.
        /// </para>
        /// <para>
        /// • true = ÁP DỤNG. Với dịch vụ KHÁM ngoại trú (treatmentTypeCode = KHÁM) của bệnh nhân
        ///   TRÁI TUYẾN và tỉ lệ hưởng theo bảng cấu hình nhỏ hơn 100%, hệ thống tính lại:
        ///     - Phần thuộc phạm vi BHYT xét duyệt = 50% x thành tiền (dùng giá trần nếu giá trần thấp hơn giá dịch vụ);
        ///     - Số tiền BHYT chi trả = 50% x thành tiền x mức hưởng ĐÚNG TUYẾN của thẻ (80% / 95% / 100%);
        ///     - Tỉ lệ hưởng lưu DB (HEIN_RATIO) = 50% x mức hưởng đúng tuyến, tức tỉ lệ THỰC TẾ đã dùng
        ///       để tính tiền (vd thẻ mã 4: 50% x 80% = 40%), bảo đảm HEIN_RATIO khớp với HEIN_PRICE;
        ///     - Số tiền bệnh nhân cùng chi trả = phần còn lại của 50% xét duyệt.
        ///   Riêng trường hợp tổng chi phí một lần KCB nhỏ hơn 15% lương cơ sở (được miễn cùng chi trả)
        ///   thì mức hưởng đúng tuyến được tính là 100%, nên BHYT chi trả 50% x thành tiền và lưu tỉ lệ 50%.
        /// </para>
        /// <para>
        /// Ví dụ tiền khám 1.000.000, thẻ mã 4 (mức hưởng đúng tuyến 80%), khám ngoại trú trái tuyến,
        /// tỉ lệ theo bảng cấu hình đang là 80% (thông tuyến huyện):
        ///     - false: lưu tỉ lệ 80%, BHYT trả 800.000;
        ///     - true : lưu tỉ lệ 40%, BHYT trả 400.000 (bệnh nhân cùng chi trả 100.000, tự trả 500.000).
        /// </para>
        /// <para>
        /// KHÔNG ảnh hưởng tới: bệnh nhân đúng tuyến, điều trị NỘI TRÚ, và các dịch vụ có tỉ lệ hưởng 100%.
        /// </para>
        /// </summary>
        public bool IsApplyOutpatientOverRoutePaidRatio
        {
            get { return this.isApplyOutpatientOverRoutePaidRatio; }
            set { this.isApplyOutpatientOverRoutePaidRatio = value; }
        }

        public BhytHeinProcessor()
        {
            //Tham so mac dinh
            this.baseSalary = 1800000;
            this.secondStentPaidRatio = 0.5m;
            this.minTotal = baseSalary * 0.15m;
            this.maxTotalPackage = baseSalary * 45;
            this.acceptedMediOrgCodes = null;
            this.thirdStentPaidRatio = 1m / 3m;
            this.fourthStentPaidRatio = 1m / 3m;
            //Mac dinh KHONG ap he so 50% cho KHAM ngoai tru + trai tuyen
            this.isApplyOutpatientOverRoutePaidRatio = false;
        }

        /// <param name="_isApplyOutpatientOverRoutePaidRatio">
        /// Có áp hệ số 50% cho dịch vụ KHÁM (ngoại trú) của bệnh nhân TRÁI TUYẾN hay không.
        /// Truyền false (mặc định) = không áp dụng, lấy đúng tỉ lệ hưởng của bảng cấu hình mức hưởng.
        /// Truyền true = tính lại: BHYT chi trả 50% x thành tiền x mức hưởng đúng tuyến của thẻ
        /// (dưới 15% lương cơ sở thì mức hưởng tính là 100%), và lưu HEIN_RATIO = 50% x mức hưởng đó
        /// (vd thẻ mã 4: 40%). Chỉ truyền true khi bảng cấu hình mức hưởng CHƯA tính sẵn phần 50%,
        /// nếu không sẽ bị nhân 50% hai lần. Xem mô tả đầy đủ tại property IsApplyOutpatientOverRoutePaidRatio.
        /// </param>
        public BhytHeinProcessor(decimal _baseSalary, decimal _minTotalBySalary, decimal _maxTotalPackageBySalary, decimal _secondStentPaidRatio, bool _noConstraintRoomWithMaterialPackage, List<string> _noLimitHighHeinServicePrefixs, List<string> _noLimitMaterialMedicinePrefixs, bool _isNoLimitSecondStentForSpecials, List<string> _acceptedMediOrgCodes, bool _isApplyOutpatientOverRoutePaidRatio = false)
        {
            this.baseSalary = _baseSalary;
            this.secondStentPaidRatio = _secondStentPaidRatio;

            this.minTotal = baseSalary * _minTotalBySalary;
            this.maxTotalPackage = baseSalary * _maxTotalPackageBySalary;
            this.isNoLimitSecondStentForSpecials = _isNoLimitSecondStentForSpecials;
            this.noLimitHighHeinServicePrefixs = _noLimitHighHeinServicePrefixs;
            this.noLimitMaterialMedicinePrefixs = _noLimitMaterialMedicinePrefixs;
            this.noConstraintRoomWithMaterialPackage = _noConstraintRoomWithMaterialPackage;
            this.acceptedMediOrgCodes = _acceptedMediOrgCodes;
            this.thirdStentPaidRatio = 1m / 3m;
            this.fourthStentPaidRatio = 1m / 3m;
            this.isApplyOutpatientOverRoutePaidRatio = _isApplyOutpatientOverRoutePaidRatio;
        }

        public BhytHeinProcessor(decimal _baseSalary, decimal _minTotalBySalary, decimal _maxTotalPackageBySalary, decimal _secondStentPaidRatio, bool _noConstraintRoomWithMaterialPackage, List<string> _noLimitHighHeinServicePrefixs, List<string> _noLimitMaterialMedicinePrefixs, bool _isNoLimitSecondStentForSpecials, List<string> _acceptedMediOrgCodes)
        {
            this.baseSalary = _baseSalary;
            this.secondStentPaidRatio = _secondStentPaidRatio;

            this.minTotal = baseSalary * _minTotalBySalary;
            this.maxTotalPackage = baseSalary * _maxTotalPackageBySalary;
            this.isNoLimitSecondStentForSpecials = _isNoLimitSecondStentForSpecials;
            this.noLimitHighHeinServicePrefixs = _noLimitHighHeinServicePrefixs;
            this.noLimitMaterialMedicinePrefixs = _noLimitMaterialMedicinePrefixs;
            this.noConstraintRoomWithMaterialPackage = _noConstraintRoomWithMaterialPackage;
            this.acceptedMediOrgCodes = _acceptedMediOrgCodes;
            this.thirdStentPaidRatio = 1m / 3m;
            this.fourthStentPaidRatio = 1m / 3m;
        }

        /// <summary>
        /// Kiem tra so the BHYT co hop le hay khong
        /// </summary>
        /// <param name="heinCardNumber">So the BHYT</param>
        /// <returns>True: hop le; False: neu khong hop le</returns>
        public bool IsValidHeinCardNumber(string heinCardNumber)
        {
            //Sua de cho phep xu ly voi the BHYT moi (chi in 10 so)
            //Chap nhan them the 17 ky tu: van doi hoi 3 ky tu dau la ma doi tuong (2) + muc huong (1) hop le
            return !string.IsNullOrWhiteSpace(heinCardNumber)
                && (heinCardNumber.Length == 10
                    || ((heinCardNumber.Length == BhytConstant.HEIN_NUMBER_LENGTH || heinCardNumber.Length == BhytConstant.HEIN_NUMBER_LENGTH_NEW)
                        && HeinObjectBenefitStore.GetHeinBenefitFromCardNumber(heinCardNumber) != null));
        }

        public decimal? GetDefaultHeinRatio(string treatmentTypeCode, string heinCardNumber, string levelCode, string rightRouteCode, decimal totalPrice)
        {
            bool notOverLimit = totalPrice < this.minTotal;
            return this.GetDefaultHeinRatio(treatmentTypeCode, heinCardNumber, levelCode, rightRouteCode, notOverLimit);
        }

        public decimal? GetDefaultHeinRatio(string treatmentTypeCode, string heinCardNumber, string levelCode, string rightRouteCode, bool notOverLimit)
        {
            BhytPatientTypeData patientTypeData = new BhytPatientTypeData();
            patientTypeData.JOIN_5_YEAR = HeinJoin5YearCode.FALSE; //gia tri mac dinh la chua dat 5 nam/6 thang
            patientTypeData.PAID_6_MONTH = HeinPaid6MonthCode.FALSE; //gia tri mac dinh la chua dat 5 nam/6 thang
            patientTypeData.LEVEL_CODE = levelCode;
            patientTypeData.RIGHT_ROUTE_CODE = rightRouteCode;
            return this.GetHeinRatio(treatmentTypeCode, heinCardNumber, HeinRatioTypeCode.NORMAL, patientTypeData, notOverLimit, null);
        }

        /// <summary>
        /// Lay muc huong tuong ung voi the
        /// </summary>
        /// <param name="treatmentTypeCode"></param>
        /// <param name="heinCardNumber"></param>
        /// <param name="levelCode"></param>
        /// <param name="rightRouteCode"></param>
        /// <returns></returns>
        public decimal? GetDefaultHeinRatio(string treatmentTypeCode, string heinCardNumber, string levelCode, string rightRouteCode)
        {
            return this.GetDefaultHeinRatio(treatmentTypeCode, heinCardNumber, levelCode, rightRouteCode, false);
        }

        public decimal? GetDefaultHeinRatio(string heinCardNumber)
        {
            return this.GetDefaultHeinRatio(HeinTreatmentTypeCode.EXAM, heinCardNumber, HeinLevelCode.DISTRICT, HeinRightRouteCode.TRUE, false);
        }

        /// <summary>
        /// Lay ti le BHYT tuong ung voi cac tham so truyen vao
        /// </summary>
        /// <param name="heinCardNumber"></param>
        /// <param name="serviceData"></param>
        /// <param name="patientTypeData"></param>
        /// <returns></returns>
        public decimal? GetDefaultHeinRatio(string treatmentTypeCode, string heinCardNumber, BhytPatientTypeData patientTypeData, decimal totalPrice)
        {
            BhytServiceRequestData data = new BhytServiceRequestData(patientTypeData, HeinRatioTypeCode.NORMAL);
            //Lay ra hein_object_id dua vao so the BHYT
            HeinBenefitData heinBenefitData = HeinObjectBenefitStore.GetHeinBenefitFromCardNumber(heinCardNumber);
            if (heinBenefitData == null)
            {
                LogSystem.Error("Khong ton tai ma quyen loi tuong ung voi so the: " + heinCardNumber);
                return null;
            }
            bool notOverLimit = totalPrice < this.minTotal;
            return GetHeinRatio(treatmentTypeCode, heinBenefitData.HeinBenefitCode, data, notOverLimit, null);
        }

        /// <summary>
        /// Lay muc huong BHYT theo phan cap chuyen mon ky thuat moi (ap dung tu 01/07/2026)
        /// </summary>
        /// <param name="facilityClassCode">Cap chuyen mon ky thuat cua co so KCB: ban dau/co ban/chuyen sau</param>
        /// <param name="formerLevelCode">Tuyen truoc 01/01/2025 (null neu khong ap dung)</param>
        /// <param name="point">diem benh vien</param>
        /// <param name="instructionTime">Thoi diem chi dinh yyyyMMddHHmmss. 0 = lay ngay hien tai.</param>
        public decimal? GetDefaultHeinRatio(string treatmentTypeCode, string heinCardNumber, string levelCode, string rightRouteCode,
            string facilityClassCode, string formerLevelCode = null, long point = 0, long instructionTime = 0, bool notOverLimit = false)
        {
            BhytPatientTypeData patientTypeData = new BhytPatientTypeData();
            patientTypeData.JOIN_5_YEAR = HeinJoin5YearCode.FALSE;
            patientTypeData.PAID_6_MONTH = HeinPaid6MonthCode.FALSE;
            patientTypeData.LEVEL_CODE = levelCode;
            patientTypeData.RIGHT_ROUTE_CODE = rightRouteCode;

            BhytServiceRequestData service = new BhytServiceRequestData(patientTypeData, HeinRatioTypeCode.NORMAL);
            service.FacilityClassCode = facilityClassCode;
            service.FormerLevelCode = formerLevelCode;   // BAT BUOC khi trai/thong tuyen (1/1/2025): NATIONAL/PROVINCE/DISTRICT/COMMUNE
            service.Point = point;             // BAT BUOC khi trai/thong tuyen: quyet dinh moc 49/69
            service.InstructionTime = instructionTime;

            return this.GetHeinRatio(treatmentTypeCode, heinCardNumber, HeinRatioTypeCode.NORMAL, patientTypeData, notOverLimit, service);
        }

        /// <summary>
        /// Lay ti le BHYT tuong ung voi cac tham so truyen vao
        /// </summary>
        /// <param name="heinCardNumber"></param>
        /// <param name="serviceData"></param>
        /// <param name="patientTypeData"></param>
        /// <returns></returns>
        private decimal? GetHeinRatio(string treatmentTypeCode, string heinCardNumber, string heinRatioTypeCode, BhytPatientTypeData patientTypeData, bool notOverLimit, BhytServiceRequestData service)
        {
            BhytServiceRequestData data = null;
            if (service == null)
            {
                data = new BhytServiceRequestData(patientTypeData, heinRatioTypeCode);
            }
            else
            {
                data = service;
                data.PatientTypeData = patientTypeData;
                data.HeinRatioTypeCode = heinRatioTypeCode;
            }

            //Lay ra hein_object_id dua vao so the BHYT
            HeinBenefitData heinBenefitData = HeinObjectBenefitStore.GetHeinBenefitFromCardNumber(heinCardNumber);
            if (heinBenefitData == null)
            {
                LogSystem.Error("Khong ton tai ma quyen loi tuong ung voi so the: " + heinCardNumber);
                return null;
            }
            return GetHeinRatio(treatmentTypeCode, heinBenefitData.HeinBenefitCode, data, notOverLimit, acceptedMediOrgCodes);
        }

        /// <summary>
        /// Lay ti le BHYT tuong ung voi cac tham so truyen vao
        /// </summary>
        /// <param name="benefitCode">Ma quyen loi</param>
        /// <param name="serviceData"></param>
        /// <param name="patientTypeData"></param>
        /// <param name="notOverLimit"></param>
        /// <returns></returns>
        private static decimal? GetHeinRatio(string treatmentTypeCode, string benefitCode, BhytServiceRequestData service, bool notOverLimit, List<string> acceptedMediOrgCodes)
        {

            //cac thong tin nay bat buoc nhap
            if (string.IsNullOrEmpty(benefitCode) || service == null || service.HeinRatioTypeCode == null || service.PatientTypeData == null)
            {
                return 0;
            }

            BhytPatientTypeData patientTypeData = service.PatientTypeData;

            string heinRightRouteCode = GetRightRouteCode(patientTypeData, treatmentTypeCode);

            decimal? result = null;

            //Neu ko truyen vao thi lay theo ngay dien doi tuong
            if (service.InstructionTime == 0)
            {
                //Neu dien doi tuong ko co ngay thi lay theo ngay hien tai
                if (patientTypeData.LOG_TIME == 0)
                {
                    patientTypeData.LOG_TIME = Inventec.Common.DateTime.Get.Now().Value;
                }
                service.InstructionTime = patientTypeData.LOG_TIME;
            }

            if (service.InstructionTime >= 20260701000000)
            {
                bool useFacilityClass = !string.IsNullOrEmpty(service.FacilityClassCode) && patientTypeData.RIGHT_ROUTE_TYPE_CODE != HeinRightRouteCode.TRUE;

                // CHAN SOM: NOI KHAM hien tai la tuyen TW (NATIONAL) + ngoai tru (EXAM) + trai tuyen (FALSE) + CO khai hang BV
                // -> khong huong (0%), khong phu thuoc tuyen truoc. Tra ve truoc khi so khop store de tranh
                // dong theo FormerLevel (tuyen truoc) bi chon nham do tie-break ThenByDescending(Ratio).
                if (useFacilityClass
                    && treatmentTypeCode == HeinTreatmentTypeCode.EXAM
                    && heinRightRouteCode == HeinRightRouteCode.FALSE
                    && patientTypeData.LEVEL_CODE == HeinLevelCode.NATIONAL)
                {
                    return 0;
                }

                HeinRatioData matched = HeinRatioStoreV3.HEIN_RATIO_STORE
                    .Where(o =>
                        (useFacilityClass
                            ? (!string.IsNullOrEmpty(o.FacilityClassCode) && o.FacilityClassCode.Equals(service.FacilityClassCode))
                            : string.IsNullOrEmpty(o.FacilityClassCode))
                            // LUON loc theo cap hien tai (LEVEL_CODE) o CA HAI nhanh; null = wildcard.
                            // Truoc day chi loc HeinLevel o nhanh KHONG co hang BV, khien nhanh useFacilityClass bo qua cap
                            // -> noi tru trai tuyen luon nhat dong COMMUNE (ratio 1.0) do tie-break ThenByDescending(Ratio).
                        && (string.IsNullOrEmpty(o.HeinLevel) || o.HeinLevel.Equals(patientTypeData.LEVEL_CODE))
                        && (string.IsNullOrEmpty(o.HeinBenefitCode) || o.HeinBenefitCode.Equals(benefitCode))
                        && (string.IsNullOrEmpty(o.HeinRatioTypeCode) || o.HeinRatioTypeCode.Equals(service.HeinRatioTypeCode))
                        && (string.IsNullOrEmpty(o.TreatmentTypeCode) || o.TreatmentTypeCode.Trim().Equals("") || o.TreatmentTypeCode.Equals(treatmentTypeCode))
                        && (string.IsNullOrEmpty(o.UpToStandardCode) || o.UpToStandardCode.Trim().Equals("") || o.UpToStandardCode == HeinUpToStandardStore.GetHeinUpToStandardCode(patientTypeData.JOIN_5_YEAR, patientTypeData.PAID_6_MONTH, patientTypeData.RIGHT_ROUTE_TYPE_CODE, patientTypeData.HEIN_MEDI_ORG_CODE, acceptedMediOrgCodes))
                        && (string.IsNullOrEmpty(o.RightRouteCode) || o.RightRouteCode.Trim().Equals("") || o.RightRouteCode == heinRightRouteCode)
                            // MOI: tuyen truoc 01/01/2025, null = wildcard
                        && (string.IsNullOrEmpty(o.FormerLevelCode) || o.FormerLevelCode.Equals(service.FormerLevelCode))
                        && (o.NotOverLimit == null || o.NotOverLimit.Value == notOverLimit)
                        && (o.PointFrom == null || service.Point >= o.PointFrom)
                        && (o.PointTo == null || service.Point <= o.PointTo))
                    .OrderByDescending(o => GetSpecificity(o))
                    .ThenByDescending(o => o.Ratio)
                    .FirstOrDefault();

                // FALLBACK: co khai bao hang BV nhung bo dong moi chua phu -> lay theo tuyen cu
                if (matched == null)
                {
                    matched = HeinRatioStoreV3.HEIN_RATIO_STORE
                        .Where(o => string.IsNullOrEmpty(o.FacilityClassCode)
                            && (string.IsNullOrEmpty(o.HeinLevel) || o.HeinLevel.Equals(patientTypeData.LEVEL_CODE))
                            && (string.IsNullOrEmpty(o.HeinBenefitCode) || o.HeinBenefitCode.Equals(benefitCode))
                            && (string.IsNullOrEmpty(o.HeinRatioTypeCode) || o.HeinRatioTypeCode.Equals(service.HeinRatioTypeCode))
                            && (string.IsNullOrEmpty(o.TreatmentTypeCode) || o.TreatmentTypeCode.Trim().Equals("") || o.TreatmentTypeCode.Equals(treatmentTypeCode))
                            && (string.IsNullOrEmpty(o.UpToStandardCode) || o.UpToStandardCode.Trim().Equals("") || o.UpToStandardCode == HeinUpToStandardStore.GetHeinUpToStandardCode(patientTypeData.JOIN_5_YEAR, patientTypeData.PAID_6_MONTH, patientTypeData.RIGHT_ROUTE_TYPE_CODE, patientTypeData.HEIN_MEDI_ORG_CODE, acceptedMediOrgCodes))
                            && (string.IsNullOrEmpty(o.RightRouteCode) || o.RightRouteCode.Trim().Equals("") || o.RightRouteCode == heinRightRouteCode)
                            && (o.NotOverLimit == null || o.NotOverLimit.Value == notOverLimit))
                        .OrderByDescending(o => GetSpecificity(o))
                        .ThenByDescending(o => o.Ratio)
                        .FirstOrDefault();
                }

                return (matched == null) ? (decimal?)null : matched.Ratio;
            }
            else if (service.InstructionTime >= 20250101000000
                 && service.FacilityClassCode == HeinFacilityClass.HeinFacilityClassCode.BASIC
                 && (service.FormerLevelCode == HeinLevelCode.DISTRICT || service.FormerLevelCode == HeinLevelCode.COMMUNE)
                 && service.Point <= 49
                 && treatmentTypeCode == HeinTreatmentTypeCode.EXAM
                 && heinRightRouteCode == HeinRightRouteCode.FALSE)
            {
                bool useFacilityClass = !string.IsNullOrEmpty(service.FacilityClassCode) && patientTypeData.RIGHT_ROUTE_TYPE_CODE != HeinRightRouteCode.TRUE;
                HeinRatioData matched = HeinRatioStoreV3.HEIN_RATIO_STORE
                       .Where(o =>
                           (useFacilityClass
                               ? (!string.IsNullOrEmpty(o.FacilityClassCode) && o.FacilityClassCode.Equals(service.FacilityClassCode))
                               : string.IsNullOrEmpty(o.FacilityClassCode))
                               // LUON loc theo cap hien tai (LEVEL_CODE) o CA HAI nhanh; null = wildcard.
                               // Truoc day chi loc HeinLevel o nhanh KHONG co hang BV, khien nhanh useFacilityClass bo qua cap
                               // -> noi tru trai tuyen luon nhat dong COMMUNE (ratio 1.0) do tie-break ThenByDescending(Ratio).
                           && (string.IsNullOrEmpty(o.HeinLevel) || o.HeinLevel.Equals(patientTypeData.LEVEL_CODE))
                           && (string.IsNullOrEmpty(o.HeinBenefitCode) || o.HeinBenefitCode.Equals(benefitCode))
                           && (string.IsNullOrEmpty(o.HeinRatioTypeCode) || o.HeinRatioTypeCode.Equals(service.HeinRatioTypeCode))
                           && (string.IsNullOrEmpty(o.TreatmentTypeCode) || o.TreatmentTypeCode.Trim().Equals("") || o.TreatmentTypeCode.Equals(treatmentTypeCode))
                           && (string.IsNullOrEmpty(o.UpToStandardCode) || o.UpToStandardCode.Trim().Equals("") || o.UpToStandardCode == HeinUpToStandardStore.GetHeinUpToStandardCode(patientTypeData.JOIN_5_YEAR, patientTypeData.PAID_6_MONTH, patientTypeData.RIGHT_ROUTE_TYPE_CODE, patientTypeData.HEIN_MEDI_ORG_CODE, acceptedMediOrgCodes))
                           && (string.IsNullOrEmpty(o.RightRouteCode) || o.RightRouteCode.Trim().Equals("") || o.RightRouteCode == heinRightRouteCode)
                               // MOI: tuyen truoc 01/01/2025, null = wildcard
                           && (string.IsNullOrEmpty(o.FormerLevelCode) || o.FormerLevelCode.Equals(service.FormerLevelCode))
                           && (o.NotOverLimit == null || o.NotOverLimit.Value == notOverLimit)
                           && (o.PointFrom == null || service.Point >= o.PointFrom)
                           && (o.PointTo == null || service.Point <= o.PointTo))
                       .OrderByDescending(o => GetSpecificity(o))
                       .ThenByDescending(o => o.Ratio)
                       .FirstOrDefault();

                // FALLBACK: co khai bao hang BV nhung bo dong moi chua phu -> lay theo tuyen cu
                if (matched == null)
                {
                    matched = HeinRatioStoreV3.HEIN_RATIO_STORE
                        .Where(o => string.IsNullOrEmpty(o.FacilityClassCode)
                            && (string.IsNullOrEmpty(o.HeinLevel) || o.HeinLevel.Equals(patientTypeData.LEVEL_CODE))
                            && (string.IsNullOrEmpty(o.HeinBenefitCode) || o.HeinBenefitCode.Equals(benefitCode))
                            && (string.IsNullOrEmpty(o.HeinRatioTypeCode) || o.HeinRatioTypeCode.Equals(service.HeinRatioTypeCode))
                            && (string.IsNullOrEmpty(o.TreatmentTypeCode) || o.TreatmentTypeCode.Trim().Equals("") || o.TreatmentTypeCode.Equals(treatmentTypeCode))
                            && (string.IsNullOrEmpty(o.UpToStandardCode) || o.UpToStandardCode.Trim().Equals("") || o.UpToStandardCode == HeinUpToStandardStore.GetHeinUpToStandardCode(patientTypeData.JOIN_5_YEAR, patientTypeData.PAID_6_MONTH, patientTypeData.RIGHT_ROUTE_TYPE_CODE, patientTypeData.HEIN_MEDI_ORG_CODE, acceptedMediOrgCodes))
                            && (string.IsNullOrEmpty(o.RightRouteCode) || o.RightRouteCode.Trim().Equals("") || o.RightRouteCode == heinRightRouteCode)
                            && (o.NotOverLimit == null || o.NotOverLimit.Value == notOverLimit))
                        .OrderByDescending(o => GetSpecificity(o))
                        .ThenByDescending(o => o.Ratio)
                        .FirstOrDefault();
                }

                return (matched == null) ? (decimal?)null : matched.Ratio;
            }
            else if (service.InstructionTime >= 20210101000000)//Tu 01/01/2021 ap dung muc huong moi voi BN trai tuyen tuyen tinh
            {
                result = HeinRatioStoreNew.HEIN_RATIO_STORE
                .Where(o => o.HeinBenefitCode.Equals(benefitCode)
                    && o.HeinRatioTypeCode.Equals(service.HeinRatioTypeCode)
                    && o.HeinLevel.Equals(patientTypeData.LEVEL_CODE)
                    && (o.TreatmentTypeCode == null || o.TreatmentTypeCode.Trim().Equals("") || o.TreatmentTypeCode.Equals(treatmentTypeCode))
                    && (o.UpToStandardCode == null || o.UpToStandardCode.Trim().Equals("") || o.UpToStandardCode == HeinUpToStandardStore.GetHeinUpToStandardCode(patientTypeData.JOIN_5_YEAR, patientTypeData.PAID_6_MONTH, patientTypeData.RIGHT_ROUTE_TYPE_CODE, patientTypeData.HEIN_MEDI_ORG_CODE, acceptedMediOrgCodes))
                    && (o.RightRouteCode == null || o.RightRouteCode.Trim().Equals("") || o.RightRouteCode == heinRightRouteCode)
                    && (o.NotOverLimit == null || o.NotOverLimit.Value == notOverLimit))
                .Select(o => o.Ratio)
                .OrderByDescending(o => o)
                .FirstOrDefault();
            }
            else
            {
                result = HeinRatioStore.HEIN_RATIO_STORE
                .Where(o => o.HeinBenefitCode.Equals(benefitCode)
                    && o.HeinRatioTypeCode.Equals(service.HeinRatioTypeCode)
                    && o.HeinLevel.Equals(patientTypeData.LEVEL_CODE)
                    && (o.TreatmentTypeCode == null || o.TreatmentTypeCode.Trim().Equals("") || o.TreatmentTypeCode.Equals(treatmentTypeCode))
                    && (o.UpToStandardCode == null || o.UpToStandardCode.Trim().Equals("") || o.UpToStandardCode == HeinUpToStandardStore.GetHeinUpToStandardCode(patientTypeData.JOIN_5_YEAR, patientTypeData.PAID_6_MONTH, patientTypeData.RIGHT_ROUTE_TYPE_CODE, patientTypeData.HEIN_MEDI_ORG_CODE, acceptedMediOrgCodes))
                    && (o.RightRouteCode == null || o.RightRouteCode.Trim().Equals("") || o.RightRouteCode == heinRightRouteCode)
                    && (o.NotOverLimit == null || o.NotOverLimit.Value == notOverLimit))
                .Select(o => o.Ratio)
                .OrderByDescending(o => o)
                .FirstOrDefault();
            }
            return result;
        }

        /// <summary>
        /// Lay ti le BHYT tuong ung voi cac tham so truyen vao
        /// </summary>
        /// <param name="benefitCode">Ma quyen loi</param>
        /// <param name="serviceData"></param>
        /// <param name="patientTypeData"></param>
        /// <param name="notOverLimit"></param>
        /// <returns></returns>
        private static decimal? GetSecondStentHeinRatio(BhytPatientTypeData patientTypeData, BhytServiceRequestData service, string treatmentTypeCode)
        {
            //cac thong tin nay bat buoc nhap
            if (patientTypeData == null)
            {
                return 0;
            }

            string heinRightRouteCode = GetRightRouteCode(patientTypeData, treatmentTypeCode);

            decimal? result = null;

            //Neu ko truyen vao thi lay theo ngay dien doi tuong
            if (service.InstructionTime == 0)
            {
                //Neu dien doi tuong ko co ngay thi lay theo ngay hien tai
                if (patientTypeData.LOG_TIME == 0)
                {
                    patientTypeData.LOG_TIME = Inventec.Common.DateTime.Get.Now().Value;
                }
                service.InstructionTime = patientTypeData.LOG_TIME;
            }

            //Tu 01/01/2021 ap dung muc huong moi voi BN trai tuyen tuyen tinh
            if (service.InstructionTime >= 20210101000000)
            {
                result = HeinRatioStoreNew.SECOND_STENT_HEIN_RATIO_STORE
                .Where(o => o.HeinLevel.Equals(patientTypeData.LEVEL_CODE)
                    && (o.RightRouteCode == null || o.RightRouteCode.Trim().Equals("") || o.RightRouteCode == heinRightRouteCode))
                .Select(o => o.Ratio)
                .OrderByDescending(o => o)
                .FirstOrDefault();
            }
            else
            {
                result = HeinRatioStore.SECOND_STENT_HEIN_RATIO_STORE
                .Where(o => o.HeinLevel.Equals(patientTypeData.LEVEL_CODE)
                    && (o.RightRouteCode == null || o.RightRouteCode.Trim().Equals("") || o.RightRouteCode == heinRightRouteCode))
                .Select(o => o.Ratio)
                .OrderByDescending(o => o)
                .FirstOrDefault();
            }

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="treatmentTypeCode"></param>
        /// <param name="mustSameRoomWithMaterialPackage">co bat buoc phong xu ly dich vu chi dinh vat tu thi moi cho vao goi VTYT hay ko</param>
        /// <param name="noLimitHighHeinServicePrefixs">Cac dau the khong ap dung tran goi vat tu y te</param>
        /// /// <param name="noLimitMaterialMedicinePrefixs">Cac dau the khong ap dung tran thanh toan doi voi thuoc/vat tu</param>
        /// <param name="requestDatas"></param>
        /// <returns></returns>
        public bool UpdateHeinInfo(string treatmentTypeCode, List<BhytServiceRequestData> requestDatas)
        {
            bool result = true;
            try
            {
                List<BhytServiceRequestData> heinServiceDatas = requestDatas != null ? requestDatas.Where(o => o.Amount > 0).ToList() : null;
                //Duyet toan bo dich vu, chi lay ra cac dich vu ma BHYT thanh toan (ratio > 0) de xu ly
                List<BhytServiceRequestData> acceptedList = new List<BhytServiceRequestData>();

                //Tinh tong tien de so sanh 15% thang luong toi thieu
                decimal totalPrice = 0;
                foreach (BhytServiceRequestData data in heinServiceDatas)
                {
                    //Lay ra hein_object_id dua vao so the BHYT
                    string heinCardNumber = data.PatientTypeData != null ? data.PatientTypeData.HEIN_CARD_NUMBER : null;
                    HeinBenefitData heinBenefitData = HeinObjectBenefitStore.GetHeinBenefitFromCardNumber(heinCardNumber);
                    if (heinBenefitData == null)
                    {
                        LogSystem.Warn("Khong co du lieu HeinBenefitData tuong ung voi so the " + heinCardNumber);
                        continue;
                    }

                    if (BhytHeinProcessor.GetHeinRatio(treatmentTypeCode, heinBenefitData.HeinBenefitCode, data, true, acceptedMediOrgCodes) > 0)
                    {
                        acceptedList.Add(data);
                        //Tinh tong chi phi KCB de so sanh 15% luong co so theo "thanh tien BH" (cot 9),
                        //tuc la phan chi phi nam trong pham vi BHYT xet duyet (da ap ty le thanh toan cua thuoc/vat tu).
                        //=> Luon lay LimitPrice (gia tran/gia da ap ty le) khi co; thuoc thanh toan 70% se lay 70% x gia,
                        //   cong kham (ko co tran/ty le => LimitPrice null) van lay du theo Price.
                        totalPrice += (data.LimitPrice.HasValue ? data.LimitPrice.Value : data.Price) * data.Amount;
                    }
                }

                //==>Da vuot so tien duoc cau hinh hay chua
                bool isNotOverLimit = totalPrice < this.minTotal;

                //Danh sach yeu cau ky thuat cao
                List<BhytServiceRequestData> highServices = new List<BhytServiceRequestData>();

                //Duyet danh sach acceptedList
                foreach (BhytServiceRequestData service in acceptedList)
                {
                    //Lay ra hein_object_id dua vao so the BHYT
                    string heinCardNumber = service.PatientTypeData != null ? service.PatientTypeData.HEIN_CARD_NUMBER : null;
                    HeinBenefitData heinBenefitData = HeinObjectBenefitStore.GetHeinBenefitFromCardNumber(heinCardNumber);

                    decimal? ratio = BhytHeinProcessor.GetHeinRatio(treatmentTypeCode, heinBenefitData.HeinBenefitCode, service, isNotOverLimit, acceptedMediOrgCodes);

                    // Chi ap he so 50% cho: KHAM (ngoai tru) + TRAI TUYEN
                    // MAC DINH KHONG AP DUNG: chi ap khi bat tham so isApplyOutpatientOverRoutePaidRatio
                    bool isExamOverRoute = this.isApplyOutpatientOverRoutePaidRatio
                        && treatmentTypeCode == HeinTreatmentTypeCode.EXAM
                        && GetRightRouteCode(service.PatientTypeData, treatmentTypeCode) == HeinRightRouteCode.FALSE;
                    //ap dung cho truong hop huong 50% muc huong the.
                    if (isExamOverRoute && ratio.HasValue && ratio < 1)
                    {
                        // baseRatio = muc huong DUNG TUYEN (80/95/100), KHONG lay ratio trai tuyen
                        decimal baseRatio = GetBaseRouteRatio(treatmentTypeCode, heinBenefitData.HeinBenefitCode, service, isNotOverLimit);
                        //So tien giu nguyen nhu cu; ham nay set luon HeinRatio = 50% x muc huong de ti le luu DB
                        //khop voi so tien BHYT chi tra (truoc day HeinRatio van la ratio cua bang cau hinh => luu sai ti le)
                        SetOutpatientOverRoutePrice(service, isNotOverLimit, baseRatio, OUTPATIENT_OVER_ROUTE_PAID_RATIO);
                    }
                    else
                    {
                        service.HeinRatio = ratio.HasValue ? ratio.Value : 0;   // set 1 lan, dung de hien thi muc huong (40%)
                        service.HeinPrice = service.LimitPrice.HasValue && service.LimitPrice.Value < service.Price
                            ? (decimal?)(service.LimitPrice.Value * service.HeinRatio) : null;
                    }

                    //neu la dich vu ki thuat cao thi them vao danh sach rieng de xu ly tiep sau
                    if ((service.HeinRatioTypeCode != null && service.HeinRatioTypeCode.Equals(HeinRatioTypeCode.HIGH)) || service.IsHighService)
                    {
                        highServices.Add(service);
                    }
                }

                //Neu ton tai y/c ky thuat cao va doi tuong bao hiem co gioi han thanh toan BHYT cho dich vu
                //ky thuat cao thi thuc hien phan bo lai so tien BHYT chi tra cho dich vu ky thuat cao
                if (highServices != null && highServices.Count > 0)
                {
                    foreach (BhytServiceRequestData d in highServices)
                    {
                        string heinCardNumber = d.PatientTypeData != null ? d.PatientTypeData.HEIN_CARD_NUMBER : null;
                        this.ProcessHighService(d, treatmentTypeCode, heinCardNumber, heinServiceDatas, acceptedMediOrgCodes);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private void ProcessHighService(BhytServiceRequestData parent, string treatmentTypeCode, string heinCardNumber, List<BhytServiceRequestData> heinServiceDatas, List<string> acceptedMediOrgCodes)
        {
            List<BhytServiceRequestData> attachments = heinServiceDatas != null ? heinServiceDatas
                .Where(o => o.ParentId == parent.Id
                    && o.ServiceType == ServiceTypeEnum.MATERIAL //chi lay vat tu vao goi de tinh
                    //chi lay cac vat tu do phong xu ly dv chi dinh
                    && (this.noConstraintRoomWithMaterialPackage || o.RequestRoomId == parent.ExecuteRoomId)
                    && o.Amount > 0
                ).ToList() : null;
            if (attachments != null && attachments.Count > 0)
            {
                //Lay ra danh sach cac vat tu la stent
                List<BhytServiceRequestData> stents = attachments
                    .Where(o => o.IsStent && o.Amount > 0)
                    .OrderBy(o => !o.StentOrder.HasValue)
                    .ThenBy(o => o.StentOrder)
                    .ThenBy(o => o.InstructionTime)
                    .ToList();

                //Lay ra danh sach cac dv dinh kem ko phai la stent
                List<BhytServiceRequestData> nonStentAttachments = attachments.Where(o => !o.IsStent).ToList();

                List<long> notInId = new List<long>();
                BhytServiceRequestData firstStent = stents != null && stents.Count > 0 ? stents[0] : null;
                BhytServiceRequestData secondStent = stents != null && stents.Count > 1 ? stents[1] : null;
                BhytServiceRequestData thirdStent = null;
                BhytServiceRequestData fourthStent = null;

                if (firstStent != null)
                {
                    notInId.Add(firstStent.Id);
                }
                if (secondStent != null)
                {
                    notInId.Add(secondStent.Id);
                }

                //lay danh sach vat tu co thoi gian chi dinh lon hon 01/09/2025
                //ko can sap xep lai
                List<BhytServiceRequestData> stentsExt = stents.Where(o => o.InstructionTime > 20250901000000 && !notInId.Contains(o.Id)).ToList();
                if (stentsExt != null && stentsExt.Count > 0)
                {
                    thirdStent = stentsExt[0];
                    notInId.Add(stentsExt[0].Id);
                }
                if (stentsExt != null && stentsExt.Count > 1)
                {
                    fourthStent = stentsExt[1];
                    notInId.Add(stentsExt[1].Id);
                }

                List<BhytServiceRequestData> otherStents = stents != null && stents.Count > 2 ? stents.Where(o => !notInId.Contains(o.Id)).ToList() : null;

                //Luu danh sach dinh kem bao gom ca stent dau tien
                List<BhytServiceRequestData> attachmentWithFirstStents = new List<BhytServiceRequestData>();
                if (nonStentAttachments != null && nonStentAttachments.Count > 0)
                {
                    attachmentWithFirstStents.AddRange(nonStentAttachments);
                }
                if (firstStent != null)
                {
                    attachmentWithFirstStents.Add(firstStent);
                }

                //Trong goi KTC: thanh phan bi UpdateHeinInfo tra ve HeinPrice = null do LimitPrice >= Price
                //van phai lay suat phan bo LimitPrice lam phan BHYT xet duyet, vi tong LimitPrice chinh la GIA GOI.
                //Neu de null, cac tong ben duoi se lay Price -> lech gia goi -> khoi phan bo thoi phong cac dong khac vuot LimitPrice.
                foreach (BhytServiceRequestData attachment in attachmentWithFirstStents)
                {
                    if (!attachment.HeinPrice.HasValue && attachment.LimitPrice.HasValue)
                    {
                        attachment.HeinPrice = attachment.HeinRatio * attachment.LimitPrice.Value;
                    }
                }

                //Tong chi phi BHYT chi tra cac dv khong tinh stent thu 2
                decimal totalAttachmentWithFirstStentHeinPrice = attachmentWithFirstStents.Sum(o => o.Amount * (o.HeinPrice.HasValue ? o.HeinPrice.Value : o.HeinRatio * o.Price));

                //Tong chi phi (tong thanh tien) cua dv khong tinh stent thu 2
                decimal totalAttachmentWithFirstStentPrice = attachmentWithFirstStents.Sum(o => o.Amount * (o.LimitPrice.HasValue ? o.LimitPrice.Value : o.Price));

                //Thuc hien cap nhat de dam bao tong so tien ma BHYT chi tra cho DV KTC (tong cua hein_price)
                //khong duoc vuot qua so tien toi da duoc quy dinh. Voi danh sach co n phan tu thi, n -1 phan tu
                //dau se duoc chia ti le thuan voi price (va co lam tron 4 chu so sau phan thap phan), va phan tu
                //cuoi cung thi se lay tong so tien max - tong so tien da duoc phan bo cho n - 1 phan tu truoc do.
                //Viec nay nham dam bao sau khi phan bo va lam tron thi tong so tien khong thay doi
                BhytPatientTypeData patientTypeData = attachments.Where(o => o.PatientTypeData != null).Select(o => o.PatientTypeData).LastOrDefault();

                decimal limit = this.GetLimitHighServicePrice(parent, treatmentTypeCode, heinCardNumber, patientTypeData, totalAttachmentWithFirstStentPrice, parent.MaxTotalPackage ?? this.maxTotalPackage);

                if (totalAttachmentWithFirstStentHeinPrice != limit && !this.IsNoLimitHighServicePriceTotal(heinCardNumber))
                {
                    //Inventec.Common.Logging.LogSystem.Warn("attachmentWithFirstStents before. totalAttachmentWithFirstStentHeinPrice:" + totalAttachmentWithFirstStentHeinPrice);
                    //Inventec.Common.Logging.LogSystem.Warn(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => attachmentWithFirstStents), attachmentWithFirstStents));
                    decimal max = limit;
                    decimal sumApportionedPrice = 0;
                    for (int i = 0; i < attachmentWithFirstStents.Count - 1; i++)
                    {
                        BhytServiceRequestData t = attachmentWithFirstStents[i];
                        decimal currentHeinPrice = t.Amount * (t.HeinPrice.HasValue ? t.HeinPrice.Value : t.HeinRatio * t.Price);

                        t.HeinPrice = Math.Round((currentHeinPrice / (totalAttachmentWithFirstStentHeinPrice * t.Amount)) * max, BhytConstant.DECIMAL_PRECISION);
                        sumApportionedPrice += t.Amount * t.HeinPrice.Value;
                    }
                    BhytServiceRequestData last = attachmentWithFirstStents[attachmentWithFirstStents.Count - 1];
                    last.HeinPrice = Math.Round((max - sumApportionedPrice) / last.Amount, BhytConstant.DECIMAL_PRECISION);

                    //Tranh truong hop do cac tinh toan o tren co su dung lam tron, dan den dv cuoi cung bi am
                    last.HeinPrice = last.HeinPrice < 0 ? 0 : last.HeinPrice;

                    //Inventec.Common.Logging.LogSystem.Warn("attachmentWithFirstStents after");
                    //Inventec.Common.Logging.LogSystem.Warn(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => attachmentWithFirstStents), attachmentWithFirstStents));
                }

                this.SetPatientPriceForServiceInPackage(heinCardNumber, attachmentWithFirstStents, totalAttachmentWithFirstStentPrice, parent.MaxTotalPackage ?? this.maxTotalPackage);

                if (secondStent != null)
                {
                    decimal? ratio = GetSecondStentHeinRatio(patientTypeData, secondStent, treatmentTypeCode);
                    if (ratio != null)
                    {
                        //Gan lai gia theo ti le thanh toan cho stent thu 2 (ap cap tren gia da co VAT)
                        if (this.isNoLimitSecondStentForSpecials && this.IsNoLimitMaterialMedicinePrice(heinCardNumber))
                        {
                            //Neu vat tu co gia tran thi gan lai theo original_price, con ko thi ko gan gia tran
                            secondStent.LimitPrice = secondStent.LimitPrice.HasValue ? (decimal?)(secondStent.OriginalPrice * (1 + secondStent.VatRatio)) : null;
                        }
                        else
                        {
                            secondStent.LimitPrice = this.secondStentPaidRatio * secondStent.OriginalPrice * (1 + secondStent.VatRatio);
                        }

                        secondStent.HeinRatio = ratio.Value;
                        secondStent.HeinPrice = ratio.Value * (secondStent.LimitPrice.HasValue ? secondStent.LimitPrice.Value : secondStent.Price);
                    }
                }

                if (thirdStent != null)
                {
                    decimal? ratio = GetSecondStentHeinRatio(patientTypeData, thirdStent, treatmentTypeCode);
                    if (ratio != null)
                    {
                        thirdStent.LimitPrice = this.thirdStentPaidRatio * thirdStent.OriginalPrice * (1 + thirdStent.VatRatio);
                        thirdStent.HeinRatio = ratio.Value;
                        thirdStent.HeinPrice = ratio.Value * (thirdStent.LimitPrice.HasValue ? thirdStent.LimitPrice.Value : thirdStent.Price);
                    }
                }

                if (fourthStent != null)
                {
                    decimal? ratio = GetSecondStentHeinRatio(patientTypeData, fourthStent, treatmentTypeCode);
                    if (ratio != null)
                    {
                        fourthStent.LimitPrice = this.fourthStentPaidRatio * fourthStent.OriginalPrice * (1 + fourthStent.VatRatio);
                        fourthStent.HeinRatio = ratio.Value;
                        fourthStent.HeinPrice = ratio.Value * (fourthStent.LimitPrice.HasValue ? fourthStent.LimitPrice.Value : fourthStent.Price);
                    }
                }

                //Cac stent khac ko duoc thanh toan, set lai tien
                if (otherStents != null)
                {
                    foreach (BhytServiceRequestData data in otherStents)
                    {
                        data.HeinPrice = 0;
                        data.HeinRatio = 0;
                        data.LimitPrice = 0;
                    }
                }
            }
        }

        /// <summary>
        /// Duyet lai de tinh lai so tien "benh nhan tu tra"
        /// </summary>
        /// <param name="heinCardNumber"></param>
        /// <param name="noLimitHighHeinServicePrefixs"></param>
        /// <param name="services"></param>
        private void SetPatientPriceForServiceInPackage(string heinCardNumber, List<BhytServiceRequestData> services, decimal totalHeinPrice, decimal maxTotalPackage)
        {
            //Tong tien BHYT (tinh theo tran chap nhan chi tra) ko tinh stent thu 2
            decimal totalPackageHein = !this.IsNoLimitHighServicePriceTotal(heinCardNumber) && totalHeinPrice > maxTotalPackage ? maxTotalPackage : totalHeinPrice;
            //Tinh lai so tien BHYT chi tra sau khi phan bo chi phi BHYT chi tra tung vat tu trong goi KTC
            decimal totalHeinPricePaid = services.Sum(o => o.Amount * (o.HeinPrice.HasValue ? o.HeinPrice.Value : o.HeinRatio * o.Price));

            //Chi xu ly khi tong tien > 0 va ko ton tai so luong nao <= 0 (de tranh loi phep chia cho 0)
            if (totalHeinPricePaid > 0 && !services.Exists(t => t.Amount <= 0))
            {
                //Lay ty le trung binh "BN cung chi tra"/ "BH thanh toan"
                decimal tmpRatio = (totalPackageHein - totalHeinPricePaid) / totalHeinPricePaid;
                decimal tmpSumPatientPrice = 0;
                for (int i = 0; i < services.Count - 1; i++)
                {
                    BhytServiceRequestData t = services[i];
                    if (t.HeinPrice.HasValue)
                    {
                        t.PatientPrice = Math.Round(tmpRatio * t.HeinPrice.Value, BhytConstant.DECIMAL_PRECISION);
                    }
                    else if (t.LimitPrice.HasValue)
                    {
                        t.PatientPrice = Math.Round(tmpRatio * t.HeinRatio * t.LimitPrice.Value, BhytConstant.DECIMAL_PRECISION);
                    }
                    else
                    {
                        t.PatientPrice = Math.Round(tmpRatio * t.HeinRatio * t.Price, BhytConstant.DECIMAL_PRECISION);
                    }
                    tmpSumPatientPrice += t.PatientPrice.Value * t.Amount;
                }

                BhytServiceRequestData last = services[services.Count - 1];
                last.PatientPrice = Math.Round((totalPackageHein - totalHeinPricePaid - tmpSumPatientPrice) / last.Amount, BhytConstant.DECIMAL_PRECISION);
            }
        }

        //Kiem tra xem the co bi gioi han tong so tien BHYT chi tra doi voi goi ky thuat cao hay khong
        private bool IsNoLimitHighServicePriceTotal(string heinCardNumber)
        {
            if (heinCardNumber != null && this.noLimitHighHeinServicePrefixs != null && this.noLimitHighHeinServicePrefixs.Count > 0)
            {
                foreach (string prefix in this.noLimitHighHeinServicePrefixs)
                {
                    if (heinCardNumber.StartsWith(prefix))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        //Kiem tra xem the co bi gioi han tran thanh toan voi thuoc, vat tu hay khong
        private bool IsNoLimitMaterialMedicinePrice(string heinCardNumber)
        {
            if (heinCardNumber != null && this.noLimitMaterialMedicinePrefixs != null && this.noLimitMaterialMedicinePrefixs.Count > 0)
            {
                foreach (string prefix in this.noLimitMaterialMedicinePrefixs)
                {
                    if (heinCardNumber.StartsWith(prefix))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private decimal GetLimitHighServicePrice(BhytServiceRequestData parent, string treatmentTypeCode, string heinCardNumber, BhytPatientTypeData patientTypeData, decimal total, decimal maxTotalPackage)
        {
            decimal result = 0;
            if (heinCardNumber != null && patientTypeData != null)
            {
                //decimal? defaultRatio = this.GetDefaultHeinRatio(heinCardNumber);
                decimal? defaultRatio = this.GetHeinRatio(treatmentTypeCode, heinCardNumber, HeinRatioTypeCode.NORMAL, patientTypeData, false, parent);

                decimal limit = maxTotalPackage < total ? maxTotalPackage : total;

                if (defaultRatio != null)
                {
                    if (patientTypeData.JOIN_5_YEAR == HeinJoin5YearCode.TRUE && patientTypeData.PAID_6_MONTH == HeinPaid6MonthCode.TRUE)
                    {
                        result = limit;
                    }
                    else if (patientTypeData.JOIN_5_YEAR == HeinJoin5YearCode.TRUE
                        && BhytConstant.DEFAULT_RATIO_FOR_HIGH_HEIN_SERVICE_5_YEAR != null
                        && BhytConstant.DEFAULT_RATIO_FOR_HIGH_HEIN_SERVICE_5_YEAR.Contains(defaultRatio.Value)
                        && patientTypeData.RIGHT_ROUTE_CODE == HeinRightRouteCode.TRUE)
                    //&& total > this.maxTotalPackage) //chi xu ly trong truong hop vuot tran
                    {
                        // theo thong tu 04/2017/TT-BYT
                        decimal x = defaultRatio.Value * limit;
                        decimal y = limit - 6 * this.baseSalary;
                        result = x > y ? x : y;
                    }
                    else
                    {
                        result = limit * defaultRatio.Value;
                    }
                }
            }
            return result;
        }

        private static string GetRightRouteCode(BhytPatientTypeData patientTypeData, string treatmentTypeCode)
        {
            if (string.IsNullOrWhiteSpace(patientTypeData.LIVE_AREA_CODE))
            {
                return patientTypeData.RIGHT_ROUTE_CODE == HeinRightRouteCode.TRUE ? HeinRightRouteCode.TRUE : HeinRightRouteCode.FALSE;
            }
            else if (HeinLiveAreaStore.IsValidCode(patientTypeData.LIVE_AREA_CODE))
            {
                //Neu tuyen huyen/xa hoac dieu tri noi tru thi coi nhu dung tuyen
                if (patientTypeData.LEVEL_CODE == HeinLevelCode.COMMUNE
                    || patientTypeData.LEVEL_CODE == HeinLevelCode.DISTRICT
                    || treatmentTypeCode == HeinTreatmentTypeCode.TREAT
                    || patientTypeData.RIGHT_ROUTE_CODE == HeinRightRouteCode.TRUE)
                {
                    return HeinRightRouteCode.TRUE;
                }
            }
            return HeinRightRouteCode.FALSE;
        }

        private static int GetSpecificity(HeinRatioData o)
        {
            int s = 0;
            if (!string.IsNullOrEmpty(o.HeinBenefitCode)) s++;
            if (!string.IsNullOrEmpty(o.HeinRatioTypeCode)) s++;
            if (!string.IsNullOrEmpty(o.HeinLevel)) s++;
            if (!string.IsNullOrEmpty(o.TreatmentTypeCode)) s++;
            if (!string.IsNullOrEmpty(o.RightRouteCode)) s++;
            if (!string.IsNullOrEmpty(o.FacilityClassCode)) s++;
            if (!string.IsNullOrEmpty(o.FormerLevelCode)) s++;
            if (o.NotOverLimit != null) s++;
            if (o.PointFrom != null || o.PointTo != null) s++;
            if (!string.IsNullOrEmpty(o.UpToStandardCode)) s += 10;   // dat chuan: override manh
            return s;
        }

        /// <summary>
        /// Tinh tien 1 dong dich vu KCB NGOAI TRU vuot tuyen (co so chuyen sau) theo bang:
        ///   Tong chi phi x 50% x muc huong BHYT.
        /// - notOverLimit: tong chi phi 1 lan KCB < 15% luong co so => mien cung chi tra.
        /// - paidRatio: he so 50%.
        /// DB tu tinh "BN tu tra" = thanh tien - HeinPrice - PatientPrice.
        /// Set luon HeinRatio = paidRatio x muc huong (= HeinPrice / gia BHYT xet duyet) de TI LE LUU DB
        /// khop voi SO TIEN BHYT chi tra. Truoc day HeinRatio giu ratio cua bang cau hinh (vd 80%) trong khi
        /// tien chi tra chi la 50% x 80% = 40% => luu sai ti le huong vao DB.
        /// </summary>
        private void SetOutpatientOverRoutePrice(BhytServiceRequestData s, bool notOverLimit, decimal baseRatio, decimal paidRatio)
        {
            decimal bhytPrice = s.LimitPrice.HasValue && s.LimitPrice.Value < s.Price
                ? s.LimitPrice.Value : s.Price;

            decimal eligible = paidRatio * bhytPrice;            // 50% thuoc pham vi BHYT xet duyet
            decimal effRatio = notOverLimit ? 1m : baseRatio;    // <15% => 100% (mien cung chi tra)

            s.HeinPrice = Math.Round(eligible * effRatio, BhytConstant.DECIMAL_PRECISION);  // BHYT tra
            s.PatientPrice = Math.Round(eligible, BhytConstant.DECIMAL_PRECISION) - s.HeinPrice.Value; // BN cung chi tra = phan con lai cua 50%
            s.HeinRatio = Math.Round(paidRatio * effRatio, BhytConstant.DECIMAL_PRECISION); // ti le huong THUC te da dung de tinh tien
        }

        private decimal GetBaseRouteRatio(string treatmentTypeCode, string benefitCode, BhytServiceRequestData service, bool notOverLimit)
        {
            var pt = service.PatientTypeData;
            string savedRoute = pt.RIGHT_ROUTE_CODE;
            string savedRouteType = pt.RIGHT_ROUTE_TYPE_CODE;
            try
            {
                pt.RIGHT_ROUTE_CODE = HeinRightRouteCode.TRUE;   // dung tuyen => lay muc huong goc
                pt.RIGHT_ROUTE_TYPE_CODE = HeinRightRouteCode.TRUE;
                decimal? r = GetHeinRatio(treatmentTypeCode, benefitCode, service, notOverLimit, acceptedMediOrgCodes);
                return r ?? 0m;
            }
            finally
            {
                pt.RIGHT_ROUTE_CODE = savedRoute;
                pt.RIGHT_ROUTE_TYPE_CODE = savedRouteType;
            }
        }
    }
}
