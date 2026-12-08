using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisSeseTransReq;
using MOS.MANAGER.HisTransReq.QrPayment.Generate;
using MOS.MANAGER.HisTransReq.TCB;
using MOS.MANAGER.HisTreatment;
using MOS.TDO;
using MOS.UTILITY;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisTransReq.QrPayment.Debt.TCB
{
    /// <summary>
    /// Kiem tra tinh hop le cua callback ket qua thanh toan tu Techcombank.
    /// Thu tu bat buoc: header -> chong trung -> verify chu ky + giai ma -> doi chieu YCTT -> kiem tra nghiep vu.
    /// </summary>
    class QrPaymentTCBbankCheck : BusinessBase
    {
        internal QrPaymentTCBbankCheck(CommonParam param)
            : base(param)
        {
        }

        #region Buoc 1 - Kiem tra dau vao va cau hinh

        /// <summary>
        /// Kiem tra dau vao toi thieu cua callback.
        /// Header x-request-id KHONG bat buoc: OneMount gui request_id ngay trong body,
        /// nen dinh danh se duoc lay lai o buoc ParseCallback.
        /// Header Signature cung khong bat buoc vi thuc te OneMount gui body JSON thuong;
        /// bu lai, callback khong co chu ky se duoc doi chieu lai voi ngan hang (xem ConfirmByInquiry).
        /// </summary>
        internal bool VerifyInput(string rawBody, string requestId, ref TCBCallbackResponseTDO resultData)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(rawBody))
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Request body is required", requestId);
                    LogSystem.Error("TCB callback: body rong. reqId=" + requestId);
                    return false;
                }
                if (!TCBUtil.IsConnectionConfigured())
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INTERNAL_ERROR, "Configuration is not correct", requestId);
                    LogSystem.Error("TCB callback: thieu cau hinh khoa PEM/ket noi. reqId=" + requestId);
                    return false;
                }
            }
            catch (Exception ex)
            {
                param.HasException = true;
                resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INTERNAL_ERROR, "Internal service error", requestId);
                LogSystem.Error(ex);
                return false;
            }
            return true;
        }

        #endregion

        #region Buoc 2 - Chong trung theo x-request-id

        /// <summary>
        /// Phuong an Phase 1: khong luu x-request-id, chong trung dua tren trang thai YCTT + BANK_TRANS_CODE
        /// (xu ly o VerifyTransReq qua co alreadyDone). Ham nay giu cho ro luong va de nang cap sau.
        /// Neu bo sung bang HIS_BANK_CALLBACK_LOG thi cai dat kiem tra o day.
        /// </summary>
        internal bool IsProcessed(string requestId)
        {
            return false;
        }

        /// <summary>Danh dau da xu ly xong callback. Phase 1 chua luu gi (xem IsProcessed).</summary>
        internal void MarkProcessed(string requestId)
        {
        }

        #endregion

        #region Buoc 3 - Doc noi dung callback (JSON thuong hoac ban ma hoa)

        /// <summary>
        /// Doc noi dung callback. Ho tro CA HAI dang:
        ///   1) JSON thuong - dang OneMount dang gui thuc te (khong ma hoa, khong boc envelope).
        ///   2) Envelope co truong "data" base64 - dang mo ta trong tai lieu QR247 v2.1,
        ///      van giu de phong moi truong khac bat ma hoa.
        ///
        /// Ve xac thuc:
        ///   - Co header Signature -> BAT BUOC verify, sai la tu choi.
        ///   - Khong co Signature  -> khong the tin body, phai doi chieu lai voi ngan hang
        ///                            bang API Inquiry truoc khi ghi nhan tien.
        /// </summary>
        internal bool ParseCallback(string rawBody, string signature, ref string requestId,
            ref TCBCallbackTDO callback, ref bool mustConfirmByInquiry, ref TCBCallbackResponseTDO resultData)
        {
            try
            {
                string plain = rawBody.Trim();
                bool encrypted = false;

                //Nhan dang envelope ma hoa: co truong "data" kieu chuoi va KHONG co transaction_status
                TCBEnvelopeRequestTDO envelope = null;
                try { envelope = JsonConvert.DeserializeObject<TCBEnvelopeRequestTDO>(plain); }
                catch { envelope = null; }

                if (IsNotNull(envelope) && !string.IsNullOrWhiteSpace(envelope.data)
                    && plain.IndexOf("transaction_status", StringComparison.OrdinalIgnoreCase) < 0)
                {
                    encrypted = true;

                    if (string.IsNullOrWhiteSpace(signature)
                        || !TCBCrypto.Verify(envelope.data, signature, TCBUtil.OmPublicKey))
                    {
                        resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_VERIFY_SIGN_FAILED, "Verify signature fail", requestId);
                        LogSystem.Error("TCB callback: ban ma hoa nhung chu ky thieu hoac sai. reqId=" + requestId);
                        return false;
                    }

                    try
                    {
                        plain = TCBCrypto.Decrypt(envelope.data, TCBUtil.HisPrivateKey);
                    }
                    catch (Exception exDecrypt)
                    {
                        resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_DECRYPT_FAILED, "Can not decrypt the message", requestId);
                        LogSystem.Error("TCB callback: giai ma that bai. reqId=" + requestId);
                        LogSystem.Error(exDecrypt);
                        return false;
                    }
                }
                else if (!string.IsNullOrWhiteSpace(signature))
                {
                    //Body JSON thuong nhung co chu ky -> chu ky ky tren chinh body
                    if (!TCBCrypto.Verify(rawBody, signature, TCBUtil.OmPublicKey)
                        && !TCBCrypto.Verify(plain, signature, TCBUtil.OmPublicKey))
                    {
                        resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_VERIFY_SIGN_FAILED, "Verify signature fail", requestId);
                        LogSystem.Error("TCB callback: co header Signature nhung verify that bai. reqId=" + requestId);
                        return false;
                    }
                }

                LogSystem.Debug("TCB callback plain (reqId=" + requestId + "): " + plain);
                callback = JsonConvert.DeserializeObject<TCBCallbackTDO>(plain);

                if (!IsNotNull(callback) || !IsNotNull(callback.order_information)
                    || string.IsNullOrWhiteSpace(callback.order_information.order_id))
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Invalid parameter", requestId);
                    LogSystem.Error("TCB callback: noi dung thieu order_id. reqId=" + requestId);
                    return false;
                }
                if (!IsNotNull(callback.payment_information))
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Invalid parameter", requestId);
                    LogSystem.Error("TCB callback: thieu payment_information. reqId=" + requestId);
                    return false;
                }

                //Header x-request-id khong bat buoc -> lay request_id trong body lam dinh danh
                if (string.IsNullOrWhiteSpace(requestId))
                {
                    requestId = !string.IsNullOrWhiteSpace(callback.request_id)
                        ? callback.request_id
                        : callback.transaction_log_id;
                }

                //Khong ky so -> khong duoc tin body, phai hoi lai ngan hang truoc khi ghi nhan tien
                mustConfirmByInquiry = !encrypted && string.IsNullOrWhiteSpace(signature);
                if (mustConfirmByInquiry)
                {
                    LogSystem.Warn(string.Format(
                        "TCB callback KHONG CO CHU KY SO (reqId={0}, order_id={1}). Se doi chieu lai voi ngan hang "
                        + "bang API Inquiry truoc khi ghi nhan. Neu OneMount bat ky so thi HIS tu dong verify.",
                        requestId, callback.order_information.order_id));
                }

                LogSystem.Info(string.Format(
                    "TCB callback: reqId={0} order_id={1} status={2} ft_id={3} amount={4} txnAmount={5} accumulative={6} coChuKy={7}",
                    requestId,
                    callback.order_information.order_id,
                    callback.transaction_status,
                    callback.payment_information.fund_transfer_transaction_id,
                    callback.order_information.amount,
                    callback.payment_information.transaction_amount,
                    callback.payment_information.accumulative_amount,
                    mustConfirmByInquiry ? "KHONG" : "CO"));
            }
            catch (Exception ex)
            {
                param.HasException = true;
                resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INTERNAL_ERROR, "Internal service error", requestId);
                LogSystem.Error(ex);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Doi chieu lai voi ngan hang bang API Inquiry. Dung khi callback khong co chu ky so:
        /// khong tin so lieu trong body ma lay so lieu tu chinh TCB.
        /// Tra ve false neu khong xac nhan duoc, khi do KHONG duoc ghi nhan tien.
        /// </summary>
        internal bool ConfirmByInquiry(TCBCallbackTDO cb, string requestId, ref TCBCallbackResponseTDO resultData)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cb.transaction_log_id))
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "transaction_log_id is required", requestId);
                    LogSystem.Error("TCB callback: khong co transaction_log_id nen khong doi chieu duoc voi ngan hang. reqId=" + requestId);
                    return false;
                }

                TCBInquiryResultTDO res = null;
                TCBApiClient client = new TCBApiClient(param);
                TCBInquiryRequestTDO req = new TCBInquiryRequestTDO();
                req.transaction_log_id = cb.transaction_log_id;

                if (!client.Inquiry(req, ref res) || !IsNotNull(res))
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INTERNAL_ERROR, "Cannot verify transaction with bank", requestId);
                    LogSystem.Error(string.Format(
                        "TCB callback: goi Inquiry de doi chieu that bai nen TU CHOI ghi nhan. code={0} msg={1} order_id={2}",
                        client.LastMetaCode, client.LastMetaMessage, cb.order_information.order_id));
                    //vCong 62522: callback tra loi ngan hang (khong co nguoi dung xem) -> chi log ro nguon loi khi goi Inquiry
                    if (client.LastError != null)
                    {
                        LogSystem.Error(MOS.MANAGER.Base.IntegrationError.IntegrationErrorMessage.TagException(client.LastError, TCBApiClient.PARTNER)
                            + " order_id=" + cb.order_information.order_id);
                    }
                    return false;
                }

                if (res.transaction_status != BankUtil.TCB_STATUS_SUCCESS)
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Transaction is not success at bank", requestId);
                    LogSystem.Error(string.Format(
                        "TCB callback: ngan hang bao trang thai {0} chu khong phai SUCCESS nen tu choi. order_id={1}",
                        res.transaction_status, cb.order_information.order_id));
                    return false;
                }

                if (!string.IsNullOrWhiteSpace(res.merchant_order_id)
                    && res.merchant_order_id != cb.order_information.order_id)
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Order mismatch", requestId);
                    LogSystem.Error(string.Format(
                        "TCB callback: order_id trong callback ({0}) khac voi ngan hang ({1}) nen tu choi.",
                        cb.order_information.order_id, res.merchant_order_id));
                    return false;
                }

                //Lay so lieu TU NGAN HANG lam chuan, khong tin so trong callback
                if (res.accounted_amount > 0)
                {
                    cb.payment_information.accumulative_amount = res.accounted_amount;
                }
                if (!string.IsNullOrWhiteSpace(res.ft_id))
                {
                    cb.payment_information.fund_transfer_transaction_id = res.ft_id;
                }

                LogSystem.Info(string.Format(
                    "TCB callback: da doi chieu voi ngan hang OK. order_id={0} status={1} accounted_amount={2} ft_id={3}",
                    cb.order_information.order_id, res.transaction_status, res.accounted_amount, res.ft_id));
                return true;
            }
            catch (Exception ex)
            {
                param.HasException = true;
                resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INTERNAL_ERROR, "Internal service error", requestId);
                LogSystem.Error(ex);
                return false;
            }
        }

        #endregion

        #region Buoc 4 - Doi chieu yeu cau thanh toan

        internal bool VerifyTransReq(TCBCallbackTDO cb, string requestId,
            ref HIS_TRANS_REQ transReq, ref bool alreadyDone,
            ref List<HIS_SESE_TRANS_REQ> lstSereTransReq, ref V_HIS_TREATMENT_FEE_1 fee,
            ref List<HIS_SERE_SERV> lstSereServ, ref HIS_DEPOSIT_REQ depositReq,
            ref TCBCallbackResponseTDO resultData)
        {
            try
            {
                string orderId = cb.order_information.order_id;
                string ftId = cb.payment_information.fund_transfer_transaction_id;

                transReq = new HisTransReqGet().GetByCode(orderId);
                if (!IsNotNull(transReq))
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_TRANS_NOT_FOUND, "Transaction not found", requestId);
                    LogSystem.Error("TCB callback: khong tim thay HIS_TRANS_REQ theo order_id=" + orderId);
                    return false;
                }

                //Doi chieu merchant_code voi cau hinh he thong
                HisTransReqCFG.ConfigTCBInfo cfg = HisTransReqCFG.CONFIG_TCB_INFO;
                if (IsNotNull(cfg) && !string.IsNullOrWhiteSpace(cfg.MerchantCode)
                    && !string.IsNullOrWhiteSpace(cb.order_information.merchant_code)
                    && !string.Equals(cfg.MerchantCode, cb.order_information.merchant_code, StringComparison.OrdinalIgnoreCase))
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Merchant is invalid", requestId);
                    LogSystem.Error(string.Format(
                        "TCB callback: merchant_code khong khop. Cau hinh='{0}', Callback='{1}', order_id={2}",
                        cfg.MerchantCode, cb.order_information.merchant_code, orderId));
                    return false;
                }

                if (!string.IsNullOrWhiteSpace(transReq.BANK) && transReq.BANK != BankUtil.BANK_TCB_STR)
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Transaction is not TCB", requestId);
                    LogSystem.Error(string.Format("TCB callback: YCTT khong phai cua TCB. BANK='{0}', TRANS_REQ_CODE={1}",
                        transReq.BANK, transReq.TRANS_REQ_CODE));
                    return false;
                }

                if (transReq.TRANS_REQ_STT_ID.HasValue)
                {
                    //Da hoan thanh: neu cung ft_id thi coi la callback lap lai -> tra OK (idempotent)
                    if (transReq.TRANS_REQ_STT_ID.Value == BankUtil.TRANS_REQ_STT_ID_SUCCESS)
                    {
                        if (!string.IsNullOrWhiteSpace(ftId) && ftId == transReq.BANK_TRANS_CODE)
                        {
                            alreadyDone = true;
                            LogSystem.Info("TCB callback: giao dich da duoc ghi nhan truoc do, tra OK. order_id=" + orderId + " ft_id=" + ftId);
                            return true;
                        }

                        resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Transaction already completed", requestId);
                        LogSystem.Error(string.Format(
                            "TCB callback: NGHI VAN THANH TOAN TRUNG. YCTT da hoan thanh voi BANK_TRANS_CODE='{0}' nhung callback mang ft_id='{1}'. order_id={2}",
                            transReq.BANK_TRANS_CODE, ftId, orderId));
                        return false;
                    }

                    if (transReq.TRANS_REQ_STT_ID.Value == BankUtil.TRANS_REQ_STT_ID_FAIL)
                    {
                        resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Transaction was failed", requestId);
                        LogSystem.Error("TCB callback: YCTT da o trang thai That bai. order_id=" + orderId);
                        return false;
                    }

                    if (transReq.TRANS_REQ_STT_ID.Value == BankUtil.TRANS_REQ_STT_ID_CANCLE)
                    {
                        resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Transaction was cancelled", requestId);
                        LogSystem.Error(string.Format(
                            "TCB callback: CANH BAO - tien vao nhung YCTT da bi HUY, can xu ly thu cong. order_id={0} ft_id={1} amount={2}",
                            orderId, ftId, cb.payment_information.transaction_amount));
                        return false;
                    }
                }

                //Doi chieu so tien don hang do TCB gui lai voi so tien YCTT
                if (cb.order_information.amount > 0 && cb.order_information.amount != transReq.AMOUNT)
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Amount is invalid", requestId);
                    LogSystem.Error(string.Format(
                        "TCB callback: so tien don hang khong khop. HIS_TRANS_REQ.AMOUNT={0}, callback.amount={1}, order_id={2}",
                        transReq.AMOUNT, cb.order_information.amount, orderId));
                    return false;
                }

                //Kiem tra vien phi / ho so
                if (transReq.TREATMENT_ID.HasValue)
                {
                    fee = new HisTreatmentGet(param).GetFeeView1ById(transReq.TREATMENT_ID.Value);
                    if (transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT && IsNotNull(fee))
                    {
                        decimal amount = Math.Round((fee.TOTAL_PATIENT_PRICE.HasValue ? fee.TOTAL_PATIENT_PRICE.Value : 0) -
                            (fee.TOTAL_DEPOSIT_AMOUNT.HasValue ? fee.TOTAL_DEPOSIT_AMOUNT.Value : 0) -
                            (fee.TOTAL_DEBT_AMOUNT.HasValue ? fee.TOTAL_DEBT_AMOUNT.Value : 0) -
                            (fee.TOTAL_BILL_AMOUNT.HasValue ? fee.TOTAL_BILL_AMOUNT.Value : 0) +
                            (fee.TOTAL_BILL_TRANSFER_AMOUNT.HasValue ? fee.TOTAL_BILL_TRANSFER_AMOUNT.Value : 0) +
                            (fee.TOTAL_REPAY_AMOUNT.HasValue ? fee.TOTAL_REPAY_AMOUNT.Value : 0));
                        if (amount != transReq.AMOUNT)
                        {
                            resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Amount is invalid", requestId);
                            LogSystem.Error(string.Format(
                                "TCB callback: so tien con phai thu khong khop. Tinh lai={0}, HIS_TRANS_REQ.AMOUNT={1}, order_id={2}",
                                amount, transReq.AMOUNT, orderId));
                            return false;
                        }
                    }

                    if (IsNotNull(fee) && fee.IS_ACTIVE != Constant.IS_TRUE && fee.IS_LOCK_HEIN == Constant.IS_TRUE
                        && transReq.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                    {
                        resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Treatment is locked", requestId);
                        LogSystem.Error("TCB callback: ho so da khoa vien phi. order_id=" + orderId);
                        return false;
                    }
                }

                if (transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE
                    || transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
                {
                    lstSereTransReq = new HisSeseTransReqGet().GetByTransReqId(transReq.ID);
                }

                if (ValidSeseTransReq(lstSereTransReq))
                {
                    if (!ValidAmount(fee, transReq, lstSereTransReq, ref lstSereServ, ref depositReq))
                    {
                        resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Transaction detail is invalid", requestId);
                        LogSystem.Error("TCB callback: chi tiet giao dich khong khop. order_id=" + orderId);
                        return false;
                    }
                }
                else
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Service already paid", requestId);
                    LogSystem.Error("TCB callback: ton tai dich vu da duoc thanh toan/tam ung o luong khac. order_id=" + orderId);
                    return false;
                }
            }
            catch (Exception ex)
            {
                param.HasException = true;
                resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INTERNAL_ERROR, "Internal service error", requestId);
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
                        List<long> ssId = ss.Select(s => s.ID).ToList();
                        LogSystem.Error("TCB callback: ton tai dich vu da duoc thanh toan/tam ung. HIS_SERE_SERV.ID: " + string.Join(", ", ssId));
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
                        LogSystem.Error("TCB callback: khong co chi tiet giao dich");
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
                        LogSystem.Error("TCB callback: sai khac giua chi tiet yeu cau thanh toan va chi tiet dich vu. HIS_TRANS_REQ.ID: " + raw.ID);
                        return false;
                    }

                    foreach (var sst in hisSeseTransReq)
                    {
                        HIS_SERE_SERV ss = sereServ.FirstOrDefault(o => o.ID == sst.SERE_SERV_ID);
                        if (!IsNotNull(ss) || Math.Abs(sst.PRICE - (ss.VIR_TOTAL_PATIENT_PRICE ?? 0)) > Constant.BANK_PRICE_DIFFERENCE)
                        {
                            LogSystem.Error(string.Format(
                                "TCB callback: sai khac giua chi tiet giao dich va dich vu. HIS_SESE_TRANS_REQ.ID={0}, PRICE={1}, VIR_TOTAL_PATIENT_PRICE={2}",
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
                        LogSystem.Error("TCB callback: khong tim duoc yeu cau tam ung hoac co nhieu hon 1. HIS_TRANS_REQ.TRANS_REQ_CODE: " + raw.TRANS_REQ_CODE);
                        return false;
                    }

                    depositReq = depositReqs.First();
                    if (!IsNotNull(depositReq) || depositReq.DEPOSIT_ID.HasValue
                        || Math.Abs(depositReq.AMOUNT - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        LogSystem.Error(string.Format(
                            "TCB callback: yeu cau tam ung da dong tien hoac sai so tien. HIS_TRANS_REQ.ID={0}, DEPOSIT_AMOUNT={1}, REQ_AMOUNT={2}",
                            raw.ID, depositReq == null ? 0 : depositReq.AMOUNT, raw.AMOUNT));
                        valid = false;
                    }
                }
                else if (treatmentFee != null && raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    decimal? unpaid = new HisTreatmentGet().GetUnpaid(treatmentFee);
                    if (!unpaid.HasValue)
                    {
                        LogSystem.Warn("TCB callback: khong tinh duoc so tien con lai cua ho so");
                        return false;
                    }

                    if (Math.Abs(unpaid.Value - raw.AMOUNT) > Constant.BANK_PRICE_DIFFERENCE)
                    {
                        LogSystem.Error(string.Format(
                            "TCB callback: so tien con lai khong khop voi yeu cau thanh toan. unpaid={0}, HIS_TRANS_REQ.AMOUNT={1}",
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
        internal bool ValidConfig(HIS_TRANS_REQ transReq, string requestId,
            ref V_HIS_ROOM room, ref TCBCallbackResponseTDO resultData)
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

                if (room == null)
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INTERNAL_ERROR, "Configuration is not correct", requestId);
                    LogSystem.Error("TCB callback: khong xac dinh phong tao yeu cau thanh toan (REQUEST_ROOM_ID): "
                        + (transReq.REQUEST_ROOM_ID.HasValue ? transReq.REQUEST_ROOM_ID.Value.ToString() : "null"));
                    return false;
                }

                if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM
                    && room.ROOM_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN
                    && !room.DEFAULT_CASHIER_ROOM_ID.HasValue)
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INTERNAL_ERROR, "Configuration is not correct", requestId);
                    LogSystem.Error(String.Format(
                        "TCB callback: phong tao yeu cau thanh toan ({0} - {1}) chua thiet lap phong thu ngan mac dinh",
                        room.ROOM_CODE, room.ROOM_NAME));
                    return false;
                }
            }
            catch (Exception ex)
            {
                resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INTERNAL_ERROR, "Configuration is not correct", requestId);
                LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        #endregion
    }
}
