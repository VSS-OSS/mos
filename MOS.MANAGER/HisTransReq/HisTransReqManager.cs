using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using MOS.SDO;
using MOS.TDO;
using MOS.MANAGER.HisTransReq.CreateSdo;
using MOS.MANAGER.HisTransReq.PatientDeposit;
using MOS.MANAGER.HisTransReq.QrPayment.Generate;
using MOS.MANAGER.HisTransReq.QrPayment.Cancel;
using MOS.MANAGER.HisTransReq.QrPayment.Debt.MBB;
using MOS.MANAGER.HisTransReq.QrPayment.Debt.VCB;
using MOS.MANAGER.HisTransReq.QrPayment.GenerateImg;
using MOS.MANAGER.HisTransReq.CheckQrStatus;
using MOS.MANAGER.HisTransReq.QrPayment.VPBank;
using MOS.MANAGER.HisTransReq.CreateRepay;
using MOS.MANAGER.HisTransReq.CheckRepay;
using MOS.MANAGER.HisTransReq.DLTW;
using MOS.MANAGER.HisTransReq.ResolveUnsettled;

namespace MOS.MANAGER.HisTransReq
{
    public partial class HisTransReqManager : BusinessBase
    {
        public HisTransReqManager()
            : base()
        {

        }

        public HisTransReqManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<List<HIS_TRANS_REQ>> Get(HisTransReqFilterQuery filter)
        {
            ApiResultObject<List<HIS_TRANS_REQ>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_TRANS_REQ> resultData = null;
                if (valid)
                {
                    resultData = new HisTransReqGet(param).Get(filter);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<HIS_TRANS_REQ> Create(HIS_TRANS_REQ data)
        {
            ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TRANS_REQ resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransReqCreate(param).Create(data);
                    resultData = isSuccess ? data : null;
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<HIS_TRANS_REQ> Update(HIS_TRANS_REQ data)
        {
            ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TRANS_REQ resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransReqUpdate(param).Update(data);
                    resultData = isSuccess ? data : null;
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<HIS_TRANS_REQ> ChangeLock(long id)
        {
            ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TRANS_REQ resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransReqLock(param).ChangeLock(id, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<HIS_TRANS_REQ> Lock(long id)
        {
            ApiResultObject<HIS_TRANS_REQ> result = null;

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TRANS_REQ resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransReqLock(param).Lock(id, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<HIS_TRANS_REQ> Unlock(long id)
        {
            ApiResultObject<HIS_TRANS_REQ> result = null;

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_TRANS_REQ resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransReqLock(param).Unlock(id, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<bool> Delete(long id)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                bool resultData = false;
                if (valid)
                {
                    resultData = new HisTransReqTruncate(param).Truncate(id);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<List<HIS_TRANS_REQ>> CreateBillTwoBook(HisTransReqBillTwoBookSDO data)
        {
            ApiResultObject<List<HIS_TRANS_REQ>> result = new ApiResultObject<List<HIS_TRANS_REQ>>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                List<HIS_TRANS_REQ> resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    //isSuccess = new HisTransReqBillTwoBookCreate(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<bool> CallbackPaylater(HisTransReqCallbackSDO data)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                bool isSuccess = false;
                if (valid)
                {
                    //isSuccess = new HisTransReqCallback(param).Run(data);
                }
                result = this.PackSingleResult(isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<HIS_TRANS_REQ> CreateBill(HisTransReqBillSDO data)
        {
            ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TRANS_REQ resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    //isSuccess = new HisTransReqBillCreate(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<HIS_TRANS_REQ> UpdateQrInfo(HisTransReqBankInfoSDO data)
        {
            ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TRANS_REQ resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    //isSuccess = new HisTransReqUpdateQrInfo(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<MerchantPaymentResultSDO> BankPayment(MerchantPaymentSDO data)
        {
            ApiResultObject<MerchantPaymentResultSDO> result = new ApiResultObject<MerchantPaymentResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                MerchantPaymentResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    //isSuccess = new HisTransReqBankPayment(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<PaymentVietinbankResultTDO> QrPaymentVietinbank(PaymentVietinbankTDO data)
        {
            ApiResultObject<PaymentVietinbankResultTDO> result = new ApiResultObject<PaymentVietinbankResultTDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                PaymentVietinbankResultTDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new Vietinbank.QrPayment(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// TKT-63. Luong moi cua BIDV: ngan hang bao DA ghi co. Tach rieng khoi QrPaymentBIDV
        /// de khong lam thay doi hanh vi cua cac vien dang chay luong cu.
        /// </summary>
        [Logger]
        public ApiResultObject<PaymentBidvResultTDO> QrPaymentCreditedBIDV(PaymentCreditedBidvTDO data)
        {
            ApiResultObject<PaymentBidvResultTDO> result = new ApiResultObject<PaymentBidvResultTDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                PaymentBidvResultTDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new BIDV.QrPaymentCredited(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<PaymentBidvResultTDO> QrPaymentBIDV(PaymentBidvTDO data)
        {
            ApiResultObject<PaymentBidvResultTDO> result = new ApiResultObject<PaymentBidvResultTDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                PaymentBidvResultTDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new BIDV.QrPayment(param).Run(data, ref resultData);
                    if (!isSuccess) Inventec.Common.Logging.LogSystem.Error("Xác nhận thanh toán BIDV thất bại"+Inventec.Common.Logging.LogUtil.TraceData("ResultData", resultData));
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// BIDV Thu ho qua tai khoan dinh danh - API van tin (bidv/dpp/get-payment).
        /// Luon tra ve resultData (ke ca khi loi) de controller tra dung dinh dang BIDV.
        /// </summary>
        [Logger]
        public ApiResultObject<BidvDppResultTDO> BidvDppGetPayment(BidvDppGetPaymentTDO data)
        {
            ApiResultObject<BidvDppResultTDO> result = new ApiResultObject<BidvDppResultTDO>(null);
            try
            {
                BidvDppResultTDO resultData = null;
                bool isSuccess = new BIDV.Dpp.BidvDppGetPayment(param).Run(data, ref resultData);
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// BIDV Thu ho qua tai khoan dinh danh - API bao co (bidv/dpp/notify-payment).
        /// requestTime: header x-dpp-request-time, luu lam thoi gian giao dich ngan hang.
        /// </summary>
        [Logger]
        public ApiResultObject<BidvDppResultTDO> BidvDppNotifyPayment(BidvDppNotifyPaymentTDO data, string requestTime)
        {
            ApiResultObject<BidvDppResultTDO> result = new ApiResultObject<BidvDppResultTDO>(null);
            try
            {
                BidvDppResultTDO resultData = null;
                bool isSuccess = new BIDV.Dpp.BidvDppNotifyPayment(param).Run(data, requestTime, ref resultData);
                if (!isSuccess) Inventec.Common.Logging.LogSystem.Error("Bao co BIDV thu ho dinh danh that bai" + Inventec.Common.Logging.LogUtil.TraceData("ResultData", resultData));
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<HIS_TRANS_REQ> CreateSDO(TransReqCreateSDO data)
        {
            ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TRANS_REQ resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransReqCreateSdo(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Tao yeu cau thanh toan cho phan thuoc/vat tu mua ngoai cua mot don thuoc.
        /// Khong du dieu kien thi tra ve du lieu rong va van bao thanh cong,
        /// vi nghiep vu nay khong duoc phep chan viec luu don.
        /// </summary>
        [Logger]
        public ApiResultObject<HIS_TRANS_REQ> CreateByOutStockPrescription(OutStockPresTransReqSDO data)
        {
            ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TRANS_REQ resultData = null;
                if (valid)
                {
                    resultData = new CreateByOutStockPres.HisTransReqCreateByOutStockPres(param).Run(data);
                }
                result = this.PackResult(resultData, valid);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<TransReqPatientDepositSDO> PatientDeposit(PatientDepositSDO data)
        {
            ApiResultObject<TransReqPatientDepositSDO> result = new ApiResultObject<TransReqPatientDepositSDO>(null);

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                TransReqPatientDepositSDO resultData = null;
                if (valid)
                {
                    new HisTransReqPatientDeposit(param).Run(data, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<BillResultTDO> QrPaymentLPBank(PayBillTDO data)
        {
            ApiResultObject<BillResultTDO> result = new ApiResultObject<BillResultTDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                BillResultTDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new LPBank.PayBill(param).Run(data, ref resultData);
                    if (!isSuccess) Inventec.Common.Logging.LogSystem.Error("Xác nhận thanh toán LPBank thất bại" + Inventec.Common.Logging.LogUtil.TraceData("ResultData", resultData));
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<BillResultTDO> GetBillLPBank(GetBillTDO data)
        {
            ApiResultObject<BillResultTDO> result = new ApiResultObject<BillResultTDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                BillResultTDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new LPBank.GetBill(param).Run(data, ref resultData);
                    if (!isSuccess) Inventec.Common.Logging.LogSystem.Error("Xác nhận thanh toán LPBank thất bại" + Inventec.Common.Logging.LogUtil.TraceData("ResultData", resultData));
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<PaymentPVcombankResultTDO> QrPaymentPVcombank(PaymentPVcombankTDO data)
        {
            ApiResultObject<PaymentPVcombankResultTDO> result = new ApiResultObject<PaymentPVcombankResultTDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                PaymentPVcombankResultTDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new PVcombank.QrPaymentPVcombank(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<HIS_TRANS_REQ> QrPaymentGenerate(QrPaymentGenerateTDO data)
        {
            ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TRANS_REQ resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new QrPaymentGenerate(param).Run(data,true, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<bool> QrPaymentCancel(QrPaymentCancelSDO data)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new QrPaymentCancle(param).Run(data);
                }
                result = this.PackSingleResult(isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<QrPaymentMBbankResultTDO> QrPaymentMBbank(QrPaymentMBbankTDO data)
        {
            ApiResultObject<QrPaymentMBbankResultTDO> result = new ApiResultObject<QrPaymentMBbankResultTDO>();
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                QrPaymentMBbankResultTDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new QrPaymentMBbank(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Nhan callback ket qua thanh toan tu Techcombank QR247.
        /// requestId lay tu header x-request-id, signature lay tu header Signature.
        /// </summary>
        [Logger]
        public ApiResultObject<TCBCallbackResponseTDO> QrPaymentTCB(string rawBody, string requestId, string signature)
        {
            ApiResultObject<TCBCallbackResponseTDO> result = new ApiResultObject<TCBCallbackResponseTDO>();
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && !string.IsNullOrWhiteSpace(rawBody);
                TCBCallbackResponseTDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new MOS.MANAGER.HisTransReq.QrPayment.Debt.TCB.QrPaymentTCBbank(param)
                        .Run(rawBody, requestId, signature, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Nhan bao co ket qua thanh toan Vietcombank Acquirer Hub (muc 3.4).
        /// rawBody: JSON tho VCB gui sang; authorization: header Authorization (basic auth tuy chon).
        /// </summary>
        [Logger]
        public ApiResultObject<QrPaymentVietcombankResultTDO> QrPaymentVietCombank(string rawBody, string authorization)
        {
            ApiResultObject<QrPaymentVietcombankResultTDO> result = new ApiResultObject<QrPaymentVietcombankResultTDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && !string.IsNullOrWhiteSpace(rawBody);
                QrPaymentVietcombankResultTDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new QrPaymentVietcombank(param).Run(rawBody, authorization, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<QrPaymentGenerateResultTDO> QrPaymentGenerateImg(QrPaymentGenerateTDO data)
        {
            ApiResultObject<QrPaymentGenerateResultTDO> result = new ApiResultObject<QrPaymentGenerateResultTDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                QrPaymentGenerateResultTDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new QrPaymentGenerateImg(param).Run(data, true, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// Ra soat/bu cac yeu cau QR ngan hang da bao thanh toan nhung HIS chua ghi nhan giao dich.
        /// </summary>
        [Logger]
        public ApiResultObject<List<HisTransReqBankRecoverResultSDO>> BankRecover(HisTransReqBankRecoverSDO data)
        {
            ApiResultObject<List<HisTransReqBankRecoverResultSDO>> result = new ApiResultObject<List<HisTransReqBankRecoverResultSDO>>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                List<HisTransReqBankRecoverResultSDO> resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new MOS.MANAGER.HisTransReq.BankRecover.HisTransReqBankRecover(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<V_HIS_TRANS_REQ> CheckQrStatus(long id)
        {
            ApiResultObject<V_HIS_TRANS_REQ> result = new ApiResultObject<V_HIS_TRANS_REQ>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                V_HIS_TRANS_REQ resultData = null;
                if (valid)
                {
                    new HisTransReqCheckQrStatus(param).CheckQrStatus(id, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<QrPaymentVPBankNotiHttpResultTDO> QrPaymentVPBank(string rawBody, string signature, string apiKey)
        {
            ApiResultObject<QrPaymentVPBankNotiHttpResultTDO> result = new ApiResultObject<QrPaymentVPBankNotiHttpResultTDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                QrPaymentVPBankNotiHttpResultTDO resultData = null;
                if (valid)
                {
                    resultData = new VPBankPayment(param).Receive(rawBody, signature, apiKey);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<QrPaymentDLTWResponseTDO> QrPaymentDLTW(QrPaymentDLTWRequestTDO data)
        {
            ApiResultObject<QrPaymentDLTWResponseTDO> result = new ApiResultObject<QrPaymentDLTWResponseTDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                QrPaymentDLTWResponseTDO resultData = null;
                if (valid)
                {
                    valid = new QrPaymentDLTW(param).Run(data, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<HIS_TRANS_REQ> CreateRepay(TransReqCreateSDO data)
        {
            ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TRANS_REQ resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransReqCreateRepay(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<bool> CheckRepayStatus(List<long> data)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransReqCheckRepay(param).CheckStatus(data);
                }
                result = this.PackSingleResult(isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        /// <summary>
        /// TKT-63. Ke toan dong mot giao dich "Tien da ve chua gach no":
        /// RESOLVE_TYPE = 2 (da gach no tay) hoac 3 (da hoan tien nguoi benh).
        /// Chi chay khi khoa MOS.HIS_TRANSACTION.QR_PAYMENT.AUTO_CREDIT_MODE = 1.
        /// </summary>
        [Logger]
        public ApiResultObject<HIS_TRANS_REQ> ResolveCreditedUnsettled(HisTransReqResolveUnsettledSDO data)
        {
            ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_TRANS_REQ resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisTransReqResolveUnsettled(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }
    }
}
