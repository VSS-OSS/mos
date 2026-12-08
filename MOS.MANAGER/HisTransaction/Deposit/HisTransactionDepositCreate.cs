using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisPayForm;
using MOS.MANAGER.HisPayFormBankFee;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServDebt;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisSeseDepoRepay;
using MOS.MANAGER.HisTransactionPayform;
using MOS.MANAGER.HisTransaction.Deposit.Epayment;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.Token;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransaction.Deposit
{
    partial class HisTransactionDepositCreate : BusinessBase
    {
        private HisTransactionCreate hisTransactionCreate;
        private HisSereServDepositCreate hisSereServDepositCreate;
        private HisDepositReqUpdate hisDepositReqUpdate;
        private HisServiceReqUpdate hisServiceReqUpdate;
        private HisTransactionPayformCreate hisTransactionPayformCreate;

        private HIS_TRANSACTION recentHisTransaction;

        internal HisTransactionDepositCreate(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        public bool CreateDeposit(HisTransactionDepositSDO data, ref V_HIS_TRANSACTION resultData)
        {
            bool result = false;
            try
            {
                this.SetServerTime(data);

                WorkPlaceSDO workPlace = null;
                V_HIS_ACCOUNT_BOOK hisAccountBook = null;
                HIS_TREATMENT treatment = null;
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);
                HisTransactionDepositCheck depositChecker = new HisTransactionDepositCheck(param);
                HisTransactionDepositEpaymentCheck epaymentChecker = new HisTransactionDepositEpaymentCheck(param);

                string theBranchCode = null;
                HIS_CARD hisCard = null;
                long? epaymentAmount = 0;

                bool valid = true;
                HisTransactionCheck checker = new HisTransactionCheck(param);
                valid = valid && IsNotNull(data);
                valid = valid && IsNotNull(data.Transaction);
                valid = valid && this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace);
                valid = valid && checker.HasNotFinancePeriod(data.Transaction);
                valid = valid && checker.IsUnlockAccountBook(data.Transaction.ACCOUNT_BOOK_ID, ref hisAccountBook);
                valid = valid && checker.IsValidNumOrder(data.Transaction, hisAccountBook);
                valid = valid && (!data.Transaction.TREATMENT_ID.HasValue || treatmentChecker.VerifyId(data.Transaction.TREATMENT_ID.Value, ref treatment));
                valid = valid && depositChecker.VerifyTransactionReason(data.Transaction.TRANSACTION_REASON_ID);
                valid = valid && this.HasNoBillSereServDeposit(data);
                valid = valid && epaymentChecker.Run(data, treatment, ref epaymentAmount, ref theBranchCode, ref hisCard);
                valid = valid && this.IsValidPayformDetails(data);
                if (valid)
                {
                    //Khi bat config MULTI_PAYFORM va co danh sach hinh thuc: hinh thuc chinh = hinh thuc dau tien
                    if (this.ShouldProcessPayformDetails(data))
                    {
                        data.Transaction.PAY_FORM_ID = data.PayformDetails.First().PayFormId;
                    }

                    //Xu ly nghiep vu giao dich the (thanh toan dien tu)
                    if (!new HisTransactionDepositEpaymentProcessor(param).Run(data, epaymentAmount, treatment.PATIENT_ID, theBranchCode, hisCard))
                    {
                        return false;
                    }

                    if (!workPlace.CashierRoomId.HasValue)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.BanKhongLamViecTaiPhongThuNgan);
                        return false;
                    }

                    List<HIS_SERE_SERV> sereServs = null;

                    data.Transaction.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU;
                    data.Transaction.CASHIER_ROOM_ID = workPlace.CashierRoomId.Value;
                    if (workPlace.BankId.HasValue && !data.Transaction.BANK_ID.HasValue)
                    {
                        data.Transaction.BANK_ID = workPlace.BankId.Value;
                    }
                    this.ProcessTransactionDeposit(data, treatment);
                    this.ProcessPayformDetails(data);
                    this.ProcessSereServDeposit(data, ref sereServs);
                    this.ProcessServiceReq(data, sereServs);
                    this.ProcessDepositReq(data);
                    this.PassResult(ref resultData);
                    result = true;
                    new EventLogGenerator(LibraryEventLog.EventLog.Enum.HisTransaction_TaoGiaoDichTamUng, this.recentHisTransaction.AMOUNT).TreatmentCode(treatment.TREATMENT_CODE).TransactionCode(this.recentHisTransaction.TRANSACTION_CODE).Run();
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

        private void Init()
        {
            this.hisTransactionCreate = new HisTransactionCreate(param);
            this.hisSereServDepositCreate = new HisSereServDepositCreate(param);
            this.hisDepositReqUpdate = new HisDepositReqUpdate(param);
            this.hisServiceReqUpdate = new HisServiceReqUpdate(param);
            this.hisTransactionPayformCreate = new HisTransactionPayformCreate(param);
        }

        private void ProcessTransactionDeposit(HisTransactionDepositSDO data, HIS_TREATMENT treatment)
        {
            if (IsNotNullOrEmpty(data.SereServDeposits))
            {
                data.Transaction.TDL_SERE_SERV_DEPOSIT_COUNT = (long)data.SereServDeposits.Count;
            }
            HisTransactionUtil.SetTreatmentFeeInfo(data.Transaction);

            if (!this.hisTransactionCreate.Create(data.Transaction, treatment))
            {
                throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
            }
            this.recentHisTransaction = data.Transaction;
        }

        private void ProcessDepositReq(HisTransactionDepositSDO data)
        {
            if (data.DepositReqId.HasValue)
            {
                HIS_DEPOSIT_REQ depositReq = new HisDepositReqGet().GetById(data.DepositReqId.Value);
                if (depositReq == null)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("depositReq null");
                }
                if (depositReq.DEPOSIT_ID.HasValue)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisDeposit_TonTaiDuLieu);
                    throw new Exception("depositReq da ton tai giao dich tam ung, ko cho tao phieu tam ung" + LogUtil.TraceData("depositReq", depositReq));
                }
                if (depositReq.AMOUNT != data.Transaction.AMOUNT)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("depositReq.AMOUNT != data.Transaction.AMOUNT");
                }
                depositReq.DEPOSIT_ID = this.recentHisTransaction.ID;
                if (!this.hisDepositReqUpdate.Update(depositReq, false))
                {
                    throw new Exception("rollback du lieu");
                }
            }
        }

        /// <summary>
        /// Xu ly trong truong hop giao dich tam ung co gan voi cac dich vu (sere_serv)
        /// </summary>
        /// <param name="data"></param>
        private void ProcessSereServDeposit(HisTransactionDepositSDO data, ref List<HIS_SERE_SERV> sereServs)
        {
            if (IsNotNullOrEmpty(data.SereServDeposits))
            {
                List<long> sereServIds = data.SereServDeposits.Select(o => o.SERE_SERV_ID).ToList();

                //Lay danh sach thong tin "cong no" (va chua bi huy) tuong ung voi sere_serv
                List<HIS_SERE_SERV_DEBT> existsDebts = new HisSereServDebtGet().GetNoCancelBySereServIds(sereServIds);
                if (IsNotNullOrEmpty(existsDebts))
                {
                    List<string> names = existsDebts.Select(o => o.TDL_SERVICE_NAME).Distinct().ToList();
                    string nameStr = string.Join(",", names);
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_DichVuDaChotNo, nameStr);
                    throw new Exception("Cac dich vu da duoc chot no: " + names);
                }

                sereServs = new HisSereServGet().GetByIds(sereServIds);

                //Lay ra cac danh sach sere_serv khong thuc hien
                List<string> noExecuteServices = sereServs
                    .Where(o => o.IS_NO_EXECUTE.HasValue && o.IS_NO_EXECUTE.Value == MOS.UTILITY.Constant.IS_TRUE)
                    .Select(o => o.TDL_SERVICE_NAME).ToList();

                if (IsNotNullOrEmpty(noExecuteServices))
                {
                    string names = string.Join(",", noExecuteServices);
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisDeposit_CacDichVuSauKhongThucHienKhongChoTamUng, names);
                    throw new Exception("Cac dich vu 'ko thuc hien' ko cho tam ung" + names);
                }

                if (!HisTransactionCFG.IS_ALLOW_TO_DEPOSIT_INPATIENT_PRESCRIPTION)
                {
                    List<string> presInServices = sereServs.Where(o => (o.MEDICINE_ID.HasValue || o.MATERIAL_ID.HasValue) && o.TDL_SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONDT).Select(s => s.TDL_SERVICE_NAME).ToList();
                    if (IsNotNullOrEmpty(presInServices))
                    {
                        string names = string.Join(",", presInServices);
                        MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisDeposit_CacThuocVatTuSauThuocDonNoiTru, names);
                        throw new Exception("Cac thuoc/vat tu sua thuoc don noi tru khong cho phep tam ung dich vu" + names);
                    }
                }

                if (!new HisSereServCheck(param).HasNoDeposit(sereServIds, true))
                {
                    throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                }

                decimal totalAmount = 0;
                foreach (HIS_SERE_SERV_DEPOSIT d in data.SereServDeposits)
                {
                    totalAmount += d.AMOUNT;
                    d.DEPOSIT_ID = this.recentHisTransaction.ID;
                    HisSereServDepositUtil.SetTdl(d, sereServs.FirstOrDefault(o => o.ID == d.SERE_SERV_ID));
                }

                if (totalAmount != data.Transaction.AMOUNT)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("Tong so tien cua HIS_SERE_SERV_DEPOSIT khong khop voi so tien tam ung trong transaction. totalDereAmount: " + totalAmount);
                }

                if (!this.hisSereServDepositCreate.CreateList(data.SereServDeposits))
                {
                    throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                }
            }
        }

        /// <summary>
        /// Dich vu da co hoa don thanh toan (HIS_SERE_SERV_BILL chua huy) thi khong cho tam ung dich vu, tranh thu tien 2 lan.
        /// Kiem tra trong chuoi valid, TRUOC khi xu ly thanh toan the (epayment) va tao giao dich, de khong tru tien the roi moi bao loi.
        /// </summary>
        private bool HasNoBillSereServDeposit(HisTransactionDepositSDO data)
        {
            if (!IsNotNullOrEmpty(data.SereServDeposits))
            {
                return true;
            }
            List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByIds(data.SereServDeposits.Select(o => o.SERE_SERV_ID).ToList());
            return new HisSereServCheck(param).HasNoBill(sereServs);
        }

        private void ProcessServiceReq(HisTransactionDepositSDO data, List<HIS_SERE_SERV> sereServs)
        {
            if (data.IsCollected.HasValue && data.IsCollected.Value && IsNotNullOrEmpty(sereServs))
            {
                List<long> serviceReqIds = sereServs.Select(s => s.SERVICE_REQ_ID.Value).Distinct().ToList();
                List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().GetByIds(serviceReqIds);
                Mapper.CreateMap<HIS_SERVICE_REQ, HIS_SERVICE_REQ>();
                List<HIS_SERVICE_REQ> befores = Mapper.Map<List<HIS_SERVICE_REQ>>(serviceReqs);
                serviceReqs.ForEach(o => o.IS_COLLECTED = Constant.IS_TRUE);

                if (!this.hisServiceReqUpdate.UpdateList(serviceReqs, befores))
                {
                    throw new Exception("hisServiceReqUpdate. Ket thuc nghiep vu");
                }
            }
        }

        private void PassResult(ref V_HIS_TRANSACTION resultData)
        {
            resultData = new HisTransactionGet(param).GetViewById(this.recentHisTransaction.ID);
        }

        private void RollbackData()
        {
            if (this.hisServiceReqUpdate != null) this.hisServiceReqUpdate.RollbackData();
            if (this.hisSereServDepositCreate != null) this.hisSereServDepositCreate.RollbackData();
            if (this.hisDepositReqUpdate != null) this.hisDepositReqUpdate.RollbackData();
            if (this.hisTransactionPayformCreate != null) this.hisTransactionPayformCreate.RollbackData();
            if (this.hisTransactionCreate != null) this.hisTransactionCreate.RollbackData();
        }

        private bool HasNoBillSereServDeposit(HisTransactionDepositSDO data)
        {
            if (!IsNotNullOrEmpty(data.SereServDeposits))
            {
                return true;
            }
            List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByIds(data.SereServDeposits.Select(o => o.SERE_SERV_ID).ToList());
            return new HisSereServCheck(param).HasNoBill(sereServs);
        }

        /// <summary>
        /// Chi xu ly danh sach hinh thuc thanh toan khi config MULTI_PAYFORM bat va co danh sach gui len
        /// </summary>
        private bool ShouldProcessPayformDetails(HisTransactionDepositSDO data)
        {
            return HisTransactionCFG.IS_MULTI_PAYFORM && data != null && IsNotNullOrEmpty(data.PayformDetails);
        }


        /// <summary>
        /// Validate danh sach hinh thuc thanh toan (chi khi config MULTI_PAYFORM bat va co danh sach):
        /// - Tong thanh tien (TotalAmount) >= so tien phai thu (so tien tam ung - Transaction.AMOUNT)
        /// - Moi PayFormId ton tai va dang hoat dong
        /// </summary>
        private bool IsValidPayformDetails(HisTransactionDepositSDO data)
        {
            if (!this.ShouldProcessPayformDetails(data))
            {
                return true;
            }

            decimal payAmount = data.Transaction != null ? data.Transaction.AMOUNT : 0;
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
        private void ProcessPayformDetails(HisTransactionDepositSDO data)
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

        /// <summary>
        /// Xu ly de gan cac thong tin thoi gian theo gio server
        /// </summary>
        /// <param name="data"></param>
        private void SetServerTime(HisTransactionDepositSDO data)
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
    }
}