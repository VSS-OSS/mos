using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServ.Update.PayslipInfo;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisSeseDepoRepay;
using MOS.MANAGER.HisSeseBillRepay;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatment.Lock;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisExpMest.Common.ApproveNotTaken;
using MOS.MANAGER.Token;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransaction.Repay
{
    partial class HisTransactionRepayCreate : BusinessBase
    {
        private HisTreatmentLock hisTreatmentLock;
        private HisTransactionCreate hisTransactionCreate;
        private HisSeseDepoRepayCreate hisSeseDepoRepayCreate;
        private HisSeseBillRepayCreate hisSeseBillRepayCreate;
        private HisSereServUpdatePayslipInfo hisSereServUpdatePayslipInfo;

        private HIS_TRANSACTION recentHisTransaction;
        private HIS_IMP_MEST recentImpMestForRepay;
        private bool repayIdUpdatedOnImpMest;

        internal HisTransactionRepayCreate(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTransactionCreate = new HisTransactionCreate(param);
            this.hisSeseDepoRepayCreate = new HisSeseDepoRepayCreate(param);
            this.hisSeseBillRepayCreate = new HisSeseBillRepayCreate(param);
            this.hisSereServUpdatePayslipInfo = new HisSereServUpdatePayslipInfo(param);
            this.hisTreatmentLock = new HisTreatmentLock(param);
        }

        public bool CreateRepay(HisTransactionRepaySDO data, ref V_HIS_TRANSACTION resultData)
        {
            bool result = false;
            try
            {
                this.SetServerTime(data);

                List<HIS_SERE_SERV_DEPOSIT> sereServDeposits = null;
                List<HIS_SERE_SERV_BILL> sereServBills = null;
                List<HIS_SERE_SERV> allExists = null;
                List<HIS_SERE_SERV> changes = null;
                V_HIS_ACCOUNT_BOOK hisAccountBook = null;
                HIS_TREATMENT treatment = null;
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);
                WorkPlaceSDO workPlace = null;
                bool valid = true;
                HisTransactionCheck checker = new HisTransactionCheck(param);
                HisTransactionRepayCheck repayChecker = new HisTransactionRepayCheck(param);
                HisTransactionRepayBillServiceCheck billServiceChecker = new HisTransactionRepayBillServiceCheck(param);
                //Hoan ung theo dich vu cua giao dich thanh toan (SereServBillIds co gia tri)
                bool isRepayByBillService = HisTransactionRepayBillServiceCheck.IsRepayByBillService(data);
                valid = valid && IsNotNull(data);
                valid = valid && IsNotNull(data.Transaction);
                valid = valid && billServiceChecker.IsValidInput(data);
                if (valid && isRepayByBillService)
                {
                    //Hoan ung theo dich vu thanh toan khong ap dung den bu
                    data.Transaction.IS_COMPENSATION = null;
                }
                valid = valid && this.ProcessImpMestAmount(data);
                // Luong "ban tra lai" (IMP_MEST_ID co gia tri): tien hoan lay tu phieu xuat ban goc,
                // khong rang buoc deposit balance cua treatment -> skip IsValidAmountRepay.
                // ProcessImpMestAmount o tren da chan hoan ung vuot computedAmount.
                if (!data.IMP_MEST_ID.HasValue)
                {
                    //Hoan ung theo dich vu thanh toan: coi nhu hoan ung chi tiet (bo qua kiem tra so tien con phai tra)
                    valid = valid && checker.IsValidAmountRepay(data.Transaction, data.SereServDepositIds != null || isRepayByBillService);
                }
                valid = valid && repayChecker.IsValidPatientPackageRepayAmount(data.Transaction);
                valid = valid && (!data.Transaction.TREATMENT_ID.HasValue || treatmentChecker.VerifyId(data.Transaction.TREATMENT_ID.Value, ref treatment));
                if (data.RequestRoomId > 0)
                {
                    valid = valid && this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace);

                    // Gan som CASHIER_ROOM_ID tu workPlace de HasNotFinancePeriod o duoi co data dung
                    if (valid && workPlace != null && workPlace.CashierRoomId.HasValue && data.Transaction.CASHIER_ROOM_ID <= 0)
                    {
                        data.Transaction.CASHIER_ROOM_ID = workPlace.CashierRoomId.Value;
                    }
                }

                if (data.Transaction.CASHIER_ROOM_ID <= 0)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.BanKhongLamViecTaiPhongThuNgan);
                    return false;
                }

                valid = valid && this.IsValidDepoRepay(data, ref sereServDeposits);
                valid = valid && billServiceChecker.Run(data, treatment, ref sereServBills);
                if (data.Transaction.TREATMENT_ID.HasValue)
                {
                    valid = valid && this.ValidateInCaseOfUpdateExecute(data.Transaction.TREATMENT_ID.Value, sereServDeposits, treatment, ref allExists, ref changes);
                }

                valid = valid && checker.HasNotFinancePeriod(data.Transaction);
                valid = valid && checker.IsUnlockAccountBook(data.Transaction.ACCOUNT_BOOK_ID, ref hisAccountBook);
                valid = valid && checker.IsValidNumOrder(data.Transaction, hisAccountBook);
                valid = valid && repayChecker.VerifyTransactionReason(data.Transaction.TRANSACTION_REASON_ID);

                if (valid)
                {

                    data.Transaction.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU;

                    this.ProcessTransactionRepay(data, treatment, sereServBills);
                    this.ProcessSeseDepoRepay(sereServDeposits);
                    this.ProcessSeseBillRepay(sereServBills);
                    this.ProcessImpMestRepayId();
                    //Hoan ung theo dich vu thanh toan khong tu dong duyet khoa vien phi
                    if (!isRepayByBillService)
                    {
                        this.ProcessTreatment(data);
                    }
                    this.ProcessSereServ(allExists, changes, treatment);//xu ly cuoi cung de tranh rollback sere_serv
                    this.ProcessSSThuocOrVatTu(changes);
                    this.PassResult(ref resultData);
                    result = true;
                    new EventLogGenerator(LibraryEventLog.EventLog.Enum.HisTransaction_TaoGiaoDichHoanUng, this.recentHisTransaction.AMOUNT).TreatmentCode(treatment != null ? treatment.TREATMENT_CODE : null).TransactionCode(this.recentHisTransaction.TRANSACTION_CODE).Run();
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

        private void ProcessSSThuocOrVatTu(List<HIS_SERE_SERV> changes)
        {
            if (IsNotNullOrEmpty(changes))
            {
                List<HIS_SERE_SERV> ssThuocOrVT = changes
                    .Where(o =>
                        o.SERVICE_REQ_ID.HasValue
                        && (o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC || o.TDL_SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__VT)
                        ).ToList();
                if (HisSereServCFG.AUTO_SET_NO_EXECUTE_FOR_REPAY == HisSereServCFG.SetExpendForAutoSetNoExecuteForRepayOption.NO_EXECUTE_FOR_MAU && IsNotNullOrEmpty(ssThuocOrVT))
                {
                    HisExpMestFilterQuery filter = new HisExpMestFilterQuery();
                    filter.SERVICE_REQ_IDs = ssThuocOrVT.Select(o => o.SERVICE_REQ_ID.Value).ToList();
                    filter.HAS_IS_NOT_TAKEN = false;
                    List<HIS_EXP_MEST> exps = new HisExpMestGet().Get(filter);

                    if (IsNotNullOrEmpty(exps))
                    {
                        foreach (var exp in exps)
                        {
                            CommonParam paramCommon = new CommonParam();
                            ExpMestProcessor expMestProcessor = new ExpMestProcessor(paramCommon);
                            if (!expMestProcessor.Run(exp))
                            {
                                string desc = "";
                                if (IsNotNullOrEmpty(paramCommon.BugCodes))
                                {
                                    desc += paramCommon.GetBugCode();
                                }
                                if (IsNotNullOrEmpty(paramCommon.Messages))
                                {
                                    desc += paramCommon.GetMessage();
                                }
                                Dictionary<string, object> takenFallParams = new Dictionary<string, object>();
                                string queryTakenFall = "UPDATE HIS_EXP_MEST SET IS_NOT_TAKEN_FAIL = 1, NOT_TAKEN_DESC = :" + SqlBind.AddP(takenFallParams, desc)
                                    + " WHERE ID = :" + SqlBind.AddP(takenFallParams, exp.ID);
                                if (!DAOWorker.SqlDAO.Execute(queryTakenFall, takenFallParams))
                                {
                                    LogSystem.Warn("Cap nhat IS_NOT_TAKEN_FAIL that bai");
                                }
                                LogSystem.Warn("Khong set Not Taken duoc cho ExpMestCode: " + exp.EXP_MEST_CODE + LogUtil.TraceData("ExpMest", exp));
                            }
                        }
                    }
                }
            }
        }

        private void ProcessTransactionRepay(HisTransactionRepaySDO data, HIS_TREATMENT treatment, List<HIS_SERE_SERV_BILL> sereServBills)
        {
            if (IsNotNullOrEmpty(data.SereServDepositIds))
            {
                data.Transaction.TDL_SESE_DEPO_REPAY_COUNT = (long)data.SereServDepositIds.Count;
            }
            if (IsNotNullOrEmpty(sereServBills))
            {
                data.Transaction.TDL_SESE_BILL_REPAY_COUNT = (long)sereServBills.Count;
            }
            else
            {
                data.Transaction.TDL_SESE_BILL_REPAY_COUNT = null;
            }
            HisTransactionUtil.SetTreatmentFeeInfo(data.Transaction);

            if (!this.hisTransactionCreate.Create(data.Transaction, treatment))
            {
                throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
            }
            this.recentHisTransaction = data.Transaction;
        }

        private void ProcessSereServ(List<HIS_SERE_SERV> allExists, List<HIS_SERE_SERV> toChanges, HIS_TREATMENT treatment)
        {
            if ((HisSereServCFG.AUTO_SET_NO_EXECUTE_FOR_REPAY == HisSereServCFG.SetExpendForAutoSetNoExecuteForRepayOption.NO_EXECUTE_FOR_TH_VT_AND_MAU || HisSereServCFG.AUTO_SET_NO_EXECUTE_FOR_REPAY == HisSereServCFG.SetExpendForAutoSetNoExecuteForRepayOption.NO_EXECUTE_FOR_MAU)
                && IsNotNullOrEmpty(toChanges)
               )
            {
                toChanges.ForEach(o => o.IS_NO_EXECUTE = Constant.IS_TRUE);

                HisSereServPayslipSDO sdo = new HisSereServPayslipSDO();
                sdo.SereServs = toChanges;
                sdo.TreatmentId = treatment.ID;
                sdo.Field = UpdateField.IS_NO_EXECUTE;
                List<HIS_SERE_SERV> resultData = null;

                List<HIS_SERVICE_REQ> affectedServiceReqs = toChanges != null ? new HisServiceReqGet().GetByIds(toChanges.Select(o => o.SERVICE_REQ_ID.Value).ToList()) : null;

                if (!this.hisSereServUpdatePayslipInfo.RunWithoutChecking(allExists, affectedServiceReqs, sdo, treatment, null, ref resultData))
                {
                    throw new Exception("Tu dong thiet lap 'ko thuc hien dich vu (is_no_execute) that bai. Rollback du lieu");
                }
            }
        }

        /// <summary>
        /// Neu co truyen len chi tiet cac dich vu can hoan ung
        /// </summary>
        /// <param name="data"></param>
        private void ProcessSeseDepoRepay(List<HIS_SERE_SERV_DEPOSIT> sereServDeposits)
        {
            if (IsNotNullOrEmpty(sereServDeposits))
            {
                List<HIS_SESE_DEPO_REPAY> toInsertes = new List<HIS_SESE_DEPO_REPAY>();
                foreach (HIS_SERE_SERV_DEPOSIT d in sereServDeposits)
                {
                    HIS_SESE_DEPO_REPAY detail = new HIS_SESE_DEPO_REPAY();
                    detail.REPAY_ID = this.recentHisTransaction.ID;
                    detail.AMOUNT = d.AMOUNT;
                    detail.SERE_SERV_DEPOSIT_ID = d.ID;
                    HisSeseDepoRepayUtil.SetTdl(detail, d);
                    toInsertes.Add(detail);
                }

                if (!this.hisSeseDepoRepayCreate.CreateList(toInsertes))
                {
                    throw new Exception("Xu ly that bai. Rollback du lieu");
                }
            }
        }

        /// <summary>
        /// Hoan ung theo dich vu cua giao dich thanh toan: tao cac ban ghi HIS_SESE_BILL_REPAY
        /// (giao dich thanh toan goc giu nguyen)
        /// </summary>
        /// <param name="sereServBills"></param>
        private void ProcessSeseBillRepay(List<HIS_SERE_SERV_BILL> sereServBills)
        {
            if (IsNotNullOrEmpty(sereServBills))
            {
                List<HIS_SESE_BILL_REPAY> toInsertes = new List<HIS_SESE_BILL_REPAY>();
                foreach (HIS_SERE_SERV_BILL ssb in sereServBills)
                {
                    HIS_SESE_BILL_REPAY detail = new HIS_SESE_BILL_REPAY();
                    detail.REPAY_ID = this.recentHisTransaction.ID;
                    detail.SERE_SERV_BILL_ID = ssb.ID;
                    detail.AMOUNT = ssb.PRICE;
                    HisSeseBillRepayUtil.SetTdl(detail, ssb);
                    toInsertes.Add(detail);
                }

                if (!this.hisSeseBillRepayCreate.CreateList(toInsertes))
                {
                    throw new Exception("Tao HIS_SESE_BILL_REPAY that bai. Rollback du lieu");
                }

                //Kiem tra lai sau khi ghi du lieu, tranh truong hop dong thoi giao dich thanh toan bi huy/khoa/xuat HDDT
                //hoac dich vu bat dau thuc hien trong luc dang hoan ung
                if (!new HisTransactionRepayBillServiceCheck(param).IsValidAfterCreate(sereServBills))
                {
                    throw new Exception("Du lieu thanh toan/dich vu da thay doi trong qua trinh hoan ung theo dich vu. Rollback du lieu");
                }
            }
        }

        private void ProcessTreatment(HisTransactionRepaySDO data)
        {
            if (HisTreatmentCFG.AUTO_LOCK_AFTER_REPAY && data.Transaction != null && data.Transaction.TREATMENT_ID.HasValue)
            {
                V_HIS_TREATMENT_FEE_1 treatmentFee = new HisTreatmentGet(param).GetFeeView1ById(data.Transaction.TREATMENT_ID.Value);

                //Neu benh nhan da ket thuc dieu tri va chua duyet khoa tai chinh
                if (treatmentFee != null && treatmentFee.IS_PAUSE == MOS.UTILITY.Constant.IS_TRUE
                    && treatmentFee.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                {
                    //So tien can thu them
                    decimal? unpaid = new HisTreatmentGet().GetUnpaid(treatmentFee);

                    //Neu so tien can thu them = 0 thi tu dong duyet khoa
                    if (unpaid == 0)
                    {
                        HIS_TREATMENT treatment = new HIS_TREATMENT();

                        HisTreatmentLockSDO sdo = new HisTreatmentLockSDO();
                        sdo.RequestRoomId = data.RequestRoomId;
                        sdo.TreatmentId = treatmentFee.ID;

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

                        if (!this.hisTreatmentLock.Run(sdo, ref treatment))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisRepay_KhongTuDongDuyetHoSoVienPhi);
                            LogSystem.Warn("Tu dong duyet khoa ho so dieu tri that bai. Treatment_id: " + treatment.ID);
                        }
                    }
                }
            }
        }

        private bool IsValidDepoRepay(HisTransactionRepaySDO data, ref List<HIS_SERE_SERV_DEPOSIT> sereServDeposits)
        {
            if (IsNotNullOrEmpty(data.SereServDepositIds))
            {
                sereServDeposits = new HisSereServDepositGet().GetByIds(data.SereServDepositIds);

                //Kiem tra du lieu xem co ban ghi nao da bi huy hoac khoa chua
                List<string> unavailables = sereServDeposits
                    .Where(o => o.IS_CANCEL == MOS.UTILITY.Constant.IS_TRUE ||
                        o.IS_ACTIVE != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)
                    .Select(o => o.TDL_SERVICE_NAME).ToList();

                if (IsNotNullOrEmpty(unavailables))
                {
                    string serviceNames = string.Join(",", unavailables);
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisRepay_GiaoDichCuaCacDichVuSauDaBiHuyHoacKhoa, serviceNames);
                    return false;
                }

                //Kiem tra du lieu xem co ban ghi nao da co thong tin repay hay chua
                List<HIS_SESE_DEPO_REPAY> ssDepoRepays = new HisSeseDepoRepayGet().GetNoCancelBySereServDepositIds(data.SereServDepositIds);
                if (IsNotNullOrEmpty(ssDepoRepays))
                {
                    string serviceNames = string.Join(",", ssDepoRepays.Select(s => s.TDL_SERVICE_NAME).ToList());
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisRepay_CacDichVuDaHoanUngKhongChoHoanUngLai, serviceNames);
                    return false;
                }
                decimal totalAmount = sereServDeposits.Sum(o => o.AMOUNT);
                if (totalAmount != data.Transaction.AMOUNT)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("Tong so tien can hoan ung khac voi so tien giao dich. totalAmount: " + totalAmount);
                }
            }
            return true;
        }

        private bool ValidateInCaseOfUpdateExecute(long? treatmentId, List<HIS_SERE_SERV_DEPOSIT> sereServDeposits, HIS_TREATMENT treatment, ref List<HIS_SERE_SERV> allExists, ref List<HIS_SERE_SERV> changes)
        {
            if (IsNotNullOrEmpty(sereServDeposits) && treatment != null)
            {
                List<long> sereServIds = null;
                if (HisSereServCFG.AUTO_SET_NO_EXECUTE_FOR_REPAY == HisSereServCFG.SetExpendForAutoSetNoExecuteForRepayOption.NO_EXECUTE_FOR_TH_VT_AND_MAU)
                {
                    //chi lay ra cac dich vu ko phai thuoc/vat tu/mau
                    sereServIds = sereServDeposits
                        .Where(d => d.TDL_SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC
                            && d.TDL_SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__VT
                            && d.TDL_SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__MAU)
                        .Select(d => d.SERE_SERV_ID).ToList();

                }
                else if (HisSereServCFG.AUTO_SET_NO_EXECUTE_FOR_REPAY == HisSereServCFG.SetExpendForAutoSetNoExecuteForRepayOption.NO_EXECUTE_FOR_MAU)
                {
                    //chi lay ra cac dich vu ko phai mau
                    sereServIds = sereServDeposits
                        .Where(d => d.TDL_SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__MAU)
                        .Select(d => d.SERE_SERV_ID).ToList();
                }

                if (IsNotNullOrEmpty(sereServIds))
                {
                    //Truyen param de thong bao cua HasNoInvoice/HasNoHeinApproval/HasNoBill tra ve duoc cho nguoi dung
                    HisSereServCheck checker = new HisSereServCheck(param);
                    HisTreatmentCheck treatmentCheck = new HisTreatmentCheck(param);
                    bool valid = true;
                    valid = valid && treatmentCheck.IsUnLock(treatment);
                    valid = valid && treatmentCheck.IsUnTemporaryLock(treatment);
                    valid = valid && treatmentCheck.IsUnLockHein(treatment);

                    if (!valid)
                    {
                        return false;
                    }

                    List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByTreatmentId(treatmentId.Value);
                    List<HIS_SERE_SERV> toChanges = sereServs.Where(o => sereServIds.Contains(o.ID)).ToList();

                    if (!checker.HasNoInvoice(toChanges)
                        || !checker.HasNoHeinApproval(toChanges)
                        || !checker.HasNoBill(toChanges))
                    {
                        return false;
                    }

                    List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().GetByIds(toChanges.Where(o => o.SERVICE_REQ_ID.HasValue).Select(o => o.SERVICE_REQ_ID.Value).ToList());
                    List<long> serviceReqIds_NotCheck = null;

                    if (HisSereServCFG.MUST_BE_ACCEPTED_BEFORE_SETING_NO_EXECUTE)
                    {
                        serviceReqIds_NotCheck = toChanges.Where(o => o.IS_ACCEPTING_NO_EXECUTE == Constant.IS_TRUE
                                                                || HisRoomCFG.DATA.Exists(t => t.ID == o.TDL_REQUEST_ROOM_ID && t.IS_EXAM == Constant.IS_TRUE) == false)
                                                        .Where(o => o.SERVICE_REQ_ID.HasValue).Select(o => o.SERVICE_REQ_ID.Value).ToList() ?? new List<long>();
                        List<HIS_SERE_SERV> ss = null;
                        if (HisSereServCFG.AUTO_SET_NO_EXECUTE_FOR_REPAY == HisSereServCFG.SetExpendForAutoSetNoExecuteForRepayOption.NO_EXECUTE_FOR_TH_VT_AND_MAU)
                        {
                            //Chi kiem tra neu dv khong phai la "thuoc/vat tu/mau" va duoc chi dinh boi phong kham
                            ss = toChanges.Where(o => o.IS_ACCEPTING_NO_EXECUTE != Constant.IS_TRUE
                                && o.TDL_SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__VT
                                && o.TDL_SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__THUOC
                                && o.TDL_SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__MAU
                                && HisRoomCFG.DATA.Exists(t => t.ID == o.TDL_REQUEST_ROOM_ID && t.IS_EXAM == Constant.IS_TRUE)).ToList();
                        }
                        else if (HisSereServCFG.AUTO_SET_NO_EXECUTE_FOR_REPAY == HisSereServCFG.SetExpendForAutoSetNoExecuteForRepayOption.NO_EXECUTE_FOR_MAU)
                        {
                            //Chi kiem tra neu dv khong phai la "mau" va duoc chi dinh boi phong kham
                            ss = toChanges.Where(o => o.IS_ACCEPTING_NO_EXECUTE != Constant.IS_TRUE
                                && o.TDL_SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__MAU
                                && HisRoomCFG.DATA.Exists(t => t.ID == o.TDL_REQUEST_ROOM_ID && t.IS_EXAM == Constant.IS_TRUE)).ToList();
                        }

                        if (IsNotNullOrEmpty(ss))
                        {
                            string str = "";
                            foreach (HIS_SERE_SERV s in ss)
                            {
                                V_HIS_ROOM room = HisRoomCFG.DATA.Where(o => o.ID == s.TDL_REQUEST_ROOM_ID).FirstOrDefault();
                                if (room != null)
                                {
                                    str += string.Format("{0} ({1}-{2}); ", s.TDL_SERVICE_NAME, s.TDL_SERVICE_REQ_CODE, room.ROOM_NAME);
                                }
                            }
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_BacSyChuaXacNhanDongYKhongThucHien, str);
                            return false;
                        }
                    }

                    List<HIS_SERVICE_REQ> startedServiceReqs = null;
                    if (IsNotNullOrEmpty(serviceReqIds_NotCheck) && IsNotNullOrEmpty(serviceReqs))
                    {
                        startedServiceReqs = serviceReqs.Where(o => o.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL && !serviceReqIds_NotCheck.Contains(o.ID)).ToList();
                    }
                    if (IsNotNullOrEmpty(startedServiceReqs))
                    {
                        List<HIS_SERVICE_REQ> serviceReqs_DXL = startedServiceReqs.Where(o => o.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL).ToList() ?? new List<HIS_SERVICE_REQ>();
                        var toChanges_ConfirmNoExcute = toChanges.Where(o => o.IS_CONFIRM_NO_EXCUTE == Constant.IS_TRUE && serviceReqs_DXL.Select(s => s.ID).Contains(o.SERVICE_REQ_ID.Value)).ToList();
                        List<string> serviceNames = toChanges.Where(o => !toChanges_ConfirmNoExcute.Contains(o) && startedServiceReqs.Select(s => s.ID).Contains(o.SERVICE_REQ_ID.Value)).Select(o => o.TDL_SERVICE_NAME).ToList();
                        if (IsNotNullOrEmpty(serviceNames))
                        {
                            string nameStr = string.Join(",", serviceNames);

                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_DichVuDaBatDauKhongChoPhepCapNhatKhongThucHien, nameStr);
                            return false;
                        }
                    }

                    allExists = sereServs;

                    if (IsNotNullOrEmpty(toChanges))
                    {
                        Mapper.CreateMap<HIS_SERE_SERV, HIS_SERE_SERV>();
                        changes = Mapper.Map<List<HIS_SERE_SERV>>(toChanges); //clone de ko anh huong den allExists
                    }
                }
            }
            return true;
        }

        private void PassResult(ref V_HIS_TRANSACTION resultData)
        {
            resultData = new HisTransactionGet(param).GetViewById(this.recentHisTransaction.ID);
        }

        /// <summary>
        /// Xu ly de gan cac thong tin thoi gian theo gio server
        /// </summary>
        /// <param name="data"></param>
        private void SetServerTime(HisTransactionRepaySDO data)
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

        /// <summary>
        /// Xu ly bo sung khi giao dich hoan ung duoc tao tu luong nhap lai xuat ban (TSD).
        /// - Validate phieu nhap, tinh tong tien tu cac phieu xuat ban goc.
        /// - Neu Transaction.AMOUNT chua duoc gan (= 0) thi gan tu dong; nguoc lai phai khop voi tong tinh duoc.
        /// </summary>
        private bool ProcessImpMestAmount(HisTransactionRepaySDO data)
        {
            if (data == null || !data.IMP_MEST_ID.HasValue)
            {
                return true;
            }

            decimal computedAmount = 0;
            HIS_IMP_MEST impMest = null;
            HisTransactionRepayImpMestProcessor processor = new HisTransactionRepayImpMestProcessor(param);
            if (!processor.Resolve(data.IMP_MEST_ID.Value, ref computedAmount, ref impMest))
            {
                return false;
            }

            if (data.Transaction.AMOUNT == 0)
            {
                data.Transaction.AMOUNT = computedAmount;
            }
            else if (data.Transaction.AMOUNT - computedAmount > Constant.BANK_PRICE_DIFFERENCE)
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param,
                    MOS.LibraryMessage.Message.Enum.HisTransaction_SoTienHoanUngKhongChoPhep);
                LogSystem.Warn("So tien hoan ung vuot qua tong tien tinh tu phieu xuat ban goc."
                    + " impMestId=" + data.IMP_MEST_ID.Value
                    + ", computed=" + computedAmount
                    + ", client=" + data.Transaction.AMOUNT);
                return false;
            }

            this.recentImpMestForRepay = impMest;
            return true;
        }

        /// <summary>
        /// Ghi nguoc REPAY_ID vao HIS_IMP_MEST sau khi tao giao dich hoan ung thanh cong.
        /// </summary>
        private void ProcessImpMestRepayId()
        {
            if (this.recentImpMestForRepay == null || this.recentHisTransaction == null)
            {
                return;
            }

            Dictionary<string, object> sqlParams = new Dictionary<string, object>();
            string sql = "UPDATE HIS_IMP_MEST SET REPAY_ID = :" + SqlBind.AddP(sqlParams, this.recentHisTransaction.ID)
                + " WHERE ID = :" + SqlBind.AddP(sqlParams, this.recentImpMestForRepay.ID);
            if (!DAOWorker.SqlDAO.Execute(sql, sqlParams))
            {
                throw new Exception("Cap nhat REPAY_ID vao HIS_IMP_MEST that bai. Rollback du lieu");
            }
            this.repayIdUpdatedOnImpMest = true;
        }

        private void RollbackData()
        {
            if (this.repayIdUpdatedOnImpMest && this.recentImpMestForRepay != null)
            {
                try
                {
                    Dictionary<string, object> rollbackParams = new Dictionary<string, object>();
                    string sql = "UPDATE HIS_IMP_MEST SET REPAY_ID = NULL WHERE ID = :" + SqlBind.AddP(rollbackParams, this.recentImpMestForRepay.ID);
                    if (!DAOWorker.SqlDAO.Execute(sql, rollbackParams))
                    {
                        LogSystem.Warn("Rollback REPAY_ID tren HIS_IMP_MEST that bai. impMestId=" + this.recentImpMestForRepay.ID);
                    }
                }
                catch (Exception ex)
                {
                    LogSystem.Error(ex);
                }
            }
            this.hisSeseBillRepayCreate.RollbackData();
            this.hisSeseDepoRepayCreate.RollbackData();
            this.hisTransactionCreate.RollbackData();
        }
    }
}
