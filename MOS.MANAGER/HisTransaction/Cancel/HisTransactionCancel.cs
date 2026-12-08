using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisBillFund;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisTreatment;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisExpMest;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisSeseDepoRepay;
using MOS.MANAGER.HisSeseBillRepay;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisExpMest.Common.Update;
using MOS.SDO;
using MOS.MANAGER.HisFinancePeriod;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.LibraryEventLog;
using MOS.MANAGER.HisVaccination;
using MOS.MANAGER.HisSereServDebt;
using MOS.MANAGER.HisServiceReq;
using MOS.UTILITY;
using System.Configuration;
using MOS.MANAGER.HisBranch;
using MOS.MANAGER.HisCancelReason;
using YTT.SDO;
using MOS.MANAGER.HisTransaction.Cancel.Epayment;
using MOS.MANAGER.HisTransactionExp;

namespace MOS.MANAGER.HisTransaction.Cancel
{
    public class HisTransactionCancel : BusinessBase
    {
        private HisSereServDepositUpdate hisSereServDepositUpdate;
        private HisSeseDepoRepayUpdate hisSeseDepoRepayUpdate;
        private HisExpMestUpdate hisExpMestUpdate;
        private HisVaccinationUpdate hisVaccinationUpdate;
        private HisTransactionUpdate hisTransactionDebtUpdate;
        private HisSereServDebtUpdate hisSereServDebtUpdate;
        private HisServiceReqUpdate hisServiceReqUpdate;

        private List<HIS_TRANSACTION> beforeUpdateHisTransactions = new List<HIS_TRANSACTION>();

        internal HisTransactionCancel()
            : base()
        {
            this.Init();
        }

        internal HisTransactionCancel(CommonParam paramDelete)
            : base(paramDelete)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisSereServDepositUpdate = new HisSereServDepositUpdate(param);
            this.hisSeseDepoRepayUpdate = new HisSeseDepoRepayUpdate(param);
            this.hisExpMestUpdate = new HisExpMestUpdate(param);
            this.hisVaccinationUpdate = new HisVaccinationUpdate(param);
            this.hisTransactionDebtUpdate = new HisTransactionUpdate(param);
            this.hisSereServDebtUpdate = new HisSereServDebtUpdate(param);
            this.hisServiceReqUpdate = new HisServiceReqUpdate(param);
        }

        /// <summary>
        /// Huy giao dich
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        internal bool Cancel(HisTransactionCancelSDO data, ref HIS_TRANSACTION resultData)
        {
            //Co danh sach giao dich huy kem (cung lan thanh toan hai so) thi huy ca nhom
            if (data != null && IsNotNullOrEmpty(data.RelatedTransactionIds))
            {
                return this.CancelSession(data, ref resultData);
            }

            bool result = false;
            try
            {
                bool valid = true;
                V_HIS_CASHIER_ROOM cashierRoom = null;
                HIS_TRANSACTION raw = null;
                HIS_TREATMENT hisTreatment = null;
                List<HIS_SERE_SERV_DEPOSIT> hisSereServDeposits = null;
                HisTransactionCheck checker = new HisTransactionCheck(param);
                HisTransactionCancelCheck cancelChecker = new HisTransactionCancelCheck(param);

                valid = valid && cancelChecker.VerifyRequireField(data);
                valid = valid && cancelChecker.HasPermission(data.RequestRoomId, ref cashierRoom);
                valid = valid && checker.VerifyId(data.TransactionId, ref raw);
                valid = valid && this.VerifyTransaction(data, raw, ref hisTreatment, ref hisSereServDeposits);
                //Kiem tra truoc cac chan dang nam trong buoc xu ly (nhu CancelSession), de chan thi chua ghi gi
                List<long> billIdsHasFund = new List<long>();
                valid = valid && this.VerifySereServBill(raw);
                valid = valid && this.VerifyBillFund(raw, billIdsHasFund);
                valid = valid && this.VerifySeseDepoRepay(raw);

                if (valid)
                {
                    List<string> sqls = new List<string>();
                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                    this.ProcessTransaction(data, raw, cashierRoom);
                    this.ProcessSereServBill(raw, ref sqls, ref sqlParams);
                    this.ProcessSereServDeposit(raw, hisSereServDeposits);
                    this.ProcessServiceReq(raw, hisSereServDeposits);
                    this.ProcessSereServDept(raw);
                    this.ProcessDebt(raw);
                    this.ProcessSeseDepoRepay(raw);
                    this.ProcessSeseBillRepay(raw, ref sqls, ref sqlParams);
                    this.ProcessSaleExpMest(raw);
                    this.ProcessVaccination(raw);

                    //Xoa HIS_BILL_FUND (khong hoan tac duoc) gom vao lan chay cuoi, cung khoi lenh voi cap nhat HIS_SERE_SERV_BILL:
                    //buoc nao truoc do loi thi dong quy van con nguyen
                    foreach (long billId in billIdsHasFund)
                    {
                        sqls.Add("DELETE FROM HIS_BILL_FUND WHERE BILL_ID = :" + SqlBind.AddP(sqlParams, billId));
                    }
                    if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("sqls faild. sqls: " + sqls.ToString());
                    }

                    resultData = raw;
                    result = true;
                    if (raw.TREATMENT_ID.HasValue)
                    {
                        new EventLogGenerator(EventLog.Enum.HisTransaction_HuyGiaoDichBenhNhan).TreatmentCode(raw.TDL_TREATMENT_CODE).TransactionCode(raw.TRANSACTION_CODE).Run();
                    }
                    else
                    {
                        new EventLogGenerator(EventLog.Enum.HisTransaction_HuyGiaoDich).TransactionCode(raw.TRANSACTION_CODE).Run();
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.Rollback();
                param.HasException = true;
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Cac dieu kien chan khi huy mot giao dich
        /// </summary>
        private bool VerifyTransaction(HisTransactionCancelSDO data, HIS_TRANSACTION raw, ref HIS_TREATMENT hisTreatment, ref List<HIS_SERE_SERV_DEPOSIT> hisSereServDeposits)
        {
            bool valid = true;
            V_HIS_ACCOUNT_BOOK hisAccountBook = null;
            HisTransactionCheck checker = new HisTransactionCheck(param);
            HisTransactionCancelCheck cancelChecker = new HisTransactionCancelCheck(param);
            HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);

            valid = valid && checker.IsNotCollect(raw);
            //Neu cau hinh DELETE_TRANSACTION_ON_QR_CANCEL = 1 hoac 2 va giao dich co thong tin yeu cau giao dich (TRANS_REQ_ID khac null) thi khong kiem tra trang thai khoa
            int deleteTransOnQrCancel = HisTransReqCFG.DELETE_TRANSACTION_ON_QR_CANCEL;
            bool skipUnLockCheck = (deleteTransOnQrCancel == 1 || deleteTransOnQrCancel == 2) && raw.TRANS_REQ_ID.HasValue;
            if (!skipUnLockCheck)
            {
                valid = valid && checker.IsUnLock(raw);
            }
            valid = valid && checker.IsUnCancel(raw);
            valid = valid && checker.HasNotFinancePeriod(raw);
            valid = valid && checker.HasNoNationalCode(raw);
            valid = valid && cancelChecker.IsValidTime(data.CancelTime, raw.TRANSACTION_TIME);
            valid = valid && checker.HasNoDeptId(raw);
            valid = valid && checker.IsUnlockAccountBook(raw.ACCOUNT_BOOK_ID, ref hisAccountBook);

            //check ho so dieu tri voi cac giao dich gan lien voi ho so dieu tri
            if (raw.TREATMENT_ID.HasValue && !raw.SALE_TYPE_ID.HasValue)
            {
                if (raw.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__NO)
                {
                    valid = valid && treatmentChecker.IsUnLock(raw.TREATMENT_ID.Value, ref hisTreatment);//chi cho cap nhat khi chua duyet khoa tai chinh
                    valid = valid && treatmentChecker.IsUnTemporaryLock(hisTreatment);
                    valid = valid && treatmentChecker.HasNoHeinApproval(raw.TREATMENT_ID.Value);//chi cho cap nhat khi chua duyet bhyt
                    valid = valid && treatmentChecker.IsUnLockHein(hisTreatment);//chi cho cap nhat khi chua duyet khoa BH
                    //Neu cau hinh DELETE_TRANSACTION_ON_QR_CANCEL = 1/2 va giao dich co thong tin yeu cau giao dich (skipUnLockCheck = true) thi bo qua kiem tra so du kha dung
                    valid = valid && checker.IsAlowCancelDeposit(raw, ref hisSereServDeposits, skipUnLockCheck);
                }

                valid = valid && cancelChecker.HasNoProcessedServiceReq(raw, hisTreatment);
            }

            //Hoan ung theo dich vu thanh toan (HIS_SESE_BILL_REPAY): thanh toan con hoan ung thi phai huy hoan ung truoc,
            //hoan ung thi kiem tra dich vu khong thuc hien va HDDT cua giao dich thanh toan goc
            valid = valid && cancelChecker.HasNoSeseBillRepay(raw);
            valid = valid && cancelChecker.IsAllowCancelSeseBillRepay(raw);
            return valid;
        }

        /// <summary>
        /// Huy giao dich kem cac giao dich cung lan thanh toan hai so (RelatedTransactionIds).
        /// Kiem tra tat ca truoc, huy tron goi: mot giao dich khong huy duoc thi khong giao dich nao bi huy
        /// </summary>
        private bool CancelSession(HisTransactionCancelSDO data, ref HIS_TRANSACTION resultData)
        {
            bool result = false;
            HIS_TRANSACTION main = null;
            HIS_TRANSACTION processing = null;
            try
            {
                bool valid = true;
                V_HIS_CASHIER_ROOM cashierRoom = null;
                List<HIS_TRANSACTION> relates = null;
                HisTransactionCheck checker = new HisTransactionCheck(param);
                HisTransactionCancelCheck cancelChecker = new HisTransactionCancelCheck(param);

                valid = valid && cancelChecker.VerifyRequireField(data);
                valid = valid && cancelChecker.HasPermission(data.RequestRoomId, ref cashierRoom);
                valid = valid && checker.VerifyId(data.TransactionId, ref main);
                valid = valid && this.VerifySession(data, main, ref relates);
                if (!valid)
                {
                    return false;
                }

                List<HIS_TRANSACTION> transactions = new List<HIS_TRANSACTION>() { main };
                transactions.AddRange(relates);

                //Kiem tra tat ca giao dich truoc khi huy giao dich dau tien, gom ca cac chan dang nam trong buoc xu ly
                Dictionary<long, List<HIS_SERE_SERV_DEPOSIT>> dicSereServDeposits = new Dictionary<long, List<HIS_SERE_SERV_DEPOSIT>>();
                List<long> billIdsHasFund = new List<long>();
                foreach (HIS_TRANSACTION raw in transactions)
                {
                    HIS_TREATMENT hisTreatment = null;
                    List<HIS_SERE_SERV_DEPOSIT> hisSereServDeposits = null;
                    bool ok = this.VerifyTransaction(data, raw, ref hisTreatment, ref hisSereServDeposits)
                        && this.VerifySereServBill(raw)
                        && this.VerifyBillFund(raw, billIdsHasFund)
                        && this.VerifySeseDepoRepay(raw);
                    if (!ok)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichCungLanThanhToanKhongHuyDuoc, raw.TRANSACTION_CODE);
                        return false;
                    }
                    dicSereServDeposits[raw.ID] = hisSereServDeposits;
                }

                //Huy tung giao dich. Cap nhat HIS_SERE_SERV_BILL va xoa HIS_BILL_FUND (khong hoan tac duoc) gom chay 1 lan sau cung
                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                foreach (HIS_TRANSACTION raw in transactions)
                {
                    processing = raw;
                    HisTransactionCancelSDO sdo = new HisTransactionCancelSDO();
                    sdo.TransactionId = raw.ID;
                    sdo.RequestRoomId = data.RequestRoomId;
                    sdo.CancelReason = data.CancelReason;
                    sdo.CancelReasonId = data.CancelReasonId;
                    sdo.CancelTime = data.CancelTime;
                    sdo.IsInternal = data.IsInternal;
                    sdo.RelatedTransactionIds = null;

                    List<HIS_SERE_SERV_DEPOSIT> hisSereServDeposits = dicSereServDeposits[raw.ID];
                    this.ProcessTransaction(sdo, raw, cashierRoom);
                    this.ProcessSereServBill(raw, ref sqls, ref sqlParams);
                    this.ProcessSereServDeposit(raw, hisSereServDeposits);
                    this.ProcessServiceReq(raw, hisSereServDeposits);
                    this.ProcessSereServDept(raw);
                    this.ProcessDebt(raw);
                    this.ProcessSeseDepoRepay(raw);
                    this.ProcessSeseBillRepay(raw, ref sqls, ref sqlParams);
                    this.ProcessSaleExpMest(raw);
                    this.ProcessVaccination(raw);
                }
                processing = null;

                foreach (long billId in billIdsHasFund)
                {
                    sqls.Add("DELETE FROM HIS_BILL_FUND WHERE BILL_ID = :" + SqlBind.AddP(sqlParams, billId));
                }
                if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    throw new Exception("sqls faild. sqls: " + String.Join(";", sqls));
                }

                resultData = main;
                result = true;
                foreach (HIS_TRANSACTION raw in transactions)
                {
                    if (raw.TREATMENT_ID.HasValue)
                    {
                        new EventLogGenerator(EventLog.Enum.HisTransaction_HuyGiaoDichBenhNhan).TreatmentCode(raw.TDL_TREATMENT_CODE).TransactionCode(raw.TRANSACTION_CODE).Run();
                    }
                    else
                    {
                        new EventLogGenerator(EventLog.Enum.HisTransaction_HuyGiaoDich).TransactionCode(raw.TRANSACTION_CODE).Run();
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.Rollback();
                HIS_TRANSACTION failed = processing ?? main;
                if (failed != null)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichCungLanThanhToanKhongHuyDuoc, failed.TRANSACTION_CODE);
                }
                param.HasException = true;
                result = false;
            }
            return result;
        }

        /// <summary>
        /// Giao dich huy kem phai cung lan thanh toan voi giao dich chinh:
        /// - Cung SESSION_CODE (khac rong) va khong phai hoa don dieu chinh, hoac
        /// - La hoa don dieu chinh cua giao dich chinh hay cua giao dich cung SESSION_CODE
        /// Giao dich da huy thi bo qua
        /// </summary>
        private bool VerifySession(HisTransactionCancelSDO data, HIS_TRANSACTION main, ref List<HIS_TRANSACTION> relates)
        {
            List<long> ids = data.RelatedTransactionIds.Where(o => o != main.ID).Distinct().ToList();
            List<HIS_TRANSACTION> founds = IsNotNullOrEmpty(ids) ? new HisTransactionGet().GetByIds(ids) : null;
            if (founds == null)
            {
                founds = new List<HIS_TRANSACTION>();
            }

            long missingId = ids.FirstOrDefault(id => !founds.Exists(o => o.ID == id));
            if (missingId > 0)
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichKhongCungLanThanhToan, missingId.ToString(), main.TRANSACTION_CODE);
                return false;
            }

            relates = founds.Where(o => o.IS_CANCEL != Constant.IS_TRUE).ToList();

            List<long> sessionIds = new List<long>() { main.ID };
            if (!String.IsNullOrWhiteSpace(main.SESSION_CODE))
            {
                sessionIds.AddRange(relates.Where(o => o.IS_ADJUSTMENT != Constant.IS_TRUE && o.SESSION_CODE == main.SESSION_CODE).Select(o => o.ID));
            }

            HIS_TRANSACTION invalid = relates.FirstOrDefault(o => !sessionIds.Contains(o.ID)
                && !(o.IS_ADJUSTMENT == Constant.IS_TRUE && o.ORIGINAL_TRANSACTION_ID.HasValue && sessionIds.Contains(o.ORIGINAL_TRANSACTION_ID.Value)));
            if (invalid != null)
            {
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichKhongCungLanThanhToan, invalid.TRANSACTION_CODE, main.TRANSACTION_CODE);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Kiem tra truoc cac chan dang nam trong ProcessSereServBill
        /// </summary>
        private bool VerifySereServBill(HIS_TRANSACTION data)
        {
            if (data.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT
                || !data.TREATMENT_ID.HasValue)
            {
                return true;
            }
            List<V_HIS_SERE_SERV_BILL> hisSereServBills = new HisSereServBillGet().GetViewByBillId(data.ID);
            if (!IsNotNullOrEmpty(hisSereServBills))
            {
                return true;
            }

            List<long> serviceReqIds = hisSereServBills
                    .Where(o => o.SERVICE_REQ_ID.HasValue && o.TDL_SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONK && o.AMOUNT > 0)
                    .Select(o => o.SERVICE_REQ_ID.Value)
                    .ToList();
            if (IsNotNullOrEmpty(serviceReqIds))
            {
                HisExpMestFilterQuery filter = new HisExpMestFilterQuery();
                filter.SERVICE_REQ_IDs = serviceReqIds;
                filter.EXP_MEST_STT_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE;
                List<HIS_EXP_MEST> expMests = new HisExpMestGet().Get(filter);
                if (IsNotNullOrEmpty(expMests))
                {
                    string expMestCodeStr = string.Join(",", expMests.Select(o => o.EXP_MEST_CODE).ToList());
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisBill_BenhNhanDaLinhThuoc, expMestCodeStr);
                    return false;
                }
            }

            if (!new HisSereServCheck(param).HasNoInvoice(hisSereServBills.Select(s => s.SERE_SERV_ID).ToList()))
            {
                return false;
            }

            Mapper.CreateMap<V_HIS_SERE_SERV_BILL, HIS_SERE_SERV_BILL>();
            List<HIS_SERE_SERV_BILL> sereServBills = Mapper.Map<List<HIS_SERE_SERV_BILL>>(hisSereServBills);
            return new HisSereServBillCheck(param).IsUnLock(sereServBills);
        }

        /// <summary>
        /// Kiem tra truoc cac chan khi xoa HIS_BILL_FUND (giong HisBillFundTruncate.TruncateList)
        /// </summary>
        private bool VerifyBillFund(HIS_TRANSACTION data, List<long> billIdsHasFund)
        {
            if (data.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT)
            {
                return true;
            }
            List<HIS_BILL_FUND> billFunds = new HisBillFundGet().GetByBillId(data.ID);
            if (!IsNotNullOrEmpty(billFunds))
            {
                return true;
            }

            bool valid = true;
            HisBillFundCheck checker = new HisBillFundCheck(param);
            foreach (HIS_BILL_FUND billFund in billFunds)
            {
                valid = valid && checker.IsUnLock(billFund.ID);
                valid = valid && checker.CheckConstraint(billFund.ID);
            }
            if (valid)
            {
                billIdsHasFund.Add(data.ID);
            }
            return valid;
        }

        /// <summary>
        /// Kiem tra truoc cac chan dang nam trong ProcessSeseDepoRepay
        /// </summary>
        private bool VerifySeseDepoRepay(HIS_TRANSACTION data)
        {
            if (data.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU)
            {
                return true;
            }
            List<HIS_SESE_DEPO_REPAY> hisSeseDepoRepays = new HisSeseDepoRepayGet().GetByRepayId(data.ID);
            if (!IsNotNullOrEmpty(hisSeseDepoRepays))
            {
                return true;
            }
            List<V_HIS_SESE_DEPO_REPAY> views = new HisSeseDepoRepayGet().GetViewByRepayId(data.ID);
            List<long> sereServIds = views.Select(s => s.SERE_SERV_ID).Distinct().ToList();
            List<HIS_SERE_SERV> hisSereServs = new HisSereServGet(param).GetByIds(sereServIds);
            if (!new HisSereServCheck().HasExecute(hisSereServs))
            {
                MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSereServ_DichVuKhongThucHienKhongChoPhepHuyHoanUng);
                return false;
            }
            return true;
        }

        private void ProcessDebt(HIS_TRANSACTION raw)
        {
            if (raw != null && raw.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT)
            {
                List<HIS_TRANSACTION> debts = new HisTransactionGet().GetByDebtBillId(raw.ID);
                if (IsNotNullOrEmpty(debts))
                {
                    Mapper.CreateMap<HIS_TRANSACTION, HIS_TRANSACTION>();
                    List<HIS_TRANSACTION> befores = Mapper.Map<List<HIS_TRANSACTION>>(debts);
                    debts.ForEach(o => o.DEBT_BILL_ID = null);

                    if (!this.hisTransactionDebtUpdate.UpdateList(debts, befores))
                    {
                        throw new Exception("Cap nhat DEBT_BILL_ID that bai");
                    }
                }
            }
        }

        private void ProcessTransaction(HisTransactionCancelSDO data, HIS_TRANSACTION raw, V_HIS_CASHIER_ROOM cashierRoom)
        {
            Mapper.CreateMap<HIS_TRANSACTION, HIS_TRANSACTION>();
            HIS_TRANSACTION before = Mapper.Map<HIS_TRANSACTION>(raw);

            raw.CANCEL_REASON = data.CancelReason;
            raw.IS_CANCEL = MOS.UTILITY.Constant.IS_TRUE;
            raw.CANCEL_CASHIER_ROOM_ID = cashierRoom.ID;
            raw.CANCEL_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
            raw.CANCEL_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
            raw.CANCEL_TIME = data.CancelTime;
            raw.CANCEL_REASON_ID = data.CancelReasonId;

            //Xu ly nghiep vu giao dich the (thanh toan dien tu)
            bool condition = false;
            if (((raw.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT) || (raw.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU))
                && raw.PAY_FORM_ID == IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__THE
                && data.IsInternal == false)
            {
                condition = true;
            }

            if (condition == true)
            {
                if (!new HisTransactionCancelEpaymentProccessor(param).Run(data, raw, cashierRoom))
                {
                    throw new Exception("Goi sang he thong the Huy giao dich that bai");
                }
            }

            if (!DAOWorker.HisTransactionDAO.Update(raw))
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisTransaction_CapNhatThatBai);
                throw new Exception("Huy giao dich that bai" + LogUtil.TraceData("raw", raw));
            }
            this.beforeUpdateHisTransactions.Add(before);
        }

        private void ProcessSereServBill(HIS_TRANSACTION data, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            //Lay ra cac sereServ co billId
            if (data.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT
                || !data.TREATMENT_ID.HasValue)
            {
                return;
            }
            List<V_HIS_SERE_SERV_BILL> hisSereServBills = new HisSereServBillGet().GetViewByBillId(data.ID);

            if (IsNotNullOrEmpty(hisSereServBills))
            {
                //Kiem tra xem BN co don nao da linh thuoc va chua thu hoi het hay ko
                List<long> serviceReqIds = hisSereServBills
                        .Where(o => o.SERVICE_REQ_ID.HasValue && o.TDL_SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONK && o.AMOUNT > 0)
                        .Select(o => o.SERVICE_REQ_ID.Value)
                        .ToList();

                //Kiem tra neu don phong kham da thuc xuat thi khong cho phep huy thanh toan
                if (IsNotNullOrEmpty(serviceReqIds))
                {
                    HisExpMestFilterQuery filter = new HisExpMestFilterQuery();
                    filter.SERVICE_REQ_IDs = serviceReqIds;
                    filter.EXP_MEST_STT_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE;
                    List<HIS_EXP_MEST> expMests = new HisExpMestGet().Get(filter);

                    if (IsNotNullOrEmpty(expMests))
                    {
                        List<string> expMestCodes = expMests.Select(o => o.EXP_MEST_CODE).ToList();
                        string expMestCodeStr = string.Join(",", expMestCodes);
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisBill_BenhNhanDaLinhThuoc, expMestCodeStr);
                        throw new Exception("Benh nhan da linh thuoc, khong cho phep huy hoa don neu chua thu hoi het");
                    }
                }

                if (!new HisSereServCheck(param).HasNoInvoice(hisSereServBills.Select(s => s.SERE_SERV_ID).ToList()))
                {
                    throw new Exception("Rollback du lieu. ket thuc nghiep vu");
                }


                Mapper.CreateMap<V_HIS_SERE_SERV_BILL, HIS_SERE_SERV_BILL>();
                //List<HIS_SERE_SERV_BILL> toUpdates = Mapper.Map<List<HIS_SERE_SERV_BILL>>(hisSereServBills);
                List<HIS_SERE_SERV_BILL> beforeUpdates = Mapper.Map<List<HIS_SERE_SERV_BILL>>(hisSereServBills);

                if (!new HisSereServBillCheck(param).IsUnLock(beforeUpdates))
                {
                    throw new Exception("HisSereServBillCheck.IsUnLock. ket thuc nghiep vu");
                }
                string sql = "UPDATE HIS_SERE_SERV_BILL SET IS_CANCEL = 1 WHERE BILL_ID = :" + SqlBind.AddP(sqlParams, data.ID);
                sqls.Add(sql);
            }
        }

        private void ProcessSereServDeposit(HIS_TRANSACTION data, List<HIS_SERE_SERV_DEPOSIT> hisSereServDeposits)
        {
            if (data.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU || !IsNotNullOrEmpty(hisSereServDeposits))
                return;
            Mapper.CreateMap<HIS_SERE_SERV_DEPOSIT, HIS_SERE_SERV_DEPOSIT>();
            List<HIS_SERE_SERV_DEPOSIT> beforeUpdates = Mapper.Map<List<HIS_SERE_SERV_DEPOSIT>>(hisSereServDeposits);
            hisSereServDeposits.ForEach(o => o.IS_CANCEL = MOS.UTILITY.Constant.IS_TRUE);
            if (!this.hisSereServDepositUpdate.UpdateList(hisSereServDeposits, beforeUpdates, true))
            {
                throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
            }
        }

        private void ProcessSeseDepoRepay(HIS_TRANSACTION data)
        {
            if (data.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU)
            {
                return;
            }

            List<HIS_SESE_DEPO_REPAY> hisSeseDepoRepays = new HisSeseDepoRepayGet().GetByRepayId(data.ID);
            if (IsNotNullOrEmpty(hisSeseDepoRepays))
            {
                //get view de lay sereServId check trang thang dang thuc hien
                List<V_HIS_SESE_DEPO_REPAY> views = new HisSeseDepoRepayGet().GetViewByRepayId(data.ID);
                List<long> sereServIds = views.Select(s => s.SERE_SERV_ID).Distinct().ToList();
                List<HIS_SERE_SERV> hisSereServs = new HisSereServGet(param).GetByIds(sereServIds);

                //Neu dich vu o trang thai khong thuc hien thi khong cho huy hoan ung, nguoi dung phai tich thuc hien thi moi cho phep huy
                if (!new HisSereServCheck().HasExecute(hisSereServs))
                {
                    MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisSereServ_DichVuKhongThucHienKhongChoPhepHuyHoanUng);
                    throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                }

                Mapper.CreateMap<HIS_SESE_DEPO_REPAY, HIS_SESE_DEPO_REPAY>();
                List<HIS_SESE_DEPO_REPAY> beforeUpdates = Mapper.Map<List<HIS_SESE_DEPO_REPAY>>(hisSeseDepoRepays);
                hisSeseDepoRepays.ForEach(o => o.IS_CANCEL = MOS.UTILITY.Constant.IS_TRUE);
                if (!this.hisSeseDepoRepayUpdate.UpdateList(hisSeseDepoRepays, beforeUpdates))
                {
                    throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                }
            }
        }

        /// <summary>
        /// Huy hoan ung theo dich vu thanh toan: danh dau huy HIS_SESE_BILL_REPAY, gom vao khoi lenh sqls chay cuoi
        /// (cung khoi lenh voi cap nhat HIS_SERE_SERV_BILL, xoa HIS_BILL_FUND)
        /// </summary>
        private void ProcessSeseBillRepay(HIS_TRANSACTION data, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            if (data.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU)
            {
                return;
            }
            List<HIS_SESE_BILL_REPAY> hisSeseBillRepays = new HisSeseBillRepayGet().GetByRepayId(data.ID);
            if (IsNotNullOrEmpty(hisSeseBillRepays))
            {
                sqls.Add("UPDATE HIS_SESE_BILL_REPAY SET IS_CANCEL = 1 WHERE REPAY_ID = :" + SqlBind.AddP(sqlParams, data.ID));
            }
        }

        private void ProcessSereServDept(HIS_TRANSACTION data)
        {
            if (data.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__NO)
            {
                return;
            }

            List<HIS_SERE_SERV_DEBT> sereServDepts = new HisSereServDebtGet().GetByDebtId(data.ID);
            if (IsNotNullOrEmpty(sereServDepts))
            {
                Mapper.CreateMap<HIS_SERE_SERV_DEBT, HIS_SERE_SERV_DEBT>();

                List<HIS_SERE_SERV_DEBT> beforeUpdates = Mapper.Map<List<HIS_SERE_SERV_DEBT>>(sereServDepts);

                sereServDepts.ForEach(o => o.IS_CANCEL = MOS.UTILITY.Constant.IS_TRUE);
                if (!this.hisSereServDebtUpdate.UpdateList(sereServDepts, beforeUpdates))
                {
                    throw new Exception("hisSereServDebtUpdate. Ket thuc nghiep vu");
                }
            }
        }

        private void ProcessSaleExpMest(HIS_TRANSACTION data)
        {
            //Neu la phieu xuat ban hoac phieu chot no nha thuoc thi can cap nhat lai phieu xuat ban
            if ((data.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT && data.SALE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SALE_TYPE.ID__SALE_EXP)
                || (data.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__NO && data.DEBT_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION.DEBT_TYPE__DRUG_STORE))
            {
                List<HIS_EXP_MEST> hisSaleExpMests = null;
                if (data.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT && data.SALE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SALE_TYPE.ID__SALE_EXP)
                {
                    hisSaleExpMests = new HisExpMestGet().GetByBillId(data.ID);
                }
                else
                {
                    hisSaleExpMests = new HisExpMestGet().GetByDebtId(data.ID);
                }

                if (IsNotNullOrEmpty(hisSaleExpMests))
                {
                    //Cau hinh DONOT_ALLOW_UNEXPORT_SALE_WHEN_HAS_TRANSACTION bat buoc huy giao dich thanh toan TRUOC roi moi huy thuc xuat
                    //--> khong chan huy giao dich thanh toan theo MUST_BILL nua, neu khong 2 chot khoa lan nhau (phieu ket vinh vien)
                    //Giao dich chot no (DEBT_ID) khong bi chot ben huy thuc xuat nen giu nguyen
                    if (((data.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT && data.SALE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SALE_TYPE.ID__SALE_EXP && !HisExpMestCFG.DONOT_ALLOW_UNEXPORT_SALE_WHEN_HAS_TRANSACTION)
                        || data.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__NO)
                        && HisExpMestCFG.EXPORT_SALE_MUST_BILL)
                    {
                        List<string> codes = hisSaleExpMests.Where(e => e.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE).Select(s => s.EXP_MEST_CODE).ToList();

                        if (IsNotNullOrEmpty(codes))
                        {
                            MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransaction_PhieuXuatBanChuaHuyThucXuat, String.Join(",", codes));
                            throw new Exception("Phieu xuat ban chua huy thuc xuat. Khong cho phep huy giao dich");
                        }
                    }

                    Mapper.CreateMap<HIS_EXP_MEST, HIS_EXP_MEST>();
                    List<HIS_EXP_MEST> befores = Mapper.Map<List<HIS_EXP_MEST>>(hisSaleExpMests);
                    hisSaleExpMests.ForEach(o =>
                    {
                        if (data.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT)
                        {
                            o.BILL_ID = null;
                        }
                        if (data.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__NO)
                        {
                            o.DEBT_ID = null;
                        }
                        o.CASHIER_LOGINNAME = null;
                        o.CASHIER_USERNAME = null;
                    });
                    if (!this.hisExpMestUpdate.UpdateTransactionId(hisSaleExpMests, befores))
                    {
                        throw new Exception("hisExpMestUpdate. Rollback du lieu. Ket thuc nghiep vu");
                    }
                }
                else if (this.IsOrphanSaleBill(data))
                {
                    //Giao dich thu tien phieu xuat ban bi mat lien ket (phieu da duoc thu o giao dich khac) --> cho phep huy, khong cap nhat phieu xuat
                    LogSystem.Warn("Huy giao dich thanh toan xuat ban khong con phieu xuat ban nao tro ve (BILL_ID). Cac phieu trong HIS_TRANSACTION_EXP da duoc thanh toan o giao dich khac. TRANSACTION_CODE: " + data.TRANSACTION_CODE);
                }
                else
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    throw new Exception("Huy giao dich thanh toan xuat ban, nhung khong lay duoc phieu xuat ban tuong ung");
                }
            }
        }

        /// <summary>
        /// Giao dich thanh toan xuat ban "mo coi": khong con phieu nao co BILL_ID tro ve,
        /// nhung lich su HIS_TRANSACTION_EXP cho thay tat ca cac phieu cua giao dich deu da duoc gan vao giao dich thanh toan khac
        /// </summary>
        private bool IsOrphanSaleBill(HIS_TRANSACTION data)
        {
            if (data.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT || data.SALE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SALE_TYPE.ID__SALE_EXP)
            {
                return false;
            }
            List<HIS_TRANSACTION_EXP> transactionExps = new HisTransactionExpGet().GetByTransactionId(data.ID);
            if (!IsNotNullOrEmpty(transactionExps) || transactionExps.Any(o => !o.EXP_MEST_ID.HasValue))
            {
                return false;
            }
            List<long> expMestIds = transactionExps.Select(o => o.EXP_MEST_ID.Value).Distinct().ToList();
            List<HIS_EXP_MEST> expMests = new HisExpMestGet().GetByIds(expMestIds);
            return expMests != null && expMests.Count == expMestIds.Count
                && expMests.All(o => o.BILL_ID.HasValue && o.BILL_ID.Value != data.ID);
        }

        private void ProcessVaccination(HIS_TRANSACTION data)
        {
            if (data.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT
                && data.SALE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SALE_TYPE.ID__SALE_VACCIN)
            {
                List<HIS_VACCINATION> vaccinations = new HisVaccinationGet().GetByBillId(data.ID);
                if (IsNotNullOrEmpty(vaccinations))
                {
                    Mapper.CreateMap<HIS_VACCINATION, HIS_VACCINATION>();
                    List<HIS_VACCINATION> befores = Mapper.Map<List<HIS_VACCINATION>>(vaccinations);

                    vaccinations.ForEach(o =>
                    {
                        o.BILL_ID = null;
                    });
                    if (!this.hisVaccinationUpdate.UpdateList(vaccinations, befores))
                    {
                        throw new Exception("hisVaccinationUpdate. Rollback du lieu. Ket thuc nghiep vu");
                    }
                }
                else
                {
                    LogSystem.Warn("Huy giao dich thanh toan vaccin, nhung khong lay duoc yeu cau tiem vaccin nao tuong ung");
                }
            }
        }

        private void ProcessServiceReq(HIS_TRANSACTION data, List<HIS_SERE_SERV_DEPOSIT> hisSereServDeposits)
        {
            if (data.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU && IsNotNullOrEmpty(hisSereServDeposits))
            {
                List<long> serviceReqIds = hisSereServDeposits.Where(o => o.TDL_SERVICE_REQ_ID != null).Select(s => s.TDL_SERVICE_REQ_ID.Value).Distinct().ToList();
                if (IsNotNullOrEmpty(serviceReqIds))
                {
                    List<HIS_SERVICE_REQ> serviceReqs = new HisServiceReqGet().GetByIds(serviceReqIds);
                    serviceReqs = serviceReqs.Where(o => o.IS_COLLECTED == Constant.IS_TRUE).ToList();
                    if (IsNotNullOrEmpty(serviceReqs))
                    {
                        Mapper.CreateMap<HIS_SERVICE_REQ, HIS_SERVICE_REQ>();
                        List<HIS_SERVICE_REQ> befores = Mapper.Map<List<HIS_SERVICE_REQ>>(serviceReqs);
                        serviceReqs.ForEach(o => o.IS_COLLECTED = null);

                        if (!this.hisServiceReqUpdate.UpdateList(serviceReqs, befores))
                        {
                            throw new Exception("hisServiceReqUpdate. Ket thuc nghiep vu");
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Rollback du lieu
        /// </summary>
        /// <returns></returns>
        internal void Rollback()
        {
            if (IsNotNullOrEmpty(this.beforeUpdateHisTransactions))
            {
                if (!DAOWorker.HisTransactionDAO.UpdateList(this.beforeUpdateHisTransactions))
                {
                    LogSystem.Warn("Rollback du lieu HisTransaction that bai, can kiem tra lai." + LogUtil.TraceData("HisTransactions", this.beforeUpdateHisTransactions));
                }
            }
            this.hisTransactionDebtUpdate.RollbackData();
            //if (this.hisSereServBillUpdate != null) this.hisSereServBillUpdate.RollbackData();
            if (this.hisSereServDepositUpdate != null) this.hisSereServDepositUpdate.RollbackData();
            if (this.hisSeseDepoRepayUpdate != null) this.hisSeseDepoRepayUpdate.RollbackData();
            if (this.hisExpMestUpdate != null) this.hisExpMestUpdate.RollbackData();
            if (this.hisVaccinationUpdate != null) this.hisVaccinationUpdate.RollbackData();
        }
    }
}
