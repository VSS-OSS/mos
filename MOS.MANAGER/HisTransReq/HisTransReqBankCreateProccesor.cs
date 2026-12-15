using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisSeseTransReq;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.HisTransReq.LPBank;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatment.Lock;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq
{
    class HisTransReqBankCreateProccesor : BusinessBase
    {
        private HisTransactionCreate hisTransactionCreate;
        private HisTransReqUpdate hisTransReqUpdate;
        private HisSereServBillCreate hisSereServBillCreate;
        private HisSereServDepositCreate hisSereServDepositCreate;
        private HisDepositReqUpdate hisDepositReqUpdate;
        private HisTreatmentLock hisTreatmentLock;
        private CreateByOutStockPres.OutStockPresSettleProcessor outStockPresSettleProcessor;

        private List<HIS_TRANSACTION> recentTransactions = new List<HIS_TRANSACTION>();
        private List<HIS_TRANS_REQ> recentTransReqs = new List<HIS_TRANS_REQ>();

        /// <summary>
        /// Thong bao cua loi lam Run() that bai. Chi de ben goi ghi lai nguyen nhan cho nguoi
        /// van hanh doc (TKT-63); khong doi hanh vi cu cua bat ky ngan hang nao.
        /// </summary>
        internal string LastErrorMessage { get; private set; }

        /// <summary>
        /// Danh sach bien lai vua lap, chi de ben goi lay ma bien lai tra lai cho ngan hang
        /// (TKT-63). Chi doc, khong doi hanh vi cu cua bat ky ngan hang nao.
        /// </summary>
        internal List<HIS_TRANSACTION> RecentTransactions { get { return this.recentTransactions; } }

        internal HisTransReqBankCreateProccesor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTransactionCreate = new HisTransactionCreate(param);
            this.hisTransReqUpdate = new HisTransReqUpdate(param);
            this.hisSereServBillCreate = new HisSereServBillCreate(param);
            this.hisSereServDepositCreate = new HisSereServDepositCreate(param);
            this.hisDepositReqUpdate = new HisDepositReqUpdate(param);
            this.hisTreatmentLock = new HisTreatmentLock(param);
            this.outStockPresSettleProcessor = new CreateByOutStockPres.OutStockPresSettleProcessor(param);
        }

        internal bool Run(HIS_TRANS_REQ raw, List<HIS_SESE_TRANS_REQ> listSeseTransReq, V_HIS_ROOM requestRoom, List<HIS_SERE_SERV> sereServ, HIS_DEPOSIT_REQ depositReq, List<HIS_TRANSACTION> transactions, V_HIS_TREATMENT_FEE_1 treatmentFee, string bankTransactionCode = null, string bankTransactionTime = null)
        {
            bool result = false;
            try
            {
                //Don thuoc/vat tu mua ngoai: duyet phieu xuat ban co san cua don va ghi bien lai,
                //khong di duong ghi nhan theo dich vu vi nhom hang nay khong co ban ghi dich vu.
                //Dat o day - noi MOI ngan hang deu di qua - nen khong phu thuoc ngan hang nao.
                if (HisTransReqUtil.IsOutStockPresTransReq(raw))
                {
                    if (!this.outStockPresSettleProcessor.Run(raw, requestRoom, treatmentFee, bankTransactionCode, bankTransactionTime))
                    {
                        throw new Exception("Duyet phieu xuat ban va ghi bien lai cho don thuoc mua ngoai that bai.");
                    }
                    return true;
                }

                if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && IsNotNullOrEmpty(transactions))
                {
                    Dictionary<string, object> ps = new Dictionary<string, object>(); //bind IN-list qua SqlBind.AddIn (thay AddInClause)
                    string sql = "UPDATE HIS_TRANSACTION SET BANK_TRANSACTION_CODE = :" + SqlBind.AddP(ps, bankTransactionCode) + ", BANK_TRANSACTION_TIME = :" + SqlBind.AddP(ps, Inventec.Common.TypeConvert.Parse.ToInt64(bankTransactionTime)) + ", IS_ACTIVE = 1 WHERE " + SqlBind.AddIn(ps, "ID", transactions.Select(o => o.ID).ToList());
                    if (!DAOWorker.SqlDAO.Execute(sql, ps))
                    {
                        throw new Exception("Cap nhat thong tin cho bang HIS_TRANSACTION that bai");
                    }
                    this.recentTransactions.AddRange(transactions);
                    Inventec.Common.Logging.LogSystem.Info("Cap nhat thong tin BANK_TRANSACTION_CODE, BANK_TRANSACTION_TIME, IS_ACTIVE cho bang HIS_TRANSACTION thành công");
                }
                else
                {
                    ProcessTransaction(treatmentFee, raw, listSeseTransReq, requestRoom, bankTransactionCode, bankTransactionTime);
                    ProcessSereServDeposit(raw, sereServ, listSeseTransReq);
                    ProcessSereServBill(raw, sereServ);
                    ProcessDepositReq(raw, depositReq);
                }
                if (IsNotNullOrEmpty(this.recentTransactions) && this.recentTransactions.Any(o => o.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT && !o.SALE_TYPE_ID.HasValue))
                {
                    ProcessAutoLock(raw, treatmentFee, requestRoom);
                }
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.LastErrorMessage = ex.Message;
                param.HasException = true;
                this.Rollback();
                result = false;
            }

            return result;
        }

        /// <summary>
        /// So thu/phong thu ngan lay tu cau hinh QR_PAYMENT.BILL_INFO (thanh toan theo ho so) hoac QR_PAYMENT.DEPOSIT_INFO
        /// (theo dich vu, theo y lenh, tam ung). Thieu thi bao loi cau hinh ro rang thay vi NullReferenceException.
        /// </summary>
        private void VerifyQrPayInfo(HIS_TRANS_REQ raw)
        {
            string configKey = null;
            HisTransReqCFG.QrPayInfo payInfo = null;
            if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
            {
                configKey = "MOS.HIS_TRANSACTION.QR_PAYMENT.BILL_INFO";
                payInfo = HisTransReqCFG.QRPAYMENT_BILL_INFO;
            }
            else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE
                || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ
                || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT)
            {
                configKey = "MOS.HIS_TRANSACTION.QR_PAYMENT.DEPOSIT_INFO";
                payInfo = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO;
            }

            if (configKey != null && !HisTransReqCFG.IsValidQrPayInfo(payInfo))
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_CauHinhHeThongKhaiBaoKhongHopLe, configKey);
                throw new Exception(string.Format("Cau hinh {0} khong hop le hoac chua nap duoc vao bo nho MOS (AccountBook: {1}, CashierRoom: {2}). TRANS_REQ_CODE: {3}",
                    configKey,
                    payInfo != null && payInfo.AccountBook != null ? payInfo.AccountBook.ACCOUNT_BOOK_CODE : "null",
                    payInfo != null && payInfo.CashierRoom != null ? payInfo.CashierRoom.CASHIER_ROOM_CODE : "null",
                    raw.TRANS_REQ_CODE));
            }
        }

        private void ProcessSereServDeposit(HIS_TRANS_REQ raw, List<HIS_SERE_SERV> listSereServ_ForDeposit, List<HIS_SESE_TRANS_REQ> listSeseTransReq)
        {
            if (IsNotNullOrEmpty(this.recentTransactions) && IsNotNullOrEmpty(listSereServ_ForDeposit) && IsNotNullOrEmpty(listSeseTransReq))
            {
                List<HIS_SERE_SERV_DEPOSIT> sereServDeposits = new List<HIS_SERE_SERV_DEPOSIT>();

                HIS_TRANSACTION tran = this.recentTransactions.FirstOrDefault(o => o.TRANS_REQ_ID == raw.ID);

                if (!IsNotNull(tran)) return;

                if (tran.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU)
                {
                    foreach (HIS_SESE_TRANS_REQ item in listSeseTransReq)
                    {
                        HIS_SERE_SERV sereServ = listSereServ_ForDeposit.First(o => o.ID == item.SERE_SERV_ID);
                        HIS_SERE_SERV_DEPOSIT ssDeposit = new HIS_SERE_SERV_DEPOSIT();
                        ssDeposit.DEPOSIT_ID = tran.ID;
                        ssDeposit.AMOUNT = item.PRICE;
                        ssDeposit.SERE_SERV_ID = item.SERE_SERV_ID;
                        ssDeposit.IS_ACTIVE = HisTransReqCFG.QRPAYMENT_STATUS_OPTION == HisTransReqCFG.QrStatusOption.IS_ACTIVE_FALSE ? IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__FALSE : IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;
                        HisSereServDepositUtil.SetTdl(ssDeposit, sereServ);
                        sereServDeposits.Add(ssDeposit);
                    }
                }

                if (IsNotNullOrEmpty(sereServDeposits) && !this.hisSereServDepositCreate.CreateList(sereServDeposits))
                {
                    throw new Exception("hisSereServDepositCreate. Rollback du lieu. Ket thuc nghiep vu");
                }
            }
        }

        private void ProcessTransaction(V_HIS_TREATMENT_FEE_1 treatmentFee, HIS_TRANS_REQ raw, List<HIS_SESE_TRANS_REQ> listSeseTransReq, V_HIS_ROOM requestRoom, string bankTransactionCode, string bankTransactionTime)
        {
            this.VerifyQrPayInfo(raw);
            HIS_TREATMENT treatment = null;
            List<HIS_TRANSACTION> creates = new List<HIS_TRANSACTION>();

            HIS_TRANSACTION tran = new HIS_TRANSACTION();
            if (treatmentFee != null)
            {
                AutoMapper.Mapper.CreateMap<V_HIS_TREATMENT_FEE_1, HIS_TREATMENT>();
                treatment = AutoMapper.Mapper.Map<HIS_TREATMENT>(treatmentFee);

                tran.BUYER_ACCOUNT_NUMBER = treatmentFee.TDL_PATIENT_ACCOUNT_NUMBER;
                tran.BUYER_ADDRESS = treatmentFee.TDL_PATIENT_ADDRESS;
                tran.BUYER_NAME = treatmentFee.TDL_PATIENT_NAME;
                tran.BUYER_TAX_CODE = treatmentFee.TDL_PATIENT_TAX_CODE;
                tran.BUYER_ORGANIZATION = treatmentFee.TDL_PATIENT_WORK_PLACE ?? treatmentFee.TDL_PATIENT_WORK_PLACE_NAME;
                tran.BUYER_WORK_PLACE_ID = treatmentFee.TDL_PATIENT_WORK_PLACE_ID;
            }

            tran.PAY_FORM_ID = IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__QR;
            tran.TRANS_REQ_ID = raw.ID;
            tran.TRANSACTION_TIME = Inventec.Common.DateTime.Get.Now().Value;
            tran.TREATMENT_ID = raw.TREATMENT_ID;
            tran.IS_ACTIVE = HisTransReqCFG.QRPAYMENT_STATUS_OPTION == HisTransReqCFG.QrStatusOption.IS_ACTIVE_FALSE ? IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__FALSE : IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE;

            tran.BANK_TRANSACTION_CODE = bankTransactionCode;
            tran.BANK_TRANSACTION_TIME = Inventec.Common.TypeConvert.Parse.ToInt64(bankTransactionTime);

            if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
            {
                tran.AMOUNT = raw.AMOUNT;
                if (HisTransReqCFG.CREATE_PAYMENT_TRANSACTION)
                {
                    tran.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT;
                    tran.SERE_SERV_AMOUNT = tran.AMOUNT;
                    tran.TDL_SERE_SERV_DEPOSIT_COUNT = null;
                }
                else
                {
                    tran.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU;
                    tran.TDL_SERE_SERV_DEPOSIT_COUNT = listSeseTransReq != null ? listSeseTransReq.Count : 0;
                }
                tran.ACCOUNT_BOOK_ID = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook.ID;
                tran.BILL_TYPE_ID = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook.BILL_TYPE_ID;
                tran.CASHIER_LOGINNAME = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname;
                tran.CASHIER_USERNAME = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Username;
                tran.CASHIER_ROOM_ID = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.CashierRoom.ID;

            }
            else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT)
            {
                tran.AMOUNT = raw.AMOUNT;
                tran.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU;
                tran.ACCOUNT_BOOK_ID = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook.ID;
                tran.BILL_TYPE_ID = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook.BILL_TYPE_ID;
                tran.CASHIER_LOGINNAME = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname;
                tran.CASHIER_USERNAME = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Username;
                tran.CASHIER_ROOM_ID = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.CashierRoom.ID;
            }
            else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
            {
                decimal payAmount = (treatmentFee.TOTAL_DEPOSIT_AMOUNT ?? 0) - (treatmentFee.TOTAL_REPAY_AMOUNT ?? 0) - (treatmentFee.TOTAL_BILL_TRANSFER_AMOUNT ?? 0);

                tran.KC_AMOUNT = payAmount;
                tran.AMOUNT = raw.AMOUNT + payAmount;
                tran.SERE_SERV_AMOUNT = tran.AMOUNT;
                tran.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT;
                tran.ACCOUNT_BOOK_ID = HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook.ID;
                tran.BILL_TYPE_ID = HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook.BILL_TYPE_ID;
                tran.CASHIER_LOGINNAME = HisTransReqCFG.QRPAYMENT_BILL_INFO.Loginname;
                tran.CASHIER_USERNAME = HisTransReqCFG.QRPAYMENT_BILL_INFO.Username;
                tran.CASHIER_ROOM_ID = HisTransReqCFG.QRPAYMENT_BILL_INFO.CashierRoom.ID;
            }
            if (requestRoom != null)
            {
                if (requestRoom.QR_ACCOUNT_BOOK_ID.HasValue)
                {
                    tran.ACCOUNT_BOOK_ID = requestRoom.QR_ACCOUNT_BOOK_ID.Value;
                }
                if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM && requestRoom.DEFAULT_CASHIER_ROOM_ID.HasValue)
                {
                    tran.CASHIER_ROOM_ID = requestRoom.DEFAULT_CASHIER_ROOM_ID.Value;
                }
            }

            if (HisTransReqCFG.QRPAYMENT_STATUS_OPTION == HisTransReqCFG.QrStatusOption.IS_ACTIVE_FALSE)
            {
                tran.BEFORE_UL_CASHIER_ROOM_ID = tran.CASHIER_ROOM_ID;
                tran.BEFORE_UL_CASHIER_LOGINNAME = tran.CASHIER_LOGINNAME;
                tran.BEFORE_UL_CASHIER_USERNAME = tran.CASHIER_USERNAME;
            }
            //Yeu cau khong co nguoi yeu cau thi giu nguoi thu mac dinh, khong ghi de thanh rong
            if (HisTransReqCFG.QRPAYMENT_CASHIER_OPTION && !String.IsNullOrWhiteSpace(raw.REQUEST_LOGINNAME))
            {
                tran.CASHIER_LOGINNAME = raw.REQUEST_LOGINNAME;
                tran.CASHIER_USERNAME = raw.REQUEST_USERNAME;
            }

            creates.Add(tran);

            if (!this.hisTransactionCreate.CreateListNotSetCashier(creates, treatment))
            {
                throw new Exception("hisTransactionCreate. Rollback du lieu. Ket thuc nghiep vu");
            }
            this.recentTransactions = creates;
        }

        private void ProcessSereServBill(HIS_TRANS_REQ raw, List<HIS_SERE_SERV> sereServ)
        {
            if (IsNotNullOrEmpty(this.recentTransactions) && IsNotNullOrEmpty(sereServ))
            {
                List<HIS_SERE_SERV_BILL> sereServBills = new List<HIS_SERE_SERV_BILL>();

                HIS_TRANSACTION tran = this.recentTransactions.FirstOrDefault(o => o.TRANS_REQ_ID == raw.ID);

                if (!IsNotNull(tran)) return;

                if (tran.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT)
                {
                    foreach (HIS_SERE_SERV item in sereServ)
                    {
                        HIS_SERE_SERV_BILL ssBill = new HIS_SERE_SERV_BILL();
                        ssBill.BILL_ID = tran.ID;
                        ssBill.PRICE = item.VIR_TOTAL_PATIENT_PRICE ?? 0;
                        ssBill.SERE_SERV_ID = item.ID;
                        ssBill.TDL_BILL_TYPE_ID = tran.BILL_TYPE_ID;
                        ssBill.TDL_TREATMENT_ID = tran.TREATMENT_ID.Value;
                        HisSereServBillUtil.SetTdl(ssBill, item);
                        sereServBills.Add(ssBill);
                    }
                }

                if (IsNotNullOrEmpty(sereServBills) && !this.hisSereServBillCreate.CreateList(sereServBills))
                {
                    throw new Exception("hisSereServBillCreate. Rollback du lieu. Ket thuc nghiep vu");
                }
            }
        }

        private void ProcessDepositReq(HIS_TRANS_REQ raw, HIS_DEPOSIT_REQ depositReq)
        {
            if (IsNotNullOrEmpty(this.recentTransactions) && IsNotNull(depositReq))
            {
                HIS_TRANSACTION tran = this.recentTransactions.FirstOrDefault(o => o.TRANS_REQ_ID == raw.ID);
                if (!IsNotNull(tran)) return;

                if (tran.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU)
                {
                    depositReq.DEPOSIT_ID = tran.ID;

                    if (!this.hisDepositReqUpdate.Update(depositReq, false))
                    {
                        throw new Exception("hisDepositReqUpdate. Rollback du lieu. Ket thuc nghiep vu");
                    }
                }
            }
        }

        private void ProcessAutoLock(HIS_TRANS_REQ raw, V_HIS_TREATMENT_FEE_1 treatmentFee, V_HIS_ROOM requestRoom)
        {
            //Neu co cau hinh tu dong khoa sau khi thanh toan
            //Neu benh nhan da ket thuc dieu tri va chua duyet khoa tai chinh
            if (HisTreatmentCFG.AUTO_LOCK_AFTER_BILL && treatmentFee != null && treatmentFee.IS_PAUSE == MOS.UTILITY.Constant.IS_TRUE
                    && treatmentFee.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
            {
                bool isPaid = false;

                //Chi kiem tra so tien can thanh toan trong truong hop ko co nghiep vu tu dong hoan ung nham toi uu hieu nang
                //vi neu xay ra nghiep vu hoan ung thi dong nghia voi viec tat ca da duoc thanh toan het
                //So tien can thu them
                decimal? unpaid = new HisTreatmentGet().GetUnpaid(treatmentFee);
                //Cho phep sai so lam tron toi da 1d (QR theo ho so lam tron so tien)
                isPaid = unpaid - raw.AMOUNT <= Constant.BANK_PRICE_DIFFERENCE;

                //Neu so tien can thu them = 0 thi tu dong duyet khoa
                if (isPaid)
                {
                    HIS_TREATMENT outTreat = new HIS_TREATMENT();
                    HisTreatmentLockSDO sdo = new HisTreatmentLockSDO();
                    sdo.RequestRoomId = requestRoom.ID;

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
                    string loginname = "";
                    string username = "";
                    sdo.TreatmentId = treatmentFee.ID;
                    if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
                    {
                        loginname = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname;
                        username = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Username;
                    }
                    else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT)
                    {
                        loginname = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname;
                        username = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Username;
                    }
                    else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                    {
                        loginname = HisTransReqCFG.QRPAYMENT_BILL_INFO.Loginname;
                        username = HisTransReqCFG.QRPAYMENT_BILL_INFO.Username;
                    }
                    else
                    {
                        loginname = raw.REQUEST_LOGINNAME;
                        username = raw.REQUEST_USERNAME;
                    }
                    if (HisTransReqCFG.QRPAYMENT_CASHIER_OPTION && !String.IsNullOrWhiteSpace(raw.REQUEST_LOGINNAME))
                    {
                        loginname = raw.REQUEST_LOGINNAME;
                        username = raw.REQUEST_USERNAME;
                    }

                    if (!this.hisTreatmentLock.Run(sdo, false, loginname, username, ref outTreat))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisBill_KhongTuDongDuyetHoSoVienPhi);
                        LogSystem.Warn("Tu dong duyet khoa ho so dieu tri that bai. Treatment_id: " + treatmentFee.ID);
                    }
                }
            }
        }

        private void Rollback()
        {
            try
            {
                this.outStockPresSettleProcessor.Rollback();
                this.hisDepositReqUpdate.RollbackData();
                this.hisSereServBillCreate.RollbackData();
                this.hisSereServDepositCreate.RollbackData();
                this.hisTransactionCreate.RollbackData();
                this.hisTransReqUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
