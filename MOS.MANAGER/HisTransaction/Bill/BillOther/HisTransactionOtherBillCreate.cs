using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.CodeGenerator.HisTreatment;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisAccountBook;
using MOS.MANAGER.HisBillGoods;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisPatient.UpdateInfo;
using MOS.MANAGER.HisPayForm;
using MOS.MANAGER.HisPayFormBankFee;
using MOS.MANAGER.HisTransactionPayform;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransaction.Bill.BillOther
{
    class HisTransactionOtherBillCreate : BusinessBase
    {
        private HisTransactionCreate hisTransactionCreate;
        private HisBillGoodsCreate hisBillGoodsCreate;
        private HisPatientUpdateInfo hisPatientUpdate;
        private HisTransactionPayformCreate hisTransactionPayformCreate;

        private HIS_TRANSACTION recentTransaction;

        internal HisTransactionOtherBillCreate()
            : base()
        {
            this.Init();
        }

        internal HisTransactionOtherBillCreate(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisBillGoodsCreate = new HisBillGoodsCreate(param);
            this.hisTransactionCreate = new HisTransactionCreate(param);
            this.hisPatientUpdate = new HisPatientUpdateInfo(param);
            this.hisTransactionPayformCreate = new HisTransactionPayformCreate(param);
        }

        internal bool Run(HisTransactionOtherBillSDO data, ref V_HIS_TRANSACTION resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                WorkPlaceSDO workPlace = null;
                V_HIS_ACCOUNT_BOOK hisAccountBook = null;
                HIS_TREATMENT treatment = null;
                this.SetServerTime(data);
                data.HisTransaction.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT;
                HisTransactionOtherBillCheck checker = new HisTransactionOtherBillCheck(param);
                HisTransactionCheck commonChecker = new HisTransactionCheck(param);
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);
                valid = valid && IsNotNull(data);
                valid = valid && IsNotNull(data.HisTransaction);
                valid = valid && IsNotNullOrEmpty(data.HisBillGoods);
                valid = valid && this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace);
                valid = valid && commonChecker.IsCashierRoom(workPlace);
                valid = valid && checker.IsValidAmount(data.HisTransaction);
                valid = valid && commonChecker.IsUnlockAccountBook(data.HisTransaction.ACCOUNT_BOOK_ID, ref hisAccountBook);
                valid = valid && commonChecker.HasNotFinancePeriod(data.HisTransaction);
                valid = valid && (!data.HisTransaction.TREATMENT_ID.HasValue || treatmentChecker.VerifyId(data.HisTransaction.TREATMENT_ID.Value, ref treatment));
                valid = valid && checker.IsGetNumOrderFromOldSystem(data.HisTransaction, hisAccountBook);
                valid = valid && commonChecker.IsValidNumOrder(data.HisTransaction, hisAccountBook, false);
                valid = valid && checker.CheckIsForOtherSale(hisAccountBook);
                valid = valid && checker.IsValidCardTransaction(data.HisTransaction);
                valid = valid && this.IsValidPayformDetails(data);
                if (valid)
                {
                    //Khi bat config MULTI_PAYFORM va co danh sach hinh thuc: hinh thuc chinh = hinh thuc dau tien
                    if (this.ShouldProcessPayformDetails(data))
                    {
                        data.HisTransaction.PAY_FORM_ID = data.PayformDetails.First().PayFormId;
                    }

                    data.HisTransaction.CASHIER_ROOM_ID = workPlace.CashierRoomId.Value;
                    this.ProcessTransactionBill(data, hisAccountBook, treatment);
                    this.ProcessPayformDetails(data);
                    this.ProcessBillGoods(data);
                    this.ProcessPatient(data, treatment);
                    this.PassResult(ref resultData);
                    result = true;
                    string treatmentCode = treatment != null ? treatment.TREATMENT_CODE : "";
                    new EventLogGenerator(LibraryEventLog.EventLog.Enum.HisTransaction_TaoGiaoDichThanhToanKhac, this.recentTransaction.AMOUNT).TreatmentCode(treatmentCode).TransactionCode(this.recentTransaction.TRANSACTION_CODE).Run();
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                result = false;
            }
            return result;
        }


        private void ProcessTransactionBill(HisTransactionOtherBillSDO data, V_HIS_ACCOUNT_BOOK hisAccountBook, HIS_TREATMENT treatment)
        {
            decimal totalGoodPrice = data.HisBillGoods.Sum(s => ((s.PRICE * s.AMOUNT) * (1 + (s.VAT_RATIO ?? 0)) - (s.DISCOUNT ?? 0)));
            if (totalGoodPrice != data.HisTransaction.AMOUNT)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                throw new Exception("Tong tien trong HisTransaction Khac voi so luong trong Goods: TranPrice: " + data.HisTransaction.AMOUNT + "; GoodsPrice: " + totalGoodPrice);
            }
            data.HisTransaction.BILL_TYPE_ID = hisAccountBook.BILL_TYPE_ID;
            data.HisTransaction.SALE_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SALE_TYPE.ID__SALE_OTHER;
            data.HisTransaction.SERE_SERV_AMOUNT = 0;
            HisTransactionUtil.SetTreatmentFeeInfo(data.HisTransaction);
            // ===== BỔ SUNG: Sinh mã tra cứu hóa đơn (Mobifone) =====
            if (data.HisTransaction.ACCOUNT_BOOK_ID > 0)
            {
                HisAccountBookGet getAccountBook = new HisAccountBookGet(param);
                V_HIS_ACCOUNT_BOOK accountBook = getAccountBook.GetViewById(data.HisTransaction.ACCOUNT_BOOK_ID);

                // Kiểm tra hóa đơn điện tử Mobifone
                if (accountBook != null && accountBook.EINVOICE_TYPE_ID == 5)
                {
                    // Sinh seedCode từ ngày hiện tại
                    long? nowLong = Inventec.Common.DateTime.Get.Now();
                    DateTime? now = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(nowLong.Value);
                    string seedCode = EndCodeGenerator.GenerateSeedCodeFromDate(now);

                    // Gọi package sinh mã tra cứu
                    string invoiceLookupCode = EndCodeGenerator.GenerateInvoiceLookupCode(seedCode);

                    // Gán vào giao dịch
                    data.HisTransaction.INVOICE_LOOKUP_CODE = invoiceLookupCode;

                    Inventec.Common.Logging.LogSystem.Info(string.Format("[EINVOICE_LOOKUP] SeedCode={0}, LookupCode={1}", seedCode, invoiceLookupCode));
                }
            }

            if (data.HisTransaction.PATIENT_PACKAGE_ID.HasValue)
            {
                string sql = "SELECT * FROM HIS_PATIENT p WHERE EXISTS(SELECT 1 FROM HIS_PATIENT_PACKAGE WHERE P.ID = PATIENT_ID AND ID = :param1)";
                HIS_PATIENT patient = DAOWorker.SqlDAO.GetSqlSingle<HIS_PATIENT>(sql, data.HisTransaction.PATIENT_PACKAGE_ID.Value);
                HisTransactionUtil.SetTdl(data.HisTransaction, patient);
            }

            if (!this.hisTransactionCreate.Create(data.HisTransaction, treatment))
            {
                throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
            }
            this.recentTransaction = data.HisTransaction;
        }

        private void ProcessBillGoods(HisTransactionOtherBillSDO data)
        {
            if (IsNotNullOrEmpty(data.HisBillGoods))
            {
                data.HisBillGoods.ForEach(o => { o.BILL_ID = this.recentTransaction.ID; o.PATIENT_PACKAGE_ID = this.recentTransaction.PATIENT_PACKAGE_ID; });
                if (!this.hisBillGoodsCreate.CreateList(data.HisBillGoods))
                {
                    throw new Exception("Khong tao duoc HisBillGoods cho giao dich thanh toan. Du lieu se bi Rollback.");
                }
            }
        }

        private void ProcessPatient(HisTransactionOtherBillSDO data, HIS_TREATMENT treatment)
        {
            if (data.HisTransaction != null && treatment != null &&
                (!string.IsNullOrWhiteSpace(data.HisTransaction.BUYER_TAX_CODE)
                || !string.IsNullOrWhiteSpace(data.HisTransaction.BUYER_ACCOUNT_NUMBER)
                || !string.IsNullOrWhiteSpace(data.HisTransaction.BUYER_ORGANIZATION)))
            {
                HIS_PATIENT patient = new HisPatientGet().GetById(treatment.PATIENT_ID);
                Mapper.CreateMap<HIS_PATIENT, HIS_PATIENT>();

                HIS_PATIENT old = Mapper.Map<HIS_PATIENT>(patient);
                patient.TAX_CODE = data.HisTransaction.BUYER_TAX_CODE;
                patient.ACCOUNT_NUMBER = data.HisTransaction.BUYER_ACCOUNT_NUMBER;
                patient.WORK_PLACE = data.HisTransaction.BUYER_ORGANIZATION;

                if (Inventec.Common.ObjectChecker.ValueChecker.IsPrimitiveDiff<HIS_PATIENT>(old, patient))
                {
                    HisPatientUpdateSDO sdo = new HisPatientUpdateSDO();
                    sdo.HisPatient = patient;
                    sdo.IsNotUpdateImage = true;
                    sdo.TreatmentId = treatment.ID;//update lai ca treatment co chua TDL
                    HIS_PATIENT resultData = null;
                    if (!this.hisPatientUpdate.Run(sdo, ref resultData))
                    {
                        LogSystem.Warn("Cap nhat thong tin patient (thong tin ma so thue, tai khoan, to chuc) that bai");
                    }
                }
            }
        }

        private void PassResult(ref V_HIS_TRANSACTION resultData)
        {
            resultData = new HisTransactionGet().GetViewById(this.recentTransaction.ID);
        }

        /// <summary>
        /// Xu ly de gan cac thong tin thoi gian theo gio server
        /// </summary>
        /// <param name="data"></param>
        private void SetServerTime(HisTransactionOtherBillSDO data)
        {
            //Neu cau hinh su dung gio server thi gan lai theo gio server cac du lieu thoi gian truyen len
            if (SystemCFG.IS_USING_SERVER_TIME && data != null)
            {
                long now = Inventec.Common.DateTime.Get.Now().Value;
                if (data.HisTransaction != null)
                {
                    data.HisTransaction.TRANSACTION_TIME = now;
                }
            }
        }

        /// <summary>
        /// Chi xu ly danh sach hinh thuc thanh toan khi config MULTI_PAYFORM bat va co danh sach gui len
        /// </summary>
        private bool ShouldProcessPayformDetails(HisTransactionOtherBillSDO data)
        {
            return HisTransactionCFG.IS_MULTI_PAYFORM && data != null && IsNotNullOrEmpty(data.PayformDetails);
        }


        /// <summary>
        /// Validate danh sach hinh thuc thanh toan (chi khi config MULTI_PAYFORM bat va co danh sach):
        /// - Tong thanh tien (TotalAmount) >= so tien phai thu (HisTransaction.AMOUNT)
        /// - Moi PayFormId ton tai va dang hoat dong
        /// </summary>
        private bool IsValidPayformDetails(HisTransactionOtherBillSDO data)
        {
            if (!this.ShouldProcessPayformDetails(data))
            {
                return true;
            }

            decimal payAmount = data.HisTransaction != null ? data.HisTransaction.AMOUNT : 0;
            decimal sumTotalAmount = data.PayformDetails.Sum(o => o.TotalAmount);
            if (sumTotalAmount < payAmount)
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_TongThanhTienChuaDuSoTienPhaiThu);
                LogSystem.Warn(String.Format("Tong thanh tien chua du so tien phai thu. Sum = {0}, PayAmount = {1}", sumTotalAmount, payAmount));
                return false;
            }

            foreach (var item in data.PayformDetails)
            {
                HIS_PAY_FORM payForm = new HisPayFormGet(param).GetById(item.PayFormId);
                if (payForm == null || payForm.IS_ACTIVE != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_HinhThucThanhToanKhongHopLe);
                    LogSystem.Warn("Hinh thuc thanh toan khong hop le. PayFormId = " + item.PayFormId);
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Luu chi tiet tung hinh thuc thanh toan vao HIS_TRANSACTION_PAYFORM.
        /// Voi moi hinh thuc co SurchargeAmount > 0 va co BankId: tra cuu HIS_PAY_FORM_BANK_FEE
        /// de lay FEE_NAME, luu snapshot vao SURCHARGE_NAME.
        /// </summary>
        private void ProcessPayformDetails(HisTransactionOtherBillSDO data)
        {
            if (!this.ShouldProcessPayformDetails(data) || this.recentTransaction == null)
            {
                return;
            }

            List<HIS_TRANSACTION_PAYFORM> payforms = new List<HIS_TRANSACTION_PAYFORM>();
            foreach (var item in data.PayformDetails)
            {
                HIS_TRANSACTION_PAYFORM payform = new HIS_TRANSACTION_PAYFORM();
                payform.TRANSACTION_ID = this.recentTransaction.ID;
                payform.PAY_FORM_ID = item.PayFormId;
                payform.BANK_ID = item.BankId;
                payform.AMOUNT = item.Amount;
                payform.SURCHARGE_AMOUNT = item.SurchargeAmount;
                payform.TOTAL_AMOUNT = item.TotalAmount;
                payform.FOREIGN_AMOUNT = item.ForeignAmount;
                payform.EXCHANGE_RATE = item.ExchangeRate;
                payform.CURRENCY_ID = item.CurrencyId;
                payform.CURRENCY_CODE = item.CurrencyCode;
                payform.IS_REMAINDER = (item.IsRemainder.HasValue && item.IsRemainder.Value) ? (short)1 : (short)0;
                payform.SORT_ORDER = item.SortOrder;
                payform.SURCHARGE_NAME = item.SurchargeName;

                // Snapshot ten phu phi tu cau hinh ngan hang (neu co phu phi va co ngan hang)
                if (CommonUtil.NVL(item.SurchargeAmount) > 0 && item.BankId.HasValue)
                {
                    string feeName = this.GetBankFeeName(item.PayFormId, item.BankId.Value);
                    if (!string.IsNullOrWhiteSpace(feeName))
                    {
                        payform.SURCHARGE_NAME = feeName;
                    }
                }
                payforms.Add(payform);
            }

            if (!this.hisTransactionPayformCreate.CreateList(payforms))
            {
                throw new Exception("Tao moi danh sach HIS_TRANSACTION_PAYFORM that bai. Rollback du lieu");
            }
        }

        /// <summary>
        /// Tra cuu ten phu phi tu HIS_PAY_FORM_BANK_FEE theo payform + ngan hang (uu tien cau hinh dung ngan hang,
        /// neu khong co lay cau hinh ap dung tat ca ngan hang - BANK_ID null).
        /// </summary>
        private string GetBankFeeName(long payFormId, long bankId)
        {
            try
            {
                HisPayFormBankFeeFilterQuery filter = new HisPayFormBankFeeFilterQuery();
                filter.PAY_FORM_ID = payFormId;
                filter.IS_ACTIVE = IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                List<HIS_PAY_FORM_BANK_FEE> fees = new HisPayFormBankFeeGet(param).Get(filter);
                if (IsNotNullOrEmpty(fees))
                {
                    HIS_PAY_FORM_BANK_FEE fee = fees.FirstOrDefault(o => o.BANK_ID == bankId)
                        ?? fees.FirstOrDefault(o => !o.BANK_ID.HasValue);
                    if (fee != null)
                    {
                        return fee.FEE_NAME;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return null;
        }

        private void Rollback()
        {
            try
            {
                this.hisBillGoodsCreate.RollbackData();
                this.hisTransactionCreate.RollbackData();
                if (this.hisTransactionPayformCreate != null) this.hisTransactionPayformCreate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
