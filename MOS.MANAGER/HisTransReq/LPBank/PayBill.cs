using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepositReq;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisSeseTransReq;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.HisTransReq.BIDV;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.LPBank
{
    class PayBill : BusinessBase
    {
        private HisTransReqUpdate hisTransReqUpdate;
        private List<HIS_TRANS_REQ> recentTransReqs = new List<HIS_TRANS_REQ>();

        internal PayBill(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTransReqUpdate = new HisTransReqUpdate(param);
        }

        internal bool Run(TDO.PayBillTDO data, ref TDO.BillResultTDO resultData)
        {
            resultData = new TDO.BillResultTDO();
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TRANS_REQ raw = null;
                V_HIS_TREATMENT_FEE_1 treatmentFee = null;
                BillCheck checker = new BillCheck(param);
                HisTransReqCheck transChecker = new HisTransReqCheck(param);
                valid = valid && checker.ValidInput(data, resultData);
                valid = valid && checker.VerifyCodeTransReq(data.key, ref raw, resultData);
                valid = valid && checker.ValidConfig(data, resultData, raw);
                valid = valid && checker.CheckSum(raw,data.checksum, data.key, data.requestId, data.transId, data.amount.ToString(), resultData);
                if (valid)
                {
                    V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == (raw.REQUEST_ROOM_ID ?? -1));
                    if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM)
                    {
                        if (requestRoom == null)
                        {
                            resultData.code = LPUtil.PaymentCode__PaymentExeption;
                            Inventec.Common.Logging.LogSystem.Error("Không xác định phòng tạo yêu cầu thanh toán (REQUEST_ROOM_ID): " + raw.REQUEST_ROOM_ID ?? "null");
                            return false;
                        }
                        else if (requestRoom.ROOM_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN && requestRoom.DEFAULT_CASHIER_ROOM_ID == null)
                        {
                            resultData.code = LPUtil.PaymentCode__PaymentExeption;
                            Inventec.Common.Logging.LogSystem.Error(String.Format("Phòng tạo yêu cầu thanh toán ({0} - {1}) chưa thiết lập thông tin phòng thu ngân mặc định", requestRoom.ROOM_CODE, requestRoom.ROOM_NAME));
                            return false;
                        }
                    }
                    if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && raw.TREATMENT_ID == null)
                    {
                        resultData.code = LPUtil.PaymentCode__PaymentExeption;
                        resultData.data.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongHopLe, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error("bắt buộc có thông tin hồ sơ(TREATMENT_ID khác null) khi loại yêu cầu không phải là thanh toán theo giao dịch(TRANS_REQ_TYPE khác 5)");
                        return result;
                    }
                    if (raw.TREATMENT_ID.HasValue && !checker.VerifyTreatmentFee(raw.TREATMENT_ID, ref treatmentFee))
                    {
                        resultData.code = LPUtil.PaymentCode__PaymentExeption;
                        return false;
                    }
                    List<HIS_TRANSACTION> transactions = null;
                    bool checkTransaction = true;
                    if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION)
                    {
                        checkTransaction = checker.VerifyTransaction(raw.ID, ref transactions, data.amount);
                    }
                    if (raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
                    {
                        resultData.code = LPUtil.PaymentCode__AlreadyPaid;
                        resultData.data.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_DonHangDaDuocThanhToan, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error("Yêu cầu thanh toán đã hoàn thành");
                        return false;
                    }
                    else if (raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL || raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED)
                    {
                        resultData.code = LPUtil.PaymentCode__ProductsOutOfStock;
                        resultData.data.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_KhoHangDaHetSanPham, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error("Yêu cầu thanh toán đã thất bại hoặc bị hủy");
                        return false;
                    }
                    else if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT && treatmentFee != null && treatmentFee.IS_ACTIVE != Constant.IS_TRUE && treatmentFee.IS_LOCK_HEIN != Constant.IS_TRUE)
                    {
                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        resultData.code = LPUtil.PaymentCode__QRTimeOut;
                        string mess = MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoDaDuyetKhoaTaiChinh, param.LanguageCode);
                        resultData.data.message = string.Format(mess, treatmentFee.TREATMENT_CODE);
                        Inventec.Common.Logging.LogSystem.Info("Hồ sơ đã khóa viện phí: " + treatmentFee.TREATMENT_CODE);
                    }
                    else if (raw.AMOUNT != data.amount)
                    {
                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        resultData.code = LPUtil.PaymentCode__QRDiffAmount;
                        resultData.data.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_SoTienKhongChinhXac, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu với mã key = {0} có số tiền thanh toán không khớp. amount: {1}, HIS_TRANS_REQ.AMOUNT: {2}", data.key, data.amount, raw.AMOUNT));
                        return false;
                    }
                    else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && !checkTransaction)
                    {
                        resultData.data.message = string.Join(", ", param.Messages);
                        return false;
                    }
                    else
                    {
                        List<HIS_SESE_TRANS_REQ> hisSeseTransReq = null;
                        if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
                        {
                            hisSeseTransReq = new HisSeseTransReqGet().GetByTransReqId(raw.ID);
                        }

                        if (transChecker.CheckSeseTransReq(hisSeseTransReq))
                        {
                            List<HIS_SERE_SERV> sereServ = null;
                            HIS_DEPOSIT_REQ depositReq = null;
                            if (transChecker.CheckAmount(treatmentFee, raw, hisSeseTransReq, ref sereServ, ref depositReq))
                            {
                                //hàm chung tạo và update Transaction,SereServDeposit, SereServBill, DepositReq 
                                if (!new HisTransReqBankCreateProccesor(param).Run(raw, hisSeseTransReq, requestRoom, sereServ, depositReq, transactions, treatmentFee, data.transId, data.transDate.ToString()))
                                {
                                    resultData.code = BIDVUtil.PaymentCode__PaymentExeption;
                                    raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                                    throw new Exception("Tạo Giao dịch thất bại");
                                }

                                resultData.code = LPUtil.PaymentCode__Success;
                                resultData.data.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_DatHangThanhCong, param.LanguageCode);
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
                            else
                            {
                                raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                                resultData.code = LPUtil.PaymentCode__IncorrectAmount;
                                resultData.data.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_SoTienKhongChinhXac, param.LanguageCode);
                            }
                        }
                        else
                        {
                            raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                            resultData.code = LPUtil.PaymentCode__ProductsOutOfStock;
                            resultData.data.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_DonHangDaDuocThanhToan, param.LanguageCode);
                        }
                    }
                    raw.BANK = string.IsNullOrWhiteSpace(raw.BANK) ? "LPBbank" : raw.BANK;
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
                        case LPUtil.PaymentCode__InvalidInput:
                            resultData.data.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_DuLieuDauVaoKhongDungDinhDang, param.LanguageCode);
                            break;
                        case LPUtil.PaymentCode__AuthenticationFailed:
                            resultData.data.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_SaiThongTinXacThuc, param.LanguageCode);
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
                resultData.code = LPUtil.PaymentCode__PaymentExeption;
                this.Rollback();
            }
            finally
            {
                if (String.IsNullOrWhiteSpace(resultData.code))
                {
                    resultData.code = LPUtil.PaymentCode__QRTimeOut;
                }
                if (resultData.code == LPUtil.PaymentCode__PaymentExeption)
                {
                    resultData.data.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.LoiHeThong, param.LanguageCode);
                }
                resultData.checksum = CheckSum(resultData.code);
                //kết quả thành công thì không có log nên bổ sung log dữ liệu vào ra
                if (result)
                {
                    Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__INPUT_DATA__", data));
                    Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__OUPUT_DATA__", resultData));
                }
            }
            return result;
        }

        private string CheckSum(string code)
        {
            List<string> checkList = new List<string>();
            checkList.Add(BankUtil.SHBClientSecret);
            if (!String.IsNullOrWhiteSpace(code))
            {
                checkList.Add(code);
            }
            string checkdata = String.Join("|", checkList);
            return CommonUtil.CreateSHA256(checkdata);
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
