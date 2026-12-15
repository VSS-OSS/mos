using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.UTILITY;
using System;
using System.Linq;

namespace MOS.MANAGER.HisTransReq.BIDV.Dpp
{
    /// <summary>
    /// Kiem tra dung chung cho API van tin va bao co BIDV Thu ho dinh danh.
    /// Cac ham tra ve ma loi BIDV (BidvDppUtil.Status__*), null = hop le.
    /// </summary>
    class BidvDppCheck : BusinessBase
    {
        internal BidvDppCheck(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Cau hinh so thu / phong thu ngan / tai khoan thu ngan de tao giao dich tu dong
        /// (giong QrPaymentCheck.ValidConfig nhung khong doi MOS.MANAGER.BIDV.SECRET_KEY cua luong QR cu).
        /// </summary>
        internal bool ValidConfig(HIS_TRANS_REQ raw)
        {
            bool valid = true;
            try
            {
                if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT)
                {
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO null");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.AccountBook null");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.CashierRoom == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.CashierRoom null");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.Loginname == null) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.Loginname null");
                    var cashierBill = HisEmployeeCFG.DATA.Where(o => o.LOGINNAME == HisTransReqCFG.QRPAYMENT_BILL_INFO.Loginname);
                    if (cashierBill == null || cashierBill.Count() != 1) throw new ArgumentNullException("QRPAYMENT_BILL_INFO.Loginname is not valid");
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook.IS_NOT_GEN_TRANSACTION_ORDER == Constant.IS_TRUE) throw new ArgumentNullException(String.Format("So thu {0} khong tu dong tao so", HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook.ACCOUNT_BOOK_CODE));
                }
                else if (raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE
                    || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_SERVICE_REQ
                    || raw.TRANS_REQ_TYPE == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_DEPOSIT)
                {
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO null");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.AccountBook null");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.CashierRoom == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.CashierRoom null");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname == null) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.Loginname null");
                    var cashierDeposit = HisEmployeeCFG.DATA.Where(o => o.LOGINNAME == HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname);
                    if (cashierDeposit == null || cashierDeposit.Count() != 1) throw new ArgumentNullException("QRPAYMENT_DEPOSIT_INFO.Loginname is not valid");
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook.IS_NOT_GEN_TRANSACTION_ORDER == Constant.IS_TRUE) throw new ArgumentNullException(String.Format("So thu {0} khong tu dong tao so", HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook.ACCOUNT_BOOK_CODE));
                }
            }
            catch (ArgumentNullException ex)
            {
                Inventec.Common.Logging.LogSystem.Error("BIDV DPP: thieu cau hinh tao giao dich tu dong. " + ex.Message);
                valid = false;
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        /// <summary>
        /// Trang thai yeu cau thanh toan con thu duoc khong. Tra ve ma loi BIDV, null = con thu duoc.
        /// </summary>
        internal string CheckPayable(HIS_TRANS_REQ raw, ref V_HIS_TREATMENT_FEE_1 treatmentFee, ref V_HIS_ROOM requestRoom)
        {
            long? transReqStt = raw.TRANS_REQ_STT_ID;
            if (transReqStt == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
            {
                Inventec.Common.Logging.LogSystem.Warn("BIDV DPP: yeu cau thanh toan da hoan thanh " + raw.TRANS_REQ_CODE);
                return BidvDppUtil.Status__AlreadyPaid;
            }
            if (transReqStt == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__CANCEL || transReqStt == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FAILED)
            {
                Inventec.Common.Logging.LogSystem.Warn("BIDV DPP: yeu cau thanh toan da huy hoac that bai " + raw.TRANS_REQ_CODE);
                return BidvDppUtil.Status__Expired;
            }
            if (raw.EXPIRED_TIME.HasValue && raw.EXPIRED_TIME.Value < Inventec.Common.DateTime.Get.Now())
            {
                Inventec.Common.Logging.LogSystem.Warn(String.Format("BIDV DPP: yeu cau thanh toan {0} het han EXPIRED_TIME = {1}", raw.TRANS_REQ_CODE, raw.EXPIRED_TIME));
                return BidvDppUtil.Status__Expired;
            }

            requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == (raw.REQUEST_ROOM_ID ?? -1));
            if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM)
            {
                if (requestRoom == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("BIDV DPP: khong xac dinh phong tao yeu cau thanh toan (REQUEST_ROOM_ID): " + raw.REQUEST_ROOM_ID);
                    return BidvDppUtil.Status__SystemError;
                }
                if (requestRoom.ROOM_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN && requestRoom.DEFAULT_CASHIER_ROOM_ID == null)
                {
                    Inventec.Common.Logging.LogSystem.Error(String.Format("BIDV DPP: phong tao yeu cau thanh toan ({0} - {1}) chua thiet lap phong thu ngan mac dinh", requestRoom.ROOM_CODE, requestRoom.ROOM_NAME));
                    return BidvDppUtil.Status__SystemError;
                }
            }

            if (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TRANSACTION && raw.TREATMENT_ID == null)
            {
                Inventec.Common.Logging.LogSystem.Error("BIDV DPP: yeu cau thanh toan khong co TREATMENT_ID " + raw.TRANS_REQ_CODE);
                return BidvDppUtil.Status__SystemError;
            }

            if (raw.TREATMENT_ID.HasValue)
            {
                treatmentFee = new HisTreatment.HisTreatmentGet().GetFeeView1ById(raw.TREATMENT_ID.Value);
                if (treatmentFee == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("BIDV DPP: khong lay duoc ho so TREATMENT_ID " + raw.TREATMENT_ID);
                    return BidvDppUtil.Status__SystemError;
                }
                //Ho so da khoa vien phi: chi con thu duoc khi thanh toan theo ho so va ho so da khoa BHYT (giong luong QR BIDV)
                if (treatmentFee.IS_ACTIVE != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE
                    && (raw.TRANS_REQ_TYPE != IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_TYPE.ID__BY_TREATMENT || treatmentFee.IS_LOCK_HEIN != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE))
                {
                    Inventec.Common.Logging.LogSystem.Warn("BIDV DPP: ho so da khoa vien phi " + treatmentFee.TREATMENT_CODE);
                    return BidvDppUtil.Status__Expired;
                }
            }
            return null;
        }
    }
}
