using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSeseTransReq;
using MOS.MANAGER.HisTransReq.LPBank;
using MOS.MANAGER.HisTreatment;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
using System.Net.Http;
using MOS.MANAGER.HisTransReq.QrPayment;

namespace MOS.MANAGER.HisTransReq.PVcombank
{
    class QrPaymentPVcombank : BusinessBase
    {
        private HisTransReqUpdate hisTransReqUpdate;

        private List<HIS_TRANS_REQ> recentTransReqs = new List<HIS_TRANS_REQ>();

        internal QrPaymentPVcombank(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisTransReqUpdate = new HisTransReqUpdate(param);
        }

        internal bool Run(TDO.PaymentPVcombankTDO tdo, ref TDO.PaymentPVcombankResultTDO resultData)
        {
            resultData = new TDO.PaymentPVcombankResultTDO();
            resultData.dataResult = new TDO.PVcombankDataResult();
            bool result = false;
            try
            {

                bool valid = true;
                HIS_TRANS_REQ raw = null;
                V_HIS_TREATMENT_FEE_1 treatmentFee = null;
                QrPaymentPVcombankCheck checker = new QrPaymentPVcombankCheck(param);
                HisTransReqCheck transChecker = new HisTransReqCheck(param);
                BillCheck billChecker = new BillCheck(param);
                Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("PaymentPVcombankTDO: ", tdo));

                valid = valid && IsNotNull(tdo);
                valid = valid && checker.VerifyValid(tdo, resultData);
                valid = valid && checker.CheckConfig(tdo);
                valid = valid && checker.CheckCertificate();
                valid = valid && checker.CheckSum(tdo, resultData);
                valid = valid && checker.VerifyCodeTransReq(this.MakeTransReqCode(tdo.data.description), ref raw, resultData);
                if (valid)
                {
                    V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == (raw.REQUEST_ROOM_ID ?? -1));
                    if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM)
                    {
                        if (requestRoom == null)
                        {
                            resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__Exception;
                            resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongTimThay, param.LanguageCode);
                            Inventec.Common.Logging.LogSystem.Error("Không xác định phòng tạo yêu cầu thanh toán (REQUEST_ROOM_ID): " + raw.REQUEST_ROOM_ID ?? "null");
                            return false;
                        }
                        else if (requestRoom.ROOM_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN && requestRoom.DEFAULT_CASHIER_ROOM_ID == null)
                        {
                            resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__Exception;
                            resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongTimThay, param.LanguageCode);
                            Inventec.Common.Logging.LogSystem.Error(String.Format("Phòng tạo yêu cầu thanh toán ({0} - {1}) chưa thiết lập thông tin phòng thu ngân mặc định", requestRoom.ROOM_CODE, requestRoom.ROOM_NAME));
                            return false;
                        }
                    }
                    if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && raw.TREATMENT_ID == null)
                    {
                        resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__HasPay;
                        resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongHopLe, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error("bắt buộc có thông tin hồ sơ(TREATMENT_ID khác null) khi loại yêu cầu không phải là thanh toán theo giao dịch(TRANS_REQ_TYPE khác 5)");
                        return result;
                    }
                    if (raw.TREATMENT_ID.HasValue && !billChecker.VerifyTreatmentFee(raw.TREATMENT_ID, ref treatmentFee))
                    {
                        resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__Exception;
                        resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongTimThay, param.LanguageCode);
                        return false;
                    }
                    decimal? amount = decimal.Parse(tdo.data.amount);
                    List<HIS_TRANSACTION> transactions = null;
                    bool checkTransaction = true;
                    if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION)
                    {
                        checkTransaction = billChecker.VerifyTransaction(raw.ID, ref transactions, amount);
                    }
                    if (raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
                    {
                        resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__HasPay;
                        resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransaction_GiaoDichDaHoanThanh, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu với mã description = {0} đã được thanh toán ", tdo.data.description));
                        return result;
                    }
                    else if (raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL || raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED)
                    {
                        resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__NotFound;
                        resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongTimThay, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu với mã description = {0} đã bị hủy hoặc thanh toán lỗi ", tdo.data.description));
                        return result;
                    }
                    else if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT && treatmentFee != null && treatmentFee.IS_ACTIVE != Constant.IS_TRUE && treatmentFee.IS_LOCK_HEIN != Constant.IS_TRUE)
                    {
                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__NotFound;
                        string mess = MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoDaDuyetKhoaTaiChinh, param.LanguageCode);
                        resultData.dataResult.message = string.Format(mess, treatmentFee.TREATMENT_CODE);
                        Inventec.Common.Logging.LogSystem.Info("Hồ sơ đã khóa viện phí: " + treatmentFee.TREATMENT_CODE);
                    }
                    else if (amount != raw.AMOUNT)
                    {
                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__InvalidAmount;
                        resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_SoTienKhongChinhXac, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu với mã tranId = {0} có số tiền thanh toán không khớp. Bank_Amount: {1}, HIS_TRANS_REQ.AMOUNT: {2}", tdo.data.tranId, tdo.data.amount, raw.AMOUNT));
                    }
                    else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && !checkTransaction)
                    {
                        resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__HasPay;
                        resultData.dataResult.message = string.Join(", ", param.Messages);
                        return false;
                    }
                    else
                    {
                        List<HIS_SESE_TRANS_REQ> hisSeseTransReq = null;
                        if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ)
                        {
                            hisSeseTransReq = new HisSeseTransReqGet().GetByTransReqId(raw.ID);
                        }

                        if (checker.CheckSeseTransReq(hisSeseTransReq))
                        {
                            V_HIS_TREATMENT_FEE_1 hisTreatmentFee = null;
                            if (raw.TREATMENT_ID.HasValue)
                            {
                                hisTreatmentFee = new HisTreatmentGet().GetFeeView1ById(raw.TREATMENT_ID.Value);
                            }
                            List<HIS_SERE_SERV> sereServ = null;
                            HIS_DEPOSIT_REQ depositReq = null;
                            if (checker.CheckAmount(hisTreatmentFee, raw, hisSeseTransReq, ref sereServ, ref depositReq))
                            {
                                string tranDateNow = Inventec.Common.DateTime.Get.Now().ToString();
                                //hàm chung tạo và update Transaction,SereServDeposit, SereServBill, DepositReq 
                                if (!new HisTransReqBankCreateProccesor(param).Run(raw, hisSeseTransReq, requestRoom, sereServ, depositReq, transactions, treatmentFee, tdo.data.tranId, tranDateNow))
                                {
                                    resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__InvalidAmount;
                                    resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransaction_SoTienKhongHopLe, param.LanguageCode);
                                    raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                                    throw new Exception("Tạo Giao dịch thất bại");
                                }
                                resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__Success;
                                resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_DatHangThanhCong, param.LanguageCode);
                                try
                                {
                                    raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED;
                                    raw.BANK_JSON_DATA = Newtonsoft.Json.JsonConvert.SerializeObject(tdo);
                                }
                                catch (Exception ex)
                                {
                                    Inventec.Common.Logging.LogSystem.Error("Loi BANK_JSON_DATA");
                                    Inventec.Common.Logging.LogSystem.Error(ex);
                                }
                            }
                            else
                            {
                                resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__InvalidAmount;
                                resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransaction_SoTienKhongHopLe, param.LanguageCode);
                                raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                            }
                        }
                        else
                        {
                            resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__HasPay;
                            resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichDaDuocThanhToanTruocDo, param.LanguageCode);
                            raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                            Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu với mã description = {0} đã được thanh toán ", tdo.data.description));
                        }
                    }
                    raw.BANK = "PVCB";
                    if (!hisTransReqUpdate.Update(raw))
                    {
                        throw new Exception("Cap nhat thong tin HisTransReq that bai.");
                    }

                    result = true;
                }
                else
                {
                    resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__Invalid;
                    resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongHopLe, param.LanguageCode);
                }
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
                resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__Exception;
                resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongTimThay, param.LanguageCode);
                this.Rollback();
            }
            finally
            {
                if (String.IsNullOrWhiteSpace(resultData.dataResult.paymentStatus))
                {
                    resultData.dataResult.paymentStatus = PVcombankUtil.PaymentCode__TimeOut;
                    resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_TimeoutChuaXacDinhDuoc, param.LanguageCode);
                }
                if (resultData.dataResult.paymentStatus == PVcombankUtil.PaymentCode__Exception)
                {
                    resultData.dataResult.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.LoiHeThong, param.LanguageCode);
                }

                //kết quả thành công thì không có log nên bổ sung log dữ liệu vào ra
                if (result)
                {
                    Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__INPUT_DATA__", tdo));
                    Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__OUPUT_DATA__", resultData));
                }
            }
            return result;
        }

        private string MakeTransReqCode(string description)
        {
            // Xóa tiền tố "HD" và hậu tố "TTBV"
            string transReqCode = "";
            int startIndex = description.IndexOf(BankUtil.PVCBankDescriptionHD);
            if (startIndex != -1)
            {
                startIndex += BankUtil.PVCBankDescriptionHD.Length; // Nhảy qua chữ "HD"
                int endIndex = description.IndexOf(BankUtil.PVCBankDescriptionTTBV, startIndex);

                if (endIndex != -1)
                {
                    transReqCode = description.Substring(startIndex, endIndex - startIndex);
                }
            }else{
                transReqCode = description;
            }
            return transReqCode;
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
