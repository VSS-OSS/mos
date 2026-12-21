

using System.Collections.Generic;
namespace MOS.MANAGER.Config
{
    class HisSereServCFG
    {
        /// <summary>
        /// Chon cac he thong LIS tich hop
        /// </summary>
        public enum SetPrimaryPatientType
        {
            /// <summary>
            /// Ko cho phep set
            /// </summary>
            NO = 0,
            /// <summary>
            /// Cho phep set nhung ko tu dong
            /// </summary>
            YES = 1,
            /// <summary>
            /// Tu dong set
            /// </summary>
            AUTO = 2,
            EXTRA = 3
        }

        /// <summary>
        /// Cho phep tick "khong thuc hien" doi voi cac dich vu da thanh toan
        /// </summary>
        public enum AllowNoExecuteForPaidServiceOption
        {
            /// <summary>
            /// Khong cho phep
            /// </summary>
            DO_NOT_ALLOW = 0,
            /// <summary>
            /// Chi cho phep trong truong hop tam thu
            /// </summary>
            ALLOW_FOR_DIPOSIT = 1
        }

        /// <summary>
        /// Cho phep tick "khong thuc hien" doi voi cac dich vu da thanh toan
        /// </summary>
        public enum ApplyBhytExamPolictyForNonBhytOption
        {
            /// <summary>
            /// Ap dung ngoai tru cau hinh cong kham thu 2 cho BN noi tru
            /// </summary>
            EXCEPT_2TH_EXAM_IN_PATIENT_POLICY = 1,

            /// <summary>
            /// Ap dung tat ca
            /// </summary>
            APPLY_ALL = 2,

            /// <summary>
            /// Khong ap dung
            /// </summary>
            NONE = 0
        }

        /// <summary>
        /// Cac tuy chon doi voi nghiep vu xu ly nguon chi tra khac doi voi 
        /// cac dich vu/thuoc co cau hinh "co nguon chi tra khac" trong danh muc
        /// </summary>
        public enum OtherSourcePaidServiceOption
        {
            /// <summary>
            /// Chi thanh toan cho BHYT
            /// </summary>
            BHYT = 1,

            /// <summary>
            /// Thanh toan cho ca BHYT va khong phai BHYT
            /// </summary>
            ALL = 2,

            /// <summary>
            /// Thanh toan cua ca BHYT va ko phai BHYT va luon thanh toan 100% (chu ko chi moi phan dong chi tra)
            /// </summary>
            PAID_ALL = 3
        }

        public enum SetExpendForAutoExpendPresOption
        {
            /// <summary>
            /// Chi set hao phi neu doi tuong thanh toan cua dich vu la BHYT
            /// </summary>
            BHYT = 1,

            /// <summary>
            /// Luon set hao phi voi moi doi tuong thanh toan cua dich vu
            /// </summary>
            ALL = 2,

            /// <summary>
            /// Set hao phi theo thiet lap "Tu dong hao phi" (IS_AUTO_EXPEND) cua loai thuoc/vat tu
            /// </summary>
            BY_TYPE = 3,
        }

        public enum SetExpendForAutoSetNoExecuteForRepayOption
        {
            /// <summary>
            /// Chi xet cac dich vu la thuoc/ vat tu/ mau
            /// </summary>
            NO_EXECUTE_FOR_TH_VT_AND_MAU = 1,

            /// <summary>
            /// Chi xet cac dich vu la mau
            /// </summary>
            NO_EXECUTE_FOR_MAU = 2,
        }

        public enum IsApplyArisingSurgPricePolicyForNonBhytOption
        {
            /// <summary>
            ///  Dịch vụ cha có đối tượng thanh toán không phải là BHYT
            /// </summary>
            BHYT = 1,

            /// <summary>
            /// Áp dụng với tất cả đối tượng thanh toán của dịch vụ cha.
            /// </summary>
            ALL = 2,
        }

        private const string AUTO_SET_NO_EXECUTE_FOR_REPAY_CFG = "MOS.HIS_SERE_SERV.AUTO_SET_NO_EXECUTE_FOR_REPAY";
        //Ti le tinh tien cong kham thu 2 doi voi BN vien phi (dich vu)
        private const string RATIO_FOR_2ND_EXAM_FOR_HOSPITAL_FEE_CFG = "MOS.HIS_SERE_SERV.RATIO_FOR_2ND_EXAM_FOR_HOSPITAL_FEE";
        //Chi tinh tien 1 cong kham doi voi BN nhap vien vao noi tru
        private const string CALC_1_EXAM_FOR_IN_PATIENT_CFG = "MOS.HIS_SERE_SERV.CALC_1_EXAM_FOR_IN_PATIENT";
        private const string TEST_SERVICE__EXECUTING__IS_ALLOW_CHECK_IS_NO_EXECUTE = "HIS.Desktop.Plugins.Bordereau.AllowCheckIsNoExecute";
        //Su dung doi tuong phu thu
        private const string SET_PRIMARY_PATIENT_TYPE_CFG = "MOS.HIS_SERE_SERV.IS_SET_PRIMARY_PATIENT_TYPE";
        //Su dung chi phi giuong tam tinh
        private const string IS_USING_BED_TEMP_CFG = "MOS.HIS_SERE_SERV.IS_USING_BED_TEMP";
        //Chinh sach phan bo ngay giuong cho chi phi giuong tam tinh (1 = ap dung quy tac theo Bien ban 2885/BB-BM)
        private const string BED_TEMP_POLICY_OPTION_CFG = "MOS.HIS_SERE_SERV.BED_TEMP_POLICY_OPTION";
        //TK-609: so luong tinh cho moi block 12 gio cua dich vu giuong theo nhom (Nhom 1;Nhom 2;Nhom 3)
        private const string BED_GROUP_AMOUNT_PER_12H_CFG = "MOS.HIS_SERE_SERV.BED_GROUP_AMOUNT_PER_12H";
        //Ma dich vu kham duoc tu ke thay tien giuong khi dot dieu tri noi tru <= 4 gio
        private const string BED_TEMP_EXAM_SERVICE_CODE_CFG = "MOS.HIS_SERE_SERV.BED_TEMP_EXAM_SERVICE_CODE";
        //Danh sach ma khoa Gay me hoi suc, phan cach bang dau phay
        private const string BED_TEMP_SURGERY_DEPARTMENT_CODES_CFG = "MOS.HIS_SERE_SERV.BED_TEMP_SURGERY_DEPARTMENT_CODES";
        //Danh sach ma CSKCB duoc cong 1 ngay giuong khi chuyen vien den, phan cach bang dau phay
        private const string BED_TEMP_PLUS_ONE_DAY_MEDI_ORG_CODES_CFG = "MOS.HIS_SERE_SERV.BED_TEMP_PLUS_ONE_DAY_MEDI_ORG_CODES";
        //Co ap dung chinh sach tinh gia cho PTTT phat sinh cho doi tuong thanh toan ko phai la BHYT hay ko
        private const string IS_APPLY_ARISING_SURG_PRICE_POLICY_FOR_NON_BHYT_CFG = "MOS.HIS_SERE_SERV.IS_APPLY_ARISING_SURG_PRICE_POLICY_FOR_NON_BHYT";
        //Tuy chon ap dung chinh sach tinh tinh gia kham cho doi tuong ko phai BHYT tuong tu nhu doi tuong BHYT hay khong
        private const string APPLY_BHYT_EXAM_POLICY_FOR_NON_BHYT_OPTION_CFG = "MOS.HIS_SERE_SERV.APPLY_BHYT_EXAM_POLICY_FOR_NON_BHYT_OPTION";

        private const string ALLOW_NO_EXECUTE_FOR_PAID_SERVICE_OPTION_CFG = "MOS.HIS_SERE_SERV.ALLOW_NO_EXECUTE_FOR_PAID_SERVICE_OPTION";
        //Bat buoc bs dong y truoc khi chuyen trang thai "khong thuc hien"
        private const string MUST_BE_ACCEPTED_BEFORE_SETING_NO_EXECUTE_CFG = "MOS.HIS_SERE_SERV.MUST_BE_ACCEPTED_BEFORE_SETING_NO_EXECUTE";

        //Bat buoc bs dong y truoc khi chuyen trang thai "khong thuc hien"
        private const string OTHER_SOURCE_PAID_SERVICE_OPTION_CFG = "MOS.HIS_SERE_SERV.OTHER_SOURCE_PAID_SERVICE_OPTION";

        //Tuy chon tu dong set "hao phi" trong truong hop tu dong ke don thuoc/vat tu tieu hao khi xu ly dich vu
        private const string AUTO_SET_EXPEND_FOR_AUTO_EXPEND_PRES_OPTION_CFG = "MOS.HIS_SERE_SERV.AUTO_SET_EXPEND_FOR_AUTO_EXPEND_PRES_OPTION";
        //Patient type of the medicines/materials of the automatic expend prescription, 1 or 2: by the patient (BHYT patient:
        //BHYT when the medicine/material has the BHYT information, else 1: hospital fee, 2: service); 0 (default): by the service
        private const string AUTO_EXPEND_PRES_PATIENT_TYPE_OPTION_CFG = "MOS.HIS_SERE_SERV.AUTO_EXPEND_PRES_PATIENT_TYPE_OPTION";
        private const string IS_NOT_ALLOW_TO_UPDATE_WHEN_TREATMENT_IS_FINISHED_CFG = "MOS.HIS_SERE_SERV.DO_NOT_ALLOW_TO_UPDATE_WHEN_TREATMENT_IS_FINISHED";
        private const string IS_VACCINE_EXP_PRICE_OPTION_CFG = "MOS.HIS_SERE_SERV.VACCINE_EXP_PRICE_OPTION";
        //Cấu hình cho phép sửa bảng kê thanh toán với thuốc/vật tư
        //1: Chỉ cho phép sửa khi phiếu xuất chưa thực xuất
        private const string DO_NOT_ALLOW_TO_UPDATE_WHEN_EXP_MEST_FINISH_CFG = "MOS.HIS_SERE_SERV.DO_NOT_ALLOW_TO_UPDATE_WHEN_EXP_MEST_FINISH";
        //Khong thuc hien cap nhat lai gia cua cac dich vu da thanh toan
        private const string DO_NOT_RECALC_PRICE_WITH_PAID_SERVICE_CFG = "MOS.HIS_SERE_SERV.DO_NOT_RECALC_PRICE_WITH_PAID_SERVICE";

        private const string PATIENT_TYPE_NOT_APPLY_BHYT_EXAM_POLICY_CFG = "MOS.HIS_SERE_SERV.PATIENT_TYPE_NOT_APPLY_BHYT_EXAM_POLICY";

        //Danh sach ma loai dich vu (SERVICE_TYPE_CODE) duoc phep sua chi dinh khi dich vu chinh con dich vu di kem, phan tach bang dau phay (VD: PT,TT,SA,CDHA). De trong = tat.
        private const string ALLOW_EDIT_WHEN_HAS_ATTACHED_SERVICE_CFG = "MOS.HIS_SERE_SERV.AllowEditWhenHasAttachedService";



        private static int? autoExpendPresPatientTypeOption;
        /// <summary>
        /// 0: every line of the automatic expend prescription takes the patient type of the service (old behaviour);
        /// 1, 2: for a BHYT patient, a line with the BHYT information is BHYT, a line that lacks it takes the hospital fee (1)
        /// or the service (2) patient type (ExpendPatientTypeUtil)
        /// </summary>
        public static int AUTO_EXPEND_PRES_PATIENT_TYPE_OPTION
        {
            get
            {
                if (!autoExpendPresPatientTypeOption.HasValue)
                {
                    autoExpendPresPatientTypeOption = ConfigUtil.GetIntConfig(AUTO_EXPEND_PRES_PATIENT_TYPE_OPTION_CFG);
                }
                return autoExpendPresPatientTypeOption.Value;
            }
        }

        private static SetExpendForAutoExpendPresOption? autoSetExpendForAutoExpendPresOption;
        public static SetExpendForAutoExpendPresOption AUTO_SET_EXPEND_FOR_AUTO_EXPEND_PRES_OPTION
        {
            get
            {
                if (!autoSetExpendForAutoExpendPresOption.HasValue)
                {
                    autoSetExpendForAutoExpendPresOption = (SetExpendForAutoExpendPresOption)ConfigUtil.GetIntConfig(AUTO_SET_EXPEND_FOR_AUTO_EXPEND_PRES_OPTION_CFG);
                }
                return autoSetExpendForAutoExpendPresOption.Value;
            }
        }

        private static SetExpendForAutoSetNoExecuteForRepayOption? autoSetNoExecuteForRepay;
        public static SetExpendForAutoSetNoExecuteForRepayOption AUTO_SET_NO_EXECUTE_FOR_REPAY
        {
            get
            {
                if (!autoSetNoExecuteForRepay.HasValue)
                {
                    autoSetNoExecuteForRepay = (SetExpendForAutoSetNoExecuteForRepayOption)ConfigUtil.GetIntConfig(AUTO_SET_NO_EXECUTE_FOR_REPAY_CFG);
                }
                return autoSetNoExecuteForRepay.Value;
            }
        }

        private static bool? mustBeAcceptedBeforeSettingNoExecute;
        public static bool MUST_BE_ACCEPTED_BEFORE_SETING_NO_EXECUTE
        {
            get
            {
                if (!mustBeAcceptedBeforeSettingNoExecute.HasValue)
                {
                    mustBeAcceptedBeforeSettingNoExecute = ConfigUtil.GetIntConfig(MUST_BE_ACCEPTED_BEFORE_SETING_NO_EXECUTE_CFG) == 1;
                }
                return mustBeAcceptedBeforeSettingNoExecute.Value;
            }
        }

        private static AllowNoExecuteForPaidServiceOption? allowNoExecuteForPaidServiceOption;
        public static AllowNoExecuteForPaidServiceOption ALLOW_NO_EXECUTE_FOR_PAID_SERVICE_OPTION
        {
            get
            {
                if (!allowNoExecuteForPaidServiceOption.HasValue)
                {
                    allowNoExecuteForPaidServiceOption = (AllowNoExecuteForPaidServiceOption)ConfigUtil.GetIntConfig(ALLOW_NO_EXECUTE_FOR_PAID_SERVICE_OPTION_CFG);
                }
                return allowNoExecuteForPaidServiceOption.Value;
            }
        }

        private static OtherSourcePaidServiceOption? otherSourcePaidServiceOption;
        public static OtherSourcePaidServiceOption OTHER_SOURCE_PAID_SERVICE_OPTION
        {
            get
            {
                if (!otherSourcePaidServiceOption.HasValue)
                {
                    otherSourcePaidServiceOption = (OtherSourcePaidServiceOption)ConfigUtil.GetIntConfig(OTHER_SOURCE_PAID_SERVICE_OPTION_CFG);
                }
                return otherSourcePaidServiceOption.Value;
            }
        }

        private static SetPrimaryPatientType? setPrimaryPatientType;
        public static SetPrimaryPatientType? SET_PRIMARY_PATIENT_TYPE
        {
            get
            {
                if (!setPrimaryPatientType.HasValue)
                {
                    setPrimaryPatientType = (SetPrimaryPatientType)ConfigUtil.GetIntConfig(SET_PRIMARY_PATIENT_TYPE_CFG);
                }
                return setPrimaryPatientType;
            }
        }

        private static bool? calc1ExamForInPatient;
        public static bool CALC_1_EXAM_FOR_IN_PATIENT
        {
            get
            {
                if (!calc1ExamForInPatient.HasValue)
                {
                    calc1ExamForInPatient = ConfigUtil.GetIntConfig(CALC_1_EXAM_FOR_IN_PATIENT_CFG) == 1;
                }
                return calc1ExamForInPatient.Value;
            }
        }

        private static IsApplyArisingSurgPricePolicyForNonBhytOption? isApplyArisingSurgPricePolicyForNonBhyt;
        public static IsApplyArisingSurgPricePolicyForNonBhytOption IS_APPLY_ARISING_SURG_POLICY_FOR_NON_BHYT
        {
            get
            {
                if (!isApplyArisingSurgPricePolicyForNonBhyt.HasValue)
                {
                    isApplyArisingSurgPricePolicyForNonBhyt = (IsApplyArisingSurgPricePolicyForNonBhytOption)ConfigUtil.GetIntConfig(IS_APPLY_ARISING_SURG_PRICE_POLICY_FOR_NON_BHYT_CFG);
                }
                return isApplyArisingSurgPricePolicyForNonBhyt.Value;
            }
        }

        private static ApplyBhytExamPolictyForNonBhytOption? applyBhytExamPolictyForNonBhytOption;
        public static ApplyBhytExamPolictyForNonBhytOption APPLY_BHYT_EXAM_POLICY_FOR_NON_BHYT_OPTION
        {
            get
            {
                if (!applyBhytExamPolictyForNonBhytOption.HasValue)
                {
                    applyBhytExamPolictyForNonBhytOption = (ApplyBhytExamPolictyForNonBhytOption)ConfigUtil.GetIntConfig(APPLY_BHYT_EXAM_POLICY_FOR_NON_BHYT_OPTION_CFG);
                }
                return applyBhytExamPolictyForNonBhytOption.Value;
            }
        }

        private static List<string> listPatientTypeNotApplyBhytExamPolicy;
        public static List<string> PATIENT_TYPE_NOT_APPLY_BHYT_EXAM_POLICY
        {
            get
            {
                if (listPatientTypeNotApplyBhytExamPolicy == null || listPatientTypeNotApplyBhytExamPolicy.Count == 0)
                {
                    string value = ConfigUtil.GetStrConfig(PATIENT_TYPE_NOT_APPLY_BHYT_EXAM_POLICY_CFG);
                    listPatientTypeNotApplyBhytExamPolicy = getListPatientTypeNotApplyBhytExamPolicy(value);
                }
                return listPatientTypeNotApplyBhytExamPolicy;
            }
        }

        private static List<string> getListPatientTypeNotApplyBhytExamPolicy(string value) {
            List<string> listPatientTypeNotApplyBhytExamPolicy = new List<string>();
            if (!string.IsNullOrWhiteSpace(value))
            {
                listPatientTypeNotApplyBhytExamPolicy.AddRange(value.Split(','));
            }
            return listPatientTypeNotApplyBhytExamPolicy;
        }

        private static List<string> allowEditWhenHasAttachedServiceTypeCodes;
        public static List<string> ALLOW_EDIT_WHEN_HAS_ATTACHED_SERVICE_TYPE_CODES
        {
            get
            {
                if (allowEditWhenHasAttachedServiceTypeCodes == null || allowEditWhenHasAttachedServiceTypeCodes.Count == 0)
                {
                    string value = ConfigUtil.GetStrConfig(ALLOW_EDIT_WHEN_HAS_ATTACHED_SERVICE_CFG);
                    allowEditWhenHasAttachedServiceTypeCodes = getListAllowEditWhenHasAttachedService(value);
                }
                return allowEditWhenHasAttachedServiceTypeCodes;
            }
        }

        private static List<string> getListAllowEditWhenHasAttachedService(string value)
        {
            List<string> result = new List<string>();
            if (!string.IsNullOrWhiteSpace(value))
            {
                foreach (var item in value.Split(','))
                {
                    if (!string.IsNullOrWhiteSpace(item))
                    {
                        result.Add(item.Trim());
                    }
                }
            }
            return result;
        }

        private static bool? doNotRecalcPriceWithPaidService;
        public static bool DO_NOT_RECALC_PRICE_WITH_PAID_SERVICE
        {
            get
            {
                if (!doNotRecalcPriceWithPaidService.HasValue)
                {
                    doNotRecalcPriceWithPaidService = ConfigUtil.GetIntConfig(DO_NOT_RECALC_PRICE_WITH_PAID_SERVICE_CFG) == 1;
                }
                return doNotRecalcPriceWithPaidService.Value;
            }
        }

        private static bool? isUsingBedTemp;
        public static bool IS_USING_BED_TEMP
        {
            get
            {
                if (!isUsingBedTemp.HasValue)
                {
                    isUsingBedTemp = ConfigUtil.GetIntConfig(IS_USING_BED_TEMP_CFG) == 1;
                }
                return isUsingBedTemp.Value;
            }
        }

        /// <summary>
        /// TK-609: smallest and largest value of HIS_SERVICE.BED_AMOUNT_GROUP
        /// </summary>
        public const long BED_AMOUNT_GROUP__MIN = 1;
        public const long BED_AMOUNT_GROUP__MAX = 3;
        private static readonly decimal[] BED_GROUP_AMOUNT_PER_12H__DEFAULT = new decimal[] { 1m, 0.5m, 0.5m };

        private static decimal[] bedGroupAmountPer12h;
        /// <summary>
        /// TK-609: amount per 12-hour block of each bed amount group (index 0 = group 1).
        /// Empty, invalid or non-positive items fall back to the default 1;0.5;0.5 per item.
        /// </summary>
        public static decimal[] BED_GROUP_AMOUNT_PER_12H
        {
            get
            {
                if (bedGroupAmountPer12h == null)
                {
                    bedGroupAmountPer12h = LoadBedGroupAmountPer12h();
                }
                return bedGroupAmountPer12h;
            }
        }

        private static decimal[] LoadBedGroupAmountPer12h()
        {
            decimal[] result = (decimal[])BED_GROUP_AMOUNT_PER_12H__DEFAULT.Clone();
            try
            {
                string value = ConfigUtil.GetStrConfig(BED_GROUP_AMOUNT_PER_12H_CFG);
                if (!string.IsNullOrWhiteSpace(value))
                {
                    string[] items = value.Split(';');
                    for (int i = 0; i < result.Length && i < items.Length; i++)
                    {
                        decimal ratio;
                        if (decimal.TryParse(items[i].Trim(), System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out ratio) && ratio > 0)
                        {
                            result[i] = ratio;
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private static int? bedTempPolicyOption;
        /// <summary>
        /// Chinh sach phan bo ngay giuong tam tinh. 1 = ap dung quy tac theo Bien ban 2885/BB-BM.
        /// Khac 1 = giu cach tinh hien tai (khong doc 3 khoa cau hinh con lai)
        /// </summary>
        public static int BED_TEMP_POLICY_OPTION
        {
            get
            {
                if (!bedTempPolicyOption.HasValue)
                {
                    bedTempPolicyOption = ConfigUtil.GetIntConfig(BED_TEMP_POLICY_OPTION_CFG);
                }
                return bedTempPolicyOption.Value;
            }
        }

        private static string bedTempExamServiceCode;
        private static bool isLoadedBedTempExamServiceCode;
        /// <summary>
        /// Ma dich vu kham duoc tu ke thay tien giuong khi dot dieu tri noi tru <= 4 gio
        /// </summary>
        public static string BED_TEMP_EXAM_SERVICE_CODE
        {
            get
            {
                if (!isLoadedBedTempExamServiceCode)
                {
                    bedTempExamServiceCode = LoadBedTempExamServiceCode();
                    isLoadedBedTempExamServiceCode = true;
                }
                return bedTempExamServiceCode;
            }
        }

        private static List<string> bedTempSurgeryDepartmentCodes;
        /// <summary>
        /// Danh sach ma khoa Gay me hoi suc. Rong = khong ap dung nhom quy tac giuong ngoai khoa
        /// </summary>
        public static List<string> BED_TEMP_SURGERY_DEPARTMENT_CODES
        {
            get
            {
                if (bedTempSurgeryDepartmentCodes == null)
                {
                    bedTempSurgeryDepartmentCodes = LoadCodeList(BED_TEMP_SURGERY_DEPARTMENT_CODES_CFG);
                }
                return bedTempSurgeryDepartmentCodes;
            }
        }

        private static List<string> bedTempPlusOneDayMediOrgCodes;
        /// <summary>
        /// Danh sach ma CSKCB duoc cong 1 ngay giuong khi chuyen vien den. Rong = khong cong theo dieu kien nay
        /// </summary>
        public static List<string> BED_TEMP_PLUS_ONE_DAY_MEDI_ORG_CODES
        {
            get
            {
                if (bedTempPlusOneDayMediOrgCodes == null)
                {
                    bedTempPlusOneDayMediOrgCodes = LoadCodeList(BED_TEMP_PLUS_ONE_DAY_MEDI_ORG_CODES_CFG);
                }
                return bedTempPlusOneDayMediOrgCodes;
            }
        }

        private static string LoadBedTempExamServiceCode()
        {
            string value = ConfigUtil.GetStrConfig(BED_TEMP_EXAM_SERVICE_CODE_CFG);
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        /// <summary>
        /// Doc khoa cau hinh dang danh sach ma phan cach bang dau phay.
        /// Loai bo khoang trang thua va phan tu rong de cau hinh kieu "A, B," khong sinh ma rong
        /// </summary>
        private static List<string> LoadCodeList(string configCode)
        {
            List<string> result = new List<string>();
            List<string> values = ConfigUtil.GetStrConfigs(configCode);
            if (values != null)
            {
                foreach (string value in values)
                {
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        result.Add(value.Trim());
                    }
                }
            }
            return result;
        }

        private static decimal? ratioFor2ndExamForHospitalFee;
        public static decimal? RATIO_FOR_2ND_EXAM_FOR_HOSPITAL_FEE
        {
            get
            {
                if (!ratioFor2ndExamForHospitalFee.HasValue)
                {
                    ratioFor2ndExamForHospitalFee = ConfigUtil.GetDecimalConfig(RATIO_FOR_2ND_EXAM_FOR_HOSPITAL_FEE_CFG);
                }
                return ratioFor2ndExamForHospitalFee.Value;
            }
        }

        private static bool? isAllowCheckIsNoExecute;
        public static bool TEST__IS_ALLOW_CHECK_IS_NO_EXECUTE
        {
            get
            {
                if (!isAllowCheckIsNoExecute.HasValue)
                {
                    isAllowCheckIsNoExecute = ConfigUtil.GetIntConfig(TEST_SERVICE__EXECUTING__IS_ALLOW_CHECK_IS_NO_EXECUTE) == 1;
                }
                return isAllowCheckIsNoExecute.Value;
            }
        }

        private static bool? isNotAllowToUpdateWhenTreatmentIsFinished;
        public static bool IS_NOT_ALLOW_TO_UPDATE_WHEN_TREATMENT_IS_FINISHED
        {
            get
            {
                if (!isNotAllowToUpdateWhenTreatmentIsFinished.HasValue)
                {
                    isNotAllowToUpdateWhenTreatmentIsFinished = ConfigUtil.GetIntConfig(IS_NOT_ALLOW_TO_UPDATE_WHEN_TREATMENT_IS_FINISHED_CFG) == 1;
                }
                return isNotAllowToUpdateWhenTreatmentIsFinished.Value;
            }
        }

        private static bool? isVaccineExpPriceOption;
        public static bool IS_VACCINE_EXP_PRICE_OPTION
        {
            get
            {
                if (!isVaccineExpPriceOption.HasValue)
                {
                    isVaccineExpPriceOption = ConfigUtil.GetIntConfig(IS_VACCINE_EXP_PRICE_OPTION_CFG) == 1;
                }
                return isVaccineExpPriceOption.Value;
            }
        }

        private static bool? doNotAllowToUpdateWhenExpMestFinish;
        public static bool DO_NOT_ALLOW_TO_UPDATE_WHEN_EXP_MEST_FINISH
        {
            get
            {
                if (!doNotAllowToUpdateWhenExpMestFinish.HasValue)
                {
                    doNotAllowToUpdateWhenExpMestFinish = ConfigUtil.GetIntConfig(DO_NOT_ALLOW_TO_UPDATE_WHEN_EXP_MEST_FINISH_CFG) == 1;
                }
                return doNotAllowToUpdateWhenExpMestFinish.Value;
            }
        }

        public static void Reload()
        {
            autoSetNoExecuteForRepay = (SetExpendForAutoSetNoExecuteForRepayOption)ConfigUtil.GetIntConfig(AUTO_SET_NO_EXECUTE_FOR_REPAY_CFG);
            ratioFor2ndExamForHospitalFee = ConfigUtil.GetDecimalConfig(RATIO_FOR_2ND_EXAM_FOR_HOSPITAL_FEE_CFG);
            isAllowCheckIsNoExecute = ConfigUtil.GetIntConfig(TEST_SERVICE__EXECUTING__IS_ALLOW_CHECK_IS_NO_EXECUTE) == 1;
            setPrimaryPatientType = (SetPrimaryPatientType)ConfigUtil.GetIntConfig(SET_PRIMARY_PATIENT_TYPE_CFG);
            calc1ExamForInPatient = ConfigUtil.GetIntConfig(CALC_1_EXAM_FOR_IN_PATIENT_CFG) == 1;
            isUsingBedTemp = ConfigUtil.GetIntConfig(IS_USING_BED_TEMP_CFG) == 1;
            bedTempPolicyOption = ConfigUtil.GetIntConfig(BED_TEMP_POLICY_OPTION_CFG);
            bedGroupAmountPer12h = LoadBedGroupAmountPer12h();
            bedTempExamServiceCode = LoadBedTempExamServiceCode();
            isLoadedBedTempExamServiceCode = true;
            bedTempSurgeryDepartmentCodes = LoadCodeList(BED_TEMP_SURGERY_DEPARTMENT_CODES_CFG);
            bedTempPlusOneDayMediOrgCodes = LoadCodeList(BED_TEMP_PLUS_ONE_DAY_MEDI_ORG_CODES_CFG);
            isApplyArisingSurgPricePolicyForNonBhyt = (IsApplyArisingSurgPricePolicyForNonBhytOption)ConfigUtil.GetIntConfig(IS_APPLY_ARISING_SURG_PRICE_POLICY_FOR_NON_BHYT_CFG);
            applyBhytExamPolictyForNonBhytOption = (ApplyBhytExamPolictyForNonBhytOption)ConfigUtil.GetIntConfig(APPLY_BHYT_EXAM_POLICY_FOR_NON_BHYT_OPTION_CFG);
            allowNoExecuteForPaidServiceOption = (AllowNoExecuteForPaidServiceOption)ConfigUtil.GetIntConfig(ALLOW_NO_EXECUTE_FOR_PAID_SERVICE_OPTION_CFG);
            mustBeAcceptedBeforeSettingNoExecute = ConfigUtil.GetIntConfig(MUST_BE_ACCEPTED_BEFORE_SETING_NO_EXECUTE_CFG) == 1;
            otherSourcePaidServiceOption = (OtherSourcePaidServiceOption)ConfigUtil.GetIntConfig(OTHER_SOURCE_PAID_SERVICE_OPTION_CFG);
            autoSetExpendForAutoExpendPresOption = (SetExpendForAutoExpendPresOption)ConfigUtil.GetIntConfig(AUTO_SET_EXPEND_FOR_AUTO_EXPEND_PRES_OPTION_CFG);
            autoExpendPresPatientTypeOption = ConfigUtil.GetIntConfig(AUTO_EXPEND_PRES_PATIENT_TYPE_OPTION_CFG);
            isNotAllowToUpdateWhenTreatmentIsFinished = ConfigUtil.GetIntConfig(IS_NOT_ALLOW_TO_UPDATE_WHEN_TREATMENT_IS_FINISHED_CFG) == 1;
            isVaccineExpPriceOption = ConfigUtil.GetIntConfig(IS_VACCINE_EXP_PRICE_OPTION_CFG) == 1;
            doNotAllowToUpdateWhenExpMestFinish = ConfigUtil.GetIntConfig(DO_NOT_ALLOW_TO_UPDATE_WHEN_EXP_MEST_FINISH_CFG) == 1;
            doNotRecalcPriceWithPaidService = ConfigUtil.GetIntConfig(DO_NOT_RECALC_PRICE_WITH_PAID_SERVICE_CFG) == 1;
            listPatientTypeNotApplyBhytExamPolicy = getListPatientTypeNotApplyBhytExamPolicy(ConfigUtil.GetStrConfig(PATIENT_TYPE_NOT_APPLY_BHYT_EXAM_POLICY_CFG));
            allowEditWhenHasAttachedServiceTypeCodes = getListAllowEditWhenHasAttachedService(ConfigUtil.GetStrConfig(ALLOW_EDIT_WHEN_HAS_ATTACHED_SERVICE_CFG));
        }
    }
}