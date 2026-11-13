using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.HisTreatment;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisSeseTransReq;
using System.Globalization;
using MOS.UTILITY;
using MOS.MANAGER.HisTransReq.LPBank;

namespace MOS.MANAGER.HisTransReq.BIDV
{
    class QrPayment : BusinessBase
    {
        private HisTransReqUpdate hisTransReqUpdate;
        private List<HIS_TRANS_REQ> recentTransReqs = new List<HIS_TRANS_REQ>();

        internal QrPayment(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTransReqUpdate = new HisTransReqUpdate(param);
        }

        internal bool Run(TDO.PaymentBidvTDO data, ref TDO.PaymentBidvResultTDO resultData)
        {
            resultData = new TDO.PaymentBidvResultTDO();
            bool result = false;
            try
            {
                bool valid = true;
                decimal amount = 0;
                HIS_TRANS_REQ raw = null;
                QrPaymentCheck checker = new QrPaymentCheck(param);
                BillCheck billChecker = new BillCheck(param);
                valid = valid && checker.ValidHisTransReq(data, resultData, ref raw);
                valid = valid && checker.ValidConfig(data, resultData, raw);
                valid = valid && checker.ValidInput(data, resultData, ref amount);
                valid = valid && checker.CheckSum(data, resultData);
                if (valid)
                {
                    V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == (raw.REQUEST_ROOM_ID ?? -1));
                    if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM)
                    {
                        if (requestRoom == null)
                        {
                            resultData.code = BIDVUtil.PaymentCode__PaymentExeption;
                            Inventec.Common.Logging.LogSystem.Error("Không xác định phòng tạo yêu cầu thanh toán (REQUEST_ROOM_ID): " + raw.REQUEST_ROOM_ID ?? "null");
                            return false;
                        }
                        else if (requestRoom.ROOM_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN && requestRoom.DEFAULT_CASHIER_ROOM_ID == null)
                        {
                            resultData.code = BIDVUtil.PaymentCode__PaymentExeption;
                            Inventec.Common.Logging.LogSystem.Error(String.Format("Phòng tạo yêu cầu thanh toán ({0} - {1}) chưa thiết lập thông tin phòng thu ngân mặc định", requestRoom.ROOM_CODE, requestRoom.ROOM_NAME));
                            return false;
                        }
                    }
                    if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && raw.TREATMENT_ID == null)
                    {
                        resultData.code = BIDVUtil.PaymentCode__PaymentExeption;
                        resultData.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongHopLe, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error("bắt buộc có thông tin hồ sơ(TREATMENT_ID khác null) khi loại yêu cầu không phải là thanh toán theo giao dịch(TRANS_REQ_TYPE khác 5)");
                        return result;
                    }
                    V_HIS_TREATMENT_FEE_1 treatmentFee = null;
                    List<HIS_TRANSACTION> transactions = null;
                    bool checkTreatmentFee = true;
                    if (raw.TREATMENT_ID.HasValue)
                    {
                        checkTreatmentFee = checker.VerifyTreatmentFee(raw.TREATMENT_ID, ref treatmentFee);
                    }
                    bool checkTransaction = true;
                    if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION)
                    {
                        checkTransaction = billChecker.VerifyTransaction(raw.ID, ref transactions, amount);
                    }
                    if (raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
                    {
                        resultData.code = BIDVUtil.PaymentCode__AlreadyPaid;
                        resultData.data = new { txnId = data.txnId };
                        resultData.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_DonHangDaDuocThanhToan, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error("Yêu cầu thanh toán đã hoàn thành");
                        return false;
                    }
                    else if (raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL || raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED)
                    {
                        resultData.code = BIDVUtil.PaymentCode__ProductsOutOfStock;
                        resultData.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_KhoHangDaHetSanPham, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error("Yêu cầu thanh toán đã thất bại hoặc bị hủy");
                        return false;
                    }
                    else if (!checkTreatmentFee && (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT || (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT && treatmentFee != null && treatmentFee.IS_LOCK_HEIN != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE)))
                    {
                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        resultData.code = BIDVUtil.PaymentCode__QRTimeOut;
                        string mess = MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoDaDuyetKhoaTaiChinh, param.LanguageCode);
                        resultData.message = string.Format(mess, treatmentFee.TREATMENT_CODE);
                        Inventec.Common.Logging.LogSystem.Info("Hồ sơ đã khóa viện phí: " + treatmentFee.TREATMENT_CODE);
                    }
                    else if (amount != raw.AMOUNT)
                    {
                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        resultData.code = BIDVUtil.PaymentCode__IncorrectAmount;
                        resultData.data = new { amount = raw.AMOUNT };
                        resultData.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_SoTienKhongChinhXac, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu với mã txnId = {0} có số tiền thanh toán không khớp. Bank_Amount: {1}, HIS_TRANS_REQ.AMOUNT: {2}", data.txnId, data.amount, raw.AMOUNT));
                    }
                    else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && !checkTransaction)
                    {
                        resultData.message = string.Join(", ", param.Messages);
                        return false;
                    }
                    else
                    {
                        List<HIS_SESE_TRANS_REQ> hisSeseTransReq = null;
                        if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
                        {
                            hisSeseTransReq = new HisSeseTransReqGet().GetByTransReqId(raw.ID);
                        }
                        if (checker.ValidSeseTransReq(hisSeseTransReq))
                        {
                            List<HIS_SERE_SERV> sereServ = null;
                            HIS_DEPOSIT_REQ depositReq = null;
                            if (checker.ValidAmount(treatmentFee, raw, hisSeseTransReq, ref sereServ, ref depositReq))
                            {
                                //hàm chung tạo và update Transaction,SereServDeposit, SereServBill, DepositReq 
                                if (!new HisTransReqBankCreateProccesor(param).Run(raw, hisSeseTransReq, requestRoom, sereServ, depositReq, transactions, treatmentFee, data.qrTrace, data.payDate))
                                {
                                    resultData.code = BIDVUtil.PaymentCode__PaymentExeption;
                                    raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                                    throw new Exception("Tạo Giao dịch thất bại");
                                }
                                
                                resultData.code = BIDVUtil.PaymentCode__Success;
                                resultData.data = new { txnId = data.txnId };
                                resultData.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_DatHangThanhCong, param.LanguageCode);
                                try
                                {
                                    raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED;
                                    raw.BANK_JSON_DATA = Newtonsoft.Json.JsonConvert.SerializeObject(data);
                                    raw.BANK_MESSAGE = data.message;
                                }
                                catch (Exception ex)
                                {
                                    Inventec.Common.Logging.LogSystem.Error("Loi BANK_JSON_DATA");
                                    Inventec.Common.Logging.LogSystem.Error(ex);
                                }
                            }
                            else
                            {
                                raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                                resultData.code = BIDVUtil.PaymentCode__IncorrectAmount;
                                resultData.data = new { amount = raw.AMOUNT };
                                resultData.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_SoTienKhongChinhXac, param.LanguageCode);
                            }
                        }
                        else
                        {
                            raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                            resultData.code = BIDVUtil.PaymentCode__AlreadyPaid;
                            resultData.data = new { txnId = data.txnId };
                            resultData.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_DonHangDaDuocThanhToan, param.LanguageCode);
                        }
                    }
                    raw.BANK = "BIDV";
                    raw.MERCHANT_CODE = data.merchantCode;
                    raw.TERMINAL_ID = data.terminalId;
                    if (!hisTransReqUpdate.Update(raw))
                    {
                        throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                    }

                    result = true;
                }
                else
                {
                    switch (resultData.code)
                    {
                        case BIDVUtil.PaymentCode__InvalidInput:
                            resultData.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_DuLieuDauVaoKhongDungDinhDang, param.LanguageCode);
                            break;
                        case BIDVUtil.PaymentCode__AuthenticationFailed:
                            resultData.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_SaiThongTinXacThuc, param.LanguageCode);
                            break;
                        default:
                            break;
                    }
                }
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
                resultData.code = BIDVUtil.PaymentCode__PaymentExeption;
                this.Rollback();
            }
            finally
            {
                if (String.IsNullOrWhiteSpace(resultData.code))
                {
                    resultData.code = BIDVUtil.PaymentCode__TimeOut;
                }
                if (resultData.code == BIDVUtil.PaymentCode__PaymentExeption)
                {
                    resultData.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.LoiHeThong, param.LanguageCode);
                }

                string secretKey = BIDVUtil.BIDVSecretKey;
                string[] checkList = { resultData.code, secretKey };
                string checkdata = String.Join("", checkList);
                string checksum = CommonUtil.CreateMD5(checkdata);
                resultData.checksum = checksum;

                //kết quả thành công thì không có log nên bổ sung log dữ liệu vào ra
                if (result)
                {
                    Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__INPUT_DATA__", data));
                    Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__OUPUT_DATA__", resultData));
                }
            }
            return result;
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
