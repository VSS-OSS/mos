using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisTransReq;
using MOS.SDO;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Description;
using System.Net.Http;
using System.Net;

namespace MOS.API.Controllers
{
    public partial class HisTransReqController : BaseApiController
    {
        [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisTransReqFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisTransReqFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_TRANS_REQ>> result = new ApiResultObject<List<HIS_TRANS_REQ>>(null);
                if (param != null)
                {
                    HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                    result = mng.Get(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<HIS_TRANS_REQ> param)
        {
            try
            {
                ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
                if (param != null)
                {
                    HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                    result = mng.Create(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [ActionName("Update")]
        public ApiResult Update(ApiParam<HIS_TRANS_REQ> param)
        {
            try
            {
                ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
                if (param != null)
                {
                    HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                    result = mng.Update(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [ActionName("Delete")]
        public ApiResult Delete(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                    result = mng.Delete(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [ActionName("ChangeLock")]
        public ApiResult ChangeLock(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
                if (param != null && param.ApiData != null)
                {
                    HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                    result = mng.ChangeLock(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [ActionName("Lock")]
        public ApiResult Lock(ApiParam<long> param)
        {
            ApiResultObject<HIS_TRANS_REQ> result = null;
            if (param != null && param.ApiData != null)
            {
                HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }

        [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [ActionName("CreateBillTwoBook")]
        public ApiResult CreateBillTwoBook(ApiParam<HisTransReqBillTwoBookSDO> param)
        {
            try
            {
                ApiResultObject<List<HIS_TRANS_REQ>> result = new ApiResultObject<List<HIS_TRANS_REQ>>(null);
                if (param != null)
                {
                    HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                    result = mng.CreateBillTwoBook(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [ActionName("CallbackPaylater")]
        public ApiResult CallbackPaylater(ApiParam<HisTransReqCallbackSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                    result = mng.CallbackPaylater(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [ActionName("CreateBill")]
        public ApiResult CreateBill(ApiParam<HisTransReqBillSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
                if (param != null)
                {
                    HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                    result = mng.CreateBill(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [ActionName("UpdateBankInfo")]
        public ApiResult UpdateQrInfo(ApiParam<HisTransReqBankInfoSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
                if (param != null)
                {
                    HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                    result = mng.UpdateQrInfo(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [ResponseType(typeof(ApiResultObject<MerchantPaymentResultSDO>))]
        [ActionName("BankPayment")]
        public ApiResult BankPayment(MerchantPaymentSDO param)
        {
            try
            {
                MerchantPaymentResultSDO result = new MerchantPaymentResultSDO();
                if (param != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    HisTransReqManager mng = new HisTransReqManager(CommonParam);
                    ApiResultObject<MerchantPaymentResultSDO> resultData = mng.BankPayment(param);
                    if (resultData != null && resultData.Data != null)
                    {
                        result = resultData.Data;
                    }
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [ResponseType(typeof(ApiResultObject<PaymentVietinbankResultTDO>))]
        [ActionName("QrPaymentVietinbank")]
        public ApiResult QrPaymentVietinbank(PaymentVietinbankTDO param)
        {
            try
            {
                PaymentVietinbankResultTDO result = new PaymentVietinbankResultTDO();
                if (param != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    HisTransReqManager mng = new HisTransReqManager(CommonParam);
                    ApiResultObject<PaymentVietinbankResultTDO> resultData = mng.QrPaymentVietinbank(param);
                    if (resultData != null && resultData.Data != null)
                    {
                        result = resultData.Data;
                    }
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// TKT-63. Ngan hang BIDV goi vao day khi DA ghi co tien vao tai khoan benh vien.
        /// Cua rieng cho luong moi; cua cu QrPaymentBIDV giu nguyen cho cac vien chua chuyen.
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        [ResponseType(typeof(ApiResultObject<PaymentBidvResultTDO>))]
        [ActionName("QrPaymentCreditedBIDV")]
        public IHttpActionResult QrPaymentCreditedBIDV(PaymentCreditedBidvTDO param, [FromUri] long id)
        {
            try
            {
                if (id != 01043)
                {
                    return new ApiForbiddenResult(this.ActionContext.Request);
                }
                PaymentBidvResultTDO result = new PaymentBidvResultTDO();
                if (param != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    HisTransReqManager mng = new HisTransReqManager(CommonParam);
                    ApiResultObject<PaymentBidvResultTDO> resultData = mng.QrPaymentCreditedBIDV(param);
                    if (resultData != null && resultData.Data != null)
                    {
                        result = resultData.Data;
                    }
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [ResponseType(typeof(ApiResultObject<PaymentBidvResultTDO>))]
        [ActionName("QrPaymentBIDV")]
        public IHttpActionResult QrPaymentBIDV(PaymentBidvTDO param, [FromUri] long id)
        {
            try
            {
                if (id != 01043)
                {
                    return new ApiForbiddenResult(this.ActionContext.Request);
                }
                PaymentBidvResultTDO result = new PaymentBidvResultTDO();
                if (param != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    HisTransReqManager mng = new HisTransReqManager(CommonParam);
                    ApiResultObject<PaymentBidvResultTDO> resultData = mng.QrPaymentBIDV(param);
                    if (resultData != null && resultData.Data != null)
                    {
                        result = resultData.Data;
                    }
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [ActionName("CreateSDO")]
        public ApiResult CreateSDO(ApiParam<TransReqCreateSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
                if (param != null)
                {
                    HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                    result = mng.CreateSDO(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Tao yeu cau thanh toan cho phan thuoc/vat tu mua ngoai cua mot don thuoc,
        /// lam co so cap ma QR in len don. Goi ngay sau khi luu don thanh cong.
        /// Khong rang buoc ngan hang nao.
        /// </summary>
        [HttpPost]
        [ActionName("CreateByOutStockPrescription")]
        public ApiResult CreateByOutStockPrescription(ApiParam<OutStockPresTransReqSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
                if (param != null)
                {
                    HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                    result = mng.CreateByOutStockPrescription(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("PatientDeposit")]
        public ApiResult PatientDeposit(ApiParam<PatientDepositSDO> param)
        {
            try
            {
                ApiResultObject<TransReqPatientDepositSDO> result = new ApiResultObject<TransReqPatientDepositSDO>(null);
                if (param != null)
                {
                    HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                    result = mng.PatientDeposit(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [ResponseType(typeof(ApiResultObject<PaymentPVcombankResultTDO>))]
        [ActionName("QrPaymentPVcombank")]
        public ApiResult QrPaymentPVcombank(PaymentPVcombankTDO param)
        {
            PaymentPVcombankResultTDO result = new PaymentPVcombankResultTDO();
            try
            {
                if (param != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    HisTransReqManager mng = new HisTransReqManager(CommonParam);
                    ApiResultObject<PaymentPVcombankResultTDO> resultData = mng.QrPaymentPVcombank(param);
                    if (resultData != null && resultData.Data != null)
                    {
                        result = resultData.Data;

                    }
                    if (result != null && result.dataResult.paymentStatus != "00")
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.BadRequest, result));
                    }
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                if (result != null && result.dataResult.paymentStatus != "00")
                {
                    throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.BadRequest, result));
                }
                return null;
            }
        }

        [HttpPost]
        [ResponseType(typeof(ApiResultObject<HIS_TRANS_REQ>))]
        [ActionName("QrPaymentGenerate")]
        public ApiResult QrPaymentGenerate(ApiParam<QrPaymentGenerateTDO> param)
        {
            try
            {
                ApiResultObject<HIS_TRANS_REQ> resultData = null;
                if (param != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    HisTransReqManager mng = new HisTransReqManager(CommonParam);
                    resultData = mng.QrPaymentGenerate(param.ApiData);

                    if (resultData == null)
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.BadRequest, resultData));
                    }
                }
                return new ApiResult(resultData, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("QrPaymentCancel")]
        public ApiResult QrPaymentCancel(ApiParam<QrPaymentCancelSDO> param)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);
            try
            {
                if (param != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    if (param != null)
                    {
                        HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                        result = mng.QrPaymentCancel(param.ApiData);
                    }
                    if (result == null)
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.BadRequest, result));
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
            return new ApiResult(result, this.ActionContext);
        }

        [HttpGet]
        [AllowAnonymous]
        [ActionName("QrPaymentMBbank")]
        public IHttpActionResult QrPaymentMBbank(String pg_amount = null, String pg_currency = null, String pg_merchant_id = null, String pg_order_info = null, String pg_order_reference = null, String pg_payment_method = null, String pg_card_number = null, String pg_card_holder_name = null, String pg_payment_channel = null, String pg_transaction_number = null, String pg_issuer_txn_reference = null, String pg_issuer_code = null, String error_code = null, String pg_issuer_response_code = null, String pg_paytime = null, String session_id = null, String mac_type = null, String mac = null)
        {
            try
            {
                ApiResultObject<QrPaymentMBbankResultTDO> result = new ApiResultObject<QrPaymentMBbankResultTDO>();
                CommonParam CommonParam = new CommonParam();
                QrPaymentMBbankTDO tdo = new QrPaymentMBbankTDO()
                {
                    pg_amount = pg_amount,
                    pg_currency = pg_currency,
                    pg_merchant_id = pg_merchant_id,
                    pg_order_info = pg_order_info,
                    pg_order_reference = pg_order_reference,
                    pg_payment_method = pg_payment_method,
                    pg_card_number = pg_card_number,
                    pg_card_holder_name = pg_card_holder_name,
                    pg_payment_channel = pg_payment_channel,
                    pg_transaction_number = pg_transaction_number,
                    pg_issuer_txn_reference = pg_issuer_txn_reference,
                    pg_issuer_code = pg_issuer_code,
                    error_code = error_code,
                    pg_issuer_response_code = pg_issuer_response_code,
                    pg_paytime = pg_paytime,
                    session_id = session_id,
                    mac_type = mac_type,
                    mac = mac
                };
                HisTransReqManager mng = new HisTransReqManager(CommonParam);
                result = mng.QrPaymentMBbank(tdo);

                if (result == null || result.Data == null)
                {
                    return new ApiBadRequestResult<QrPaymentMBbankResultTDO>(this.Request, null);
                }
                else if (result.Data.status != MOS.MANAGER.HisTransReq.QrPayment.BankUtil.MBB_PaymentCode__Success)
                {
                    return new ApiBadRequestResult<QrPaymentMBbankResultTDO>(this.Request, result.Data);
                }
                return new ApiResult(result.Data, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Endpoint nhan callback ket qua thanh toan tu Techcombank QR247 (OneMount TPay).
        /// Body: { "data": "<base64 RSA_AES256>" }
        /// Header bat buoc: x-request-id, Signature, Content-Type: application/json
        ///
        /// Luon tra HTTP 200 kem meta.code theo dac ta cua TCB (TCB doc meta.code, khong doc HTTP status).
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        [ActionName("QrPaymentTCB")]
        public IHttpActionResult QrPaymentTCB()
        {
            string requestId = null;
            string signature = null;
            try
            {
                //Doc body THO thay vi bind sang object: OneMount gui JSON thuong,
                //con tai lieu v2.1 mo ta dang envelope ma hoa. Tang nghiep vu tu nhan dang ca hai.
                string rawBody = this.Request.Content.ReadAsStringAsync().Result;
                Inventec.Common.Logging.LogSystem.Info("TCB Call Back raw body: " + rawBody);

                IEnumerable<string> headerValues;
                if (this.Request.Headers.TryGetValues("x-request-id", out headerValues))
                {
                    requestId = headerValues.FirstOrDefault();
                }
                if (this.Request.Headers.TryGetValues("Signature", out headerValues))
                {
                    signature = headerValues.FirstOrDefault();
                }

                CommonParam CommonParam = new CommonParam();
                HisTransReqManager mng = new HisTransReqManager(CommonParam);
                ApiResultObject<TCBCallbackResponseTDO> result = mng.QrPaymentTCB(rawBody, requestId, signature);
                Inventec.Common.Logging.LogSystem.Info("TCB Call Back Res TCBCallbackResponseTDO" + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => result), result));

                if (result != null && result.Data != null)
                {
                    return Ok(result.Data);
                }

                return Ok(new TCBCallbackResponseTDO
                {
                    meta = new TCBMetaTDO
                    {
                        code = MOS.MANAGER.HisTransReq.QrPayment.BankUtil.TCB_CODE_INTERNAL_ERROR,
                        message = "Internal service error",
                        request_id = requestId
                    }
                });
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return Ok(new TCBCallbackResponseTDO
                {
                    meta = new TCBMetaTDO
                    {
                        code = MOS.MANAGER.HisTransReq.QrPayment.BankUtil.TCB_CODE_INTERNAL_ERROR,
                        message = "Internal service error",
                        request_id = requestId
                    }
                });
            }
        }

        /// <summary>
        /// Endpoint nhan bao co ket qua thanh toan Vietcombank Acquirer Hub (tai lieu ACQHUB v1.1.0 muc 3.4).
        /// Body: JSON tho { payStatus, payDesc, requestId, payRef, amount, mid, tid, billNumber, ..., checksum }
        /// Header: Authorization: Basic ... (tuy chon, chi kiem tra khi cau hinh AdviceUser)
        ///
        /// Luon tra HTTP 200 kem { code, message, data } - VCB doc truong code ("00" la thanh cong).
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        [ActionName("QrPaymentVietcombank")]
        public IHttpActionResult QrPaymentVietcombank()
        {
            try
            {
                string rawBody = this.Request.Content.ReadAsStringAsync().Result;
                Inventec.Common.Logging.LogSystem.Info("VCB Advice raw body: " + rawBody);

                string authorization = this.Request.Headers.Authorization != null ? this.Request.Headers.Authorization.ToString() : null;

                CommonParam CommonParam = new CommonParam();
                HisTransReqManager mng = new HisTransReqManager(CommonParam);
                ApiResultObject<QrPaymentVietcombankResultTDO> result = mng.QrPaymentVietCombank(rawBody, authorization);
                Inventec.Common.Logging.LogSystem.Info("VCB Advice Res QrPaymentVietcombankResultTDO" + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => result), result));

                if (result != null && result.Data != null)
                {
                    return Ok(result.Data);
                }
                return Ok(new QrPaymentVietcombankResultTDO
                {
                    code = MOS.MANAGER.HisTransReq.QrPayment.BankUtil.VCB_ACQ_CODE_INVALID_INPUT,
                    message = "Invalid input"
                });
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return Ok(new QrPaymentVietcombankResultTDO
                {
                    code = MOS.MANAGER.HisTransReq.QrPayment.BankUtil.VCB_ACQ_CODE_INTERNAL_ERROR,
                    message = "Internal Server Occurs"
                });
            }
        }

        [HttpPost]
        [ResponseType(typeof(ApiResultObject<QrPaymentGenerateResultTDO>))]
        [ActionName("QrPaymentGenerateImg")]
        public ApiResult QrPaymentGenerateImg(ApiParam<QrPaymentGenerateTDO> param)
        {
            try
            {
                ApiResultObject<QrPaymentGenerateResultTDO> resultData = null;
                if (param != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    HisTransReqManager mng = new HisTransReqManager(CommonParam);
                    resultData = mng.QrPaymentGenerateImg(param.ApiData);

                    if (resultData == null)
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.BadRequest, resultData));
                    }
                }
                return new ApiResult(resultData, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }
        /// <summary>
        /// Ra soat/bu giao dich QR VietinBank: ngan hang da bao thanh toan nhung HIS chua ghi nhan giao dich.
        /// IsCheckOnly = true chi liet ke; TransReqIds rong thi quet theo thoi gian tao yeu cau (mac dinh 3 ngay).
        /// </summary>
        [HttpPost]
        [ResponseType(typeof(ApiResultObject<List<HisTransReqBankRecoverResultSDO>>))]
        [ActionName("BankRecover")]
        public ApiResult BankRecover(ApiParam<HisTransReqBankRecoverSDO> param)
        {
            try
            {
                ApiResultObject<List<HisTransReqBankRecoverResultSDO>> resultData = null;
                if (param != null && param.ApiData != null)
                {
                    CommonParam commonParam = (param.CommonParam != null ? param.CommonParam : new CommonParam());
                    HisTransReqManager mng = new HisTransReqManager(commonParam);
                    resultData = mng.BankRecover(param.ApiData);
                }
                return new ApiResult(resultData, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ResponseType(typeof(ApiResultObject<V_HIS_TRANS_REQ>))]
        [ActionName("CheckQrStatus")]
        public ApiResult CheckQrStatus(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<V_HIS_TRANS_REQ> resultData = null;
                if (param != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    HisTransReqManager mng = new HisTransReqManager(CommonParam);
                    resultData = mng.CheckQrStatus(param.ApiData);
                }
                return new ApiResult(resultData, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Api nhan ket qua thanh toan VPBank (tai lieu QR Payment v1.7 muc 2.5)
        /// Body: { "data": "<Base64 wire format da ma hoa>" }
        /// Header: x-jws-signature (bat buoc), X-API-Key
        /// Response 200 duoc ma hoa va ky (header x-jws-signature). Khac 2xx khong ma hoa.
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        [ActionName("QrPaymentVPBank")]
        public IHttpActionResult QrPaymentVPBank()
        {
            try
            {
                string rawBody = this.Request.Content.ReadAsStringAsync().Result;
                Inventec.Common.Logging.LogSystem.Info("VPBank noti raw body: " + rawBody);

                string signature = null;
                string apiKey = null;
                IEnumerable<string> headerValues;
                if (this.Request.Headers.TryGetValues("x-jws-signature", out headerValues))
                {
                    signature = headerValues.FirstOrDefault();
                }
                if (this.Request.Headers.TryGetValues("X-API-Key", out headerValues))
                {
                    apiKey = headerValues.FirstOrDefault();
                }

                CommonParam CommonParam = new CommonParam();
                HisTransReqManager mng = new HisTransReqManager(CommonParam);
                ApiResultObject<QrPaymentVPBankNotiHttpResultTDO> result = mng.QrPaymentVPBank(rawBody, signature, apiKey);
                if (result == null || result.Data == null)
                {
                    return ResponseMessage(Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = "INTERNAL_ERROR", message = "Internal server error" }));
                }

                HttpResponseMessage response = new HttpResponseMessage((HttpStatusCode)result.Data.HttpStatus);
                response.Content = new StringContent(result.Data.Body ?? "", System.Text.Encoding.UTF8, "application/json");
                if (!String.IsNullOrWhiteSpace(result.Data.Signature))
                {
                    response.Headers.TryAddWithoutValidation("x-jws-signature", result.Data.Signature);
                }
                return ResponseMessage(response);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return ResponseMessage(Request.CreateResponse(HttpStatusCode.InternalServerError, new { error = "INTERNAL_ERROR", message = "Internal server error" }));
            }
        }

        [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [ActionName("CreateRepay")]
        public ApiResult CreateRepay(ApiParam<TransReqCreateSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
                if (param != null)
                {
                    HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                    result = mng.CreateRepay(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [AllowAnonymous]
        [ActionName("QrPaymentDLTW")]
        public IHttpActionResult QrPaymentDLTW(QrPaymentDLTWRequestTDO tdo)
        {
            try
            {
                ApiResultObject<QrPaymentDLTWResponseTDO> result = null;
                if (tdo != null)
                {
                    CommonParam CommonParam = new CommonParam();
                    HisTransReqManager mng = new HisTransReqManager(CommonParam);
                    result = mng.QrPaymentDLTW(tdo);
                    if (result != null)
                    {
                        return Ok(result.Data);
                    }
                    else
                    {
                        throw new HttpResponseException(Request.CreateResponse(HttpStatusCode.NotFound, "Not Found!"));
                    }
                }
                else
                {
                    return NotFound();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [ActionName("CheckRepayStatus")]
        public ApiResult CheckRepayStatus(ApiParam<List<long>> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                    result = mng.CheckRepayStatus(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// TKT-63. Ke toan dong giao dich "Tien da ve chua gach no" tai man Danh sach QR.
        /// </summary>
        [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
        [HttpPost]
        [ActionName("ResolveCreditedUnsettled")]
        public ApiResult ResolveCreditedUnsettled(ApiParam<HisTransReqResolveUnsettledSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TRANS_REQ> result = new ApiResultObject<HIS_TRANS_REQ>(null);
                if (param != null)
                {
                    HisTransReqManager mng = new HisTransReqManager(param.CommonParam);
                    result = mng.ResolveCreditedUnsettled(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }
    }
}
