using Inventec.Common.Logging;
using Inventec.Core;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisPatient;
using MOS.SDO;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MOS.MANAGER.HisGender;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisServiceReq.Exam.Register.Dkk;
using MOS.MANAGER.HisServiceRoom;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.LPBank;
using MOS.UTILITY;
using MOS.MANAGER.HisSeseTransReq;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTransReq.QrPayment;
namespace MOS.MANAGER.Vietcombank.Payment
{
    class VietcombankPayment : BusinessBase
    {
        public VietcombankPayment()
            : base()
        {

        }

        public VietcombankPayment(CommonParam param)
            : base(param)
        {

        }

        internal VietcombankPaymentResultTDO Run(VietcombankPaymentTDO data)
        {
            VietcombankPaymentResultTDO result = new VietcombankPaymentResultTDO();
            VietcombankContextResultTDO context = null;
            try
            {
                bool valid = true;
                VietcombankPaymentCheck check = new VietcombankPaymentCheck(param);
                BillCheck billChecker = new BillCheck(param);
                V_HIS_TREATMENT_FEE_1 treatmentFee = null;
                HIS_TRANS_REQ raw = null;
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("VietcombankPaymentTDO: ", data));

                valid = valid && IsNotNull(param);
                valid = valid && check.VerifyRequireField(data, ref context);
                //valid = valid && check.VerifyConfig(ref result);
                valid = valid && check.VerifySignature(data, ref context);
                valid = valid && check.VerifyTransReq(data, ref raw, ref context);
                if (valid)
                {
                    V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == (raw.REQUEST_ROOM_ID ?? -1));
                    if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM)
                    {
                        if (requestRoom == null)
                        {
                            context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString());
                            result = this.MakeDataResultFail(data, context);
                            Inventec.Common.Logging.LogSystem.Error("Không xác định phòng tạo yêu cầu thanh toán (REQUEST_ROOM_ID): " + raw.REQUEST_ROOM_ID ?? "null");
                            return result;
                        }
                        else if (requestRoom.ROOM_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN && requestRoom.DEFAULT_CASHIER_ROOM_ID == null)
                        {
                            context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString());
                            result = this.MakeDataResultFail(data, context);
                            Inventec.Common.Logging.LogSystem.Error(String.Format("Phòng tạo yêu cầu thanh toán ({0} - {1}) chưa thiết lập thông tin phòng thu ngân mặc định", requestRoom.ROOM_CODE, requestRoom.ROOM_NAME));
                            return result;
                        }
                    }
                    if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && raw.TREATMENT_ID == null)
                    {
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString());
                        result = this.MakeDataResultFail(data, context);
                        Inventec.Common.Logging.LogSystem.Error("bắt buộc có thông tin hồ sơ(TREATMENT_ID khác null) khi loại yêu cầu không phải là thanh toán theo giao dịch(TRANS_REQ_TYPE khác 5)");
                        return result;
                    }
                    if (raw.TREATMENT_ID.HasValue && !billChecker.VerifyTreatmentFee(raw.TREATMENT_ID, ref treatmentFee))
                    {
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString());
                        result = this.MakeDataResultFail(data, context);
                        Inventec.Common.Logging.LogSystem.Error("Khong lay duoc thong tin giao dich TreatmentFee");
                        return result;
                    }
                    decimal? amount = decimal.Parse(data.payload.bills.FirstOrDefault().amount);
                    List<HIS_TRANSACTION> transactions = null;
                    bool checkTransaction = true;
                    if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION)
                    {
                        checkTransaction = billChecker.VerifyTransaction(raw.ID, ref transactions, amount);
                    }
                    if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT && treatmentFee != null && treatmentFee.IS_ACTIVE != Constant.IS_TRUE && (!treatmentFee.IS_LOCK_HEIN.HasValue || treatmentFee.IS_LOCK_HEIN.Value != Constant.IS_TRUE))
                    {
                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        string mess = MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoDaDuyetKhoaTaiChinh, param.LanguageCode);
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString());
                        result = this.MakeDataResultFail(data, context);
                        Inventec.Common.Logging.LogSystem.Info("Hồ sơ đã khóa viện phí: " + treatmentFee.TREATMENT_CODE);
                    }
                    else if (amount != raw.AMOUNT)
                    {
                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString());
                        result = this.MakeDataResultFail(data, context);
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu với mã billId = {0} có số tiền thanh toán không khớp. Bank_Amount: {1}, HIS_TRANS_REQ.AMOUNT: {2}", data.payload.bills.FirstOrDefault().billId, data.payload.bills.FirstOrDefault().amount, raw.AMOUNT));
                    }
                    else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && !checkTransaction)
                    {
                        Inventec.Common.Logging.LogSystem.Error(string.Join(", ", param.Messages));
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString());
                        result = this.MakeDataResultFail(data, context);
                        return result;
                    }
                    else
                    {
                        List<HIS_SESE_TRANS_REQ> hisSeseTransReq = null;
                        if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
                        {
                            hisSeseTransReq = new HisSeseTransReqGet().GetByTransReqId(raw.ID);
                        }

                        if (check.CheckSeseTransReq(hisSeseTransReq, ref context))
                        {
                            V_HIS_TREATMENT_FEE_1 hisTreatmentFee = null;
                            if (raw.TREATMENT_ID.HasValue)
                            {
                                hisTreatmentFee = new HisTreatmentGet().GetFeeView1ById(raw.TREATMENT_ID.Value);
                            }
                            List<HIS_SERE_SERV> sereServ = null;
                            HIS_DEPOSIT_REQ depositReq = null;
                            if (check.CheckAmount(hisTreatmentFee, raw, hisSeseTransReq, ref sereServ, ref depositReq, ref context))
                            {
                                string tranDateNow = Inventec.Common.DateTime.Get.Now().ToString();
                                //hàm chung tạo và update Transaction,SereServDeposit, SereServBill, DepositReq 
                                if (!new HisTransReqBankCreateProccesor(param).Run(raw, hisSeseTransReq, requestRoom, sereServ, depositReq, transactions, treatmentFee, data.payload.customerCode, tranDateNow))
                                {
                                    context = new VietcombankContextResultTDO((int)VCBTransactionStatus.VALIDATION_ERROR, VCBTransactionStatus.VALIDATION_ERROR.ToString());
                                    result = this.MakeDataResultFail(data, context);
                                    raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                                    Inventec.Common.Logging.LogSystem.Error("Tạo Giao dịch thất bại");
                                    //throw new Exception("Tạo Giao dịch thất bại");
                                }
                                else
                                {
                                    result = this.MakeDataResultSuccess(data, raw, treatmentFee);
                                    try
                                    {
                                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED;
                                        raw.BANK_JSON_DATA = Newtonsoft.Json.JsonConvert.SerializeObject(data);
                                    }
                                    catch (Exception ex)
                                    {
                                        Inventec.Common.Logging.LogSystem.Error("Loi BANK_JSON_DATA");
                                        Inventec.Common.Logging.LogSystem.Error(ex);
                                    }
                                }
                            }
                            else
                            {
                                context = new VietcombankContextResultTDO((int)VCBTransactionStatus.INVALID_AMOUNT, VCBTransactionStatus.INVALID_AMOUNT.ToString());
                                result = this.MakeDataResultFail(data, context);
                                raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                            }
                        }
                        else
                        {
                            context = new VietcombankContextResultTDO((int)VCBTransactionStatus.PAID, VCBTransactionStatus.PAID.ToString());
                            result = this.MakeDataResultFail(data, context);
                            raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                            Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu với mã billId = {0} đã được thanh toán ", data.payload.bills.FirstOrDefault().billId));
                        }
                    }
                    raw.BANK = BankUtil.BANK_VCB_STR;
                    raw.BANK_TRANS_CODE = data.payload.customerCode;
                    if (!DAOWorker.HisTransReqDAO.Update(raw))
                    {
                        context = new VietcombankContextResultTDO((int)VCBTransactionStatus.EXCEPTION, VCBTransactionStatus.EXCEPTION.ToString());
                        result = this.MakeDataResultFail(data, context);
                        throw new Exception("Cap nhat thong tin HisTransReq that bai." + LogUtil.TraceData("data", data));
                    }
                }
                else
                {
                    result = this.MakeDataResultFail(data, context);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                context = new VietcombankContextResultTDO((int)VCBTransactionStatus.EXCEPTION, VCBTransactionStatus.EXCEPTION.ToString());
                result = this.MakeDataResultFail(data, context);
                return result;
            }
            finally
            {
                if (!IsNotNull(result) || !IsNotNull(result.context) || String.IsNullOrWhiteSpace(result.context.errorCode.ToString()))
                {
                    context = new VietcombankContextResultTDO((int)VCBTransactionStatus.TIMEOUT, VCBTransactionStatus.TIMEOUT.ToString());
                    result = this.MakeDataResultFail(data, context);
                }
                //kết quả thành công thì không có log nên bổ sung log dữ liệu vào ra
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__INPUT_DATA__", data));
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__OUPUT_DATA__", result));
            }
            return result;

        }

        private VietcombankPaymentResultTDO MakeDataResultSuccess(VietcombankPaymentTDO tdo, HIS_TRANS_REQ transReq, V_HIS_TREATMENT_FEE_1 treatFee)
        {
            VietcombankContextResultTDO context = new VietcombankContextResultTDO((int)VCBTransactionStatus.SUCCESSFUL, VCBTransactionStatus.SUCCESSFUL.ToString());
            context.channelId = tdo.context.channelId;
            context.channelRefNumber = tdo.context.channelRefNumber;
            context.requestDateTime = tdo.context.requestDateTime;
            context.responseMsgId = Guid.NewGuid().ToString();
            context.status = BankUtil.VCB_Payment__Success;
            VietcombankPaymentResultTDO result = new VietcombankPaymentResultTDO();
            result.context = context;
            result.payload = new VietcombankPaymentPayloadResultTDO();
            result.payload.providerId = tdo.payload.providerId;
            result.payload.serviceId = tdo.payload.serviceId;
            result.payload.bills = new List<VietcombankPayloadPaymentBillResultTDO>();
            VietcombankPayloadPaymentBillResultTDO vcbPayloadPaymentBillResultTDO = new VietcombankPayloadPaymentBillResultTDO();
            vcbPayloadPaymentBillResultTDO.billId = tdo.payload.bills.FirstOrDefault().billId;
            vcbPayloadPaymentBillResultTDO.amount = transReq.AMOUNT.ToString();
            vcbPayloadPaymentBillResultTDO.billErrCode = BankUtil.VCB_PaymentCode__Success;
            vcbPayloadPaymentBillResultTDO.billErrDesc = BankUtil.VCB_Payment__Success;
            result.payload.bills.Add(vcbPayloadPaymentBillResultTDO);
            result.signature = MakeSign(tdo, context);
            return result;
        }

        private VietcombankPaymentResultTDO MakeDataResultFail(VietcombankPaymentTDO tdo, VietcombankContextResultTDO context)
        {
            VietcombankPaymentResultTDO result = new VietcombankPaymentResultTDO();
            if (context == null)
            {
                context = new VietcombankContextResultTDO((int)VCBTransactionStatus.TIMEOUT, VCBTransactionStatus.TIMEOUT.ToString());
            }
            context.channelId = tdo.context.channelId;
            context.channelRefNumber = tdo.context.channelRefNumber;
            context.requestDateTime = tdo.context.requestDateTime;
            context.responseMsgId = Guid.NewGuid().ToString();
            context.status = BankUtil.MBB_PaymentCode__Failed;
            result.payload = new VietcombankPaymentPayloadResultTDO();
            result.payload.providerId = "";
            result.payload.serviceId = "";
            result.payload.bills = new List<VietcombankPayloadPaymentBillResultTDO>();
            result.context = context;
            result.signature = MakeSign(tdo, context);
            return result;
        }

        private string MakeSign(VietcombankPaymentTDO tdo, VietcombankContextResultTDO context)
        {
            List<string> lstSignData = new List<string>() { tdo.context.channelId, tdo.context.channelRefNumber, context.responseMsgId };
            string signData = string.Join("|", lstSignData);
            return BankUtil.VCBDoSigningMessageSHA256(BankUtil.VCBSecretKey, signData);
        }
    }
}
