using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryBillTwoBook.Calculator;
using MOS.MANAGER.Base;
using MOS.MANAGER.CodeGenerator.HisTreatment;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisAccountBook;
using MOS.MANAGER.HisDepartmentTran;
using MOS.MANAGER.HisMaterialType;
using MOS.MANAGER.HisMedicineType;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisPatient.UpdateInfo;
using MOS.MANAGER.HisPayForm;
using MOS.MANAGER.HisPayFormBankFee;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisServiceType;
using MOS.MANAGER.HisTransactionDiscount;
using MOS.MANAGER.HisTransactionPayform;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatment.Lock;
using MOS.SDO;
using MOS.UTILITY;
using System;
using MOS.MANAGER.HisFundAllocation;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransaction.Bill.BillTwoBook
{
    class HisTransactionBillTwoBookCreate : BusinessBase
    {
        private const string TOTAL_DEPOSIT_AMOUNT = "TOTAL_DEPOSIT_AMOUNT";
        private const string DEPARTMENT_CODE = "DEPARTMENT_CODE";
        private const string DEPARTMENT_NAME = "DEPARTMENT_NAME";
        private const string MUST_PAY_AMOUNT = "MUST_PAY_AMOUNT";
        private const string AMOUNT_ = "AMOUNT_";
        private const string RECIEPT_AMOUNT = "RECIEPT_AMOUNT";
        private const string INVOICE_AMOUNT = "INVOICE_AMOUNT";
        private const string _BH = "_BH";
        private const string _VP = "_VP";
        private const string _DV = "_DV";

        private const decimal DISCOUNT_DIFF_TOLERANCE = 0.001m;

        private HIS_TRANSACTION recentRecieptTransaction;
        private HIS_TRANSACTION recentInvoiceTransaction;
        private HIS_TRANSACTION recentRepayTransaction;

        private HisTransactionCreate hisTransactionCreate;
        private HisSereServBillCreate hisSereServBillCreate;
        private HisTreatmentLock hisTreatmentLock;
        private HisPatientUpdateInfo hisPatientUpdate;
        private HisTransactionCreate hisTransactionAutoRepayCreate;
        private HisTransactionDiscountCreate hisTransactionDiscountCreate;
        private HisTransactionDiscountUpdate hisTransactionDiscountUpdate;
        private HisTransactionPayformCreate hisTransactionPayformCreate;

        private bool updateIsCreating = false;
        private HIS_TREATMENT recentTreatment = null;
        private long? fundAllocationId;

        internal HisTransactionBillTwoBookCreate(CommonParam param)
            : base(param)
        {
            this.hisTransactionCreate = new HisTransactionCreate(param);
            this.hisSereServBillCreate = new HisSereServBillCreate(param);
            this.hisPatientUpdate = new HisPatientUpdateInfo(param);
            this.hisTreatmentLock = new HisTreatmentLock(param);
            this.hisTransactionAutoRepayCreate = new HisTransactionCreate(param);
            this.hisTransactionDiscountCreate = new HisTransactionDiscountCreate(param);
            this.hisTransactionDiscountUpdate = new HisTransactionDiscountUpdate(param);
            this.hisTransactionPayformCreate = new HisTransactionPayformCreate(param);
        }

        internal bool Run(HisTransactionBillTwoBookSDO data, ref List<V_HIS_TRANSACTION> resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                long time = Inventec.Common.DateTime.Get.Now().Value;
                string sessionCode = Guid.NewGuid().ToString();
                this.SetServerTime(data, time);
                this.SetSessionCode(data, sessionCode);
                HIS_TREATMENT treatment = null;
                WorkPlaceSDO workPlace = null;
                V_HIS_ACCOUNT_BOOK recieptAccountBook = null;
                V_HIS_ACCOUNT_BOOK invoiceAccountBook = null;
                List<HIS_SERE_SERV> listSereServs = null;
                List<HIS_SERE_SERV_BILL> existsSereServBill = null;
                HisTransactionBillTwoBookCheck checker = new HisTransactionBillTwoBookCheck(param);
                HisTransactionBillCheck billChecker = new HisTransactionBillCheck(param);
                valid = valid && IsNotNull(data);
                valid = valid && checker.Run(data, true, ref workPlace, ref recieptAccountBook, ref invoiceAccountBook, ref treatment, ref listSereServs, ref existsSereServBill);
                valid = valid && checker.IsValidCardTransaction(data);
                valid = valid && billChecker.IsValidCarerCardBorrow(listSereServs);
                //TKT-63: man "Thanh toan hai so" khong di qua HisTransactionBillCheck.Run nen
                //chot chan giu cho o do khong co tac dung tren duong nay. Gan rieng tai day.
                valid = valid && new HisTransReq.HisTransReqHoldCheck(param).IsNotHolding(
                    treatment != null ? treatment.ID : (long?)null);
                valid = valid && this.IsValidTransactionDiscountAmount(data.RecieptTransaction, data.RecieptHisTransactionDiscounts);
                valid = valid && this.IsValidTransactionDiscountAmount(data.InvoiceTransaction, data.InvoiceHisTransactionDiscounts);
                valid = valid && this.IsValidPayformDetails(data);
                valid = valid && new HisFundAllocationBillCheck(param).Run(treatment, new List<HIS_TRANSACTION> { data.RecieptTransaction, data.InvoiceTransaction }, ref this.fundAllocationId);

                if (valid)
                {
                    //Khi bat config MULTI_PAYFORM va co danh sach hinh thuc: hinh thuc chinh = hinh thuc dau tien
                    if (this.ShouldProcessPayformDetails(data))
                    {
                        HIS_TRANSACTION primary = data.RecieptTransaction ?? data.InvoiceTransaction;
                        if (primary != null)
                        {
                            primary.PAY_FORM_ID = data.PayformDetails.First().PayFormId;
                        }
                    }

                    this.ProcessTreatment(treatment, true);
                    this.ProcessTransaction(data, treatment, workPlace, recieptAccountBook, invoiceAccountBook, listSereServs, existsSereServBill);
                    this.ProcessPayformDetails(data);
                    this.ProcessTransactionDiscounts(this.recentRecieptTransaction, data.RecieptHisTransactionDiscounts);
                    this.ProcessTransactionDiscounts(this.recentInvoiceTransaction, data.InvoiceHisTransactionDiscounts);
                    this.ProcessSereServBill(data, listSereServs, existsSereServBill);
                    this.ProcessPatient(data, treatment);
                    this.ProcessTreatment(treatment, false);
                    this.ProcessAuto(data, treatment, workPlace);

                    result = true;
                    this.PassResult(ref resultData);

                    HisTransactionLog.Run(this.recentRecieptTransaction, this.recentInvoiceTransaction, treatment, LibraryEventLog.EventLog.Enum.HisTransaction_TaoGiaoDichThanhToanHaiSo);
                }

            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                this.Rollback();
                resultData = null;
                result = false;
            }
            return result;
        }

        private void ProcessTreatment(HIS_TREATMENT treatment, bool isCreate)
        {
            if (treatment != null)
            {
                string sql = "";
                if (isCreate)
                {
                    sql = "UPDATE HIS_TREATMENT SET IS_CREATING_TRANSACTION = 1, PERMISION_UPDATE = 'IS_CREATING_TRANSACTION' WHERE ID = :param1";
                }
                else
                {
                    sql = "UPDATE HIS_TREATMENT SET IS_CREATING_TRANSACTION = NULL, PERMISION_UPDATE = 'IS_CREATING_TRANSACTION' WHERE ID = :param1";
                }
                if (!DAOWorker.SqlDAO.Execute(sql, treatment.ID))
                {
                    throw new Exception("Update IsCreating cho HisTreatment that bai. SQL: " + sql);
                }
                this.updateIsCreating = isCreate;
                this.recentTreatment = treatment;
            }
        }

        private void ProcessTransaction(HisTransactionBillTwoBookSDO data, HIS_TREATMENT treatment, WorkPlaceSDO workPlace, V_HIS_ACCOUNT_BOOK recieptAccountBook, V_HIS_ACCOUNT_BOOK invoiceAccountBook, List<HIS_SERE_SERV> listSereServs, List<HIS_SERE_SERV_BILL> existsSereServBill)
        {
            List<HIS_TRANSACTION> creates = new List<HIS_TRANSACTION>();
            if (data.RecieptTransaction != null)
            {
                data.RecieptTransaction.CASHIER_ROOM_ID = workPlace.CashierRoomId.Value;
                data.RecieptTransaction.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT;
                data.RecieptTransaction.BILL_TYPE_ID = recieptAccountBook.BILL_TYPE_ID;
                decimal fundPaidTotal = data.RecieptTransaction.HIS_BILL_FUND != null ? data.RecieptTransaction.HIS_BILL_FUND.Sum(o => o.AMOUNT) : 0;
                if (fundPaidTotal > 0)
                {
                    data.RecieptTransaction.TDL_BILL_FUND_AMOUNT = fundPaidTotal;
                }
                data.RecieptTransaction.SALE_TYPE_ID = null;
                data.RecieptTransaction.FUND_ALLOCATION_ID = this.fundAllocationId;
                HisTransactionUtil.SetTreatmentFeeInfo(data.RecieptTransaction);
                data.RecieptTransaction.SERE_SERV_AMOUNT = data.RecieptTransaction.AMOUNT;
                if (data.RecieptTransaction.BANK_ID == null && workPlace.BankId.HasValue)
                {
                    data.InvoiceTransaction.BANK_ID = workPlace.BankId.Value;
                }
                creates.Add(data.RecieptTransaction);
            }
            if (data.InvoiceTransaction != null)
            {
                data.InvoiceTransaction.CASHIER_ROOM_ID = workPlace.CashierRoomId.Value;
                data.InvoiceTransaction.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT;
                data.InvoiceTransaction.BILL_TYPE_ID = invoiceAccountBook.BILL_TYPE_ID;
                decimal fundPaidTotal = data.InvoiceTransaction.HIS_BILL_FUND != null ? data.InvoiceTransaction.HIS_BILL_FUND.Sum(o => o.AMOUNT) : 0;
                if (fundPaidTotal > 0)
                {
                    data.InvoiceTransaction.TDL_BILL_FUND_AMOUNT = fundPaidTotal;
                }
                data.InvoiceTransaction.SALE_TYPE_ID = null;
                data.InvoiceTransaction.FUND_ALLOCATION_ID = this.fundAllocationId;
                if (data.RecieptTransaction != null)
                {
                    HisTransactionUtil.SetTreatmentFeeInfo(data.InvoiceTransaction, data.RecieptTransaction);
                }
                else
                {
                    HisTransactionUtil.SetTreatmentFeeInfo(data.InvoiceTransaction);
                }
                data.InvoiceTransaction.SERE_SERV_AMOUNT = data.InvoiceTransaction.AMOUNT;
                creates.Add(data.InvoiceTransaction);
            }

            V_HIS_TREATMENT_FEE_1 treatmentFee = null;
            decimal mustPayAmount = 0;
            Dictionary<long, BillAmountSDO> dicPriceSerivceType = new Dictionary<long, BillAmountSDO>();

            this.CalcTransferAmount(data, ref treatmentFee, ref mustPayAmount);

            this.ProcessCalcPriceByAccountBook(data, treatment, listSereServs, existsSereServBill, ref dicPriceSerivceType);

            this.ProcessTransactionInfo(data, treatmentFee, dicPriceSerivceType, mustPayAmount);

            // ===== BỔ SUNG: Sinh mã tra cứu hóa đơn (Mobifone) =====
            if (data.RecieptTransaction != null && data.RecieptTransaction.ACCOUNT_BOOK_ID > 0)
            {
                HisAccountBookGet getAccountBook = new HisAccountBookGet(param);
                V_HIS_ACCOUNT_BOOK accountBook = getAccountBook.GetViewById(data.RecieptTransaction.ACCOUNT_BOOK_ID);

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
                    data.RecieptTransaction.INVOICE_LOOKUP_CODE = invoiceLookupCode;

                    Inventec.Common.Logging.LogSystem.Info(string.Format("[EINVOICE_LOOKUP] SeedCode={0}, LookupCode={1}", seedCode, invoiceLookupCode));
                }
            }

            if (!this.hisTransactionCreate.CreateList(creates, treatment))
            {
                throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
            }
            this.recentRecieptTransaction = data.RecieptTransaction;
            this.recentInvoiceTransaction = data.InvoiceTransaction;
        }

        public void CalcTransferAmount(HisTransactionBillTwoBookSDO data, ref V_HIS_TREATMENT_FEE_1 treatmentFee, ref decimal mustPayAmount)
        {
            decimal transferAmount = 0;
            decimal recieptMustPaid = 0;
            decimal invoiceMustPaid = 0;
            decimal payAmount = 0;
            if (data.RecieptTransaction != null)
            {
                recieptMustPaid = data.RecieptTransaction.AMOUNT - ((data.RecieptTransaction.TDL_BILL_FUND_AMOUNT ?? 0) + (data.RecieptTransaction.EXEMPTION ?? 0));
                payAmount += data.RecieptPayAmount;
                data.RecieptTransaction.KC_AMOUNT = null;
            }
            if (data.InvoiceTransaction != null)
            {
                invoiceMustPaid = data.InvoiceTransaction.AMOUNT - ((data.InvoiceTransaction.TDL_BILL_FUND_AMOUNT ?? 0) + (data.InvoiceTransaction.EXEMPTION ?? 0));
                payAmount += data.InvoicePayAmount;
                data.InvoiceTransaction.KC_AMOUNT = null;
            }
            //So tien benh nhan phai tra
            decimal mustPaid = (recieptMustPaid + invoiceMustPaid);
            treatmentFee = new HisTreatmentGet(param).GetFeeView1ById(data.TreatmentId);
            //Neu so tien thanh toan khac so tien can giao dich ==> co ket chuyen
            if (payAmount != mustPaid)
            {
                //Tong so tien cho phep dung de ket chuyen (so tien Hiện dư)
                decimal? availableAmount = new HisTreatmentGet().GetAvailableAmount(treatmentFee);
                decimal calcPayAmount = 0;

                //Nếu Hiện dư >= Số tiền (tổng số tiền các dịch vụ cần thanh toán) --> "Cần thu" = 0, KC_AMOUNT = "Số tiền"
                //Nếu Hiện dư < Số tiền (tổng số tiền các dịch vụ cần thanh toán) --> "Cần thu" = Số tiền - Hiện dư, KC_AMOUNT = Hiện dư
                //Nếu Hiện dư=0 --> KC_amount=null
                if (availableAmount <= 0)
                {
                    transferAmount = 0;
                    calcPayAmount = mustPaid;
                }
                else if (availableAmount >= mustPaid)
                {
                    calcPayAmount = 0;
                    transferAmount = mustPaid;
                }
                else
                {
                    calcPayAmount = mustPaid - availableAmount.Value;
                    transferAmount = availableAmount.Value;
                }

                //Neu so tien server tinh lech so voi so tien client tinh qua 0.0001 thi ko cho thanh toan
                //(so sanh voi 0.0001 la vi de tranh truong hop client lam tron den 4 chu so sau phan thap phan)
                if (Math.Abs(calcPayAmount - payAmount) > Constant.PRICE_DIFFERENCE)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("So tien can thu do server tinh la: " + calcPayAmount + " khac voi so tien do client y/c la: " + payAmount);
                }

                if (transferAmount > 0 && data.RecieptTransaction != null)
                {
                    if (transferAmount >= recieptMustPaid)
                    {
                        data.RecieptTransaction.KC_AMOUNT = recieptMustPaid;
                        transferAmount = transferAmount - recieptMustPaid;
                    }
                    else
                    {
                        data.RecieptTransaction.KC_AMOUNT = transferAmount;
                        transferAmount = 0;
                    }
                }

                if (transferAmount > 0 && data.InvoiceTransaction != null)
                {
                    if (transferAmount >= invoiceMustPaid)
                    {
                        data.InvoiceTransaction.KC_AMOUNT = invoiceMustPaid;
                        transferAmount = transferAmount - invoiceMustPaid;
                    }
                    else
                    {
                        data.InvoiceTransaction.KC_AMOUNT = transferAmount;
                        transferAmount = 0;
                    }
                }
            }
            mustPayAmount = payAmount;
        }

        /// <summary>
        /// SERVICE_ID cua cac dong thuoc / vat tu KINH DOANH (loai thuoc / vat tu IS_BUSINESS = 1).
        /// Doc thang DB (khong dung cache) de loai moi khai bao cung nhan ngay.
        /// Chi can khi bat khoa MEDICINE_MATERIAL_ALWAYS_RECIEPT.
        /// </summary>
        private HashSet<long> GetBusinessGoodsServiceIds(List<HIS_SERE_SERV> listSereServs)
        {
            HashSet<long> result = new HashSet<long>();
            if (!HisTransactionCFG.MEDICINE_MATERIAL_ALWAYS_RECIEPT || listSereServs == null) return result;

            List<long> mediServiceIds = listSereServs.Where(o => o.MEDICINE_ID.HasValue).Select(o => o.SERVICE_ID).Distinct().ToList();
            if (mediServiceIds.Count > 0)
            {
                HisMedicineTypeViewFilterQuery filter = new HisMedicineTypeViewFilterQuery();
                filter.SERVICE_IDs = mediServiceIds;
                List<V_HIS_MEDICINE_TYPE> types = new HisMedicineTypeGet().GetView(filter);
                if (types != null)
                    result.UnionWith(types.Where(o => o.IS_BUSINESS == Constant.IS_TRUE).Select(o => o.SERVICE_ID));
            }

            List<long> mateServiceIds = listSereServs.Where(o => o.MATERIAL_ID.HasValue).Select(o => o.SERVICE_ID).Distinct().ToList();
            if (mateServiceIds.Count > 0)
            {
                HisMaterialTypeViewFilterQuery filter = new HisMaterialTypeViewFilterQuery();
                filter.SERVICE_IDs = mateServiceIds;
                List<V_HIS_MATERIAL_TYPE> types = new HisMaterialTypeGet().GetView(filter);
                if (types != null)
                    result.UnionWith(types.Where(o => o.IS_BUSINESS == Constant.IS_TRUE).Select(o => o.SERVICE_ID));
            }
            return result;
        }

        private void ProcessCalcPriceByAccountBook(HisTransactionBillTwoBookSDO data, HIS_TREATMENT treatment, List<HIS_SERE_SERV> listSereServs, List<HIS_SERE_SERV_BILL> existsSereServBill, ref Dictionary<long, BillAmountSDO> dicPrice)
        {
            //Chap nhan moi cach tinh da khai bao trong ENUM_BILL_OPTION (them option moi
            //chi can bo sung enum + calculator tuong ung trong BillCalculatorFactory)
            if (!Enum.IsDefined(typeof(HisTransactionCFG.ENUM_BILL_OPTION), HisTransactionCFG.BILL_TWO_BOOK_OPTION))
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                throw new Exception("Khong lay duoc cau hinh thanh toan hai so");
            }
            decimal totalRecieptAmount = 0;
            decimal totalInvoiceAmount = 0;
            Dictionary<long, BillAmountSDO> dicPriceByType = new Dictionary<long, BillAmountSDO>();

            IBillTwoBookCalculator calculator = BillCalculatorFactory.Create(HisTransactionCFG.BILL_TWO_BOOK_OPTION);

            BillCalcInput dataInput = new BillCalcInput();
            dataInput.PatientTypeIdBhyt = HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT;
            dataInput.PatientTypeIdFee = HisPatientTypeCFG.PATIENT_TYPE_ID__HOSPITAL_FEE;
            dataInput.PatientTypeIdService = HisPatientTypeCFG.PATIENT_TYPE_ID__SERVICE;
            dataInput.LstPatientType = HisPatientTypeCFG.DATA;
            dataInput.IsMedicineMaterialAlwaysReciept = HisTransactionCFG.MEDICINE_MATERIAL_ALWAYS_RECIEPT;

            //Chi thu phan dong chi tra BHYT khi ho so dieu tri da ket thuc.
            //Ho so chua ket thuc => tru phan dong chi tra ra khoi so tien can thu,
            //de khoan nay chi thu mot lan duy nhat vao cuoi dot dieu tri.
            bool deferCopay = HisTransactionCFG.COPAY_AFTER_TREATMENT_FINISH
                && !HisTransactionCFG.IsTreatmentFinished(treatment);

            HashSet<long> businessGoodsServiceIds = this.GetBusinessGoodsServiceIds(listSereServs);

            foreach (var item in listSereServs)
            {
                //So tien DA THU tren tung so (chung tu chua huy). Truoc day chi dung co da thu/chua thu
                //nen khong ho tro thu lam nhieu lan tren cung 1 so.
                bool existReceipt = existsSereServBill != null && existsSereServBill.Any(a => a.SERE_SERV_ID == item.ID && (!a.TDL_BILL_TYPE_ID.HasValue || a.TDL_BILL_TYPE_ID != HisAccountBookCFG.BILL_TYPE_ID__INVOICE));
                bool existInvoice = existsSereServBill != null && existsSereServBill.Any(a => a.SERE_SERV_ID == item.ID && a.TDL_BILL_TYPE_ID.HasValue && a.TDL_BILL_TYPE_ID.Value == HisAccountBookCFG.BILL_TYPE_ID__INVOICE);

                decimal paidReceipt = existsSereServBill != null
                    ? existsSereServBill.Where(a => a.SERE_SERV_ID == item.ID && (!a.TDL_BILL_TYPE_ID.HasValue || a.TDL_BILL_TYPE_ID != HisAccountBookCFG.BILL_TYPE_ID__INVOICE)).Sum(a => a.PRICE)
                    : 0;
                decimal paidInvoice = existsSereServBill != null
                    ? existsSereServBill.Where(a => a.SERE_SERV_ID == item.ID && a.TDL_BILL_TYPE_ID.HasValue && a.TDL_BILL_TYPE_ID.Value == HisAccountBookCFG.BILL_TYPE_ID__INVOICE).Sum(a => a.PRICE)
                    : 0;

                dataInput.SereServ = item;
                dataInput.IsBusinessGoods = businessGoodsServiceIds.Contains(item.SERVICE_ID);
                dataInput.RecieptSSBill = null;
                if (HisTransactionCFG.BILL_TWO_BOOK_OPTION != (int)HisTransactionCFG.ENUM_BILL_OPTION.HCM_115
                    && HisTransactionCFG.BILL_TWO_BOOK_OPTION != (int)HisTransactionCFG.ENUM_BILL_OPTION.QBH_CUBA)
                {
                    dataInput.RecieptSSBill = data.RecieptSereServBills != null ? data.RecieptSereServBills.FirstOrDefault(o => o.SERE_SERV_ID == item.ID) : null;
                }

                BillCalcResult result = calculator.Calculate(dataInput);
                if (result == null)
                {
                    Inventec.Common.Logging.LogSystem.Error(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => dataInput), dataInput));
                    throw new Exception("ProcessCalcPriceByAccountBook no result");
                }

                //Dong thuoc / vat tu da lo thu o so hoa don TRUOC khi bat khoa TK-162: khoan do
                //nay thuoc so bien lai, phai tru luon vao so bien lai de khong doi thu lan hai.
                //Nguoc lai, thuoc / vat tu kinh doanh nha thuoc luon vao so hoa don (cung dieu kien voi
                //MedicineMaterialRecieptCalculator): khoan da lo thu o so bien lai cung tru vao so hoa don.
                bool goods = HisTransactionCFG.MEDICINE_MATERIAL_ALWAYS_RECIEPT
                    && (item.MEDICINE_ID.HasValue || item.MATERIAL_ID.HasValue);
                bool goodsToInvoice = goods && (dataInput.IsBusinessGoods || item.TDL_BILL_OPTION == 0);
                bool goodsToReciept = goods && !goodsToInvoice;
                decimal paidForReciept = goodsToReciept ? paidReceipt + paidInvoice : paidReceipt;
                decimal paidForInvoice = goodsToInvoice ? paidReceipt + paidInvoice : paidInvoice;

                //Bat cong tac: chi con phai thu phan chenh giua so tien cua so va so tien da thu tren so do.
                //Tat cong tac: giu hanh vi cu - da co chung tu tren so nao thi bo qua toan bo so tien cua so do.
                decimal recieptToCollect;
                decimal invoiceToCollect;
                if (HisTransactionCFG.ALLOW_COLLECT_SHORTFALL)
                {
                    recieptToCollect = result.RecieptAmount - paidForReciept;
                    if (recieptToCollect < 0) recieptToCollect = 0;
                    invoiceToCollect = result.InvoiceAmount - paidForInvoice;
                    if (invoiceToCollect < 0) invoiceToCollect = 0;
                }
                else
                {
                    recieptToCollect = (existReceipt || (goodsToReciept && existInvoice)) ? 0 : result.RecieptAmount;
                    invoiceToCollect = (existInvoice || (goodsToInvoice && existReceipt)) ? 0 : result.InvoiceAmount;
                }

                //Hoan thu phan dong chi tra: tru khoi so tien can thu, uu tien tru o so bien lai truoc
                //(vi phan dong chi tra thuong nam o so nay), con lai moi tru sang so hoa don.
                if (deferCopay)
                {
                    decimal remainDefer = GetCopayAmount(item);
                    decimal cutReciept = Math.Min(remainDefer, recieptToCollect);
                    recieptToCollect -= cutReciept;
                    remainDefer -= cutReciept;

                    decimal cutInvoice = Math.Min(remainDefer, invoiceToCollect);
                    invoiceToCollect -= cutInvoice;
                }

                totalRecieptAmount += recieptToCollect;
                totalInvoiceAmount += invoiceToCollect;

                if (recieptToCollect > 0 || invoiceToCollect > 0)
                {
                    if (!dicPriceByType.ContainsKey(item.TDL_SERVICE_TYPE_ID))
                        dicPriceByType[item.TDL_SERVICE_TYPE_ID] = new BillAmountSDO();

                    dicPriceByType[item.TDL_SERVICE_TYPE_ID].BH += (item.VIR_TOTAL_HEIN_PRICE ?? 0);
                    dicPriceByType[item.TDL_SERVICE_TYPE_ID].VP += recieptToCollect;
                    dicPriceByType[item.TDL_SERVICE_TYPE_ID].DV += invoiceToCollect;
                }
            }

            if (data.RecieptTransaction != null && Math.Abs(data.RecieptTransaction.AMOUNT - totalRecieptAmount) > Constant.PRICE_DIFFERENCE)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                throw new Exception("So tien Thanh toan bien lai cua HIS: " + data.RecieptTransaction.AMOUNT + " khong giong voi MOS: " + totalRecieptAmount);
            }

            if (data.InvoiceTransaction != null && Math.Abs(data.InvoiceTransaction.AMOUNT - totalInvoiceAmount) > Constant.PRICE_DIFFERENCE)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                throw new Exception("So tien Thanh toan bien lai cua HIS: " + data.InvoiceTransaction.AMOUNT + " khong giong voi MOS: " + totalInvoiceAmount);
            }

            dicPrice = dicPriceByType;
        }

        /// <summary>
        /// Phan dong chi tra BHYT cua mot dich vu.
        /// Chi tinh khi BHYT thuc su co chi tra (VIR_TOTAL_HEIN_PRICE > 0) - loai tru dich vu
        /// thu phi 100% va benh nhan khong thuoc doi tuong BHYT.
        /// Phai khop voi cach tinh cua cot "Dong chi tra BHYT" tren man thanh toan.
        /// </summary>
        private static decimal GetCopayAmount(HIS_SERE_SERV sereServ)
        {
            if (sereServ == null) return 0;
            if ((sereServ.VIR_TOTAL_HEIN_PRICE ?? 0) <= 0) return 0;

            decimal copay = sereServ.VIR_TOTAL_PATIENT_PRICE_BHYT ?? 0;
            decimal patientTotal = sereServ.VIR_TOTAL_PATIENT_PRICE ?? 0;
            if (copay < 0) copay = 0;
            if (copay > patientTotal) copay = patientTotal;
            return copay;
        }

        private void ProcessTransactionInfo(HisTransactionBillTwoBookSDO data, V_HIS_TREATMENT_FEE_1 treatmentFee, Dictionary<long, BillAmountSDO> dicPriceByType, decimal mustPayAmount)
        {
            ExpandoObject infoObject = new ExpandoObject();
            decimal? depositAmount = new HisTreatmentGet().GetAvailableAmount(treatmentFee);
            if (depositAmount.HasValue)
            {
                HisTransactionUtil.AddProperty(infoObject, TOTAL_DEPOSIT_AMOUNT, depositAmount.Value);
            }
            V_HIS_DEPARTMENT_TRAN departTran = new HisDepartmentTranGet().GetViewLastByTreatmentId(data.TreatmentId);
            if (departTran != null)
            {
                HisTransactionUtil.AddProperty(infoObject, DEPARTMENT_CODE, departTran.DEPARTMENT_CODE);
                HisTransactionUtil.AddProperty(infoObject, DEPARTMENT_NAME, departTran.DEPARTMENT_NAME);
            }
            HisTransactionUtil.AddProperty(infoObject, MUST_PAY_AMOUNT, mustPayAmount);
            if (dicPriceByType.Count > 0)
            {
                foreach (var dic in dicPriceByType)
                {
                    BillAmountSDO a = dic.Value;
                    if (a == null) continue;
                    HIS_SERVICE_TYPE sType = HisServiceTypeCFG.DATA.FirstOrDefault(o => o.ID == dic.Key);
                    if (sType == null)
                    {
                        sType = new HisServiceTypeGet().GetById(dic.Key);
                    }

                    HisTransactionUtil.AddProperty(infoObject, AMOUNT_ + sType.SERVICE_TYPE_CODE + _BH, a.BH);
                    HisTransactionUtil.AddProperty(infoObject, AMOUNT_ + sType.SERVICE_TYPE_CODE + _VP, a.VP);
                    HisTransactionUtil.AddProperty(infoObject, AMOUNT_ + sType.SERVICE_TYPE_CODE + _DV, a.DV);
                }
            }
            if (data.RecieptTransaction != null)
            {
                HisTransactionUtil.AddProperty(infoObject, RECIEPT_AMOUNT, data.RecieptTransaction.AMOUNT);
            }
            if (data.InvoiceTransaction != null)
            {
                HisTransactionUtil.AddProperty(infoObject, INVOICE_AMOUNT, data.InvoiceTransaction.AMOUNT);
            }
            string jsonInfo = Newtonsoft.Json.JsonConvert.SerializeObject(infoObject);
            if (data.RecieptTransaction != null)
            {
                data.RecieptTransaction.TRANSACTION_INFO = jsonInfo;
            }

            if (data.InvoiceTransaction != null)
            {
                data.InvoiceTransaction.TRANSACTION_INFO = jsonInfo;
            }
        }

        private void ProcessSereServBill(HisTransactionBillTwoBookSDO data, List<HIS_SERE_SERV> sereServs, List<HIS_SERE_SERV_BILL> existsSereServBill)
        {
            List<HIS_SERE_SERV_BILL> sereServBills = new List<HIS_SERE_SERV_BILL>();
            if (this.recentRecieptTransaction != null)
            {
                data.RecieptSereServBills.ForEach(o =>
                {
                    o.BILL_ID = this.recentRecieptTransaction.ID;
                    o.TDL_BILL_TYPE_ID = this.recentRecieptTransaction.BILL_TYPE_ID;
                    o.TDL_TREATMENT_ID = data.TreatmentId;
                    HIS_SERE_SERV sereServ = sereServs.FirstOrDefault(f => f.ID == o.SERE_SERV_ID);
                    HisSereServBillUtil.SetTdl(o, sereServ);
                    this.SetBangKe697Detail(o, sereServ, existsSereServBill, false);
                });
                sereServBills.AddRange(data.RecieptSereServBills);
            }
            if (this.recentInvoiceTransaction != null)
            {
                data.InvoiceSereServBills.ForEach(o =>
                {
                    o.BILL_ID = this.recentInvoiceTransaction.ID;
                    o.TDL_BILL_TYPE_ID = this.recentInvoiceTransaction.BILL_TYPE_ID;
                    o.TDL_TREATMENT_ID = data.TreatmentId;
                    HIS_SERE_SERV sereServ = sereServs.FirstOrDefault(f => f.ID == o.SERE_SERV_ID);
                    HisSereServBillUtil.SetTdl(o, sereServ);
                    this.SetBangKe697Detail(o, sereServ, existsSereServBill, true);
                });
                sereServBills.AddRange(data.InvoiceSereServBills);
            }

            if (IsNotNullOrEmpty(sereServBills) && !this.hisSereServBillCreate.CreateList(sereServBills))
            {
                throw new Exception("Cap nhat thong tin BILL_ID cho yeu cau dich vu (His_Sere_Serv) that bai. Du lieu se bi rollback");
            }
        }

        /// <summary>
        /// Bang ke 697 (chi ap dung cho cach tinh HCM_115_NQ399 - viec 54227):
        /// tren tung dong chung tu, tach phan DONG CHI TRA BHYT va phan BENH NHAN TU TRA.
        ///
        /// - Dong cua so hoa don dich vu: toan bo la phan tu tra / chenh lech.
        /// - Dong cua so hoa don vien phi: phan dong chi tra con lai
        ///   = dong chi tra cua dich vu - da ghi nhan o cac chung tu so vien phi truoc do (chua huy),
        ///   de truong hop thu nhieu lan khong bi cong doi.
        /// </summary>
        private void SetBangKe697Detail(HIS_SERE_SERV_BILL ssBill, HIS_SERE_SERV sereServ, List<HIS_SERE_SERV_BILL> existsSereServBill, bool isInvoiceBook)
        {
            if (ssBill == null || sereServ == null) return;
            if (HisTransactionCFG.BILL_TWO_BOOK_OPTION != (int)HisTransactionCFG.ENUM_BILL_OPTION.HCM_115_NQ399) return;

            if (isInvoiceBook)
            {
                ssBill.PATIENT_BHYT_PRICE = 0;
                ssBill.PATIENT_PAY_PRICE = ssBill.PRICE;
                return;
            }

            decimal copayTotal = GetCopayAmount(sereServ);
            decimal copayPaid = existsSereServBill != null
                ? existsSereServBill.Where(o => o.SERE_SERV_ID == sereServ.ID
                        && (!o.TDL_BILL_TYPE_ID.HasValue || o.TDL_BILL_TYPE_ID != HisAccountBookCFG.BILL_TYPE_ID__INVOICE))
                    .Sum(o => o.PATIENT_BHYT_PRICE ?? 0)
                : 0;

            decimal copayRemain = copayTotal - copayPaid;
            if (copayRemain < 0) copayRemain = 0;

            decimal copay = Math.Min(ssBill.PRICE, copayRemain);
            if (copay < 0) copay = 0;

            ssBill.PATIENT_BHYT_PRICE = copay;
            ssBill.PATIENT_PAY_PRICE = ssBill.PRICE - copay;
        }

        private void ProcessAuto(HisTransactionBillTwoBookSDO data, HIS_TREATMENT treatment, WorkPlaceSDO workPlace)
        {
            V_HIS_TREATMENT_FEE_1 treatmentFee = null;
            if ((data.IsAutoRepay && treatment != null && treatment.IS_PAUSE == Constant.IS_TRUE)
                || (HisTreatmentCFG.AUTO_LOCK_AFTER_BILL && data != null))
            {
                treatmentFee = new HisTreatmentGet(param).GetFeeView1ById(treatment.ID);
            }

            bool isRepay = false;

            if (data.IsAutoRepay && treatment != null && treatment.IS_PAUSE == Constant.IS_TRUE && treatmentFee != null)
            {
                decimal? unpaid = new HisTreatmentGet().GetUnpaid(treatmentFee);
                decimal absUnpaid = Math.Abs(unpaid ?? 0);
                if (unpaid.HasValue && unpaid.Value < 0 && absUnpaid > Constant.PRICE_DIFFERENCE)
                {
                    V_HIS_ACCOUNT_BOOK repayAccount = null;
                    if (!data.RepayAccountBookId.HasValue || data.RepayAccountBookId.Value <= 0)
                    {
                        MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransaction_KhongCoSoHoanUngTuDong);
                        throw new Exception("data.RepayAccountBookId is null");
                    }

                    HIS_TRANSACTION repayTransaction = new HIS_TRANSACTION();
                    HIS_TRANSACTION recentHisTransaction = recentRecieptTransaction != null ? recentRecieptTransaction : recentInvoiceTransaction;

                    repayTransaction.ACCOUNT_BOOK_ID = data.RepayAccountBookId.Value;
                    repayTransaction.NUM_ORDER = (data.RepayNumOrder ?? 0);
                    repayTransaction.AMOUNT = absUnpaid;
                    repayTransaction.CASHIER_ROOM_ID = workPlace.CashierRoomId.Value;
                    repayTransaction.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU;
                    repayTransaction.TREATMENT_ID = treatment.ID;
                    repayTransaction.CASHIER_LOGINNAME = recentHisTransaction.CASHIER_LOGINNAME;
                    repayTransaction.CASHIER_USERNAME = recentHisTransaction.CASHIER_USERNAME;
                    repayTransaction.TRANSACTION_TIME = recentHisTransaction.TRANSACTION_TIME;
                    repayTransaction.PAY_FORM_ID = recentHisTransaction.PAY_FORM_ID;
                    //Gan cung ma lan thanh toan voi bien lai, hoa don de khi huy co the huy kem phieu hoan ung
                    repayTransaction.SESSION_CODE = recentHisTransaction.SESSION_CODE;
                    repayTransaction.FUND_ALLOCATION_ID = this.fundAllocationId;

                    bool valid = true;
                    HisTransactionCheck checker = new HisTransactionCheck(param);
                    valid = valid && checker.IsUnlockAccountBook(repayTransaction.ACCOUNT_BOOK_ID, ref repayAccount);
                    valid = valid && checker.IsValidNumOrder(repayTransaction, repayAccount);
                    if (!valid)
                    {
                        throw new Exception();
                    }
                    HisTransactionUtil.SetTreatmentFeeInfo(repayTransaction);

                    if (!this.hisTransactionAutoRepayCreate.Create(repayTransaction, treatment))
                    {
                        throw new Exception("hisTransactionAutoRepayCreate. Ket thuc nghiep vu");
                    }
                    this.recentRepayTransaction = repayTransaction;
                    isRepay = true;
                }
            }

            if (HisTreatmentCFG.AUTO_LOCK_AFTER_BILL && data != null && treatment != null)
            {
                //Neu benh nhan da ket thuc dieu tri va chua duyet khoa tai chinh
                if (treatmentFee != null && treatmentFee.IS_PAUSE == MOS.UTILITY.Constant.IS_TRUE
                    && treatmentFee.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                {
                    //So tien can thu them
                    decimal? unpaid = new HisTreatmentGet().GetUnpaid(treatmentFee);

                    //Neu so tien can thu them = 0 thi tu dong duyet khoa
                    if (unpaid <= Constant.PRICE_DIFFERENCE || isRepay)
                    {
                        HIS_TREATMENT treat = new HIS_TREATMENT();

                        HisTreatmentLockSDO sdo = new HisTreatmentLockSDO();
                        sdo.RequestRoomId = data.RequestRoomId;

                        //Trong truong hop co cau hinh lay gio duyet khoa vien phi theo gio ra vien trong truong hop tu dong
                        if (HisTreatmentCFG.IS_USING_OUT_TIME_FOR_FEE_LOCK_TIME_IN_CASE_OF_AUTO
                            && treatmentFee.OUT_TIME.HasValue)
                        {
                            sdo.FeeLockTime = treatmentFee.OUT_TIME.Value;
                        }
                        else
                        {
                            sdo.FeeLockTime = Inventec.Common.DateTime.Get.Now().Value;
                        }

                        sdo.TreatmentId = treatmentFee.ID;
                        if (!this.hisTreatmentLock.Run(sdo, ref treat))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisBill_KhongTuDongDuyetHoSoVienPhi);
                            LogSystem.Warn("Tu dong duyet khoa ho so dieu tri that bai. Treatment_id: " + treatment.ID);
                        }
                    }
                }
            }
        }

        private void ProcessPatient(HisTransactionBillTwoBookSDO data, HIS_TREATMENT treatment)
        {
            if (data.RecieptTransaction != null && treatment != null &&
                (!string.IsNullOrWhiteSpace(data.RecieptTransaction.BUYER_TAX_CODE)
                || !string.IsNullOrWhiteSpace(data.RecieptTransaction.BUYER_ACCOUNT_NUMBER)
                || !string.IsNullOrWhiteSpace(data.RecieptTransaction.BUYER_ORGANIZATION)))
            {
                HIS_PATIENT patient = new HisPatientGet().GetById(treatment.PATIENT_ID);
                Mapper.CreateMap<HIS_PATIENT, HIS_PATIENT>();

                HIS_PATIENT old = Mapper.Map<HIS_PATIENT>(patient);
                patient.TAX_CODE = data.RecieptTransaction.BUYER_TAX_CODE;
                patient.ACCOUNT_NUMBER = data.RecieptTransaction.BUYER_ACCOUNT_NUMBER;
                patient.WORK_PLACE = data.RecieptTransaction.BUYER_ORGANIZATION;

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
            else if (data.InvoiceTransaction != null && treatment != null &&
                (!string.IsNullOrWhiteSpace(data.InvoiceTransaction.BUYER_TAX_CODE)
                || !string.IsNullOrWhiteSpace(data.InvoiceTransaction.BUYER_ACCOUNT_NUMBER)
                || !string.IsNullOrWhiteSpace(data.InvoiceTransaction.BUYER_ORGANIZATION)))
            {
                HIS_PATIENT patient = new HisPatientGet().GetById(treatment.PATIENT_ID);
                Mapper.CreateMap<HIS_PATIENT, HIS_PATIENT>();

                HIS_PATIENT old = Mapper.Map<HIS_PATIENT>(patient);
                patient.TAX_CODE = data.InvoiceTransaction.BUYER_TAX_CODE;
                patient.ACCOUNT_NUMBER = data.InvoiceTransaction.BUYER_ACCOUNT_NUMBER;
                patient.WORK_PLACE = data.InvoiceTransaction.BUYER_ORGANIZATION;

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

        private void PassResult(ref List<V_HIS_TRANSACTION> resultData)
        {
            resultData = new List<V_HIS_TRANSACTION>();
            if (this.recentRecieptTransaction != null)
            {
                resultData.Add(new HisTransactionGet(param).GetViewById(this.recentRecieptTransaction.ID));
            }

            if (this.recentInvoiceTransaction != null)
            {
                resultData.Add(new HisTransactionGet(param).GetViewById(this.recentInvoiceTransaction.ID));
            }

            if (this.recentRepayTransaction != null)
            {
                resultData.Add(new HisTransactionGet(param).GetViewById(this.recentRepayTransaction.ID));
            }
        }

        private void SetServerTime(HisTransactionBillTwoBookSDO data, long time)
        {
            //Neu cau hinh su dung gio server thi gan lai theo gio server cac du lieu thoi gian truyen len
            if (SystemCFG.IS_USING_SERVER_TIME && data != null)
            {
                if (data.RecieptTransaction != null)
                {
                    data.RecieptTransaction.TRANSACTION_TIME = time;
                }
                if (data.InvoiceTransaction != null)
                {
                    data.InvoiceTransaction.TRANSACTION_TIME = time;
                }
            }
        }

        private void SetSessionCode(HisTransactionBillTwoBookSDO data, string sessionCode)
        {
            //Neu cau hinh su dung gio server thi gan lai theo gio server cac du lieu thoi gian truyen len
            if (data != null)
            {
                if (data.RecieptTransaction != null)
                {
                    data.RecieptTransaction.SESSION_CODE = sessionCode;
                }
                if (data.InvoiceTransaction != null)
                {
                    data.InvoiceTransaction.SESSION_CODE = sessionCode;
                }
            }
        }

        /// <summary>
        /// Kiem tra tong DISCOUNT cua List<HIS_TRANSACTION_DISCOUNT> khong vuot qua EXEMPTION cua HIS_TRANSACTION
        /// Ap dung doc lap cho tung ben (Reciept/Invoice).
        /// </summary>
        private bool IsValidTransactionDiscountAmount(HIS_TRANSACTION transaction, List<HIS_TRANSACTION_DISCOUNT> discounts)
        {
            if (transaction == null || discounts == null || discounts.Count == 0)
            {
                return true;
            }
            decimal sumDiscount = discounts.Sum(o => o.DISCOUNT ?? 0);
            decimal exemption = transaction.EXEMPTION ?? 0;
            if (sumDiscount - exemption > DISCOUNT_DIFF_TOLERANCE)
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisBill_TongSoTienMienGiamVaQuyChiTraKhongDuocLonHonTongSoTienPhaiThanhToanDichVu);
                LogSystem.Warn("Tong DISCOUNT cua HIS_TRANSACTION_DISCOUNT vuot qua EXEMPTION."
                    + Inventec.Common.Logging.LogUtil.TraceData("sumDiscount", sumDiscount)
                    + Inventec.Common.Logging.LogUtil.TraceData("exemption", exemption));
                return false;
            }
            return true;
        }

        /// <summary>
        /// Tach List<HIS_TRANSACTION_DISCOUNT> thanh 2 danh sach: co ID -> update; ID = 0/null -> create
        /// (TRANSACTION_ID gan voi giao dich tuong ung Reciept/Invoice vua tao)
        /// </summary>
        private void ProcessTransactionDiscounts(HIS_TRANSACTION recentTransaction, List<HIS_TRANSACTION_DISCOUNT> discounts)
        {
            if (recentTransaction == null || discounts == null || discounts.Count == 0)
            {
                return;
            }
            List<HIS_TRANSACTION_DISCOUNT> toUpdates = discounts.Where(o => o.ID > 0).ToList();
            List<HIS_TRANSACTION_DISCOUNT> toCreates = discounts.Where(o => o.ID <= 0).ToList();

            if (IsNotNullOrEmpty(toUpdates))
            {
                if (!this.hisTransactionDiscountUpdate.UpdateList(toUpdates))
                {
                    throw new Exception("Cap nhat HIS_TRANSACTION_DISCOUNT that bai. Rollback du lieu");
                }
            }
            if (IsNotNullOrEmpty(toCreates))
            {
                foreach (var d in toCreates)
                {
                    d.TRANSACTION_ID = recentTransaction.ID;
                    if (d.TREATMENT_ID <= 0 && recentTransaction.TREATMENT_ID.HasValue)
                    {
                        d.TREATMENT_ID = recentTransaction.TREATMENT_ID.Value;
                    }
                }
                if (!this.hisTransactionDiscountCreate.CreateList(toCreates))
                {
                    throw new Exception("Tao moi HIS_TRANSACTION_DISCOUNT that bai. Rollback du lieu");
                }
            }
        }

        /// <summary>
        /// Chi xu ly danh sach hinh thuc thanh toan khi config MULTI_PAYFORM bat va co danh sach gui len
        /// </summary>
        private bool ShouldProcessPayformDetails(HisTransactionBillTwoBookSDO data)
        {
            return HisTransactionCFG.IS_MULTI_PAYFORM && data != null && IsNotNullOrEmpty(data.PayformDetails);
        }


        /// <summary>
        /// Validate danh sach hinh thuc thanh toan (chi khi config MULTI_PAYFORM bat va co danh sach):
        /// - Tong thanh tien (TotalAmount) >= so tien phai thu (RecieptPayAmount + InvoicePayAmount)
        /// - Moi PayFormId ton tai va dang hoat dong
        /// </summary>
        private bool IsValidPayformDetails(HisTransactionBillTwoBookSDO data)
        {
            if (!this.ShouldProcessPayformDetails(data))
            {
                return true;
            }

            decimal payAmount = data.RecieptPayAmount + data.InvoicePayAmount;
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
        /// Luu chi tiet tung hinh thuc thanh toan vao HIS_TRANSACTION_PAYFORM, gan voi giao dich chinh
        /// (uu tien giao dich bien lai - Reciept, neu khong co lay giao dich hoa don - Invoice).
        /// Voi moi hinh thuc co SurchargeAmount > 0 va co BankId: tra cuu HIS_PAY_FORM_BANK_FEE
        /// de lay FEE_NAME, luu snapshot vao SURCHARGE_NAME.
        /// </summary>
        private void ProcessPayformDetails(HisTransactionBillTwoBookSDO data)
        {
            if (!this.ShouldProcessPayformDetails(data))
            {
                return;
            }
            HIS_TRANSACTION primary = this.recentRecieptTransaction ?? this.recentInvoiceTransaction;
            if (primary == null)
            {
                return;
            }

            List<HIS_TRANSACTION_PAYFORM> payforms = new List<HIS_TRANSACTION_PAYFORM>();
            foreach (var item in data.PayformDetails)
            {
                HIS_TRANSACTION_PAYFORM payform = new HIS_TRANSACTION_PAYFORM();
                payform.TRANSACTION_ID = primary.ID;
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
                this.hisTransactionAutoRepayCreate.RollbackData();
                this.hisSereServBillCreate.RollbackData();
                this.hisTransactionCreate.RollbackData();
                if (this.hisTransactionDiscountCreate != null) this.hisTransactionDiscountCreate.RollbackData();
                if (this.hisTransactionDiscountUpdate != null) this.hisTransactionDiscountUpdate.RollbackData();
                if (this.hisTransactionPayformCreate != null) this.hisTransactionPayformCreate.RollbackData();
                this.RollbackTreatment();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private void RollbackTreatment()
        {
            if (this.recentTreatment != null && this.updateIsCreating)
            {
                if (!DAOWorker.SqlDAO.Execute("UPDATE HIS_TREATMENT SET IS_CREATING_TRANSACTION = NULL, PERMISION_UPDATE = 'IS_CREATING_TRANSACTION' WHERE ID = :param1", this.recentTreatment.ID))
                {
                    LogSystem.Error("Update IsCreating cho HisTreatment that bai");
                }
            }
        }
    }
}
