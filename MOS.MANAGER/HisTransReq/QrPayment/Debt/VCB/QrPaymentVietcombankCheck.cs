using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisSeseTransReq;
using MOS.MANAGER.HisTransReq.VCB;
using MOS.MANAGER.HisTreatment;
using MOS.TDO;
using MOS.UTILITY;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisTransReq.QrPayment.Debt.VCB
{
    /// <summary>
    /// Kiem tra du lieu bao co Vietcombank ACQHUB (muc 3.4 Cap nhat tinh trang giao dich cho merchant).
    /// Ma loi tra ve theo muc 3.4.3 va bang ma loi chung muc 6.
    /// </summary>
    class QrPaymentVietcombankCheck : BusinessBase
    {
        internal QrPaymentVietcombankCheck(CommonParam param)
            : base(param)
        {

        }

        #region Buoc 1 - Xac thuc, doc du lieu, checksum

        /// <summary>Basic authentication (tuy chon). Chi kiem tra khi da cau hinh AdviceUser.</summary>
        internal bool VerifyAuthorization(string authorization, ref QrPaymentVietcombankResultTDO resultData)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(BankUtil.VCBAcqAdviceUser))
                {
                    return true;
                }

                string expected = "Basic " + Convert.ToBase64String(Encoding.UTF8.GetBytes(BankUtil.VCBAcqAdviceUser + ":" + (BankUtil.VCBAcqAdvicePassword ?? "")));
                if (string.IsNullOrWhiteSpace(authorization) || !string.Equals(authorization.Trim(), expected, StringComparison.Ordinal))
                {
                    resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_FAILED, "Unauthorized", null);
                    LogSystem.Error("VCB bao co: sai thong tin basic authentication");
                    return false;
                }
            }
            catch (Exception ex)
            {
                resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_FAILED, "Unauthorized", null);
                LogSystem.Error(ex);
                return false;
            }
            return true;
        }

        internal bool ParseInput(string rawBody, ref QrPaymentVietcombankTDO tdo, ref QrPaymentVietcombankResultTDO resultData)
        {
            try
            {
                tdo = JsonConvert.DeserializeObject<QrPaymentVietcombankTDO>(rawBody);
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                tdo = null;
            }

            if (tdo == null)
            {
                resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_INVALID_INPUT, "Invalid input", null);
                LogSystem.Error("VCB bao co: body khong dung dinh dang JSON");
                return false;
            }
            return true;
        }

        internal bool VerifyValid(QrPaymentVietcombankTDO tdo, ref QrPaymentVietcombankResultTDO resultData)
        {
            bool valid = true;
            try
            {
                if (string.IsNullOrWhiteSpace(tdo.payStatus)) throw new ArgumentNullException("tdo.payStatus");
                if (string.IsNullOrWhiteSpace(tdo.requestId)) throw new ArgumentNullException("tdo.requestId");
                if (string.IsNullOrWhiteSpace(tdo.payRef)) throw new ArgumentNullException("tdo.payRef");
                if (!tdo.amount.HasValue) throw new ArgumentNullException("tdo.amount");
                if (string.IsNullOrWhiteSpace(tdo.mid)) throw new ArgumentNullException("tdo.mid");
                if (string.IsNullOrWhiteSpace(tdo.tid)) throw new ArgumentNullException("tdo.tid");
                if (string.IsNullOrWhiteSpace(tdo.billNumber)) throw new ArgumentNullException("tdo.billNumber");
                if (string.IsNullOrWhiteSpace(tdo.checksum)) throw new ArgumentNullException("tdo.checksum");
            }
            catch (ArgumentNullException ex)
            {
                resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_INVALID_INPUT, "Invalid input", null);
                LogSystem.Error("VCB bao co: thieu thong tin bat buoc " + ex.ParamName);
                valid = false;
            }
            return valid;
        }

        /// <summary>Can AdviceChecksumKey (Web.config) va PartnerCode (cau hinh VCBInfo) de tinh checksum</summary>
        internal bool CheckConfig(ref HisTransReqCFG.VCBConfigInfo cfg, ref QrPaymentVietcombankResultTDO resultData)
        {
            cfg = HisTransReqCFG.CONFIG_VCB_INFO;
            if (string.IsNullOrWhiteSpace(BankUtil.VCBAcqAdviceChecksumKey) || !VCBUtil.IsAcqHub(cfg))
            {
                resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_INVALID_CONFIG, "Invalid configuration", null);
                LogSystem.Error("VCB bao co: thieu cau hinh MOS.MANAGER.Vietcombank.AcqHub.AdviceChecksumKey (Web.config) hoac PartnerCode (HIS.Desktop.Plugins.PaymentQrCode.VCBInfo)");
                return false;
            }
            return true;
        }

        /// <summary>checksum = MD5(requestId|mid|tid|billNumber|payRef|amount|payStatus|partnerCode|checksumKey)</summary>
        internal bool CheckSum(QrPaymentVietcombankTDO tdo, HisTransReqCFG.VCBConfigInfo cfg, ref QrPaymentVietcombankResultTDO resultData)
        {
            string expected = VCBUtil.MakeChecksum(BankUtil.VCBAcqAdviceChecksumKey,
                tdo.requestId, tdo.mid, tdo.tid, tdo.billNumber, tdo.payRef,
                VCBUtil.FormatAmount(tdo.amount.Value), tdo.payStatus, cfg.PartnerCode);
            if (!VCBUtil.IsChecksumMatch(expected, tdo.checksum))
            {
                resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_INVALID_CHECKSUM, "Invalid checksum", null);
                LogSystem.Error(string.Format("VCB bao co: sai checksum. billNumber={0} checksum={1} tinh lai={2}", tdo.billNumber, tdo.checksum, expected));
                return false;
            }
            return true;
        }

        #endregion

        #region Buoc 2 - Doi chieu yeu cau thanh toan

        /// <summary>
        /// Doi chieu HIS_TRANS_REQ theo billNumber (= TRANS_REQ_CODE).
        /// alreadyDone = true: bao co lap lai cho giao dich da ghi nhan (tra 05, khong xu ly lai).
        /// markFailed = true: loi nghiep vu, caller dat YCTT ve That bai.
        /// </summary>
        internal bool VerifyTransReq(QrPaymentVietcombankTDO tdo, HisTransReqCFG.VCBConfigInfo cfg,
            ref HIS_TRANS_REQ transReq, ref bool alreadyDone, ref bool markFailed,
            ref List<HIS_SESE_TRANS_REQ> lstSereTransReq, ref V_HIS_TREATMENT_FEE_1 fee,
            ref List<HIS_SERE_SERV> lstSereServ, ref HIS_DEPOSIT_REQ depositReq,
            ref QrPaymentVietcombankResultTDO resultData)
        {
            try
            {
                transReq = new HisTransReqGet().GetByCode(tdo.billNumber);
                if (!IsNotNull(transReq))
                {
                    resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_NOT_FOUND, "Data not found", null);
                    LogSystem.Error("VCB bao co: khong tim thay HIS_TRANS_REQ theo billNumber=" + tdo.billNumber);
                    return false;
                }

                if (!string.IsNullOrWhiteSpace(transReq.BANK) && transReq.BANK != BankUtil.BANK_VCB_STR)
                {
                    resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_FAILED, "Transaction is not VCB", null);
                    LogSystem.Error(string.Format("VCB bao co: YCTT khong phai cua VCB. BANK='{0}', billNumber={1}", transReq.BANK, tdo.billNumber));
                    return false;
                }

                if (transReq.TRANS_REQ_STT_ID.HasValue)
                {
                    if (transReq.TRANS_REQ_STT_ID.Value == BankUtil.TRANS_REQ_STT_ID_SUCCESS)
                    {
                        alreadyDone = true;
                        resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_DUPLICATE, "Transaction already succeed or Duplicate transaction", null);
                        if (!string.IsNullOrWhiteSpace(transReq.BANK_TRANS_CODE) && transReq.BANK_TRANS_CODE != tdo.payRef)
                        {
                            LogSystem.Error(string.Format("VCB bao co: NGHI VAN THANH TOAN TRUNG. YCTT da hoan thanh voi BANK_TRANS_CODE='{0}' nhung bao co payRef='{1}'. billNumber={2}",
                                transReq.BANK_TRANS_CODE, tdo.payRef, tdo.billNumber));
                        }
                        else
                        {
                            LogSystem.Info("VCB bao co: giao dich da duoc ghi nhan truoc do. billNumber=" + tdo.billNumber);
                        }
                        return true;
                    }

                    if (transReq.TRANS_REQ_STT_ID.Value == BankUtil.TRANS_REQ_STT_ID_FAIL || transReq.TRANS_REQ_STT_ID.Value == BankUtil.TRANS_REQ_STT_ID_CANCLE)
                    {
                        resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_FAILED, "Transaction was failed or cancelled", null);
                        LogSystem.Error(string.Format("VCB bao co: CANH BAO - tien vao nhung YCTT da That bai/Huy, can xu ly thu cong. billNumber={0} payRef={1} amount={2} TRANS_REQ_STT_ID={3}",
                            tdo.billNumber, tdo.payRef, tdo.amount, transReq.TRANS_REQ_STT_ID));
                        return false;
                    }
                }

                //Doi chieu paymentRef / merchant da luu khi sinh QR
                if (!string.IsNullOrWhiteSpace(transReq.BANK_TRANS_CODE) && transReq.BANK_TRANS_CODE != tdo.payRef)
                {
                    resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_FAILED, "payRef is invalid", null);
                    LogSystem.Error(string.Format("VCB bao co: payRef khong khop. HIS='{0}', VCB='{1}', billNumber={2}", transReq.BANK_TRANS_CODE, tdo.payRef, tdo.billNumber));
                    return false;
                }
                string mid = !string.IsNullOrWhiteSpace(transReq.MERCHANT_CODE) ? transReq.MERCHANT_CODE : cfg.MID;
                string tid = !string.IsNullOrWhiteSpace(transReq.TERMINAL_ID) ? transReq.TERMINAL_ID : cfg.TID;
                if ((!string.IsNullOrWhiteSpace(mid) && mid != tdo.mid) || (!string.IsNullOrWhiteSpace(tid) && tid != tdo.tid))
                {
                    resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_FAILED, "Merchant is invalid", null);
                    LogSystem.Error(string.Format("VCB bao co: mid/tid khong khop. HIS={0}/{1}, VCB={2}/{3}, billNumber={4}", mid, tid, tdo.mid, tdo.tid, tdo.billNumber));
                    return false;
                }

                if (Math.Abs(VCBUtil.RoundAmount(transReq.AMOUNT) - tdo.amount.Value) > Constant.BANK_PRICE_DIFFERENCE)
                {
                    markFailed = true;
                    resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_FAILED, "Amount is invalid", null);
                    LogSystem.Error(string.Format("VCB bao co: so tien khong khop. HIS_TRANS_REQ.AMOUNT={0}, VCB amount={1}, billNumber={2}", transReq.AMOUNT, tdo.amount, tdo.billNumber));
                    return false;
                }

                //Kiem tra vien phi / ho so
                if (transReq.TREATMENT_ID.HasValue)
                {
                    fee = new HisTreatmentGet(param).GetFeeView1ById(transReq.TREATMENT_ID.Value);
                    if (IsNotNull(fee) && fee.IS_ACTIVE != Constant.IS_TRUE && fee.IS_LOCK_HEIN == Constant.IS_TRUE
                        && transReq.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                    {
                        markFailed = true;
                        resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_FAILED, "Treatment is locked", null);
                        LogSystem.Error("VCB bao co: ho so da khoa vien phi. billNumber=" + tdo.billNumber);
                        return false;
                    }
                }
                else if (transReq.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION)
                {
                    markFailed = true;
                    resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_FAILED, "Transaction is invalid", null);
                    LogSystem.Error("VCB bao co: YCTT khong co TREATMENT_ID khi loai yeu cau khac thanh toan theo giao dich. billNumber=" + tdo.billNumber);
                    return false;
                }

                if (transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE
                    || transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
                {
                    lstSereTransReq = new HisSeseTransReqGet().GetByTransReqId(transReq.ID);
                }

                if (!this.ValidSeseTransReq(lstSereTransReq))
                {
                    markFailed = true;
                    resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_FAILED, "Service already paid", null);
                    LogSystem.Error("VCB bao co: ton tai dich vu da duoc thanh toan/tam ung o luong khac. billNumber=" + tdo.billNumber);
                    return false;
                }

                if (!this.ValidAmount(fee, transReq, lstSereTransReq, ref lstSereServ, ref depositReq))
                {
                    markFailed = true;
                    resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_FAILED, "Transaction detail is invalid", null);
                    LogSystem.Error("VCB bao co: chi tiet giao dich khong khop. billNumber=" + tdo.billNumber);
                    return false;
                }
            }
            catch (Exception ex)
            {
                param.HasException = true;
                resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_INTERNAL_ERROR, "Internal Server Occurs", null);
                LogSystem.Error(ex);
                return false;
            }
            return true;
        }

        #endregion

        #region Kiem tra nghiep vu dung chung

        internal bool ValidSeseTransReq(List<HIS_SESE_TRANS_REQ> hisSeseTransReq)
        {
            bool valid = true;
            try
            {
                if (IsNotNullOrEmpty(hisSeseTransReq))
                {
                    List<long> sereServId = hisSeseTransReq.Select(s => s.SERE_SERV_ID).ToList();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("SELECT * FROM HIS_SERE_SERV SESE WHERE");
                    sb.Append(" (EXISTS (SELECT 1 FROM HIS_SERE_SERV_BILL B WHERE SESE.ID = B.SERE_SERV_ID AND NVL(B.IS_CANCEL,0) = 0) ");
                    sb.Append(" OR EXISTS (SELECT 1 FROM HIS_SERE_SERV_DEPOSIT C WHERE SESE.ID = C.SERE_SERV_ID AND NVL(C.IS_CANCEL,0) = 0 ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SESE_DEPO_REPAY D WHERE D.SERE_SERV_DEPOSIT_ID = C.ID AND NVL(D.IS_CANCEL,0) = 0))) ");
                    sb.Append(" AND %IN_CLAUSE% ");

                    Dictionary<string, object> ps = new Dictionary<string, object>(); //bind IN-list qua SqlBind.AddIn (thay AddInClause)
                    string sql = sb.ToString().Replace("%IN_CLAUSE%", SqlBind.AddIn(ps, "SESE.ID", sereServId));

                    List<HIS_SERE_SERV> ss = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sql, ps);
                    if (IsNotNullOrEmpty(ss))
                    {
                        LogSystem.Error("VCB bao co: ton tai dich vu da duoc thanh toan/tam ung. HIS_SERE_SERV.ID: " + string.Join(", ", ss.Select(s => s.ID)));
                        valid = false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        internal bool ValidAmount(V_HIS_TREATMENT_FEE_1 treatmentFee, HIS_TRANS_REQ raw,
            List<HIS_SESE_TRANS_REQ> hisSeseTransReq, ref List<HIS_SERE_SERV> sereServ, ref HIS_DEPOSIT_REQ depositReq)
        {
            bool valid = true;
            try
            {
                if (treatmentFee != null && (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ
                    || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE))
                {
                    if (!IsNotNullOrEmpty(hisSeseTransReq))
                    {
                        LogSystem.Error("VCB bao co: khong co chi tiet giao dich");
                        return false;
                    }

                    List<long> sereServId = hisSeseTransReq.Select(s => s.SERE_SERV_ID).ToList();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("SELECT * FROM HIS_SERE_SERV SESE WHERE SESE.TDL_TREATMENT_ID = :param1");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_BILL B WHERE SESE.ID = B.SERE_SERV_ID AND NVL(B.IS_CANCEL,0) = 0) ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_DEPOSIT C WHERE SESE.ID = C.SERE_SERV_ID AND NVL(C.IS_CANCEL,0) = 0 ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SESE_DEPO_REPAY D WHERE D.SERE_SERV_DEPOSIT_ID = C.ID AND NVL(D.IS_CANCEL,0) = 0)) ");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_DEBT E WHERE SESE.ID = E.SERE_SERV_ID AND NVL(E.IS_CANCEL,0) = 0) ");
                    sb.Append(" AND SESE.VIR_TOTAL_PATIENT_PRICE > 0 ");
                    sb.Append(" AND SESE.SERVICE_REQ_ID IS NOT NULL ");
                    sb.Append(" AND NVL(SESE.IS_DELETE,0) = 0 ");
                    sb.Append(" AND %IN_CLAUSE% ");

                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    SqlBind.AddP(ps, treatmentFee.ID); //:param1 dung truoc %IN_CLAUSE%, DAO bind theo vi tri => AddP truoc roi moi AddIn
                    string sql = sb.ToString().Replace("%IN_CLAUSE%", SqlBind.AddIn(ps, "SESE.ID", sereServId));

                    sereServ = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sql, ps);

                    if (!IsNotNullOrEmpty(sereServ) || sereServ.Count != hisSeseTransReq.Count)
                    {
                        LogSystem.Error("VCB bao co: sai khac giua chi tiet yeu cau thanh toan va chi tiet dich vu. HIS_TRANS_REQ.ID: " + raw.ID);
                        return false;
                    }

                    foreach (var sst in hisSeseTransReq)
                    {
                        HIS_SERE_SERV ss = sereServ.FirstOrDefault(o => o.ID == sst.SERE_SERV_ID);
                        if (!IsNotNull(ss) || Math.Abs(sst.PRICE - (ss.VIR_TOTAL_PATIENT_PRICE ?? 0)) > Constant.BANK_PRICE_DIFFERENCE)
                        {
                            LogSystem.Error(string.Format(
                                "VCB bao co: sai khac giua chi tiet giao dich va dich vu. HIS_SESE_TRANS_REQ.ID={0}, PRICE={1}, VIR_TOTAL_PATIENT_PRICE={2}",
                                sst.ID, sst.PRICE, ss == null ? null : ss.VIR_TOTAL_PATIENT_PRICE));
                            valid = false;
                            break;
                        }
                    }
                }
                else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT)
                {
                    List<HIS_DEPOSIT_REQ> depositReqs = new HisDepositReqGet().Get(new HisDepositReqFilterQuery() { TRANS_REQ_ID = raw.ID });
                    if (!IsNotNullOrEmpty(depositReqs) || depositReqs.Count != 1)
                    {
                        LogSystem.Error("VCB bao co: khong tim duoc yeu cau tam ung hoac co nhieu hon 1. HIS_TRANS_REQ.TRANS_REQ_CODE: " + raw.TRANS_REQ_CODE);
                        return false;
                    }

                    depositReq = depositReqs.First();
                    if (!IsNotNull(depositReq) || depositReq.DEPOSIT_ID.HasValue
                        || Math.Abs(depositReq.AMOUNT - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        LogSystem.Error(string.Format(
                            "VCB bao co: yeu cau tam ung da dong tien hoac sai so tien. HIS_TRANS_REQ.ID={0}, DEPOSIT_AMOUNT={1}, REQ_AMOUNT={2}",
                            raw.ID, depositReq == null ? 0 : depositReq.AMOUNT, raw.AMOUNT));
                        valid = false;
                    }
                }
                else if (treatmentFee != null && raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    decimal? unpaid = new HisTreatmentGet().GetUnpaid(treatmentFee);
                    if (!unpaid.HasValue)
                    {
                        LogSystem.Warn("VCB bao co: khong tinh duoc so tien con lai cua ho so");
                        return false;
                    }

                    if (Math.Abs(unpaid.Value - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        LogSystem.Error(string.Format(
                            "VCB bao co: so tien con lai khong khop voi yeu cau thanh toan. unpaid={0}, HIS_TRANS_REQ.AMOUNT={1}",
                            unpaid.Value, raw.AMOUNT));
                        return false;
                    }

                    //Thanh toan ra vien -> lay tat ca dich vu chua thanh toan
                    StringBuilder sb = new StringBuilder();
                    sb.Append("SELECT * FROM HIS_SERE_SERV SESE WHERE SESE.TDL_TREATMENT_ID = :param1");
                    sb.Append(" AND NOT EXISTS (SELECT 1 FROM HIS_SERE_SERV_BILL B WHERE SESE.ID = B.SERE_SERV_ID AND NVL(B.IS_CANCEL,0) = 0) ");
                    sb.Append(" AND SESE.SERVICE_REQ_ID IS NOT NULL ");
                    sb.Append(" AND NVL(SESE.IS_DELETE,0) = 0 ");
                    if (!HisTransactionCFG.IS_ALLOW_TO_CREATE_NO_PRICE_TRANSACTION)
                    {
                        sb.Append(" AND NVL(SESE.VIR_TOTAL_PATIENT_PRICE,0) > 0 ");
                    }

                    sereServ = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV>(sb.ToString(), treatmentFee.ID);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        /// <summary>Kiem tra cau hinh so thu / phong thu ngan / thu ngan mac dinh.</summary>
        internal bool ValidConfig(HIS_TRANS_REQ transReq, ref V_HIS_ROOM room, ref QrPaymentVietcombankResultTDO resultData)
        {
            bool valid = true;
            try
            {
                if (transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO null");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.AccountBook null");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.CashierRoom == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.CashierRoom null");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.Loginname == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.Loginname null");
                    var cashierBill = HisEmployeeCFG.DATA.Where(o => o.LOGINNAME == HisTransReqCFG.QRPAYMENT_BILL_INFO.Loginname);
                    if (cashierBill == null || cashierBill.Count() != 1) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.Loginname is not valid");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook.IS_NOT_GEN_TRANSACTION_ORDER == Constant.IS_TRUE)
                        throw new ArgumentNullException(String.Format("So thu {0} khong tu dong tao so", HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook.ACCOUNT_BOOK_CODE));
                }
                else if (transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE
                    || transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ
                    || transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT)
                {
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO null");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.AccountBook null");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.CashierRoom == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.CashierRoom null");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.Loginname null");
                    var cashierDeposit = HisEmployeeCFG.DATA.Where(o => o.LOGINNAME == HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname);
                    if (cashierDeposit == null || cashierDeposit.Count() != 1) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.Loginname is not valid");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook.IS_NOT_GEN_TRANSACTION_ORDER == Constant.IS_TRUE)
                        throw new ArgumentNullException(String.Format("So thu {0} khong tu dong tao so", HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook.ACCOUNT_BOOK_CODE));
                }

                room = HisRoomCFG.DATA.Where(o => o.ID == transReq.REQUEST_ROOM_ID).FirstOrDefault();

                if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM)
                {
                    if (room == null)
                    {
                        resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_INVALID_CONFIG, "Invalid configuration", null);
                        LogSystem.Error("VCB bao co: khong xac dinh phong tao yeu cau thanh toan (REQUEST_ROOM_ID): "
                            + (transReq.REQUEST_ROOM_ID.HasValue ? transReq.REQUEST_ROOM_ID.Value.ToString() : "null"));
                        return false;
                    }
                    else if (room.ROOM_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN && !room.DEFAULT_CASHIER_ROOM_ID.HasValue)
                    {
                        resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_INVALID_CONFIG, "Invalid configuration", null);
                        LogSystem.Error(String.Format("VCB bao co: phong tao yeu cau thanh toan ({0} - {1}) chua thiet lap phong thu ngan mac dinh", room.ROOM_CODE, room.ROOM_NAME));
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_INVALID_CONFIG, "Invalid configuration", null);
                LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        #endregion
    }
}
