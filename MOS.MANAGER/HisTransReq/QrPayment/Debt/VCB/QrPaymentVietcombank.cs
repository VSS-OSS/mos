using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.LPBank;
using MOS.MANAGER.HisTransReq.VCB;
using MOS.TDO;
using System;

using System.Collections.Generic;

namespace MOS.MANAGER.HisTransReq.QrPayment.Debt.VCB
{
    /// <summary>
    /// Nhan bao co ket qua thanh toan tu Vietcombank Acquirer Hub (muc 3.4 /advice, chieu VCB -> HIS).
    ///
    /// Chi ghi nhan phieu thu khi payStatus thuoc 4, 5, 55 (hach toan thanh cong - muc 3.8/4.1).
    /// Trang thai khac chi ghi thong tin vao YCTT de tra soat, tra "00" (da nhan) cho VCB.
    /// </summary>
    class QrPaymentVietcombank : BusinessBase
    {
        //Khoa theo billNumber de 2 bao co dong thoi cho cung 1 YCTT khong tao 2 phieu thu (trong 1 tien trinh IIS)
        private static readonly object[] BILL_LOCKS = CreateLocks(64);

        private static object[] CreateLocks(int size)
        {
            object[] locks = new object[size];
            for (int i = 0; i < size; i++)
            {
                locks[i] = new object();
            }
            return locks;
        }

        private HisTransReqUpdate hisTransReqUpdate;

        internal QrPaymentVietcombank(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTransReqUpdate = new HisTransReqUpdate(param);
        }

        internal bool Run(string rawBody, string authorization, ref QrPaymentVietcombankResultTDO resultData)
        {
            QrPaymentVietcombankTDO tdo = null;
            HisTransReqCFG.VCBConfigInfo cfg = null;
            QrPaymentVietcombankCheck checker = new QrPaymentVietcombankCheck(param);

            //B1. Xac thuc + doc du lieu + checksum
            if (!checker.VerifyAuthorization(authorization, ref resultData)
                || !checker.ParseInput(rawBody, ref tdo, ref resultData)
                || !checker.VerifyValid(tdo, ref resultData)
                || !checker.CheckConfig(ref cfg, ref resultData)
                || !checker.CheckSum(tdo, cfg, ref resultData))
            {
                return false;
            }

            object billLock = BILL_LOCKS[(tdo.billNumber.GetHashCode() & int.MaxValue) % BILL_LOCKS.Length];
            lock (billLock)
            {
                return this.Process(tdo, rawBody, cfg, checker, ref resultData);
            }
        }

        private bool Process(QrPaymentVietcombankTDO tdo, string rawBody, HisTransReqCFG.VCBConfigInfo cfg, QrPaymentVietcombankCheck checker, ref QrPaymentVietcombankResultTDO resultData)
        {
            bool result = false;
            HIS_TRANS_REQ transReq = null;
            try
            {
                //B2. Trang thai khong phai thanh cong -> chi luu thong tin, khong ghi nhan thu tien
                if (!VCBUtil.IsPayStatusSuccess(tdo.payStatus))
                {
                    this.SaveNotSuccess(tdo, rawBody);
                    resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_SUCCESS, "Succeed", tdo.requestId);
                    return true;
                }

                //B3. Doi chieu yeu cau thanh toan
                bool alreadyDone = false;
                bool markFailed = false;
                List<HIS_SESE_TRANS_REQ> lstSereTransReq = null;
                V_HIS_TREATMENT_FEE_1 treatmentFee = null;
                List<HIS_SERE_SERV> lstSereServ = null;
                HIS_DEPOSIT_REQ depositReq = null;

                if (!checker.VerifyTransReq(tdo, cfg, ref transReq, ref alreadyDone, ref markFailed,
                        ref lstSereTransReq, ref treatmentFee, ref lstSereServ, ref depositReq, ref resultData))
                {
                    if (markFailed)
                    {
                        this.MarkFailed(transReq, rawBody);
                    }
                    return false;
                }

                //Bao co lap lai cho giao dich da ghi nhan -> tra 05, khong xu ly lai
                if (alreadyDone)
                {
                    return true;
                }

                //B4. Kiem tra nghiep vu HIS
                V_HIS_ROOM requestRoom = null;
                List<HIS_TRANSACTION> lstHisTransaction = null;
                BillCheck billChecker = new BillCheck(param);
                bool valid = true;
                if (transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION)
                {
                    valid = billChecker.VerifyTransaction(transReq.ID, ref lstHisTransaction, transReq.AMOUNT);
                }
                valid = valid && checker.ValidConfig(transReq, ref requestRoom, ref resultData);
                if (!valid)
                {
                    if (resultData == null)
                    {
                        resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_FAILED, "Transaction is invalid", null);
                    }
                    this.MarkFailed(transReq, rawBody);
                    return false;
                }

                //B5. Ghi nhan thu tien
                string bankTime = VCBUtil.ResolveBankTime(tdo.postingDate, tdo.pcTime, tdo.txnDate);
                if (!new HisTransReqBankCreateProccesor(param).Run(transReq, lstSereTransReq, requestRoom,
                        lstSereServ, depositReq, lstHisTransaction, treatmentFee, tdo.payRef, bankTime))
                {
                    resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_FAILED, "Cannot create transaction", null);
                    LogSystem.Error("VCB bao co: tao giao dich HIS that bai. billNumber=" + tdo.billNumber);
                    this.MarkFailed(transReq, rawBody);
                    return false;
                }

                transReq.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED;
                transReq.BANK = BankUtil.BANK_VCB_STR;
                transReq.BANK_TRANS_CODE = tdo.payRef;
                transReq.BANK_JSON_DATA = rawBody;
                transReq.BANK_MESSAGE = VCBUtil.Truncate(tdo.payStatus + " - " + tdo.payDesc, 200);
                if (!hisTransReqUpdate.Update(transReq))
                {
                    throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                }

                resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_SUCCESS, "Succeed", tdo.requestId);
                result = true;
            }
            catch (Exception ex)
            {
                resultData = VCBUtil.MakeAdviceResult(BankUtil.VCB_ACQ_CODE_INTERNAL_ERROR, "Internal Server Occurs", null);
                LogSystem.Error(ex);
                result = false;
            }
            finally
            {
                LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__INPUT_DATA__", tdo));
                LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__OUPUT_DATA__", resultData));
            }
            return result;
        }

        /// <summary>
        /// payStatus khong phai thanh cong (vd 6 - hach toan that bai, 8 - het han, 33 - dang xu ly...).
        /// Khong doi trang thai YCTT, chi luu thong tin ngan hang de thu ngan tra soat.
        /// </summary>
        private void SaveNotSuccess(QrPaymentVietcombankTDO tdo, string rawBody)
        {
            try
            {
                LogSystem.Warn(string.Format("VCB bao co: payStatus={0} ({1}) khong phai thanh cong, khong ghi nhan thu tien. billNumber={2} payRef={3}",
                    tdo.payStatus, tdo.payDesc, tdo.billNumber, tdo.payRef));

                HIS_TRANS_REQ transReq = new HisTransReqGet().GetByCode(tdo.billNumber);
                if (!IsNotNull(transReq)
                    || (transReq.TRANS_REQ_STT_ID.HasValue && transReq.TRANS_REQ_STT_ID.Value != BankUtil.TRANS_REQ_STT_ID_REQUEST)
                    || (!string.IsNullOrWhiteSpace(transReq.BANK) && transReq.BANK != BankUtil.BANK_VCB_STR))
                {
                    return;
                }

                transReq.BANK_MESSAGE = VCBUtil.Truncate(tdo.payStatus + " - " + tdo.payDesc, 200);
                transReq.BANK_JSON_DATA = rawBody;
                if (!hisTransReqUpdate.Update(transReq))
                {
                    LogSystem.Error("VCB bao co: cap nhat thong tin bao co khong thanh cong. HIS_TRANS_REQ.ID=" + transReq.ID);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>Dat YCTT ve trang thai That bai va luu du lieu ngan hang de tra soat.</summary>
        private void MarkFailed(HIS_TRANS_REQ transReq, string rawBody)
        {
            try
            {
                if (!IsNotNull(transReq)) return;

                //Khong ha trang thai cua giao dich da hoan thanh / da huy
                if (transReq.TRANS_REQ_STT_ID.HasValue
                    && (transReq.TRANS_REQ_STT_ID.Value == BankUtil.TRANS_REQ_STT_ID_SUCCESS
                        || transReq.TRANS_REQ_STT_ID.Value == BankUtil.TRANS_REQ_STT_ID_CANCLE))
                {
                    return;
                }

                transReq.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                transReq.BANK_JSON_DATA = rawBody;
                if (!hisTransReqUpdate.Update(transReq))
                {
                    LogSystem.Error("VCB bao co: cap nhat trang thai That bai khong thanh cong. HIS_TRANS_REQ.ID=" + transReq.ID);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
