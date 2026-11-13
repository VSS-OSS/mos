using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisTransReq.LPBank;
using MOS.MANAGER.HisTransReq.TCB;
using MOS.TDO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTransReq.QrPayment.Debt.TCB
{
    /// <summary>
    /// Xu ly callback ket qua thanh toan tu Techcombank QR247.
    ///
    /// Quy tac quan trong (BR-05): chi ghi nhan phieu thu khi
    ///   transaction_status = SUCCESS VA accumulative_amount >= HIS_TRANS_REQ.AMOUNT.
    /// Truong hop PARTIAL PAID chi ghi thong tin canh bao vao nhom cot BANK_QUERY_*, giu nguyen trang thai YCTT.
    /// </summary>
    class QrPaymentTCBbank : BusinessBase
    {
        private HisTransReqUpdate hisTransReqUpdate;

        internal QrPaymentTCBbank(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTransReqUpdate = new HisTransReqUpdate(param);
        }

        /// <param name="rawBody">
        /// Noi dung body THO. Phai nhan dang chuoi chu khong bind sang object,
        /// vi OneMount gui JSON thuong con tai lieu v2.1 mo ta dang envelope ma hoa - ho tro ca hai.
        /// </param>
        internal bool Run(string rawBody, string requestId, string signature,
            ref TCBCallbackResponseTDO resultData)
        {
            bool result = false;
            TCBCallbackTDO callback = null;
            HIS_TRANS_REQ transReq = null;

            try
            {
                QrPaymentTCBbankCheck checker = new QrPaymentTCBbankCheck(param);
                BillCheck billChecker = new BillCheck(param);

                //B1. Dau vao + cau hinh
                if (!checker.VerifyInput(rawBody, requestId, ref resultData))
                {
                    return false;
                }

                //B2. Chong trung theo x-request-id
                if (checker.IsProcessed(requestId))
                {
                    resultData = TCBUtil.MakeOk(requestId);
                    return true;
                }

                //B3. Doc noi dung callback (JSON thuong hoac ban ma hoa) + verify chu ky neu co
                bool mustConfirmByInquiry = false;
                if (!checker.ParseCallback(rawBody, signature, ref requestId, ref callback,
                        ref mustConfirmByInquiry, ref resultData))
                {
                    return false;
                }

                //B4. Doi chieu yeu cau thanh toan
                List<HIS_SESE_TRANS_REQ> lstSereTransReq = null;
                V_HIS_TREATMENT_FEE_1 treatmentFee = null;
                List<HIS_SERE_SERV> lstSereServ = null;
                HIS_DEPOSIT_REQ depositReq = null;
                bool alreadyDone = false;

                if (!checker.VerifyTransReq(callback, requestId, ref transReq, ref alreadyDone,
                        ref lstSereTransReq, ref treatmentFee, ref lstSereServ, ref depositReq, ref resultData))
                {
                    //Ghi nhan du lieu ngan hang de tra soat, dat YCTT ve That bai neu chua o trang thai cuoi
                    MarkFailed(transReq, callback);
                    return false;
                }

                //Callback lap lai cho giao dich da ghi nhan -> tra OK, khong xu ly lai
                if (alreadyDone)
                {
                    resultData = TCBUtil.MakeOk(requestId);
                    return true;
                }

                //B4b. Callback khong ky so thi khong duoc tin body -> hoi lai ngan hang.
                //ConfirmByInquiry se ghi de accumulative_amount va ft_id bang so lieu cua TCB.
                if (mustConfirmByInquiry && !checker.ConfirmByInquiry(callback, requestId, ref resultData))
                {
                    return false;
                }

                //B5. BR-05 - chua du tien thi KHONG ghi nhan phieu thu
                decimal accumulative = callback.payment_information.accumulative_amount;
                if (callback.transaction_status != BankUtil.TCB_STATUS_SUCCESS || accumulative < transReq.AMOUNT)
                {
                    SavePartialPaid(transReq, callback, accumulative);
                    resultData = TCBUtil.MakeOk(requestId);
                    return true;
                }

                //B6. Kiem tra nghiep vu HIS
                V_HIS_ROOM requestRoom = null;
                List<HIS_TRANSACTION> lstHisTransaction = null;
                bool valid = true;

                if (transReq.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION)
                {
                    valid = billChecker.VerifyTransaction(transReq.ID, ref lstHisTransaction, transReq.AMOUNT);
                }
                valid = valid && checker.ValidConfig(transReq, requestId, ref requestRoom, ref resultData);

                if (!valid)
                {
                    if (resultData == null)
                    {
                        resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INVALID_PARAM, "Transaction is invalid", requestId);
                    }
                    MarkFailed(transReq, callback);
                    return false;
                }

                //B7. Ghi nhan thu tien
                string ftId = callback.payment_information.fund_transfer_transaction_id;
                string payTime = Inventec.Common.DateTime.Get.Now().ToString();

                if (!new HisTransReqBankCreateProccesor(param).Run(transReq, lstSereTransReq, requestRoom,
                        lstSereServ, depositReq, lstHisTransaction, treatmentFee, ftId, payTime))
                {
                    resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INTERNAL_ERROR, "Cannot create transaction", requestId);
                    LogSystem.Error("TCB callback: tao giao dich HIS that bai. order_id=" + callback.order_information.order_id);
                    MarkFailed(transReq, callback);
                    return false;
                }

                transReq.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED;
                transReq.BANK_TRANS_CODE = ftId;
                transReq.BANK = BankUtil.BANK_TCB_STR;
                transReq.BANK_JSON_DATA = SafeSerialize(callback);

                if (!hisTransReqUpdate.Update(transReq))
                {
                    throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                }

                checker.MarkProcessed(requestId);
                resultData = TCBUtil.MakeOk(requestId);
                result = true;
            }
            catch (Exception ex)
            {
                resultData = TCBUtil.MakeMeta(BankUtil.TCB_CODE_INTERNAL_ERROR, "Internal service error", requestId);
                LogSystem.Error(ex);
                result = false;
            }
            finally
            {
                if (result)
                {
                    LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__INPUT_DATA__", callback));
                    LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__OUPUT_DATA__", resultData));
                }
            }
            return result;
        }

        /// <summary>
        /// BR-05: da co tien vao nhung chua du. Khong tao phieu thu, chi ghi thong tin de thu ngan xu ly thu cong.
        /// </summary>
        private void SavePartialPaid(HIS_TRANS_REQ transReq, TCBCallbackTDO callback, decimal accumulative)
        {
            try
            {
                decimal remain = transReq.AMOUNT - accumulative;

                transReq.BANK = BankUtil.BANK_TCB_STR;
                transReq.BANK_QUERY_STATUS = BankUtil.Fail;
                transReq.BANK_QUERY_AMOUNT = accumulative;
                transReq.BANK_QUERY_TIME = Inventec.Common.DateTime.Convert.SystemDateTimeToTimeNumber(DateTime.Now);
                transReq.BANK_QUERY_RESPONSE = SafeSerialize(callback);
                transReq.BANK_MESSAGE = string.Format("Da nhan {0}/{1}, con thieu {2}",
                    accumulative, transReq.AMOUNT, remain);
                //Giu nguyen TRANS_REQ_STT_ID = Yeu cau

                LogSystem.Warn(string.Format(
                    "TCB callback: THANH TOAN CHUA DU. order_id={0} status={1} da nhan={2} can thu={3} con thieu={4} ft_id={5}",
                    callback.order_information.order_id, callback.transaction_status,
                    accumulative, transReq.AMOUNT, remain,
                    callback.payment_information.fund_transfer_transaction_id));

                if (!hisTransReqUpdate.Update(transReq))
                {
                    LogSystem.Error("TCB callback: cap nhat thong tin thanh toan tung phan that bai. HIS_TRANS_REQ.ID=" + transReq.ID);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>Dat YCTT ve trang thai That bai va luu du lieu ngan hang de tra soat.</summary>
        private void MarkFailed(HIS_TRANS_REQ transReq, TCBCallbackTDO callback)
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
                transReq.BANK_JSON_DATA = SafeSerialize(callback);

                if (!hisTransReqUpdate.Update(transReq))
                {
                    LogSystem.Error("TCB callback: cap nhat trang thai That bai khong thanh cong. HIS_TRANS_REQ.ID=" + transReq.ID);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private string SafeSerialize(object data)
        {
            try
            {
                return data == null ? null : JsonConvert.SerializeObject(data);
            }
            catch (Exception ex)
            {
                LogSystem.Error("TCB callback: khong serialize duoc du lieu ngan hang");
                LogSystem.Error(ex);
                return null;
            }
        }

        private void Rollback()
        {
            try
            {
                this.hisTransReqUpdate.RollbackData();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
