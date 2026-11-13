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
using MOS.MANAGER.HisFinancePeriod;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisPatient.UpdateInfo;
using MOS.MANAGER.HisPatientBankAccount;
using MOS.MANAGER.HisPayForm;
using MOS.MANAGER.HisPayFormBankFee;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisTransactionDiscount;
using MOS.MANAGER.HisTransactionPayform;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatment.Lock;
using MOS.MANAGER.Token;
using MOS.SDO;
using MOS.UTILITY;
using System;
using MOS.MANAGER.HisFundAllocation;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace MOS.MANAGER.HisTransaction.Bill
{
    partial class HisTransactionBillCreate : BusinessBase
    {
        private const decimal DISCOUNT_DIFF_TOLERANCE = 0.001m;

        private HisTransactionCreate hisTransactionCreate;
        private HisSereServBillCreate hisSereServBillCreate;
        private HisTreatmentLock hisTreatmentLock;
        private HisPatientUpdateInfo hisPatientUpdate;
        private HisTransactionCreate hisTransactionAutoRepayCreate;
        private HisTransactionCreate hisTransactionAutoDepositCreate;
        private HisTransactionDiscountCreate hisTransactionDiscountCreate;
        private HisTransactionDiscountUpdate hisTransactionDiscountUpdate;
        private HisTransactionPayformCreate hisTransactionPayformCreate;

        private HIS_TRANSACTION recentHisTransaction;
        private HIS_TRANSACTION recentRepayTransaction;
        private long? fundAllocationId;
        private HIS_TRANSACTION recentDepositTransaction;

        private bool updateIsCreating = false;
        private HIS_TREATMENT recentTreatment = null;

        internal HisTransactionBillCreate(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTransactionCreate = new HisTransactionCreate(param);
            this.hisSereServBillCreate = new HisSereServBillCreate(param);
            this.hisTreatmentLock = new HisTreatmentLock(param);
            this.hisPatientUpdate = new HisPatientUpdateInfo(param);
            this.hisTransactionAutoRepayCreate = new HisTransactionCreate(param);
            this.hisTransactionAutoDepositCreate = new HisTransactionCreate(param);
            this.hisTransactionDiscountCreate = new HisTransactionDiscountCreate(param);
            this.hisTransactionDiscountUpdate = new HisTransactionDiscountUpdate(param);
            this.hisTransactionPayformCreate = new HisTransactionPayformCreate(param);
        }

        public bool CreateBill(HisTransactionBillSDO data, ref HisTransactionBillResultSDO resultData, bool isAuthorized = false, long? cashierRoomId = null)
        {
            bool result = false;
            try
            {
                WorkPlaceSDO workPlace = null;
                V_HIS_ACCOUNT_BOOK hisAccountBook = null;
                V_HIS_ACCOUNT_BOOK depositAccountBook = null;
                HIS_TREATMENT treatment = null;
                HIS_TRANSACTION originalTransaction = null;
                List<HIS_SERE_SERV> sereServs = null;
                HIS_CARD card = null;

                decimal exemption = 0;
                decimal fundPaidTotal = 0;
                decimal? transferAmount = null;
                this.SetServerTime(data);
                HisTransactionBillCheck checker = new HisTransactionBillCheck(param);
                HisTransactionCheck transactionChecker = new HisTransactionCheck(param);
                bool valid = true;
                valid = valid && IsNotNull(data);

                valid = valid && checker.Run(data, true, ref workPlace, ref hisAccountBook, ref treatment, ref sereServs, ref originalTransaction, ref exemption, ref fundPaidTotal, ref transferAmount, cashierRoomId);
                valid = valid && checker.IsValidCardTransaction(data, treatment, ref card);
                if (data.DepositAccountBookId.HasValue)
                {
                    valid = valid && transactionChecker.IsUnlockAccountBook(data.DepositAccountBookId.Value, ref depositAccountBook);//Sổ tạm ứng không bị khóa
                    valid = valid && transactionChecker.IsValidNumOrder(data.DepositNumOrder, depositAccountBook);//Số hóa đơn tạm ứng(DepositNumOrder) không bị trùng
                }
                valid = valid && this.IsValidTransactionDiscountAmount(data.Transaction, data.HisTransactionDiscounts);
                valid = valid && this.IsValidPayformDetails(data);
                valid = valid && new HisFundAllocationBillCheck(param).Run(treatment, data.Transaction != null ? new List<HIS_TRANSACTION> { data.Transaction } : null, ref this.fundAllocationId);
                if (valid)
                {
                    //Khi bat config MULTI_PAYFORM va co danh sach hinh thuc: hinh thuc chinh = hinh thuc dau tien
                    if (this.ShouldProcessPayformDetails(data))
                    {
                        data.PayFormId = data.PayformDetails.First().PayFormId;
                    }

                    List<HIS_SERE_SERV_BILL> sereServBills = null;

                    //Co giao dich (thanh toan hoac hoan ung) hay khong
                    bool hasTransaction = data.Transaction != null || data.RepayAmount.HasValue;

                    if (hasTransaction)
                    {
                        //Neu co thong tin giao dich thanh toan
                        if (data.Transaction != null)
                        {
                            if (workPlace.CashierRoomId.HasValue)
                            {
                                data.Transaction.CASHIER_ROOM_ID = workPlace.CashierRoomId.Value;
                            }
                            if (!data.Transaction.BANK_ID.HasValue && workPlace.BankId.HasValue)
                            {
                                data.Transaction.BANK_ID = workPlace.BankId.Value;
                            }
                            data.Transaction.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT;
                        }
                        //Giao dịch thanh toán hiện tại bệnh nhân cần phải nộp thêm tiền
                        decimal amountToBePaid = data.Transaction.AMOUNT - CommonUtil.NVL(data.Transaction.KC_AMOUNT) - CommonUtil.NVL(data.Transaction.EXEMPTION) - fundPaidTotal;

                        //Cap nhat ho so ve trang thai "dang giao dich" de khoa khong cho phep nguoi khac thuc hien giao dich vao ho so nay
                        this.UpdateIsCreatingTransaction(treatment, true);
                        this.ProcessAutoDeposit(data, workPlace, treatment, card, amountToBePaid);//tự động tạo giao dịch tạm ứng
                        this.ProcessTransactionBill(data, hisAccountBook, treatment, sereServs, card, exemption, fundPaidTotal, transferAmount, isAuthorized, originalTransaction, amountToBePaid);
                        this.ProcessPayformDetails(data);
                        this.ProcessTransactionDiscounts(data.HisTransactionDiscounts);
                        this.ProcessSereServBill(data, sereServs, ref sereServBills);
                        this.ProcessPatient(data, treatment);
                        this.ProcessAutoRepay(data, workPlace, treatment, card);//tự động tạo giao dịch hoàn ứng

                        //Cap nhat lai ho so ve trang thai ko giao dich
                        this.UpdateIsCreatingTransaction(treatment, false);
                    }

                    //Xu ly tu dong khoa ho so
                    this.ProcessAutoLock(data, treatment);

                    this.PassResult(sereServBills, ref resultData);
                    result = true;

                    new EventLogGenerator(LibraryEventLog.EventLog.Enum.HisTransaction_TaoGiaoDichThanhToan, this.recentHisTransaction.AMOUNT).TreatmentCode(treatment.TREATMENT_CODE).TransactionCode(this.recentHisTransaction.TRANSACTION_CODE).Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                this.RollbackData();
                result = false;
            }

            return result;
        }

        private void UpdateIsCreatingTransaction(HIS_TREATMENT treatment, bool isCreate)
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

        private void ProcessPatient(HisTransactionBillSDO data, HIS_TREATMENT treatment)
        {
            if (data.Transaction != null && treatment != null &&
                (!string.IsNullOrWhiteSpace(data.Transaction.BUYER_TAX_CODE)
                || !string.IsNullOrWhiteSpace(data.Transaction.BUYER_ACCOUNT_NUMBER)
                || !string.IsNullOrWhiteSpace(data.Transaction.BUYER_ORGANIZATION)))
            {
                HIS_PATIENT patient = new HisPatientGet().GetById(treatment.PATIENT_ID);
                Mapper.CreateMap<HIS_PATIENT, HIS_PATIENT>();

                HIS_PATIENT old = Mapper.Map<HIS_PATIENT>(patient);

                if (!string.IsNullOrWhiteSpace(data.Transaction.BUYER_TAX_CODE))
                {
                    patient.TAX_CODE = data.Transaction.BUYER_TAX_CODE;
                }
                if (!string.IsNullOrWhiteSpace(data.Transaction.BUYER_ACCOUNT_NUMBER))
                {
                    patient.ACCOUNT_NUMBER = data.Transaction.BUYER_ACCOUNT_NUMBER;
                }
                if (!string.IsNullOrWhiteSpace(data.Transaction.BUYER_ORGANIZATION))
                {
                    patient.WORK_PLACE = data.Transaction.BUYER_ORGANIZATION;
                }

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

        private void ProcessTransactionBill(HisTransactionBillSDO data, V_HIS_ACCOUNT_BOOK hisAccountBook, HIS_TREATMENT treatment, List<HIS_SERE_SERV> sereServs, HIS_CARD card, decimal exemption, decimal fundPaidTotal, decimal? transferAmount, bool isAuthorized, HIS_TRANSACTION originalTransaction, decimal amountToBePaid)
        {
            data.Transaction.BILL_TYPE_ID = hisAccountBook.BILL_TYPE_ID;
            if (fundPaidTotal > 0)
            {
                data.Transaction.TDL_BILL_FUND_AMOUNT = fundPaidTotal;
            }
            if (this.recentDepositTransaction != null)
            {
                data.Transaction.KC_AMOUNT = ((transferAmount ?? 0) + this.recentDepositTransaction.AMOUNT);
                data.Transaction.RELATE_TRANSACTION_ID = this.recentDepositTransaction.ID;
            }
            else
            {
                data.Transaction.KC_AMOUNT = transferAmount;
            }
            data.Transaction.SALE_TYPE_ID = null;
            data.Transaction.SERE_SERV_AMOUNT = data.Transaction.AMOUNT;
            data.Transaction.PAY_FORM_ID = data.PayFormId;
            data.Transaction.TRANSACTION_TIME = data.TransactionTime;


            //Chi trong truong hop thanh toan the moi gan thong tin giao dich de tranh gan nham ma giao dich cua giao dich 
            //hoan ung (trong truong hop thanh toan tu dong hoan ung)
            if (data.Transaction.PAY_FORM_ID == IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__THE)
            {
                string tigTransactionCode = null;
                if ((data.Transaction.AMOUNT - (data.Transaction.KC_AMOUNT ?? 0) - (data.Transaction.EXEMPTION ?? 0) - (data.Transaction.TDL_BILL_FUND_AMOUNT ?? 0)) != 0)
                {
                    tigTransactionCode = data.TigTransactionCode;
                }
                HisTransactionUtil.SetEpaymentInfo(data.Transaction, card, tigTransactionCode, data.TigTransactionTime);
            }

            List<HIS_TRANSACTION> previous = null;
            HisTransactionUtil.SetTreatmentFeeInfo(data.Transaction, ref previous);
            HisTransactionUtil.SetTransactionInfo(data.Transaction, treatment, previous, sereServs);

            // Cap nhat thong tin giao dich goc
            if (originalTransaction != null)
            {
                data.Transaction.REPLACE_REASON = data.ReplaceReason;
                data.Transaction.REPLACE_TIME = Inventec.Common.DateTime.Get.Now();
                data.Transaction.ORIGINAL_TRANSACTION_ID = originalTransaction.ID;
                data.Transaction.TDL_ORIGINAL_EI_NUM_ORDER = originalTransaction.EINVOICE_NUM_ORDER;
                data.Transaction.TDL_ORIGINAL_EI_TIME = originalTransaction.EINVOICE_TIME;
                data.Transaction.TDL_ORIGINAL_EI_CODE = originalTransaction.INVOICE_CODE;
                data.Transaction.TDL_ORIGINAL_TRAN_CODE = originalTransaction.TRANSACTION_CODE;
            }
            
            if (data.Transaction.ACCOUNT_BOOK_ID > 0)
            {
                HisAccountBookGet getAccountBook = new HisAccountBookGet(param);
                V_HIS_ACCOUNT_BOOK accountBook = getAccountBook.GetViewById(data.Transaction.ACCOUNT_BOOK_ID);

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
                    data.Transaction.INVOICE_LOOKUP_CODE = invoiceLookupCode;

                    Inventec.Common.Logging.LogSystem.Info(string.Format("[EINVOICE_LOOKUP] SeedCode={0}, LookupCode={1}", seedCode, invoiceLookupCode));
                }
            }
            data.Transaction.FUND_ALLOCATION_ID = this.fundAllocationId;
            if (!this.hisTransactionCreate.Create(data.Transaction, treatment, isAuthorized))
            {
                throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
            }
            this.recentHisTransaction = data.Transaction;
        }

        private void ProcessSereServBill(HisTransactionBillSDO data, List<HIS_SERE_SERV> sereServs, ref List<HIS_SERE_SERV_BILL> sereServBills)
        {
            if (IsNotNullOrEmpty(data.SereServBills) && this.recentHisTransaction.TREATMENT_ID.HasValue)
            {
                data.SereServBills.ForEach(o =>
                {
                    o.BILL_ID = this.recentHisTransaction.ID;
                    o.TDL_BILL_TYPE_ID = this.recentHisTransaction.BILL_TYPE_ID;
                    o.TDL_TREATMENT_ID = this.recentHisTransaction.TREATMENT_ID.Value;
                    HisSereServBillUtil.SetTdl(o, sereServs.FirstOrDefault(f => f.ID == o.SERE_SERV_ID));
                });
                if (!this.hisSereServBillCreate.CreateList(data.SereServBills))
                {
                    throw new Exception("Cap nhat thong tin BILL_ID cho yeu cau dich vu (His_Sere_Serv) that bai. Du lieu se bi rollback");
                }
                sereServBills = data.SereServBills;
            }
        }

        private void ProcessAutoRepay(HisTransactionBillSDO data, WorkPlaceSDO workPlace, HIS_TREATMENT treatment, HIS_CARD card)
        {
            if (treatment == null)
            {
                return;
            }

            if (data.IsAutoRepay && data.RepayAmount.HasValue)
            {
                HIS_TRANSACTION repayTransaction = new HIS_TRANSACTION();
                repayTransaction.ACCOUNT_BOOK_ID = data.RepayAccountBookId.Value;
                repayTransaction.NUM_ORDER = (data.RepayNumOrder ?? 0);
                repayTransaction.AMOUNT = data.RepayAmount.Value;
                repayTransaction.CASHIER_ROOM_ID = workPlace.CashierRoomId.Value;
                repayTransaction.PAY_FORM_ID = data.PayFormId;
                if (data.RepayPatientBankAccountId.HasValue)
                {
                    repayTransaction.PATIENT_BANK_ACCOUNT_ID = data.RepayPatientBankAccountId;
                    repayTransaction.PAY_FORM_ID = IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__CK;
                }
                if (repayTransaction.PAY_FORM_ID == IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__THE)
                {
                    HisTransactionUtil.SetEpaymentInfo(repayTransaction, card, data.TigTransactionCode, data.TigTransactionTime);
                }
                repayTransaction.TRANSACTION_TIME = data.TransactionTime;
                repayTransaction.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU;
                repayTransaction.TREATMENT_ID = treatment.ID;

                if (recentHisTransaction != null)
                {
                    repayTransaction.CASHIER_LOGINNAME = recentHisTransaction.CASHIER_LOGINNAME;
                    repayTransaction.CASHIER_USERNAME = recentHisTransaction.CASHIER_USERNAME;
                }
                else
                {
                    repayTransaction.CASHIER_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                    repayTransaction.CASHIER_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                }
                repayTransaction.RELATE_TRANSACTION_ID = data.Transaction.ID;

                repayTransaction.FUND_ALLOCATION_ID = this.fundAllocationId;
                HisTransactionUtil.SetTreatmentFeeInfo(repayTransaction);               
                if (!this.hisTransactionAutoRepayCreate.Create(repayTransaction, treatment))
                {
                    throw new Exception("hisTransactionAutoRepayCreate. Ket thuc nghiep vu");
                }
                this.recentRepayTransaction = repayTransaction;

                //tien trinh goi api tao lenh chuyen tien voi trang thai cho duyet
                this.IntegrateThreadDomesticPaymentInit(repayTransaction);
            }
        }
        
        private void ProcessAutoDeposit(HisTransactionBillSDO data, WorkPlaceSDO workPlace, HIS_TREATMENT treatment, HIS_CARD card, decimal amountToBePaid)
        {
            if (treatment == null)
            {
                return;
            }
            bool validCheck = true;


            if (treatment.IS_PAUSE == Constant.IS_TRUE && amountToBePaid > 0 && data.DepositAccountBookId.HasValue && validCheck)
            {
                HIS_TRANSACTION depositTransaction = new HIS_TRANSACTION();
                depositTransaction.ACCOUNT_BOOK_ID = data.DepositAccountBookId.Value;
                depositTransaction.NUM_ORDER = (data.DepositNumOrder ?? 0);
                depositTransaction.AMOUNT = amountToBePaid;
                depositTransaction.CASHIER_ROOM_ID = workPlace.CashierRoomId.Value;
                depositTransaction.PAY_FORM_ID = data.PayFormId;
                if (depositTransaction.PAY_FORM_ID == IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__THE)
                {
                    HisTransactionUtil.SetEpaymentInfo(depositTransaction, card, data.TigTransactionCode, data.TigTransactionTime);
                }
                depositTransaction.TRANSACTION_TIME = data.TransactionTime;
                depositTransaction.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU;
                depositTransaction.TREATMENT_ID = treatment.ID;

                HisTransactionUtil.SetTreatmentFeeInfo(depositTransaction);

                if (!this.hisTransactionAutoDepositCreate.Create(depositTransaction, treatment))
                {
                    throw new Exception("hisTransactionAutoDepositCreate. Ket thuc nghiep vu");
                }
                this.recentDepositTransaction = depositTransaction;
            }
        }

        private void ProcessAutoLock(HisTransactionBillSDO data, HIS_TREATMENT treatment)
        {
            //Neu co cau hinh tu dong khoa sau khi thanh toan
            //Hoac co nghiep vu xu ly khi tao giao dich nhung khong co thong tin thanh toan thi deu xu ly de khoa ho so
            if ((HisTreatmentCFG.AUTO_LOCK_AFTER_BILL && data.Transaction != null && data.Transaction.TREATMENT_ID.HasValue)
                || (HisTransactionCFG.IS_ALLOW_PROCESS_WITH_NO_TRANSACTION && data.Transaction == null && !IsNotNullOrEmpty(data.SereServBills) && data.TreatmentId.HasValue))
            {
                //Neu benh nhan da ket thuc dieu tri va chua duyet khoa tai chinh
                if (treatment != null && treatment.IS_PAUSE == MOS.UTILITY.Constant.IS_TRUE
                    && treatment.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                {
                    bool isPaid = false;

                    //Chi kiem tra so tien can thanh toan trong truong hop ko co nghiep vu tu dong hoan ung nham toi uu hieu nang
                    //vi neu xay ra nghiep vu hoan ung thi dong nghia voi viec tat ca da duoc thanh toan het
                    if (data.IsAutoRepay && data.RepayAmount.HasValue)
                    {
                        isPaid = true;
                    }
                    else
                    {
                        V_HIS_TREATMENT_FEE_1 treatmentFee = new HisTreatmentGet(param).GetFeeView1ById(treatment.ID);
                        //So tien can thu them
                        decimal? unpaid = new HisTreatmentGet().GetUnpaid(treatmentFee);
                        isPaid = unpaid <= Constant.PRICE_DIFFERENCE;
                    }

                    //Neu so tien can thu them = 0 thi tu dong duyet khoa
                    if (isPaid)
                    {
                        HIS_TREATMENT outTreat = new HIS_TREATMENT();

                        HisTreatmentLockSDO sdo = new HisTreatmentLockSDO();
                        sdo.RequestRoomId = data.RequestRoomId;

                        //Trong truong hop co cau hinh lay gio duyet khoa vien phi theo gio ra vien trong truong hop tu dong
                        if (HisTreatmentCFG.IS_USING_OUT_TIME_FOR_FEE_LOCK_TIME_IN_CASE_OF_AUTO
                            && treatment.OUT_TIME.HasValue)
                        {
                            sdo.FeeLockTime = treatment.OUT_TIME.Value;
                        }
                        else
                        {
                            sdo.FeeLockTime = Inventec.Common.DateTime.Get.Now().Value;
                        }

                        sdo.TreatmentId = treatment.ID;
                        if (!this.hisTreatmentLock.Run(sdo, ref outTreat))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisBill_KhongTuDongDuyetHoSoVienPhi);
                            LogSystem.Warn("Tu dong duyet khoa ho so dieu tri that bai. Treatment_id: " + data.TreatmentId);
                        }
                    }
                }
            }
        }

        private void PassResult(List<HIS_SERE_SERV_BILL> sereServBills, ref HisTransactionBillResultSDO resultData)
        {
            resultData = new HisTransactionBillResultSDO();
            resultData.SereServBills = sereServBills;

            if (this.recentDepositTransaction != null)
            {
                resultData.TransactionDeposit = new HisTransactionGet(param).GetViewById(this.recentDepositTransaction.ID);
            }
            if (this.recentHisTransaction != null)
            {
                resultData.TransactionBill = new HisTransactionGet(param).GetViewById(this.recentHisTransaction.ID);
            }
            if (this.recentRepayTransaction != null)
            {
                resultData.TransactionRepay = new HisTransactionGet(param).GetViewById(this.recentRepayTransaction.ID);
            }
        }

        /// <summary>
        /// Xu ly de gan cac thong tin thoi gian theo gio server
        /// </summary>
        /// <param name="data"></param>
        private void SetServerTime(HisTransactionBillSDO data)
        {
            //Neu cau hinh su dung gio server thi gan lai theo gio server cac du lieu thoi gian truyen len
            if (SystemCFG.IS_USING_SERVER_TIME && data != null)
            {
                long now = Inventec.Common.DateTime.Get.Now().Value;
                if (data.Transaction != null)
                {
                    data.Transaction.TRANSACTION_TIME = now;
                }
            }
        }

        //Tien trinh tao lenh chuyen tien voi trang thai cho duyet
        private void IntegrateThreadDomesticPaymentInit(HIS_TRANSACTION repayTransaction)
        {
            try
            {
                HIS_TRANSACTION threadData = new HIS_TRANSACTION();
                threadData = repayTransaction;
                Thread thread = new Thread(new ParameterizedThreadStart(this.ProcessSendingIntegration));
                thread.Priority = ThreadPriority.Normal;
                thread.Start(threadData);
            }
            catch (Exception ex)
            {
                LogSystem.Error("Khoi tao tien trinh gui thong tin nhap vien sang HMS", ex);
            }
        }

        private void ProcessSendingIntegration(object threadData)
        {
            try
            {
                HIS_TRANSACTION repayTransaction = (HIS_TRANSACTION)threadData;
                //xu ly lay luong nghiep vu
                if (!repayTransaction.PATIENT_BANK_ACCOUNT_ID.HasValue || !repayTransaction.TREATMENT_ID.HasValue)
                {
                    LogSystem.Info("Khong khoi tao tien trinh tao lenh chuyen tien voi trang thai cho duyet do khong co PATIENT_BANK_ACCOUNT_ID hoac ID ho so trong HIS_TRANSACTION: TRANSACTION_CODE = " + repayTransaction.TRANSACTION_CODE);
                    return;
                }
                HisPatientBankAccountViewFilterQuery filter = new HisPatientBankAccountViewFilterQuery();
                filter.ID = repayTransaction.PATIENT_BANK_ACCOUNT_ID.Value;
                List<V_HIS_PATIENT_BANK_ACCOUNT> lstPatientBankAccount = new HisPatientBankAccountGet().GetView(filter);
                if (!IsNotNullOrEmpty(lstPatientBankAccount))
                {
                    LogSystem.Info("Thong tin tai khoan benh nhan khong dung PATIENT_BANK_ACCOUNT_ID trong HIS_TRANSACTION: TRANSACTION_CODE = " + repayTransaction.TRANSACTION_CODE);
                    return;
                }
                LogSystem.Info("khoi tao tien trinh tao lenh chuyen tien voi trang thai cho duyet");
                V_HIS_PATIENT_BANK_ACCOUNT patientBankAccount = lstPatientBankAccount.FirstOrDefault();
                HIS_TREATMENT treatment = new HisTreatmentGet().GetById(repayTransaction.TREATMENT_ID.Value);
                if (treatment == null)
                {
                    LogSystem.Info("Thong tin ho so benh nhan khong dung trong HIS_TRANSACTION: TRANSACTION_CODE = " + repayTransaction.TRANSACTION_CODE);
                    return;
                }
                //Nếu hồ sơ chưa kết thúc điều trị thì thông tin tài khoản chi trả lấy từ thông tin phòng thu ngân tạo giao dịch(CASHIER_ROOM_ID trong HIS_TRANSACTION)
                //Nếu hồ sơ đã kết thúc điều trị thì thông tin tài khoản chi trả lấy từ thông tin phòng kết thúc điều trị(END_ROOM_ID trong HIS_TREATMENT)
                V_HIS_ROOM room = null;
                if (treatment.IS_PAUSE != Constant.IS_TRUE)
                {
                    room = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == repayTransaction.CASHIER_ROOM_ID);
                }
                else
                {
                    if (treatment.END_ROOM_ID.HasValue)
                    {
                        room = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == treatment.END_ROOM_ID);
                    }
                }
                if (room == null)
                {
                    LogSystem.Info("Khong lay duoc thong tin phong, neu ho so chua ket thuc dieu tri thi thong tin tai khoan chi tra lay tu thong tin phong thu ngan tao giao dich, neu ho so da ket thuc dieu tri thi thong tin tai khoan chi tra lay tu thong tin phong ket thuc dieu tri: TRANSACTION_CODE = " + repayTransaction.TRANSACTION_CODE + "TREATMENT_CODE = " + treatment.TREATMENT_CODE);
                    return;
                }
                if (string.IsNullOrWhiteSpace(room.PAYER_ACCOUNT))
                {
                    LogSystem.Info("Phong khong duoc thiet lap tai khoan ROOM_CODE = " + room.ROOM_CODE);
                    return;
                }
                HisTransReqCFG.ConfigBIDVInfo configBIDVInfo = MOS.MANAGER.Config.HisTransReqCFG.CONFIG_BIDV_INFO;
                if (!IsNotNull(configBIDVInfo) ||
                    (string.IsNullOrWhiteSpace(configBIDVInfo.MerchantCode) ||
                    string.IsNullOrWhiteSpace(configBIDVInfo.TerminalLabel) ||
                    string.IsNullOrWhiteSpace(configBIDVInfo.Channel)))
                {
                    Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                    return;
                }

                //DomesticPaymentBody body = new DomesticPaymentBody();
                //body.AppAcct = room.PAYER_ACCOUNT;
                //body.BenAcct = patientBankAccount.PAYEE_ACCOUNT_NUMBER;
                //body.BenAcctName = patientBankAccount.PAYEE_NAME;
                //body.BenBankCode = patientBankAccount.PAYEE_BANK_CODE;
                //body.BenBankName = patientBankAccount.PAYEE_BANK_NAME;
                //body.Amount = repayTransaction.AMOUNT;
                //body.Remark = "";
                //body.Ref = "";
                //body.EffDate = DateTime.Now.ToString("yyyyMMdd");
                //DomesticPaymentResponse response = new DomesticPaymentResponse();
                //OpenCommonRequest<DomesticPaymentBody> data = new OpenCommonRequest<DomesticPaymentBody>();
                //data.body = body;
                //BIDVProcessor processor = new BIDVProcessor(new CommonParam());

                //if (!processor.DomesticPayment(data, configBIDVInfo, ref response))
                //{
                //    Inventec.Common.Logging.LogSystem.Error("Yeu cau hoan tien that bai");
                //    return;
                //}

                //if (string.IsNullOrWhiteSpace(response.PaymentID))
                //{
                //    Inventec.Common.Logging.LogSystem.Error("Khong co thong tin ID dinh danh yeu cau hoan tien tra ve");
                //    return;
                //}
                //Lưu thông tin ID định danh giao dịch vào BANK_TRANSACTION_CODE trong giao dịch hoàn ứng.
                //Thực hiện khóa giao dịch hoàn ứng.(IS_ACTIVE = 0)
                //repayTransaction.BANK_TRANSACTION_CODE = response.PaymentID;
                //repayTransaction.IS_ACTIVE = Constant.IS_FALSE;
                //HisTransactionUpdate hisTransactionRepayUpdate = new HisTransactionUpdate(param);
                //if (!hisTransactionRepayUpdate.Update(repayTransaction))
                //{
                //    Inventec.Common.Logging.LogSystem.Error("Update thonng tin hoan ung that bai");
                //    return;
                //}
            }
            catch (Exception)
            {

                throw;
            }
        }

        /// <summary>
        /// Kiem tra tong DISCOUNT cua List<HIS_TRANSACTION_DISCOUNT> khong vuot qua EXEMPTION cua HIS_TRANSACTION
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
                LogSystem.Warn("Tong DISCOUNT cua HIS_TRANSACTION_DISCOUNT vuot qua EXEMPTION cua HIS_TRANSACTION."
                    + Inventec.Common.Logging.LogUtil.TraceData("sumDiscount", sumDiscount)
                    + Inventec.Common.Logging.LogUtil.TraceData("exemption", exemption));
                return false;
            }
            return true;
        }

        /// <summary>
        /// Tach List<HIS_TRANSACTION_DISCOUNT> thanh 2: co ID -> update; ID = 0/null -> create
        /// </summary>
        private void ProcessTransactionDiscounts(List<HIS_TRANSACTION_DISCOUNT> discounts)
        {
            if (discounts == null || discounts.Count == 0 || this.recentHisTransaction == null)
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
                    d.TRANSACTION_ID = this.recentHisTransaction.ID;
                    if (d.TREATMENT_ID <= 0 && this.recentHisTransaction.TREATMENT_ID.HasValue)
                    {
                        d.TREATMENT_ID = this.recentHisTransaction.TREATMENT_ID.Value;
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
        private bool ShouldProcessPayformDetails(HisTransactionBillSDO data)
        {
            return HisTransactionCFG.IS_MULTI_PAYFORM && data != null && IsNotNullOrEmpty(data.PayformDetails);
        }


        /// <summary>
        /// Validate danh sach hinh thuc thanh toan (chi khi config MULTI_PAYFORM bat va co danh sach):
        /// - Tong thanh tien (TotalAmount) >= so tien phai thu (PayAmount)
        /// - Moi PayFormId ton tai va dang hoat dong
        /// </summary>
        private bool IsValidPayformDetails(HisTransactionBillSDO data)
        {
            if (!this.ShouldProcessPayformDetails(data))
            {
                return true;
            }

            decimal sumTotalAmount = data.PayformDetails.Sum(o => o.TotalAmount);
            if (sumTotalAmount < data.PayAmount)
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_TongThanhTienChuaDuSoTienPhaiThu);
                LogSystem.Warn(String.Format("Tong thanh tien chua du so tien phai thu. Sum = {0}, PayAmount = {1}", sumTotalAmount, data.PayAmount));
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
        private void ProcessPayformDetails(HisTransactionBillSDO data)
        {
            if (!this.ShouldProcessPayformDetails(data) || this.recentHisTransaction == null)
            {
                return;
            }

            List<HIS_TRANSACTION_PAYFORM> payforms = new List<HIS_TRANSACTION_PAYFORM>();
            foreach (var item in data.PayformDetails)
            {
                HIS_TRANSACTION_PAYFORM payform = new HIS_TRANSACTION_PAYFORM();
                payform.TRANSACTION_ID = this.recentHisTransaction.ID;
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

        internal void RollbackData()
        {
            if (this.hisTransactionAutoRepayCreate != null) this.hisTransactionAutoRepayCreate.RollbackData();
            if (this.hisTransactionAutoDepositCreate != null) this.hisTransactionAutoDepositCreate.RollbackData();
            if (this.hisSereServBillCreate != null) this.hisSereServBillCreate.RollbackData();
            if (this.hisTransactionCreate != null) this.hisTransactionCreate.RollbackData();
            if (this.hisTransactionDiscountCreate != null) this.hisTransactionDiscountCreate.RollbackData();
            if (this.hisTransactionDiscountUpdate != null) this.hisTransactionDiscountUpdate.RollbackData();
            if (this.hisTransactionPayformCreate != null) this.hisTransactionPayformCreate.RollbackData();
            this.RollbackTreatment();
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
