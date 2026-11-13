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
using MOS.MANAGER.KioskRegister;
namespace MOS.MANAGER.Napas.NotifyBill
{
    class NapasNotifyBill : BusinessBase
    {
        public NapasNotifyBill()
            : base()
        {

        }

        public NapasNotifyBill(CommonParam param)
            : base(param)
        {

        }

        internal NapasNotificationResponseTDO Run(NapasNotificationRequestTDO data)
        {
            NapasNotificationResponseTDO result = null;
            try
            {
                bool valid = true;
                NapasNotifyBillCheck check = new NapasNotifyBillCheck(param);
                BillCheck billChecker = new BillCheck(param);
                V_HIS_TREATMENT_FEE_1 treatmentFee = null;
                HIS_TRANS_REQ raw = null;
                string messageCode = null;
                string messageName = null;
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("NAPAS__INPUT_DATA__", data));

                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data) && data.payload.status == BankUtil.STATUS_NOTI_SUCCESS;
                valid = valid && check.VerifyRequireField(data, ref messageCode, ref messageName);
                valid = valid && check.VerifyConfig(ref messageCode, ref messageName);
                valid = valid && check.VerifySignature(data, ref messageCode, ref messageName);
                valid = valid && check.VerifyTransReq(data, ref raw, ref messageCode, ref messageName);
                if (valid)
                {
                    V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == (raw.REQUEST_ROOM_ID ?? -1));
                    if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM)
                    {
                        if (requestRoom == null)
                        {
                            messageCode = KioskStatusCode.GetCode(KioskStatus.PAID);
                            messageName = "Không xác định phòng tạo yêu cầu thanh toán";
                            result = this.MakeDataResult(messageCode, messageName);
                            Inventec.Common.Logging.LogSystem.Error("Không xác định phòng tạo yêu cầu thanh toán (REQUEST_ROOM_ID): " + raw.REQUEST_ROOM_ID ?? "null");
                            return result;
                        }
                        else if (requestRoom.ROOM_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN && requestRoom.DEFAULT_CASHIER_ROOM_ID == null)
                        {
                            messageCode = KioskStatusCode.GetCode(KioskStatus.PAID);
                            messageName = String.Format("Phòng tạo yêu cầu thanh toán ({0} - {1}) chưa thiết lập thông tin phòng thu ngân mặc định", requestRoom.ROOM_CODE, requestRoom.ROOM_NAME);
                            result = this.MakeDataResult(messageCode, messageName);

                            Inventec.Common.Logging.LogSystem.Error(String.Format("Phòng tạo yêu cầu thanh toán ({0} - {1}) chưa thiết lập thông tin phòng thu ngân mặc định", requestRoom.ROOM_CODE, requestRoom.ROOM_NAME));
                            return result;
                        }
                    }
                    if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && raw.TREATMENT_ID == null)
                    {
                        messageCode = KioskStatusCode.GetCode(KioskStatus.PAID);
                        messageName = "bắt buộc có thông tin hồ sơ(TREATMENT_ID khác null) khi loại yêu cầu không phải là thanh toán theo giao dịch(TRANS_REQ_TYPE khác 5)";
                        result = this.MakeDataResult(messageCode, messageName);

                        Inventec.Common.Logging.LogSystem.Error("bắt buộc có thông tin hồ sơ(TREATMENT_ID khác null) khi loại yêu cầu không phải là thanh toán theo giao dịch(TRANS_REQ_TYPE khác 5)");
                        return result;
                    }
                    if (raw.TREATMENT_ID.HasValue && !billChecker.VerifyTreatmentFee(raw.TREATMENT_ID, ref treatmentFee))
                    {
                        messageCode = KioskStatusCode.GetCode(KioskStatus.PAID);
                        messageName = "Khong lay duoc thong tin giao dich TreatmentFee";
                        result = this.MakeDataResult(messageCode, messageName);

                        Inventec.Common.Logging.LogSystem.Error("Khong lay duoc thong tin giao dich TreatmentFee");
                        return result;
                    }
                    decimal? amount = decimal.Parse(data.payload.amount);
                    List<HIS_TRANSACTION> transactions = null;
                    bool checkTransaction = true;
                    if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION)
                    {
                        checkTransaction = billChecker.VerifyTransaction(raw.ID, ref transactions, amount);
                    }
                    if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT && treatmentFee != null && treatmentFee.IS_ACTIVE != Constant.IS_TRUE && (!treatmentFee.IS_LOCK_HEIN.HasValue || treatmentFee.IS_LOCK_HEIN.Value != Constant.IS_TRUE))
                    {
                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        messageCode = KioskStatusCode.GetCode(KioskStatus.PAID);
                        messageName = "Hồ sơ đã khóa viện phí";
                        result = this.MakeDataResult(messageCode, messageName);

                        Inventec.Common.Logging.LogSystem.Info("Hồ sơ đã khóa viện phí: " + treatmentFee.TREATMENT_CODE);
                    }
                    else if (amount != raw.AMOUNT)
                    {
                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        messageCode = KioskStatusCode.GetCode(KioskStatus.PAID);
                        messageName = "Số tiền thanh toán không khớp";
                        result = this.MakeDataResult(messageCode, messageName);

                        Inventec.Common.Logging.LogSystem.Error("Số tiền thanh toán không khớp");
                    }
                    else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && !checkTransaction)
                    {
                        Inventec.Common.Logging.LogSystem.Error(string.Join(", ", param.Messages));
                        messageCode = KioskStatusCode.GetCode(KioskStatus.INVALID_AMOUNT);
                        messageName = KioskStatusCode.GetEnumDescription(KioskStatus.INVALID_AMOUNT);
                        return result;
                    }
                    else
                    {
                        List<HIS_SESE_TRANS_REQ> hisSeseTransReq = null;
                        if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
                        {
                            hisSeseTransReq = new HisSeseTransReqGet().GetByTransReqId(raw.ID);
                        }

                        if (check.CheckSeseTransReq(hisSeseTransReq))
                        {
                            V_HIS_TREATMENT_FEE_1 hisTreatmentFee = null;
                            if (raw.TREATMENT_ID.HasValue)
                            {
                                hisTreatmentFee = new HisTreatmentGet().GetFeeView1ById(raw.TREATMENT_ID.Value);
                            }
                            List<HIS_SERE_SERV> sereServ = null;
                            HIS_DEPOSIT_REQ depositReq = null;
                            if (check.CheckAmount(hisTreatmentFee, raw, hisSeseTransReq, ref sereServ, ref depositReq))
                            {
                                string tranDateNow = Inventec.Common.DateTime.Get.Now().ToString();
                                //hàm chung tạo và update Transaction,SereServDeposit, SereServBill, DepositReq 
                                if (!new HisTransReqBankCreateProccesor(param).Run(raw, hisSeseTransReq, requestRoom, sereServ, depositReq, transactions, treatmentFee, data.payload.id, tranDateNow))
                                {
                                    messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                                    messageName = "Tạo Giao dịch thất bại";
                                    raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                                    Inventec.Common.Logging.LogSystem.Error("Tạo Giao dịch thất bại");
                                    //throw new Exception("Tạo Giao dịch thất bại");
                                }
                                else
                                {
                                    messageCode = KioskStatusCode.GetCode(KioskStatus.SUCCESSFUL);
                                    messageName = KioskStatusCode.GetEnumDescription(KioskStatus.SUCCESSFUL);
                                    result = this.MakeDataResult(messageCode, messageName);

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
                                messageCode = KioskStatusCode.GetCode(KioskStatus.INVALID_AMOUNT);
                                messageName = KioskStatusCode.GetEnumDescription(KioskStatus.INVALID_AMOUNT);
                                result = this.MakeDataResult(messageCode, messageName);

                                raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                            }
                        }
                        else
                        {
                            raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                            messageCode = KioskStatusCode.GetCode(KioskStatus.PAID);
                            messageName = "Thông tin thanh toán không khớp với chi tiết dịch vụ ";
                            result = this.MakeDataResult(messageCode, messageName);

                            Inventec.Common.Logging.LogSystem.Error("Thông tin thanh toán không khớp với chi tiết dịch vụ ");
                        }
                    }
                    raw.BANK = BankUtil.BANK_NAPAS_STR;
                    if (!DAOWorker.HisTransReqDAO.Update(raw))
                    {
                        messageCode = KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                        messageName = KioskStatusCode.GetEnumDescription(KioskStatus.TIMEOUT_EXCEPTION);
                        result = this.MakeDataResult(messageCode, messageName);

                        throw new Exception("Cap nhat thong tin HisTransReq that bai." + LogUtil.TraceData("data", data));
                    }
                }
                else
                {
                    messageCode = !string.IsNullOrWhiteSpace(messageCode) ? messageCode : KioskStatusCode.GetCode(KioskStatus.TIMEOUT_EXCEPTION);
                    messageName = !string.IsNullOrWhiteSpace(messageCode) ? messageName : KioskStatusCode.GetEnumDescription(KioskStatus.TIMEOUT_EXCEPTION);
                    result = this.MakeDataResult(messageCode, messageName);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error("Co loi exception xay ra: " + ex);
                result = result != null ? result :new NapasNotificationResponseTDO(BankUtil.STATUS_CODE_FAIL, "Xay ra Exception");
                return result;
            }
            finally
            {
                if (!IsNotNull(result) || String.IsNullOrWhiteSpace(result.code))
                {
                    result = new NapasNotificationResponseTDO(BankUtil.STATUS_CODE_FAIL, MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_TimeoutChuaXacDinhDuoc, param.LanguageCode));
                }
                //kết quả thành công thì không có log nên bổ sung log dữ liệu vào ra
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__INPUT_DATA__", data));
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__OUPUT_DATA__", result));
            }
            return result;

        }


        private NapasNotificationResponseTDO MakeDataResult(string messageCode, string messageName)
        {
            NapasNotificationResponseTDO res = new NapasNotificationResponseTDO();
            res.code = messageCode;
            res.message = !string.IsNullOrWhiteSpace(messageName) ? messageName : String.Join(",", param.Messages);
            return res;
        }

    }
}
