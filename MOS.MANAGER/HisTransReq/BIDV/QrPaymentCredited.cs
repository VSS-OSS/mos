using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisSeseTransReq;
using MOS.MANAGER.HisTransReq.LPBank;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace MOS.MANAGER.HisTransReq.BIDV
{
    /// <summary>
    /// TKT-63. Xu ly thong bao "da ghi co" theo luong moi cua BIDV.
    /// Lam dung theo dac ta API_BIDV_ThongBaoGhiCo v0.1 (ban gui BIDV ngay 07/12/2026).
    ///
    /// Vi sao tach rieng khoi QrPayment (luong cu):
    /// - Luong cu la ngan hang HOI, benh vien duoc quyen tu choi va ngan hang hoan tien cho
    ///   nguoi benh. Luong moi la ngan hang BAO, tien da nam trong tai khoan benh vien.
    /// - Gan 700 benh vien dang dung luong cu; khong cham vao QrPayment thi ho khong phai
    ///   kiem tra hoi quy.
    ///
    /// Bang ma (dac ta muc 5): chi 04, 06, 11 la tu choi. MOI tinh huong nghiep vu khac -
    /// khong tim thay yeu cau, da thu tien mat, lech tien, khoa vien phi - deu tra 00.
    /// </summary>
    class QrPaymentCredited : BusinessBase
    {
        private HisTransReqUpdate hisTransReqUpdate;

        internal QrPaymentCredited(CommonParam param)
            : base(param)
        {
            this.hisTransReqUpdate = new HisTransReqUpdate(param);
        }

        internal bool Run(TDO.PaymentCreditedBidvTDO data, ref TDO.PaymentBidvResultTDO resultData)
        {
            resultData = new TDO.PaymentBidvResultTDO();
            bool result = false;
            HIS_TRANS_REQ raw = null;
            try
            {
                //1. Benh vien chua bat luong nay. Tinh huong nay khong duoc phep xay ra khi da
                //   trien khai that; tra 04 de ngan hang goi lai sau khi ben minh xu ly xong.
                if (!HisTransReqCFG.QRPAYMENT_AUTO_CREDIT_MODE)
                {
                    resultData.code = BIDVUtil.PaymentCode__PaymentExeption;
                    resultData.message = "He thong benh vien chua san sang tiep nhan thong bao ghi co.";
                    Inventec.Common.Logging.LogSystem.Error("TKT-63: nhan duoc thong bao ghi co nhung cau hinh MOS.HIS_TRANSACTION.QR_PAYMENT.AUTO_CREDIT_MODE dang tat.");
                    return false;
                }

                //2. Du lieu dau vao -> ma 11.
                decimal amount = 0;
                if (!this.ValidInput(data, resultData, ref amount))
                {
                    return false;
                }

                //3. Chu ky -> ma 06. Day la truong hop duy nhat tu choi vi noi dung.
                if (!this.VerifyChecksum(data, resultData))
                {
                    return false;
                }

                //4. Tim yeu cau thanh toan. KHONG tim thay van tra 00 theo dac ta muc 5:
                //   tien da ve roi, bao loi cho ngan hang cung khong giup gi. Ghi nhat ky de
                //   ke toan tim ra khi doi soat sao ke.
                raw = new HisTransReqGet().GetByCode(data.txnId);
                if (!IsNotNull(raw))
                {
                    resultData.code = BIDVUtil.PaymentCode__Success;
                    resultData.message = "Da tiep nhan. Benh vien dang xu ly noi bo";
                    resultData.data = new { txnId = data.txnId };
                    Inventec.Common.Logging.LogSystem.Error(string.Format(
                        "TKT-63: TIEN DA VE NHUNG KHONG TIM THAY YEU CAU THANH TOAN. txnId = {0}, qrTrace = {1}, amount = {2}. Can doi soat sao ke ngan hang.",
                        data.txnId, data.qrTrace, data.amount));
                    return true;
                }

                //5. Ngan hang goi lai cho giao dich da xong (dac ta muc 6, quy tac 1):
                //   tra dung ket qua lan dau, TUYET DOI khong lap them bien lai.
                if (raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
                {
                    resultData.code = BIDVUtil.PaymentCode__Success;
                    resultData.message = "Da tiep nhan truoc do";
                    resultData.data = BuildData(data.txnId, this.GetBillCode(raw));
                    Inventec.Common.Logging.LogSystem.Info(string.Format(
                        "TKT-63: bo qua thong bao ghi co lap lai. TRANS_REQ_ID = {0}", raw.ID));
                    return true;
                }

                //6. Ghi nhan thong tin ghi co truoc, du sau do co gach duoc no hay khong.
                this.ApplyCreditInfo(raw, data);

                //7. Doi chieu roi re nhanh.
                string unsettledReason = null;
                string billCode = null;
                bool settled = false;

                if (raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL
                    || raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED)
                {
                    unsettledReason = "Yeu cau thanh toan da bi huy hoac da that bai truoc khi ngan hang bao ghi co.";
                }
                else if (Math.Abs(amount - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                {
                    unsettledReason = string.Format("Lech tien. Ngan hang ghi co {0}, yeu cau thanh toan {1}.", amount, raw.AMOUNT);
                }
                else
                {
                    settled = this.TrySettle(raw, ref billCode, ref unsettledReason);
                }

                //8. Chot trang thai, khong dung cot rieng nao:
                //   - Gach no duoc  -> FINISHED, va da co bien lai tro toi yeu cau.
                //   - Chua gach no  -> de o REQUEST. Dung voi BANK_TRANS_CODE da ghi o buoc 6,
                //     day chinh la cach HIS danh dau "ngan hang da bao co, HIS chua ghi nhan"
                //     (xem HisTransReqUtil.IsCreditedUnsettled). Yeu cau da huy hoac da that bai
                //     ma tien van ve cung dua ve REQUEST de ke toan nhin thay va xu ly.
                if (settled)
                {
                    raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED;
                }
                else
                {
                    long? sttTruoc = raw.TRANS_REQ_STT_ID;
                    raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__REQUEST;
                    raw.BANK_MESSAGE = Truncate(unsettledReason, 2000);
                    Inventec.Common.Logging.LogSystem.Error(string.Format(
                        "TKT-63: Tien da ve nhung chua gach no. TRANS_REQ_ID = {0}, BANK_TRANS_CODE = {1}, trang thai truoc = {2}, ly do: {3}",
                        raw.ID, raw.BANK_TRANS_CODE, sttTruoc, raw.BANK_MESSAGE));
                }

                if (!this.hisTransReqUpdate.Update(raw))
                {
                    throw new Exception("Cap nhat HIS_TRANS_REQ that bai.");
                }

                //9. Moi nhanh deu bao da tiep nhan (dac ta muc 5).
                resultData.code = BIDVUtil.PaymentCode__Success;
                resultData.message = settled ? "Da tiep nhan va gach no thanh cong" : "Da tiep nhan. Benh vien dang xu ly noi bo";
                resultData.data = BuildData(data.txnId, billCode);
                result = true;
            }
            catch (Exception ex)
            {
                //Chua ghi nhan duoc gi -> tra 04 de ngan hang goi lai (dac ta muc 6, quy tac 2).
                //An toan hon tra 00: quy tac 4 cam ngan hang hoan tien theo ma tra ve, nen goi
                //lai chi cho benh vien them mot co hoi xu ly chu khong hai gi nguoi benh.
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
                this.Rollback();
                resultData.code = BIDVUtil.PaymentCode__PaymentExeption;
                resultData.message = "Loi he thong phia benh vien, chua ghi nhan duoc.";
                resultData.data = new { txnId = data != null ? data.txnId : null };
                Inventec.Common.Logging.LogSystem.Error(string.Format(
                    "TKT-63: loi khi xu ly thong bao ghi co, da de nghi ngan hang goi lai. txnId = {0}, TRANS_REQ_ID = {1}",
                    data != null ? data.txnId : null, raw != null ? (object)raw.ID : null));
            }
            finally
            {
                if (string.IsNullOrWhiteSpace(resultData.code))
                {
                    resultData.code = BIDVUtil.PaymentCode__PaymentExeption;
                }
                //Dac ta muc 4.1: MD5(code + secretKey), noi khong dau phan cach, chu thuong.
                resultData.checksum = Md5Lower(resultData.code + BIDVUtil.BIDVSecretKey);
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__TKT63_INPUT__", data));
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__TKT63_OUTPUT__", resultData));
            }
            return result;
        }

        /// <summary>Dac ta muc 4.1: data gom txnId, va receiptNo khi gach no duoc ngay.</summary>
        private static object BuildData(string txnId, string billCode)
        {
            if (string.IsNullOrWhiteSpace(billCode))
            {
                return new { txnId = txnId };
            }
            return new { txnId = txnId, receiptNo = billCode };
        }

        private string GetBillCode(HIS_TRANS_REQ raw)
        {
            try
            {
                List<HIS_TRANSACTION> trans = new HisTransaction.HisTransactionGet().Get(
                    new HisTransaction.HisTransactionFilterQuery() { TRANS_REQ_ID = raw.ID });
                if (IsNotNullOrEmpty(trans))
                {
                    HIS_TRANSACTION t = trans.FirstOrDefault(o => o.IS_CANCEL != Constant.IS_TRUE);
                    if (t != null) { return t.TRANSACTION_CODE; }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return null;
        }

        /// <summary>
        /// Lap bien lai va gach no. Tra ve false kem ly do khi khong lam duoc - khong nem
        /// ngoai le ra ngoai, vi o luong nay khong duoc phep tu choi ngan hang.
        /// </summary>
        private bool TrySettle(HIS_TRANS_REQ raw, ref string billCode, ref string reason)
        {
            try
            {
                QrPaymentCheck checker = new QrPaymentCheck(param);
                BillCheck billChecker = new BillCheck(param);

                V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == (raw.REQUEST_ROOM_ID ?? -1));
                if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM)
                {
                    if (requestRoom == null)
                    {
                        reason = "Khong xac dinh duoc phong tao yeu cau thanh toan.";
                        return false;
                    }
                    if (requestRoom.ROOM_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN && requestRoom.DEFAULT_CASHIER_ROOM_ID == null)
                    {
                        reason = string.Format("Phong tao yeu cau ({0}) chua thiet lap phong thu ngan mac dinh.", requestRoom.ROOM_CODE);
                        return false;
                    }
                }

                if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && raw.TREATMENT_ID == null)
                {
                    reason = "Yeu cau thanh toan khong gan voi ho so dieu tri.";
                    return false;
                }

                string configReason = null;
                if (!this.CheckBillConfig(raw, ref configReason))
                {
                    reason = configReason;
                    return false;
                }

                V_HIS_TREATMENT_FEE_1 treatmentFee = null;
                if (raw.TREATMENT_ID.HasValue && !checker.VerifyTreatmentFee(raw.TREATMENT_ID, ref treatmentFee))
                {
                    reason = "Ho so da khoa vien phi hoac du lieu ho so khong hop le.";
                    return false;
                }

                List<HIS_TRANSACTION> transactions = null;
                if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION
                    && !billChecker.VerifyTransaction(raw.ID, ref transactions, raw.AMOUNT))
                {
                    reason = "Khong doi chieu duoc bien lai cho yeu cau thanh toan theo giao dich.";
                    return false;
                }

                List<HIS_SESE_TRANS_REQ> hisSeseTransReq = null;
                if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE
                    || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
                {
                    hisSeseTransReq = new HisSeseTransReqGet().GetByTransReqId(raw.ID);
                }

                //Nhanh B trong thiet ke: dich vu da duoc thu bang hinh thuc khac -> thua tien,
                //ke toan phai hoan lai cho nguoi benh.
                if (!checker.ValidSeseTransReq(hisSeseTransReq))
                {
                    reason = "Dich vu da duoc thanh toan hoac tam ung bang hinh thuc khac. Can hoan tien cho nguoi benh.";
                    return false;
                }

                List<HIS_SERE_SERV> sereServ = null;
                HIS_DEPOSIT_REQ depositReq = null;
                if (!checker.ValidAmount(treatmentFee, raw, hisSeseTransReq, ref sereServ, ref depositReq))
                {
                    reason = "Doi chieu so tien voi chi tiet dich vu khong khop.";
                    return false;
                }

                HisTransReqBankCreateProccesor billProcessor = new HisTransReqBankCreateProccesor(param);
                bool created = billProcessor.Run(raw, hisSeseTransReq, requestRoom, sereServ, depositReq, transactions, treatmentFee, raw.BANK_TRANS_CODE, raw.BANK_QUERY_TIME.HasValue ? raw.BANK_QUERY_TIME.Value.ToString() : null);
                if (!created)
                {
                    reason = BuildFailureReason(billProcessor.LastErrorMessage);
                    return false;
                }

                if (IsNotNullOrEmpty(billProcessor.RecentTransactions))
                {
                    HIS_TRANSACTION tran = billProcessor.RecentTransactions.FirstOrDefault(o => o.TRANS_REQ_ID == raw.ID);
                    if (tran != null) { billCode = tran.TRANSACTION_CODE; }
                }
                return true;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                reason = BuildFailureReason(ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Kiem tra khai bao so thu / quay thu cho thanh toan QR. O luong moi, thieu cau hinh
        /// KHONG phai ly do tu choi ngan hang ma la ly do de giao dich nam lai cho ke toan.
        /// </summary>
        private bool CheckBillConfig(HIS_TRANS_REQ raw, ref string reason)
        {
            HisTransReqCFG.QrPayInfo info = null;
            string name = null;
            if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
            {
                info = HisTransReqCFG.QRPAYMENT_BILL_INFO;
                name = "QR_PAYMENT.BILL_INFO";
            }
            else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE
                || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ
                || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT)
            {
                info = HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO;
                name = "QR_PAYMENT.DEPOSIT_INFO";
            }
            else
            {
                return true;
            }

            if (info == null || info.AccountBook == null || info.CashierRoom == null || string.IsNullOrWhiteSpace(info.Loginname))
            {
                reason = string.Format("Chua khai bao day du cau hinh {0} (so thu, quay thu, tai khoan thu).", name);
                return false;
            }
            if (HisEmployeeCFG.DATA.Count(o => o.LOGINNAME == info.Loginname) != 1)
            {
                reason = string.Format("Tai khoan thu ngan khai trong {0} khong hop le.", name);
                return false;
            }
            if (info.AccountBook.IS_NOT_GEN_TRANSACTION_ORDER == Constant.IS_TRUE)
            {
                reason = string.Format("So thu {0} khong tu dong sinh so bien lai.", info.AccountBook.ACCOUNT_BOOK_CODE);
                return false;
            }
            return true;
        }

        private void ApplyCreditInfo(HIS_TRANS_REQ raw, TDO.PaymentCreditedBidvTDO data)
        {
            try
            {
                //Dac ta muc 3.3: creditDate la thoi diem ngan hang ghi co; payDate la thoi diem
                //nguoi benh tra tien. Luu vao BANK_QUERY_TIME - cot san co ghi "thoi diem HIS biet
                //ket qua tu ngan hang"; luong nay ngan hang bao sang nen khong co viec van tin.
                long creditTime = Inventec.Common.TypeConvert.Parse.ToInt64(data.creditDate);
                if (creditTime <= 0) { creditTime = Inventec.Common.TypeConvert.Parse.ToInt64(data.payDate); }
                raw.BANK_QUERY_TIME = creditTime;
                //BANK_TRANS_CODE la cho cac ngan hang khac dang ghi ma giao dich bao co
                //(MBB pg_issuer_txn_reference, VCB payRef, TCB ft_id). Cot chi 50 ky tu.
                raw.BANK_TRANS_CODE = Truncate(data.qrTrace, 50);
                raw.BANK = "BIDV";
                //KHONG ghi data.message vao BANK_MESSAGE: cot do danh cho ly do chua gach no
                //(buoc 8). Nguyen goi ngan hang gui sang van con trong BANK_JSON_DATA.
                if (!string.IsNullOrWhiteSpace(data.merchantCode)) raw.MERCHANT_CODE = data.merchantCode;
                if (!string.IsNullOrWhiteSpace(data.terminalId)) raw.TERMINAL_ID = data.terminalId;
                raw.BANK_JSON_DATA = Newtonsoft.Json.JsonConvert.SerializeObject(data);
            }
            catch (Exception ex)
            {
                //Khong duoc de loi ghi nhat ky lam hong ca nghiep vu gach no.
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }

        private bool ValidInput(TDO.PaymentCreditedBidvTDO data, TDO.PaymentBidvResultTDO resultData, ref decimal amount)
        {
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (string.IsNullOrWhiteSpace(data.code)) throw new ArgumentNullException("data.code");
                if (data.code != BIDVUtil.PaymentCode__Success) throw new ArgumentNullException("data.code: " + data.code);
                if (string.IsNullOrWhiteSpace(data.msgType)) throw new ArgumentNullException("data.msgType");
                if (string.IsNullOrWhiteSpace(data.txnId)) throw new ArgumentNullException("data.txnId");
                if (string.IsNullOrWhiteSpace(data.qrTrace)) throw new ArgumentNullException("data.qrTrace");
                if (string.IsNullOrWhiteSpace(data.bankCode)) throw new ArgumentNullException("data.bankCode");
                if (string.IsNullOrWhiteSpace(data.amount)) throw new ArgumentNullException("data.amount");
                if (string.IsNullOrWhiteSpace(data.payDate)) throw new ArgumentNullException("data.payDate");
                if (string.IsNullOrWhiteSpace(data.creditDate)) throw new ArgumentNullException("data.creditDate");
                if (string.IsNullOrWhiteSpace(data.checksum)) throw new ArgumentNullException("data.checksum");
                if (!decimal.TryParse(data.amount, NumberStyles.Any, CultureInfo.CreateSpecificCulture("en-US"), out amount))
                {
                    throw new ArgumentNullException("data.amount: " + data.amount);
                }
                if (amount <= 0) throw new ArgumentNullException("data.amount <= 0");
                return true;
            }
            catch (ArgumentNullException ex)
            {
                resultData.code = BIDVUtil.PaymentCode__InvalidInput;
                resultData.message = "Thieu truong bat buoc hoac sai dinh dang.";
                Inventec.Common.Logging.LogSystem.Warn(ex);
                return false;
            }
        }

        /// <summary>
        /// Dac ta muc 3.4: MD5 chu thuong cua chuoi noi bang dau |, theo dung thu tu
        /// code|msgType|txnId|qrTrace|bankCode|mobile|accountNo|amount|payDate|merchantCode|creditDate|secretKey
        /// Truong rong van tham gia noi chuoi. So voi luong cu chi chen them creditDate truoc secretKey.
        /// </summary>
        private bool VerifyChecksum(TDO.PaymentCreditedBidvTDO data, TDO.PaymentBidvResultTDO resultData)
        {
            try
            {
                string secretKey = BIDVUtil.BIDVSecretKey;
                if (string.IsNullOrWhiteSpace(secretKey))
                {
                    resultData.code = BIDVUtil.PaymentCode__PaymentExeption;
                    resultData.message = "He thong benh vien chua san sang tiep nhan thong bao ghi co.";
                    Inventec.Common.Logging.LogSystem.Error("TKT-63: chua cau hinh MOS.MANAGER.BIDV.SECRET_KEY.");
                    return false;
                }
                string[] parts = { data.code, data.msgType, data.txnId, data.qrTrace, data.bankCode,
                                   data.mobile, data.accountNo, data.amount, data.payDate,
                                   data.merchantCode, data.creditDate, secretKey };
                string expected = Md5Lower(string.Join("|", parts));
                //So sanh khong phan biet hoa thuong: dac ta ghi chu thuong, nhung neu doi tac
                //gui chu hoa thi chan lai chi gay tranh cai vo ich, tien van da ve roi.
                if (!string.Equals(expected, data.checksum, StringComparison.OrdinalIgnoreCase))
                {
                    resultData.code = BIDVUtil.PaymentCode__AuthenticationFailed;
                    resultData.message = "Sai thong tin xac thuc.";
                    Inventec.Common.Logging.LogSystem.Error("TKT-63: chu ky khong hop le cho txnId = " + data.txnId);
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                resultData.code = BIDVUtil.PaymentCode__AuthenticationFailed;
                resultData.message = "Sai thong tin xac thuc.";
                Inventec.Common.Logging.LogSystem.Error(ex);
                return false;
            }
        }

        private static string Md5Lower(string value)
        {
            try
            {
                string hash = CommonUtil.CreateMD5(value);
                return hash != null ? hash.ToLowerInvariant() : null;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>Gom thong bao loi de ke toan doc hieu. Khong ghi thong tin dinh danh nguoi benh.</summary>
        private string BuildFailureReason(string lastError)
        {
            string reason = null;
            if (param != null && param.Messages != null && param.Messages.Count > 0)
            {
                reason = string.Join("; ", param.Messages);
            }
            if (string.IsNullOrWhiteSpace(reason))
            {
                reason = string.IsNullOrWhiteSpace(lastError)
                    ? "Lap bien lai that bai, khong co thong bao chi tiet."
                    : ("Lap bien lai that bai: " + Truncate(lastError.Replace("\r", " ").Replace("\n", " "), 500));
            }
            return reason;
        }

        /// <summary>Cat chuoi cho vua suc chua cua cot, tranh ORA-12899 lam hong ca lenh luu.</summary>
        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
            {
                return value;
            }
            return value.Substring(0, maxLength);
        }

        private void Rollback()
        {
            try
            {
                this.hisTransReqUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
        }
    }
}
