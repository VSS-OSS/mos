using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSeseTransReq;
using MOS.MANAGER.HisTreatment;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.LPBank
{
    class GetBill : BusinessBase
    {
        internal GetBill(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            //this.hisTransactionCreate = new HisTransactionCreate(param);
            //this.hisTransReqUpdate = new HisTransReqUpdate(param);
            //this.hisSereServBillCreate = new HisSereServBillCreate(param);
            //this.hisSereServDepositCreate = new HisSereServDepositCreate(param);
            //this.hisDepositReqUpdate = new HisDepositReqUpdate(param);
        }


        internal bool Run(TDO.GetBillTDO data, ref TDO.BillResultTDO resultData)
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
                valid = valid && checker.CheckSum(raw,data.checksum, data.key, null, null, null, resultData);
                if (valid)
                {
                    if (raw.TREATMENT_ID.HasValue)
                    {
                        treatmentFee = new HisTreatmentGet().GetFeeView1ById(raw.TREATMENT_ID.Value);
                    }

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

                    if (raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
                    {
                        resultData.code = LPUtil.PaymentCode__AlreadyPaid;
                        resultData.data.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_DonHangDaDuocThanhToan, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error("Yêu cầu thanh toán đã hoàn thành");
                        return false;
                    }
                    else if (raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL
                        || raw.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED
                        )
                    {
                        resultData.code = LPUtil.PaymentCode__ProductsOutOfStock;
                        resultData.data.message = MessageUtil.GetMessage(LibraryMessage.Message.Enum.HisTransReq_KhoHangDaHetSanPham, param.LanguageCode);
                        Inventec.Common.Logging.LogSystem.Error("Yêu cầu thanh toán đã thất bại hoặc bị hủy");
                        return false;
                    }
                    else if (raw.EXPIRED_TIME.HasValue && raw.EXPIRED_TIME.Value < Inventec.Common.DateTime.Get.Now())
                    {
                        resultData.code = LPUtil.PaymentCode__ProductsOutOfStock;
                        Inventec.Common.Logging.LogSystem.Error(string.Format("Yêu cầu thanh toán đã hết thời gian hiệu lực EXPIRED_TIME = {0} nhỏ hơn ngày hiện tại {1}", raw.EXPIRED_TIME, Inventec.Common.DateTime.Get.Now()));
                        return false;
                    }
                    else if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT &&
                        IsNotNull(treatmentFee) &&
                        treatmentFee.IS_ACTIVE != Constant.IS_TRUE && treatmentFee.IS_LOCK_HEIN != Constant.IS_TRUE)
                    {
                        raw.TRANS_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED;
                        resultData.code = LPUtil.PaymentCode__QRTimeOut;
                        string mess = MessageUtil.GetMessage(MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoDaDuyetKhoaTaiChinh, param.LanguageCode);
                        resultData.data.message = string.Format(mess, treatmentFee.TREATMENT_CODE);
                        Inventec.Common.Logging.LogSystem.Info("Hồ sơ đã khóa viện phí: " + treatmentFee.TREATMENT_CODE);
                    }
                    else
                    {
                        long amount = (long)raw.AMOUNT;
                        resultData.code = LPUtil.PaymentCode__Success;
                        resultData.data.status = "open";
                        resultData.data._id = raw.TRANS_REQ_CODE;
                        resultData.data.code = raw.TDL_TREATMENT_CODE;
                        resultData.data.createdAt = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(raw.CREATE_TIME ?? 0) ?? DateTime.Now;
                        resultData.data.updatedAt = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(raw.MODIFY_TIME ?? 0) ?? DateTime.Now;
                        resultData.data.amountDue = amount;
                        resultData.data.amountRemaining = amount;
                        resultData.data.customerInfo = new TDO.CustomerInfo();
                        resultData.data.customerInfo._id = "";
                        resultData.data.customerInfo.customerId = raw.TDL_PATIENT_CODE;
                        resultData.data.customerInfo.name = raw.TDL_PATIENT_NAME;
                        if (IsNotNull(treatmentFee))
                        {
                            resultData.data.customerInfo.address = treatmentFee.TDL_PATIENT_ADDRESS;
                            resultData.data.customerInfo.cmtCccd = treatmentFee.TDL_PATIENT_CCCD_NUMBER ?? treatmentFee.TDL_PATIENT_CMND_NUMBER;
                        }
                        resultData.data.items = new List<TDO.ItemDetail>();
                        resultData.data.items.Add(new TDO.ItemDetail
                        {
                            _id = "",
                            priceId = "",
                            quantity = 1,
                            productCode = "TTQR",
                            productId = "",
                            productName = string.Format("TTQR {0}({1})", raw.TDL_PATIENT_NAME, raw.TDL_TREATMENT_CODE),
                            unitAmount = amount,
                            unitLabel = "Lần"
                        });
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

                //kết quả thành công thì không có log nên bổ sung log dữ liệu vào ra
                if (result)
                {
                    Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__INPUT_DATA__", data));
                    Inventec.Common.Logging.LogSystem.Info(Inventec.Common.Logging.LogUtil.TraceData("__OUPUT_DATA__", resultData));
                }
            }
            return result;
        }
    }
}
