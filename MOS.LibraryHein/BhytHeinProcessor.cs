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
using Inventec.Common.DateTime;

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
        private bool isApplyOutpatientOverRoutePaidRatio;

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
            if (!string.IsNullOrWhiteSpace(heinCardNumber))
            {
                if (heinCardNumber.Length != 10)
                {
                    if (heinCardNumber.Length == 15 || heinCardNumber.Length == 17)
                    {
                        return HeinObjectBenefitStore.GetHeinBenefitFromCardNumber(heinCardNumber) != null;
                    }
                    return false;
                }
                return true;
            }
            return false;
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
            if (string.IsNullOrEmpty(benefitCode) || service == null || service.HeinRatioTypeCode == null || service.PatientTypeData == null)
            {
                return 0m;
            }
            BhytPatientTypeData patientTypeData = service.PatientTypeData;
            string heinRightRouteCode = GetRightRouteCode(patientTypeData, treatmentTypeCode);
            decimal? result = null;
            if (service.InstructionTime == 0)
            {
                if (patientTypeData.LOG_TIME == 0)
                {
                    patientTypeData.LOG_TIME = Get.Now().Value;
                }
                service.InstructionTime = patientTypeData.LOG_TIME;
            }
            if (service.InstructionTime >= 20260701000000L)
            {
                bool useFacilityClass = !string.IsNullOrEmpty(service.FacilityClassCode) && patientTypeData.RIGHT_ROUTE_TYPE_CODE != "DT";
                if (useFacilityClass && treatmentTypeCode == "KH" && heinRightRouteCode == "TT" && patientTypeData.LEVEL_CODE == "1")
                {
                    return 0m;
                }
                HeinRatioData heinRatioData = (from o in HeinRatioStoreV3.HEIN_RATIO_STORE.Where(delegate(HeinRatioData o)
                    {
                        bool num;
                        if (!useFacilityClass)
                        {
                            num = string.IsNullOrEmpty(o.FacilityClassCode);
                        }
                        else
                        {
                            if (string.IsNullOrEmpty(o.FacilityClassCode))
                            {
                                goto IL_02c0;
                            }
                            num = o.FacilityClassCode.Equals(service.FacilityClassCode);
                        }
                        if (num && (string.IsNullOrEmpty(o.HeinLevel) || o.HeinLevel.Equals(patientTypeData.LEVEL_CODE)) && (string.IsNullOrEmpty(o.HeinBenefitCode) || o.HeinBenefitCode.Equals(benefitCode)) && (string.IsNullOrEmpty(o.HeinRatioTypeCode) || o.HeinRatioTypeCode.Equals(service.HeinRatioTypeCode)) && (string.IsNullOrEmpty(o.TreatmentTypeCode) || o.TreatmentTypeCode.Trim().Equals("") || o.TreatmentTypeCode.Equals(treatmentTypeCode)) && (string.IsNullOrEmpty(o.UpToStandardCode) || o.UpToStandardCode.Trim().Equals("") || o.UpToStandardCode == HeinUpToStandardStore.GetHeinUpToStandardCode(patientTypeData.JOIN_5_YEAR, patientTypeData.PAID_6_MONTH, patientTypeData.RIGHT_ROUTE_TYPE_CODE, patientTypeData.HEIN_MEDI_ORG_CODE, acceptedMediOrgCodes)) && (string.IsNullOrEmpty(o.RightRouteCode) || o.RightRouteCode.Trim().Equals("") || o.RightRouteCode == heinRightRouteCode) && (string.IsNullOrEmpty(o.FormerLevelCode) || o.FormerLevelCode.Equals(service.FormerLevelCode)) && (!o.NotOverLimit.HasValue || o.NotOverLimit.Value == notOverLimit) && (!o.PointFrom.HasValue || service.Point >= o.PointFrom))
                        {
                            if (o.PointTo.HasValue)
                            {
                                return service.Point <= o.PointTo;
                            }
                            return true;
                        }
                        goto IL_02c0;
                        IL_02c0:
                        return false;
                    })
                    orderby GetSpecificity(o) descending, o.Ratio descending
                    select o).FirstOrDefault();
                if (heinRatioData == null)
                {
                    heinRatioData = (from o in HeinRatioStoreV3.HEIN_RATIO_STORE
                        where string.IsNullOrEmpty(o.FacilityClassCode) && (string.IsNullOrEmpty(o.HeinLevel) || o.HeinLevel.Equals(patientTypeData.LEVEL_CODE)) && (string.IsNullOrEmpty(o.HeinBenefitCode) || o.HeinBenefitCode.Equals(benefitCode)) && (string.IsNullOrEmpty(o.HeinRatioTypeCode) || o.HeinRatioTypeCode.Equals(service.HeinRatioTypeCode)) && (string.IsNullOrEmpty(o.TreatmentTypeCode) || o.TreatmentTypeCode.Trim().Equals("") || o.TreatmentTypeCode.Equals(treatmentTypeCode)) && (string.IsNullOrEmpty(o.UpToStandardCode) || o.UpToStandardCode.Trim().Equals("") || o.UpToStandardCode == HeinUpToStandardStore.GetHeinUpToStandardCode(patientTypeData.JOIN_5_YEAR, patientTypeData.PAID_6_MONTH, patientTypeData.RIGHT_ROUTE_TYPE_CODE, patientTypeData.HEIN_MEDI_ORG_CODE, acceptedMediOrgCodes)) && (string.IsNullOrEmpty(o.RightRouteCode) || o.RightRouteCode.Trim().Equals("") || o.RightRouteCode == heinRightRouteCode) && (!o.NotOverLimit.HasValue || o.NotOverLimit.Value == notOverLimit)
                        orderby GetSpecificity(o) descending, o.Ratio descending
                        select o).FirstOrDefault();
                }
                return heinRatioData?.Ratio;
            }
            if (service.InstructionTime >= 20250101000000L && service.FacilityClassCode == "BASIC" && (service.FormerLevelCode == "3" || service.FormerLevelCode == "4"))
            {
                long? point = service.Point;
                if (point.GetValueOrDefault() <= 49 && point.HasValue && treatmentTypeCode == "KH" && heinRightRouteCode == "TT")
                {
                    bool useFacilityClass2 = !string.IsNullOrEmpty(service.FacilityClassCode) && patientTypeData.RIGHT_ROUTE_TYPE_CODE != "DT";
                    HeinRatioData heinRatioData2 = (from o in HeinRatioStoreV3.HEIN_RATIO_STORE.Where(delegate(HeinRatioData o)
                        {
                            bool num;
                            if (!useFacilityClass2)
                            {
                                num = string.IsNullOrEmpty(o.FacilityClassCode);
                            }
                            else
                            {
                                if (string.IsNullOrEmpty(o.FacilityClassCode))
                                {
                                    goto IL_02c0;
                                }
                                num = o.FacilityClassCode.Equals(service.FacilityClassCode);
                            }
                            if (num && (string.IsNullOrEmpty(o.HeinLevel) || o.HeinLevel.Equals(patientTypeData.LEVEL_CODE)) && (string.IsNullOrEmpty(o.HeinBenefitCode) || o.HeinBenefitCode.Equals(benefitCode)) && (string.IsNullOrEmpty(o.HeinRatioTypeCode) || o.HeinRatioTypeCode.Equals(service.HeinRatioTypeCode)) && (string.IsNullOrEmpty(o.TreatmentTypeCode) || o.TreatmentTypeCode.Trim().Equals("") || o.TreatmentTypeCode.Equals(treatmentTypeCode)) && (string.IsNullOrEmpty(o.UpToStandardCode) || o.UpToStandardCode.Trim().Equals("") || o.UpToStandardCode == HeinUpToStandardStore.GetHeinUpToStandardCode(patientTypeData.JOIN_5_YEAR, patientTypeData.PAID_6_MONTH, patientTypeData.RIGHT_ROUTE_TYPE_CODE, patientTypeData.HEIN_MEDI_ORG_CODE, acceptedMediOrgCodes)) && (string.IsNullOrEmpty(o.RightRouteCode) || o.RightRouteCode.Trim().Equals("") || o.RightRouteCode == heinRightRouteCode) && (string.IsNullOrEmpty(o.FormerLevelCode) || o.FormerLevelCode.Equals(service.FormerLevelCode)) && (!o.NotOverLimit.HasValue || o.NotOverLimit.Value == notOverLimit) && (!o.PointFrom.HasValue || service.Point >= o.PointFrom))
                            {
                                if (o.PointTo.HasValue)
                                {
                                    return service.Point <= o.PointTo;
                                }
                                return true;
                            }
                            goto IL_02c0;
                            IL_02c0:
                            return false;
                        })
                        orderby GetSpecificity(o) descending, o.Ratio descending
                        select o).FirstOrDefault();
                    if (heinRatioData2 == null)
                    {
                        heinRatioData2 = (from o in HeinRatioStoreV3.HEIN_RATIO_STORE
                            where string.IsNullOrEmpty(o.FacilityClassCode) && (string.IsNullOrEmpty(o.HeinLevel) || o.HeinLevel.Equals(patientTypeData.LEVEL_CODE)) && (string.IsNullOrEmpty(o.HeinBenefitCode) || o.HeinBenefitCode.Equals(benefitCode)) && (string.IsNullOrEmpty(o.HeinRatioTypeCode) || o.HeinRatioTypeCode.Equals(service.HeinRatioTypeCode)) && (string.IsNullOrEmpty(o.TreatmentTypeCode) || o.TreatmentTypeCode.Trim().Equals("") || o.TreatmentTypeCode.Equals(treatmentTypeCode)) && (string.IsNullOrEmpty(o.UpToStandardCode) || o.UpToStandardCode.Trim().Equals("") || o.UpToStandardCode == HeinUpToStandardStore.GetHeinUpToStandardCode(patientTypeData.JOIN_5_YEAR, patientTypeData.PAID_6_MONTH, patientTypeData.RIGHT_ROUTE_TYPE_CODE, patientTypeData.HEIN_MEDI_ORG_CODE, acceptedMediOrgCodes)) && (string.IsNullOrEmpty(o.RightRouteCode) || o.RightRouteCode.Trim().Equals("") || o.RightRouteCode == heinRightRouteCode) && (!o.NotOverLimit.HasValue || o.NotOverLimit.Value == notOverLimit)
                            orderby GetSpecificity(o) descending, o.Ratio descending
                            select o).FirstOrDefault();
                    }
                    return heinRatioData2?.Ratio;
                }
            }
            result = ((service.InstructionTime < 20210101000000L) ? new decimal?((from o in HeinRatioStore.HEIN_RATIO_STORE
                where o.HeinBenefitCode.Equals(benefitCode) && o.HeinRatioTypeCode.Equals(service.HeinRatioTypeCode) && o.HeinLevel.Equals(patientTypeData.LEVEL_CODE) && (o.TreatmentTypeCode == null || o.TreatmentTypeCode.Trim().Equals("") || o.TreatmentTypeCode.Equals(treatmentTypeCode)) && (o.UpToStandardCode == null || o.UpToStandardCode.Trim().Equals("") || o.UpToStandardCode == HeinUpToStandardStore.GetHeinUpToStandardCode(patientTypeData.JOIN_5_YEAR, patientTypeData.PAID_6_MONTH, patientTypeData.RIGHT_ROUTE_TYPE_CODE, patientTypeData.HEIN_MEDI_ORG_CODE, acceptedMediOrgCodes)) && (o.RightRouteCode == null || o.RightRouteCode.Trim().Equals("") || o.RightRouteCode == heinRightRouteCode) && (!o.NotOverLimit.HasValue || o.NotOverLimit.Value == notOverLimit)
                select o.Ratio into o
                orderby o descending
                select o).FirstOrDefault()) : new decimal?((from o in HeinRatioStoreNew.HEIN_RATIO_STORE
                where o.HeinBenefitCode.Equals(benefitCode) && o.HeinRatioTypeCode.Equals(service.HeinRatioTypeCode) && o.HeinLevel.Equals(patientTypeData.LEVEL_CODE) && (o.TreatmentTypeCode == null || o.TreatmentTypeCode.Trim().Equals("") || o.TreatmentTypeCode.Equals(treatmentTypeCode)) && (o.UpToStandardCode == null || o.UpToStandardCode.Trim().Equals("") || o.UpToStandardCode == HeinUpToStandardStore.GetHeinUpToStandardCode(patientTypeData.JOIN_5_YEAR, patientTypeData.PAID_6_MONTH, patientTypeData.RIGHT_ROUTE_TYPE_CODE, patientTypeData.HEIN_MEDI_ORG_CODE, acceptedMediOrgCodes)) && (o.RightRouteCode == null || o.RightRouteCode.Trim().Equals("") || o.RightRouteCode == heinRightRouteCode) && (!o.NotOverLimit.HasValue || o.NotOverLimit.Value == notOverLimit)
                select o.Ratio into o
                orderby o descending
                select o).FirstOrDefault()));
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
                List<BhytServiceRequestData> list = requestDatas?.Where((BhytServiceRequestData o) => o.Amount > 0m).ToList();
                List<BhytServiceRequestData> list2 = new List<BhytServiceRequestData>();
                decimal num = 0m;
                foreach (BhytServiceRequestData item in list)
                {
                    string text = ((item.PatientTypeData != null) ? item.PatientTypeData.HEIN_CARD_NUMBER : null);
                    HeinBenefitData heinBenefitFromCardNumber = HeinObjectBenefitStore.GetHeinBenefitFromCardNumber(text);
                    if (heinBenefitFromCardNumber == null)
                    {
                        LogSystem.Warn("Khong co du lieu HeinBenefitData tuong ung voi so the " + text);
                        continue;
                    }
                    decimal? heinRatio = GetHeinRatio(treatmentTypeCode, heinBenefitFromCardNumber.HeinBenefitCode, item, notOverLimit: true, acceptedMediOrgCodes);
                    if (heinRatio.GetValueOrDefault() > 0m && heinRatio.HasValue)
                    {
                        list2.Add(item);
                        num += (item.LimitPrice.HasValue ? item.LimitPrice.Value : item.Price) * item.Amount;
                    }
                }
                bool notOverLimit = num < minTotal;
                List<BhytServiceRequestData> list3 = new List<BhytServiceRequestData>();
                foreach (BhytServiceRequestData item2 in list2)
                {
                    string heinCardNumber = ((item2.PatientTypeData != null) ? item2.PatientTypeData.HEIN_CARD_NUMBER : null);
                    HeinBenefitData heinBenefitFromCardNumber2 = HeinObjectBenefitStore.GetHeinBenefitFromCardNumber(heinCardNumber);
                    decimal? heinRatio2 = GetHeinRatio(treatmentTypeCode, heinBenefitFromCardNumber2.HeinBenefitCode, item2, notOverLimit, acceptedMediOrgCodes);
                    if (isApplyOutpatientOverRoutePaidRatio && treatmentTypeCode == "KH" && GetRightRouteCode(item2.PatientTypeData, treatmentTypeCode) == "TT" && heinRatio2.HasValue)
                    {
                        decimal? num2 = heinRatio2;
                        if (num2.GetValueOrDefault() < 1m && num2.HasValue)
                        {
                            decimal baseRouteRatio = GetBaseRouteRatio(treatmentTypeCode, heinBenefitFromCardNumber2.HeinBenefitCode, item2, notOverLimit);
                            SetOutpatientOverRoutePrice(item2, notOverLimit, baseRouteRatio, 0.5m);
                            goto IL_02a3;
                        }
                    }
                    item2.HeinRatio = (heinRatio2.HasValue ? heinRatio2.Value : 0m);
                    item2.HeinPrice = ((item2.LimitPrice.HasValue && item2.LimitPrice.Value < item2.Price) ? new decimal?(item2.LimitPrice.Value * item2.HeinRatio) : ((decimal?)null));
                    goto IL_02a3;
                    IL_02a3:
                    if ((item2.HeinRatioTypeCode != null && item2.HeinRatioTypeCode.Equals(HeinRatioTypeCode.HIGH)) || item2.IsHighService)
                    {
                        list3.Add(item2);
                    }
                }
                if (list3 != null && list3.Count > 0)
                {
                    foreach (BhytServiceRequestData item3 in list3)
                    {
                        string heinCardNumber2 = ((item3.PatientTypeData != null) ? item3.PatientTypeData.HEIN_CARD_NUMBER : null);
                        ProcessHighService(item3, treatmentTypeCode, heinCardNumber2, list, acceptedMediOrgCodes, notOverLimit);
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

        private void ProcessHighService(BhytServiceRequestData parent, string treatmentTypeCode, string heinCardNumber, List<BhytServiceRequestData> heinServiceDatas, List<string> acceptedMediOrgCodes, bool notOverLimit)
        {
            List<BhytServiceRequestData> list = heinServiceDatas?.Where(delegate(BhytServiceRequestData o)
            {
                long? parentId = o.ParentId;
                long id = parent.Id;
                return parentId.GetValueOrDefault() == id && parentId.HasValue && o.ServiceType == ServiceTypeEnum.MATERIAL && (noConstraintRoomWithMaterialPackage || o.RequestRoomId == parent.ExecuteRoomId) && o.Amount > 0m;
            }).ToList();
            if (list == null || list.Count <= 0)
            {
                return;
            }
            List<BhytServiceRequestData> list2 = (from o in list
                where o.IsStent && o.Amount > 0m
                orderby !o.StentOrder.HasValue, o.StentOrder, o.InstructionTime
                select o).ToList();
            List<BhytServiceRequestData> list3 = list.Where((BhytServiceRequestData o) => !o.IsStent).ToList();
            List<long> notInId = new List<long>();
            BhytServiceRequestData bhytServiceRequestData = ((list2 != null && list2.Count > 0) ? list2[0] : null);
            BhytServiceRequestData bhytServiceRequestData2 = ((list2 != null && list2.Count > 1) ? list2[1] : null);
            BhytServiceRequestData bhytServiceRequestData3 = null;
            BhytServiceRequestData bhytServiceRequestData4 = null;
            if (bhytServiceRequestData != null)
            {
                notInId.Add(bhytServiceRequestData.Id);
            }
            if (bhytServiceRequestData2 != null)
            {
                notInId.Add(bhytServiceRequestData2.Id);
            }
            List<BhytServiceRequestData> list4 = list2.Where((BhytServiceRequestData o) => o.InstructionTime > 20250901000000L && !notInId.Contains(o.Id)).ToList();
            if (list4 != null && list4.Count > 0)
            {
                bhytServiceRequestData3 = list4[0];
                notInId.Add(list4[0].Id);
            }
            if (list4 != null && list4.Count > 1)
            {
                bhytServiceRequestData4 = list4[1];
                notInId.Add(list4[1].Id);
            }
            List<BhytServiceRequestData> list5 = ((list2 != null && list2.Count > 2) ? list2.Where((BhytServiceRequestData o) => !notInId.Contains(o.Id)).ToList() : null);
            List<BhytServiceRequestData> list6 = new List<BhytServiceRequestData>();
            if (list3 != null && list3.Count > 0)
            {
                list6.AddRange(list3);
            }
            if (bhytServiceRequestData != null)
            {
                list6.Add(bhytServiceRequestData);
            }
            foreach (BhytServiceRequestData item in list6)
            {
                if (!item.HeinPrice.HasValue && item.LimitPrice.HasValue)
                {
                    item.HeinPrice = item.HeinRatio * item.LimitPrice.Value;
                }
            }
            decimal num = list6.Sum((BhytServiceRequestData o) => o.Amount * (o.HeinPrice.HasValue ? o.HeinPrice.Value : (o.HeinRatio * o.Price)));
            decimal num2 = list6.Sum((BhytServiceRequestData o) => o.Amount * (o.LimitPrice.HasValue ? o.LimitPrice.Value : o.Price));
            BhytPatientTypeData patientTypeData = (from o in list
                where o.PatientTypeData != null
                select o.PatientTypeData).LastOrDefault();
            decimal limitHighServicePrice = GetLimitHighServicePrice(parent, treatmentTypeCode, heinCardNumber, patientTypeData, num2, parent.MaxTotalPackage ?? maxTotalPackage, notOverLimit);
            if (num != limitHighServicePrice && !IsNoLimitHighServicePriceTotal(heinCardNumber))
            {
                decimal num3 = limitHighServicePrice;
                decimal num4 = 0m;
                for (int num5 = 0; num5 < list6.Count - 1; num5++)
                {
                    BhytServiceRequestData bhytServiceRequestData5 = list6[num5];
                    decimal num6 = bhytServiceRequestData5.Amount * (bhytServiceRequestData5.HeinPrice.HasValue ? bhytServiceRequestData5.HeinPrice.Value : (bhytServiceRequestData5.HeinRatio * bhytServiceRequestData5.Price));
                    bhytServiceRequestData5.HeinPrice = Math.Round(num6 / (num * bhytServiceRequestData5.Amount) * num3, 4);
                    num4 += bhytServiceRequestData5.Amount * bhytServiceRequestData5.HeinPrice.Value;
                }
                BhytServiceRequestData bhytServiceRequestData6 = list6[list6.Count - 1];
                bhytServiceRequestData6.HeinPrice = Math.Round((num3 - num4) / bhytServiceRequestData6.Amount, 4);
                decimal? heinPrice = bhytServiceRequestData6.HeinPrice;
                bhytServiceRequestData6.HeinPrice = ((heinPrice.GetValueOrDefault() < 0m && heinPrice.HasValue) ? new decimal?(0m) : bhytServiceRequestData6.HeinPrice);
            }
            SetPatientPriceForServiceInPackage(heinCardNumber, list6, num2, parent.MaxTotalPackage ?? maxTotalPackage);
            if (bhytServiceRequestData2 != null)
            {
                decimal? secondStentHeinRatio = GetSecondStentHeinRatio(patientTypeData, bhytServiceRequestData2, treatmentTypeCode);
                if (secondStentHeinRatio.HasValue)
                {
                    if (isNoLimitSecondStentForSpecials && IsNoLimitMaterialMedicinePrice(heinCardNumber))
                    {
                        bhytServiceRequestData2.LimitPrice = (bhytServiceRequestData2.LimitPrice.HasValue ? new decimal?(bhytServiceRequestData2.OriginalPrice * (bhytServiceRequestData2.VatRatio + 1m)) : ((decimal?)null));
                    }
                    else
                    {
                        bhytServiceRequestData2.LimitPrice = secondStentPaidRatio * bhytServiceRequestData2.OriginalPrice * (bhytServiceRequestData2.VatRatio + 1m);
                    }
                    bhytServiceRequestData2.HeinRatio = secondStentHeinRatio.Value;
                    bhytServiceRequestData2.HeinPrice = secondStentHeinRatio.Value * (bhytServiceRequestData2.LimitPrice.HasValue ? bhytServiceRequestData2.LimitPrice.Value : bhytServiceRequestData2.Price);
                }
            }
            if (bhytServiceRequestData3 != null)
            {
                decimal? secondStentHeinRatio2 = GetSecondStentHeinRatio(patientTypeData, bhytServiceRequestData3, treatmentTypeCode);
                if (secondStentHeinRatio2.HasValue)
                {
                    bhytServiceRequestData3.LimitPrice = thirdStentPaidRatio * bhytServiceRequestData3.OriginalPrice * (bhytServiceRequestData3.VatRatio + 1m);
                    bhytServiceRequestData3.HeinRatio = secondStentHeinRatio2.Value;
                    bhytServiceRequestData3.HeinPrice = secondStentHeinRatio2.Value * (bhytServiceRequestData3.LimitPrice.HasValue ? bhytServiceRequestData3.LimitPrice.Value : bhytServiceRequestData3.Price);
                }
            }
            if (bhytServiceRequestData4 != null)
            {
                decimal? secondStentHeinRatio3 = GetSecondStentHeinRatio(patientTypeData, bhytServiceRequestData4, treatmentTypeCode);
                if (secondStentHeinRatio3.HasValue)
                {
                    bhytServiceRequestData4.LimitPrice = fourthStentPaidRatio * bhytServiceRequestData4.OriginalPrice * (bhytServiceRequestData4.VatRatio + 1m);
                    bhytServiceRequestData4.HeinRatio = secondStentHeinRatio3.Value;
                    bhytServiceRequestData4.HeinPrice = secondStentHeinRatio3.Value * (bhytServiceRequestData4.LimitPrice.HasValue ? bhytServiceRequestData4.LimitPrice.Value : bhytServiceRequestData4.Price);
                }
            }
            if (list5 == null)
            {
                return;
            }
            foreach (BhytServiceRequestData item2 in list5)
            {
                item2.HeinPrice = 0m;
                item2.HeinRatio = 0m;
                item2.LimitPrice = 0m;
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

        private decimal GetLimitHighServicePrice(BhytServiceRequestData parent, string treatmentTypeCode, string heinCardNumber, BhytPatientTypeData patientTypeData, decimal total, decimal maxTotalPackage, bool notOverLimit)
        {
            decimal result = 0m;
            if (heinCardNumber != null && patientTypeData != null)
            {
                decimal? heinRatio = GetHeinRatio(treatmentTypeCode, heinCardNumber, HeinRatioTypeCode.NORMAL, patientTypeData, notOverLimit, parent);
                decimal num = ((maxTotalPackage < total) ? maxTotalPackage : total);
                if (heinRatio.HasValue)
                {
                    if (patientTypeData.JOIN_5_YEAR == "C" && patientTypeData.PAID_6_MONTH == "C")
                    {
                        result = num;
                    }
                    else if (patientTypeData.JOIN_5_YEAR == "C" && BhytConstant.DEFAULT_RATIO_FOR_HIGH_HEIN_SERVICE_5_YEAR != null && BhytConstant.DEFAULT_RATIO_FOR_HIGH_HEIN_SERVICE_5_YEAR.Contains(heinRatio.Value) && patientTypeData.RIGHT_ROUTE_CODE == "DT")
                    {
                        decimal num2 = heinRatio.Value * num;
                        decimal num3 = num - 6m * baseSalary;
                        result = ((num2 > num3) ? num2 : num3);
                    }
                    else
                    {
                        result = num * heinRatio.Value;
                    }
                }
            }
            return result;
        }

        private static string GetRightRouteCode(BhytPatientTypeData patientTypeData, string treatmentTypeCode)
        {
            if (string.IsNullOrWhiteSpace(patientTypeData.LIVE_AREA_CODE))
            {
                if (!(patientTypeData.RIGHT_ROUTE_CODE == "DT"))
                {
                    return "TT";
                }
                return "DT";
            }
            if (HeinLiveAreaStore.IsValidCode(patientTypeData.LIVE_AREA_CODE) && (patientTypeData.LEVEL_CODE == "4" || patientTypeData.LEVEL_CODE == "3" || treatmentTypeCode == "DT" || patientTypeData.RIGHT_ROUTE_CODE == "DT"))
            {
                return "DT";
            }
            return "TT";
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
            BhytPatientTypeData patientTypeData = service.PatientTypeData;
            string rIGHT_ROUTE_CODE = patientTypeData.RIGHT_ROUTE_CODE;
            string rIGHT_ROUTE_TYPE_CODE = patientTypeData.RIGHT_ROUTE_TYPE_CODE;
            try
            {
                patientTypeData.RIGHT_ROUTE_CODE = "DT";
                patientTypeData.RIGHT_ROUTE_TYPE_CODE = "DT";
                return GetHeinRatio(treatmentTypeCode, benefitCode, service, notOverLimit, acceptedMediOrgCodes) ?? 0m;
            }
            finally
            {
                patientTypeData.RIGHT_ROUTE_CODE = rIGHT_ROUTE_CODE;
                patientTypeData.RIGHT_ROUTE_TYPE_CODE = rIGHT_ROUTE_TYPE_CODE;
            }
        }
    }
}
