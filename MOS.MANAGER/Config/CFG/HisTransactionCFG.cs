using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisTransaction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    class HisTransactionCFG
    {
        private const string SET_TREATMENT_FEE_INFO_CFG = "MOS.HIS_TRANSACTION.SET_TREATMENT_FEE_INFO";

        private const string IS_USING_SERVER_TIME_CFG = "MOS.HIS_TRANSACTION.IS_USING_SERVER_TIME";

        private const string CFG_TRANSACTION_BILL_TWO_BOOK__OPTION = "MOS.HIS_TRANSACTION.BILL_TWO_BOOK.OPTION";
        //Chi thu phan dong chi tra BHYT khi ho so dieu tri da ket thuc
        private const string CFG_BILL_TWO_BOOK__COPAY_AFTER_TREATMENT_FINISH = "MOS.HIS_TRANSACTION.BILL_TWO_BOOK.COPAY_AFTER_TREATMENT_FINISH";
        //Cho phep thu phan con thieu sau khi tinh lai gia (vuot nguong 15% luong co so)
        private const string CFG_BILL_TWO_BOOK__ALLOW_COLLECT_SHORTFALL = "MOS.HIS_TRANSACTION.BILL_TWO_BOOK.ALLOW_COLLECT_SHORTFALL";
        //Thuoc, vat tu y te luon vao so bien lai, moi doi tuong thanh toan (viec TK-162)
        private const string CFG_BILL_TWO_BOOK__MEDICINE_MATERIAL_ALWAYS_RECIEPT = "MOS.HIS_TRANSACTION.BILL_TWO_BOOK.MEDICINE_MATERIAL_ALWAYS_RECIEPT";
        //Che do thanh toan: 2 = thanh toan hai so (bien lai + hoa don), khac 2 = thanh toan mot so
        private const string CFG_TRANSACTION_BILL_SELECT = "HIS.Desktop.TransactionBillSelect";
        private const int BILL_SELECT__TWO_BOOK = 2;

        private const string CFG_MUST_FINISH_TREATMENT = "MOS.HIS_BILL.BHYT.MUST_FINISH_TREATMENT_BEFORE_BILLING";
        private const string CFG_IS_ALLOW_EDIT_NUM_ORDER = "MOS.HIS_TRANSACTION.NUM_ORDER.ALLOW_EDIT";
        private const string CFG_ALLOW_UPDATE_ACCOUNT_BOOK = "MOS.HIS_TRANSACTION.ALLOW_UPDATE_ACCOUNT_BOOK";
        private const string CFG_VERIFY_INVOICE_INFO_MATERIAL_BEFORE_BILLING = "MOS.HIS_TRANSACTION.VERIFY_INVOICE_INFO_MATERIAL_BEFORE_BILLING";
        private const string CFG_DO_NOT_ALLOW_CANCEL_BILL_IF_SERVICE_REQ_IS_PROCESSED = "MOS.HIS_TRANSACTION.DO_NOT_ALLOW_CANCEL_BILL_IF_SERVICE_REQ_IS_PROCESSED";
        private const string CFG_ALLOW_PROCESS_WITH_NO_TRANSACTION = "HIS.Desktop.Plugins.TransactionBill.EnableSaveOption";
        private const string CFG_ALLOW_TO_CREATE_NO_PRICE_TRANSACTION = "HIS.Desktop.Plugins.TransactionBill.AllowToCreateNoPriceTransaction";
        private const string CFG_ALLOW_TO_DEPOSIT_INPATIENT_PRESCRIPTION = "MOS.HIS_TRANSACTION.ALLOW_TO_DEPOSIT_INPATIENT_PRESCRIPTION";
        private const string CFG_MULTI_PAYFORM = "MOS.HIS_TRANSACTION.MULTI_PAYFORM";
        private const string CFG_ALLOW_BILL_BY_DEPOSIT_WHEN_HAS_NORMAL_DEPOSIT = "MOS.HIS_TRANSACTION.BILL_BY_DEPOSIT.ALLOW_WHEN_NORMAL_DEPOSIT_SETTLED";
        //Ma doi tuong benh nhan (PATIENT_TYPE_CODE, cach nhau dau phay) duoc hoan ung theo tung dich vu cua giao dich thanh toan
        private const string CFG_REPAY_BY_BILL_SERVICE__PATIENT_TYPE_CODES = "MOS.HIS_TRANSACTION.REPAY_BY_BILL_SERVICE.PATIENT_TYPE_CODES";

        internal enum ENUM_BILL_OPTION
        {
            CTO_TW = 1,
            HCM_115 = 2,
            QBH_CUBA = 3,
            NTP = 4,
            //BVND 115: tach tien theo cau hinh tung dich vu (HIS_SERVICE.BILL_OPTION),
            //dap ung NQ 399 / NQ 11 va bang ke 697. Viec 54227.
            HCM_115_NQ399 = 5,
        }

        internal enum MUST_FINISH_TREATMENT
        {
            BHYT_ONLY = 1,
            ALL = 2,
        }

        private static bool? isUsingServerTime;
        public static bool IS_USING_SERVER_TIME
        {
            get
            {
                if (!isUsingServerTime.HasValue)
                {
                    isUsingServerTime = ConfigUtil.GetIntConfig(IS_USING_SERVER_TIME_CFG) == 1;
                }
                return isUsingServerTime.Value;
            }
        }

        private static bool? setTreatmentFeeInfo;
        public static bool SET_TREATMENT_FEE_INFO
        {
            get
            {
                if (!setTreatmentFeeInfo.HasValue)
                {
                    setTreatmentFeeInfo = ConfigUtil.GetIntConfig(SET_TREATMENT_FEE_INFO_CFG) == 1;
                }
                return setTreatmentFeeInfo.Value;
            }
            set
            {
                setTreatmentFeeInfo = value;
            }
        }

        private static int? billTwoBookOption;
        public static int BILL_TWO_BOOK_OPTION
        {
            get
            {
                if (!billTwoBookOption.HasValue)
                {
                    billTwoBookOption = ConfigUtil.GetIntConfig(CFG_TRANSACTION_BILL_TWO_BOOK__OPTION);
                }
                return billTwoBookOption.Value;
            }
            set
            {
                billTwoBookOption = value;
            }
        }

        private static int? transactionBillSelect;
        private static bool? allowCollectShortfall;
        private static bool? copayAfterTreatmentFinish;
        private static bool? medicineMaterialAlwaysReciept;
        /// <summary>
        /// Benh vien co dang dung che do THANH TOAN HAI SO hay khong.
        /// Cac nghiep vu thu bo sung / hoan thu dong chi tra chi ap dung cho che do nay.
        /// </summary>
        public static bool IS_TWO_BOOK_MODE
        {
            get
            {
                if (!transactionBillSelect.HasValue)
                {
                    transactionBillSelect = ConfigUtil.GetIntConfig(CFG_TRANSACTION_BILL_SELECT);
                }
                return transactionBillSelect.Value == BILL_SELECT__TWO_BOOK;
            }
            set
            {
                transactionBillSelect = value ? BILL_SELECT__TWO_BOOK : 0;
            }
        }

        /// <summary>
        /// BAT (=1): chi thu phan DONG CHI TRA BHYT khi ho so dieu tri DA KET THUC.
        /// Ho so chua ket thuc thi so tien can thu cua dich vu se tru phan dong chi tra ra,
        /// de khoan nay chi thu mot lan duy nhat vao cuoi dot dieu tri.
        /// TAT (khac 1): giu nguyen hanh vi cu - thu tron so tien BN phai tra.
        ///
        /// Ho so duoc coi la DA KET THUC khi: IS_PAUSE = 1.
        ///
        /// LUU Y: gia tri nay phai luon khop voi cau hinh cung ten ben frontend. Neu lech thi
        /// so tien man hinh gui len khac so tien backend tinh ra va giao dich bi tu choi.
        /// </summary>
        public static bool COPAY_AFTER_TREATMENT_FINISH
        {
            get
            {
                if (!copayAfterTreatmentFinish.HasValue)
                {
                    copayAfterTreatmentFinish = ConfigUtil.GetIntConfig(CFG_BILL_TWO_BOOK__COPAY_AFTER_TREATMENT_FINISH) == 1;
                }
                //Chi ap dung cho che do thanh toan hai so
                return copayAfterTreatmentFinish.Value && IS_TWO_BOOK_MODE;
            }
            set
            {
                copayAfterTreatmentFinish = value;
            }
        }

        /// <summary>
        /// Ho so dieu tri da ket thuc hay chua: IS_PAUSE = 1.
        /// </summary>
        public static bool IsTreatmentFinished(HIS_TREATMENT treatment)
        {
            if (treatment == null) return false;
            return treatment.IS_PAUSE.HasValue && treatment.IS_PAUSE.Value == 1;
        }

        /// <summary>
        /// Phan dong chi tra BHYT cua ho so nay hien dang bi HOAN THU (chua thu) hay khong:
        /// bat COPAY_AFTER_TREATMENT_FINISH va ho so chua ket thuc.
        /// Khi dang hoan thu, chung tu da phat hanh chi chua phan phu thu (khong phu thuoc ti le huong),
        /// nen ti le huong thay doi theo bat ky chieu nao cung KHONG lam thua tien so voi chung tu.
        /// Khong biet ho so (null) thi coi la KHONG hoan thu de giu hanh vi an toan.
        /// </summary>
        public static bool IsCopayDeferred(HIS_TREATMENT treatment)
        {
            if (treatment == null) return false;
            return COPAY_AFTER_TREATMENT_FINISH && !IsTreatmentFinished(treatment);
        }

        /// <summary>
        /// CONG TAC DUY NHAT cua nghiep vu "thu phan con thieu sau khi tinh lai gia".
        /// Boi canh: dich vu da thu tien, sau do tong chi phi trong dot vuot nguong 15% luong co so
        /// => ti le huong BHYT giam => BN phai tra them. Phan chenh nay phai thu duoc.
        ///
        /// BAT:
        /// - Noi rang buoc "tong chung tu = so tien phai tra" thanh "khong duoc vuot qua"
        /// - Noi khoa gia: chi chan khi thay doi lam sai lech phan tien da phat hanh chung tu
        /// - So tien con phai thu = so tien BN phai tra - so tien da thu (theo tung so)
        /// TAT: giu nguyen toan bo hanh vi cu.
        ///
        /// KHONG dung cong tac nay de doi quy tac tach tien giua bien lai va hoa don -
        /// quy tac do da duoc dac ta theo tung mo hinh benh vien (BILL_TWO_BOOK.OPTION).
        ///
        /// LUU Y: gia tri nay phai luon khop voi cau hinh cung ten ben frontend.
        /// </summary>
        public static bool ALLOW_COLLECT_SHORTFALL
        {
            get
            {
                if (!allowCollectShortfall.HasValue)
                {
                    allowCollectShortfall = ConfigUtil.GetIntConfig(CFG_BILL_TWO_BOOK__ALLOW_COLLECT_SHORTFALL) == 1;
            transactionBillSelect = ConfigUtil.GetIntConfig(CFG_TRANSACTION_BILL_SELECT);
                }
                //Chi ap dung cho che do thanh toan hai so
                return allowCollectShortfall.Value && IS_TWO_BOOK_MODE;
            }
            set
            {
                allowCollectShortfall = value;
            }
        }

        /// <summary>
        /// BAT (= 1): dong thuoc / vat tu y te LUON vao so bien lai, moi doi tuong thanh toan,
        /// ke ca doi tuong khac BHYT / thu phi va dong co phu thu (viec TK-162, BV Nguyen Tri Phuong).
        /// Mau, kham, ky thuat, giuong... chia so theo BILL_TWO_BOOK.OPTION nhu cu.
        /// TAT (mac dinh): giu nguyen hanh vi cu, vien khac khong bi anh huong.
        ///
        /// LUU Y: gia tri nay phai luon khop voi cau hinh cung ten ben frontend,
        /// lech la giao dich bi tu choi ("khong giong voi MOS").
        /// </summary>
        public static bool MEDICINE_MATERIAL_ALWAYS_RECIEPT
        {
            get
            {
                if (!medicineMaterialAlwaysReciept.HasValue)
                {
                    medicineMaterialAlwaysReciept = ConfigUtil.GetIntConfig(CFG_BILL_TWO_BOOK__MEDICINE_MATERIAL_ALWAYS_RECIEPT) == 1;
                }
                //Chi ap dung cho che do thanh toan hai so
                return medicineMaterialAlwaysReciept.Value && IS_TWO_BOOK_MODE;
            }
            set
            {
                medicineMaterialAlwaysReciept = value;
            }
        }

        private static int? mustFinishTreatmentForBill;
        public static int MUST_FINISH_TREATMENT_FOR_BILL
        {
            get
            {
                if (!mustFinishTreatmentForBill.HasValue)
                {
                    mustFinishTreatmentForBill = ConfigUtil.GetIntConfig(CFG_MUST_FINISH_TREATMENT);
                }
                return mustFinishTreatmentForBill.Value;
            }
            set
            {
                mustFinishTreatmentForBill = value;
            }
        }

        private static bool? isAllowEditNumOrder;
        public static bool IS_ALLOW_EDIT_NUM_ORDER
        {
            get
            {
                if (!isAllowEditNumOrder.HasValue)
                {
                    isAllowEditNumOrder = ConfigUtil.GetIntConfig(CFG_IS_ALLOW_EDIT_NUM_ORDER) == 1;
                }
                return isAllowEditNumOrder.Value;
            }
            set
            {
                isAllowEditNumOrder = value;
            }
        }

        private static bool? allowUpdateAccountBook;
        public static bool ALLOW_UPDATE_ACCOUNT_BOOK
        {
            get
            {
                if (!allowUpdateAccountBook.HasValue)
                {
                    allowUpdateAccountBook = ConfigUtil.GetIntConfig(CFG_ALLOW_UPDATE_ACCOUNT_BOOK) == 1;
                }
                return allowUpdateAccountBook.Value;
            }
            set
            {
                allowUpdateAccountBook = value;
            }
        }

        private static bool? verifyInvoiceInfoMaterialBeforeBilling;
        public static bool VERIFY_INVOICE_MATERIAL_BEFORE_BILLING
        {
            get
            {
                if (!verifyInvoiceInfoMaterialBeforeBilling.HasValue)
                {
                    verifyInvoiceInfoMaterialBeforeBilling = ConfigUtil.GetIntConfig(CFG_VERIFY_INVOICE_INFO_MATERIAL_BEFORE_BILLING) == 1;
                }
                return verifyInvoiceInfoMaterialBeforeBilling.Value;
            }
            set
            {
                verifyInvoiceInfoMaterialBeforeBilling = value;
            }
        }

        private static bool? doNotAllowCancelBillIfServiceReqIsProcessed;
        public static bool DO_NOT_ALLOW_CANCEL_BILL_IF_SERVICE_REQ_IS_PROCESSED
        {
            get
            {
                if (!doNotAllowCancelBillIfServiceReqIsProcessed.HasValue)
                {
                    doNotAllowCancelBillIfServiceReqIsProcessed = ConfigUtil.GetIntConfig(CFG_DO_NOT_ALLOW_CANCEL_BILL_IF_SERVICE_REQ_IS_PROCESSED) == 1;
                }
                return doNotAllowCancelBillIfServiceReqIsProcessed.Value;
            }
            set
            {
                doNotAllowCancelBillIfServiceReqIsProcessed = value;
            }
        }

        private static bool? isAllowProcessWithNoTransaction;
        public static bool IS_ALLOW_PROCESS_WITH_NO_TRANSACTION
        {
            get
            {
                if (!isAllowProcessWithNoTransaction.HasValue)
                {
                    isAllowProcessWithNoTransaction = ConfigUtil.GetIntConfig(CFG_ALLOW_PROCESS_WITH_NO_TRANSACTION) == 1;
                }
                return isAllowProcessWithNoTransaction.Value;
            }
            set
            {
                isAllowProcessWithNoTransaction = value;
            }
        }

        private static bool? isAllowToCreateNoPriceTransaction;
        public static bool IS_ALLOW_TO_CREATE_NO_PRICE_TRANSACTION
        {
            get
            {
                if (!isAllowToCreateNoPriceTransaction.HasValue)
                {
                    isAllowToCreateNoPriceTransaction = ConfigUtil.GetIntConfig(CFG_ALLOW_TO_CREATE_NO_PRICE_TRANSACTION) == 1;
                }
                return isAllowToCreateNoPriceTransaction.Value;
            }
            set
            {
                isAllowToCreateNoPriceTransaction = value;
            }
        }

        private static bool? isAllowToDepositInPatientPrescription;
        public static bool IS_ALLOW_TO_DEPOSIT_INPATIENT_PRESCRIPTION
        {
            get
            {
                if (!isAllowToDepositInPatientPrescription.HasValue)
                {
                    isAllowToDepositInPatientPrescription = ConfigUtil.GetIntConfig(CFG_ALLOW_TO_DEPOSIT_INPATIENT_PRESCRIPTION) == 1;
                }
                return isAllowToDepositInPatientPrescription.Value;
            }
            set
            {
                isAllowToDepositInPatientPrescription = value;
            }
        }
        private static bool? isMultiPayform;
        public static bool IS_MULTI_PAYFORM
        {
            get
            {
                if (!isMultiPayform.HasValue)
                {
                    isMultiPayform = ConfigUtil.GetIntConfig(CFG_MULTI_PAYFORM) == 1;
                }
                return isMultiPayform.Value;
            }
            set
            {
                isMultiPayform = value;
            }
        }

        /// <summary>
        /// Cho phep xuat hoa don tam ung dich vu khi ho so ton tai phieu tam ung thuong
        /// ma khong canh bao (bo qua kiem tra). Mac dinh TAT (giu hanh vi cu).
        /// Doc truc tiep tu config moi lan de phan anh dung gia tri hien tai (Loader da cache trong RAM).
        /// </summary>
        public static bool ALLOW_BILL_BY_DEPOSIT_WHEN_HAS_NORMAL_DEPOSIT
        {
            get
            {
                return ConfigUtil.GetIntConfig(CFG_ALLOW_BILL_BY_DEPOSIT_WHEN_HAS_NORMAL_DEPOSIT) == 1;
            }
        }

        private static List<long> repayByBillServicePatientTypeIds;
        /// <summary>
        /// Danh sach id doi tuong benh nhan duoc hoan ung theo tung dich vu cua giao dich thanh toan
        /// (hoan tien dich vu chua thuc hien tu man Chi tiet thanh toan).
        /// Cau hinh de trong => danh sach rong => tat nghiep vu.
        /// </summary>
        internal static List<long> REPAY_BY_BILL_SERVICE_PATIENT_TYPE_IDS
        {
            get
            {
                if (repayByBillServicePatientTypeIds == null)
                {
                    repayByBillServicePatientTypeIds = GetPatientTypeIds(CFG_REPAY_BY_BILL_SERVICE__PATIENT_TYPE_CODES);
                }
                return repayByBillServicePatientTypeIds;
            }
            set
            {
                repayByBillServicePatientTypeIds = value;
            }
        }

        /// <summary>
        /// Doc danh sach ma doi tuong (cach nhau dau phay) va doi sang id theo danh muc doi tuong.
        /// Luon tra ve danh sach (khong null), cau hinh de trong thi tra ve danh sach rong.
        /// </summary>
        private static List<long> GetPatientTypeIds(string code)
        {
            List<long> result = new List<long>();
            try
            {
                List<string> codes = ConfigUtil.GetStrConfigs(code);
                if (codes != null && codes.Count > 0)
                {
                    List<string> codeStrs = codes.Where(o => !String.IsNullOrWhiteSpace(o)).Select(o => o.Trim()).Distinct().ToList();
                    if (codeStrs.Count > 0 && HisPatientTypeCFG.DATA != null)
                    {
                        result = HisPatientTypeCFG.DATA.Where(o => codeStrs.Contains(o.PATIENT_TYPE_CODE)).Select(o => o.ID).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = new List<long>();
            }
            return result;
        }

        //private static List<V_HIS_TRANSACTION> data;
        //public static List<V_HIS_TRANSACTION> DATAVIEW
        //{
        //    get
        //    {
        //        if (data == null)
        //        {
        //            data = new HisTransactionGet().GetView(new HisTransactionViewFilterQuery());
        //        }
        //        return data;
        //    }
        //}

        public static void Reload()
        {
            setTreatmentFeeInfo = ConfigUtil.GetIntConfig(SET_TREATMENT_FEE_INFO_CFG) == 1;
            isUsingServerTime = ConfigUtil.GetIntConfig(IS_USING_SERVER_TIME_CFG) == 1;
            billTwoBookOption = ConfigUtil.GetIntConfig(CFG_TRANSACTION_BILL_TWO_BOOK__OPTION);
            copayAfterTreatmentFinish = ConfigUtil.GetIntConfig(CFG_BILL_TWO_BOOK__COPAY_AFTER_TREATMENT_FINISH) == 1;
            allowCollectShortfall = ConfigUtil.GetIntConfig(CFG_BILL_TWO_BOOK__ALLOW_COLLECT_SHORTFALL) == 1;
            medicineMaterialAlwaysReciept = ConfigUtil.GetIntConfig(CFG_BILL_TWO_BOOK__MEDICINE_MATERIAL_ALWAYS_RECIEPT) == 1;
            mustFinishTreatmentForBill = ConfigUtil.GetIntConfig(CFG_MUST_FINISH_TREATMENT);
            isAllowEditNumOrder = ConfigUtil.GetIntConfig(CFG_IS_ALLOW_EDIT_NUM_ORDER) == 1;
            allowUpdateAccountBook = ConfigUtil.GetIntConfig(CFG_ALLOW_UPDATE_ACCOUNT_BOOK) == 1;
            verifyInvoiceInfoMaterialBeforeBilling = ConfigUtil.GetIntConfig(CFG_VERIFY_INVOICE_INFO_MATERIAL_BEFORE_BILLING) == 1;
            doNotAllowCancelBillIfServiceReqIsProcessed = ConfigUtil.GetIntConfig(CFG_DO_NOT_ALLOW_CANCEL_BILL_IF_SERVICE_REQ_IS_PROCESSED) == 1;
            isAllowProcessWithNoTransaction = ConfigUtil.GetIntConfig(CFG_ALLOW_PROCESS_WITH_NO_TRANSACTION) == 1;
            isAllowToCreateNoPriceTransaction = ConfigUtil.GetIntConfig(CFG_ALLOW_TO_CREATE_NO_PRICE_TRANSACTION) == 1;
            isAllowToDepositInPatientPrescription = ConfigUtil.GetIntConfig(CFG_ALLOW_TO_DEPOSIT_INPATIENT_PRESCRIPTION) == 1;
            isMultiPayform = ConfigUtil.GetIntConfig(CFG_MULTI_PAYFORM) == 1;
            repayByBillServicePatientTypeIds = GetPatientTypeIds(CFG_REPAY_BY_BILL_SERVICE__PATIENT_TYPE_CODES);

        }
    }
}
