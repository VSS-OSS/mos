using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisAccountBook;
using MOS.MANAGER.HisPayForm;
using MOS.MANAGER.HisRepayReason;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisWorkingShift;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransaction.Update
{
    /// <summary>
    /// Xu ly cap nhat cac truong thong tin lien quan den hoa don ma cho phep sua (vd: thong tin nguoi mua, ...)
    /// </summary>
    class HisTransactionUpdateInfo : BusinessBase
    {
        internal HisTransactionUpdateInfo()
            : base()
        {

        }

        internal HisTransactionUpdateInfo(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HisTransactionUpdateInfoSDO sdo, ref HIS_TRANSACTION resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TRANSACTION raw = null;
                HisTransactionCheck checker = new HisTransactionCheck(param);

                valid = valid && checker.VerifyId(sdo.TransactionId, ref raw);
                valid = valid && checker.IsUnCancel(raw);
                valid = valid && CheckConfig(sdo, raw);
                valid = valid && VerifyPayFormChange(sdo, raw);
                valid = valid && VerifyTransactionReason(sdo.TransactionReasonId);
                valid = valid && VerifyTreatmentNotFeeLocked(sdo, raw);
                if (valid)
                {
                    Mapper.CreateMap<HIS_TRANSACTION, HIS_TRANSACTION>();
                    HIS_TRANSACTION before = Mapper.Map<HIS_TRANSACTION>(raw);

                    raw.BUYER_ACCOUNT_NUMBER = sdo.BuyerAccountNumber;
                    raw.BUYER_ADDRESS = sdo.BuyerAddress;
                    raw.BUYER_NAME = sdo.BuyerName;
                    raw.BUYER_ORGANIZATION = sdo.BuyerOrganization;
                    raw.BUYER_TAX_CODE = sdo.BuyerTaxCode;
                    //raw.PAY_FORM_ID = sdo.PayFormId;
                    if (sdo.PayFormId > 0)
                    {
                        raw.PAY_FORM_ID = sdo.PayFormId;
                    }
                    raw.TRANSFER_AMOUNT = sdo.TransferAmount;
                    raw.DESCRIPTION = sdo.Description;
                    raw.WORKING_SHIFT_ID = sdo.WorkingShiftId;
                    raw.BUYER_EMAIL = sdo.BuyerEmail;
                    raw.BUYER_PHONE = sdo.BuyerPhone;
                    raw.BUYER_IDENTITY_NUMBER = sdo.BuyerIdentityNumber;
                    raw.BUYER_IDENTITY_TYPE = sdo.BuyerIdentityType;
                    raw.BANK_ID = sdo.BankId;
                    raw.BUYER_SOCIAL_RELATIONS_CODE = sdo.BuyerSocailRelationscode;
                    raw.TRANSACTION_REASON_ID = sdo.TransactionReasonId;
                    if (raw.TRANSACTION_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU)
                    {
                        raw.REPAY_REASON_ID = sdo.RepayReasonId;
                    }

                    if ((sdo.NumOrder.HasValue && sdo.NumOrder != before.NUM_ORDER) || (sdo.AccountBookId.HasValue && sdo.AccountBookId != before.ACCOUNT_BOOK_ID))
                    {
                        if (sdo.NumOrder.HasValue && sdo.NumOrder != raw.NUM_ORDER)
                        {
                            raw.NUM_ORDER = sdo.NumOrder.Value;
                        }

                        V_HIS_ACCOUNT_BOOK hisAccountBook = null;
                        valid = valid && checker.IsUnlockAccountBook(sdo.AccountBookId.HasValue ? sdo.AccountBookId.Value : raw.ACCOUNT_BOOK_ID, ref hisAccountBook);

                        if (sdo.AccountBookId.HasValue && sdo.AccountBookId != raw.ACCOUNT_BOOK_ID)
                        {
                            V_HIS_CASHIER_ROOM cashierRoom = null;
                            valid = valid && checker.HasPermission(sdo.RequestRoomId, ref cashierRoom);
                            valid = valid && checker.HasPermissionAccountBook(hisAccountBook, cashierRoom.ID);
                            raw.ACCOUNT_BOOK_ID = sdo.AccountBookId.Value;
                            if (hisAccountBook.IS_NOT_GEN_TRANSACTION_ORDER != MOS.UTILITY.Constant.IS_TRUE)
                            {
                                raw.NUM_ORDER = 0;
                            }
                        }

                        //sua so chung tu khong duoc trung voi so da co
                        valid = valid && checker.IsValidNumOrderUpdate(raw, hisAccountBook);
                    }

                    if (!valid)
                    {
                        return false;
                    }

                    if (!DAOWorker.HisTransactionDAO.Update(raw))
                    {
                        return false;
                    }
                    result = true;
                    //Doi so thu chi thi NUM_ORDER = 0 va so moi do trigger DB cap => doc lai ban ghi de tra dung so chung tu
                    HIS_TRANSACTION reloaded = new HisTransactionGet().GetById(raw.ID);
                    resultData = reloaded != null ? reloaded : raw;

                    new EventLogGenerator(EventLog.Enum.HisTransaction_CapNhatThongTin, this.LogInfo(before), this.LogInfo(resultData)).TransactionCode(raw.TRANSACTION_CODE).Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool CheckConfig(HisTransactionUpdateInfoSDO sdo, HIS_TRANSACTION raw)
        {
            bool result = true;
            try
            {
                //Chỉ cho phép sửa sổ thu chi (account_book_id) và số chứng từ (num_order) trong trường hợp key cấu hình "MOS.HIS_TRANSACTION.ALLOW_UPDATE_ACCOUNT_BOOK" được bật
                if (!Config.HisTransactionCFG.ALLOW_UPDATE_ACCOUNT_BOOK)
                {
                    result = result && (!sdo.AccountBookId.HasValue || (sdo.AccountBookId.HasValue && sdo.AccountBookId == raw.ACCOUNT_BOOK_ID));
                    result = result && (!sdo.NumOrder.HasValue || (sdo.NumOrder.HasValue && sdo.NumOrder == raw.NUM_ORDER));
                }

                if (!result)
                {
                    if (sdo.NumOrder.HasValue && !sdo.AccountBookId.HasValue)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransaction_KhongChoPhepSuSoChungTu);
                    }
                    else if (!sdo.NumOrder.HasValue && sdo.AccountBookId.HasValue)
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransaction_KhongChoPhepSuaSoThuChi);
                    }
                    else
                    {
                        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransaction_KhongChoPhepSuaSoThuChiVaSoChungTu);
                    }
                }
            }
            catch (Exception ex)
            {
                result = false;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private string LogInfo(HIS_TRANSACTION input)
        {
            string rs = "";
            try
            {
                string name = LogCommonUtil.GetEventLogContent(EventLog.Enum.TenNguoiMua);
                string address = LogCommonUtil.GetEventLogContent(EventLog.Enum.DiaChiNguoiMua);
                string accountNumber = LogCommonUtil.GetEventLogContent(EventLog.Enum.SoTaiKhoanNguoiMua);
                string taxcode = LogCommonUtil.GetEventLogContent(EventLog.Enum.MaSoThueNguoiMua);
                string organization = LogCommonUtil.GetEventLogContent(EventLog.Enum.CongTyNguoiMua);
                string payForm = LogCommonUtil.GetEventLogContent(EventLog.Enum.HinhThucGiaoDich);
                string transferAmount = LogCommonUtil.GetEventLogContent(EventLog.Enum.SoTienChuyenKhoan);
                string description = LogCommonUtil.GetEventLogContent(EventLog.Enum.MoTa);
                string WorkingShift = LogCommonUtil.GetEventLogContent(EventLog.Enum.CaLamViec);
                string AccountBook = LogCommonUtil.GetEventLogContent(EventLog.Enum.SoThuChi);
                string NumOrder = LogCommonUtil.GetEventLogContent(EventLog.Enum.SoChungTu);
                string RepayReason = LogCommonUtil.GetEventLogContent(EventLog.Enum.LyDoHoanUng);
                string payFormName = "";
                HIS_PAY_FORM pF = new HisPayFormGet().GetById(input.PAY_FORM_ID);
                payFormName = pF != null ? pF.PAY_FORM_NAME : "";

                string workingShiftName = "";
                HIS_WORKING_SHIFT wf = new HisWorkingShiftGet().GetById(input.WORKING_SHIFT_ID ?? 0);
                workingShiftName = wf != null ? wf.WORKING_SHIFT_NAME : "";
                string accountBookName = "";
                HIS_ACCOUNT_BOOK accb = new HisAccountBookGet().GetById(input.ACCOUNT_BOOK_ID);
                accountBookName = accb != null ? accb.ACCOUNT_BOOK_NAME : "";
                string repayReasonName = "";
                HIS_REPAY_REASON rp = new HisRepayReasonGet().GetById(input.REPAY_REASON_ID ?? 0);
                repayReasonName = rp != null ? rp.REPAY_REASON_NAME : "";

                rs = string.Format("{0}: {1}; {2}: {3}; {4}: {5}; {6}: {7}; {8}: {9}; {10}: {11}; {12}: {13}; {14}: {15}; {16}: {17}; {18}: {19}; {20}: {21}; {22}:{23}",
                    name, CommonUtil.NVL(input.BUYER_NAME),
                    address, CommonUtil.NVL(input.BUYER_ADDRESS),
                    accountNumber, CommonUtil.NVL(input.BUYER_ACCOUNT_NUMBER),
                    taxcode, CommonUtil.NVL(input.BUYER_TAX_CODE),
                    organization, CommonUtil.NVL(input.BUYER_ORGANIZATION),
                    payForm, CommonUtil.NVL(payFormName),
                    transferAmount, CommonUtil.NVL(input.TRANSFER_AMOUNT),
                    description, CommonUtil.NVL(input.DESCRIPTION),
                    WorkingShift, CommonUtil.NVL(workingShiftName),
                    AccountBook, CommonUtil.NVL(accountBookName),
                    NumOrder, CommonUtil.NVL(input.NUM_ORDER),
                    RepayReason, CommonUtil.NVL(repayReasonName)
                    );
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return rs;
        }

        /// <summary>
        /// Validate sdo.TransactionReasonId neu duoc gui len:
        /// phai ton tai trong HIS_TRANSACTION_REASON va dang hoat dong (IS_ACTIVE = 1)
        /// </summary>
        private bool VerifyTransactionReason(long? transactionReasonId)
        {
            bool valid = true;
            try
            {
                if (transactionReasonId.HasValue && transactionReasonId.Value > 0)
                {
                    HIS_TRANSACTION_REASON reason = DAOWorker.HisTransactionReasonDAO.GetById(transactionReasonId.Value, new MOS.DAO.StagingObject.HisTransactionReasonSO());
                    if (reason == null || !reason.IS_ACTIVE.HasValue || reason.IS_ACTIVE.Value != Constant.IS_TRUE)
                    {
                        valid = false;
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_LyDoGiaoDichKhongHopLe);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        /// <summary>
        /// Neu ho so dieu tri da khoa vien phi (FEE_LOCK_TIME co gia tri) va sdo.TransactionReasonId
        /// khac voi gia tri hien tai cua raw -> khong cho phep sua ly do giao dich.
        /// </summary>
        private bool VerifyTreatmentNotFeeLocked(HisTransactionUpdateInfoSDO sdo, HIS_TRANSACTION raw)
        {
            bool valid = true;
            try
            {
                if (raw == null || !raw.TREATMENT_ID.HasValue)
                {
                    return true;
                }

                //Neu client khong gui hoac gui dung gia tri hien tai -> khong coi la "cap nhat ly do giao dich"
                if (sdo.TransactionReasonId == raw.TRANSACTION_REASON_ID)
                {
                    return true;
                }

                HIS_TREATMENT treatment = new HisTreatmentGet().GetById(raw.TREATMENT_ID.Value);
                if (treatment != null && treatment.FEE_LOCK_TIME.HasValue)
                {
                    valid = false;
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_HoSoDaKhoaVienPhiKhongChoSuaLyDoGiaoDich);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }

        /// <summary>
        /// Kiem tra rang buoc doi hinh thuc thanh toan lien quan QR.
        /// - Chi xet khi client thuc su gui len mot hinh thuc hop le va khac hinh thuc hien tai.
        /// - Chieu "hinh thuc khac -> QR": chan khi cau hinh HIS.HIS_TRANS_REQ.DELETE_TRANSACTION_ON_QR_CANCEL = 1 hoac 2,
        ///   vi luc do he thong tu huy giao dich khi huy yeu cau thanh toan QR -> co rui ro mat giao dich da thu tien.
        /// - Chieu "QR -> hinh thuc khac": khong xu ly tai chuc nang nay. Chuc nang Doi hinh thuc thanh toan
        ///   (api/HisTransaction/ChangePayForm) moi la duong dung, vi no con go lien ket yeu cau QR va mo khoa giao dich.
        /// - Gap loi bat thuong: chan (fail-closed), khong cho di qua nhu truoc.
        /// </summary>
        private bool VerifyPayFormChange(HisTransactionUpdateInfoSDO sdo, HIS_TRANSACTION hisTransaction)
        {
            try
            {
                if (hisTransaction == null)
                {
                    return true;
                }

                // Client khong gui hinh thuc (gui 0) hoac gui dung hinh thuc hien tai -> khong coi la doi hinh thuc.
                // Bat buoc phai co dieu kiem nay: Run() cung chi gan PAY_FORM_ID khi sdo.PayFormId > 0.
                if (sdo.PayFormId <= 0 || sdo.PayFormId == hisTransaction.PAY_FORM_ID)
                {
                    return true;
                }

                bool isCurrentPayFormQr = hisTransaction.PAY_FORM_ID == IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__QR;
                bool isNewPayFormQr = sdo.PayFormId == IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__QR;

                // Chieu 1: hinh thuc khac -> QR
                if (!isCurrentPayFormQr && isNewPayFormQr)
                {
                    int deleteTransOnQrCancel = Config.HisTransReqCFG.DELETE_TRANSACTION_ON_QR_CANCEL;
                    if (deleteTransOnQrCancel == 1 || deleteTransOnQrCancel == 2)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_DangBatTuDongHuyGiaoDichKhongChoChuyenSangHinhThucQR);
                        LogSystem.Warn("Khong cho chuyen sang hinh thuc QR khi cau hinh tu dong huy giao dich dang bat."
                            + LogUtil.TraceData("TransactionId", hisTransaction.ID)
                            + LogUtil.TraceData("DeleteTransactionOnQrCancel", deleteTransOnQrCancel));
                        return false;
                    }
                    return true;
                }

                // Chieu 2: QR -> hinh thuc khac
                if (isCurrentPayFormQr && !isNewPayFormQr)
                {
                    if (hisTransaction.TRANS_REQ_ID.HasValue)
                    {
                        HIS_TRANS_REQ hisTransReq = new HisTransReqGet().GetById(hisTransaction.TRANS_REQ_ID.Value);
                        if (!IsNotNull(hisTransReq))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_ThongTinGiaoDichKhongHopLe);
                            LogSystem.Warn("Khong tra duoc yeu cau thanh toan cua giao dich."
                                + LogUtil.TraceData("TransReqId", hisTransaction.TRANS_REQ_ID.Value));
                            return false;
                        }

                        if (hisTransReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichThanhToanQRDaHoanThanhKhongChoSuaHinhThuc);
                            LogSystem.Warn("Trang thai cua giao dich QR la hoan thanh, khong cho sua hinh thuc."
                                + LogUtil.TraceData("TransactionId", hisTransaction.ID));
                            return false;
                        }
                    }

                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_KhongSuaHinhThucGiaoDichQRTaiChucNangNay);
                    LogSystem.Warn("Khong sua hinh thuc cua giao dich QR tai chuc nang UpdateInfo, phai dung ChangePayForm."
                        + LogUtil.TraceData("TransactionId", hisTransaction.ID));
                    return false;
                }

                // Doi giua cac hinh thuc khong lien quan QR -> cho phep
                return true;
            }
            catch (Exception ex)
            {
                // Rang buoc bao ve tien: gap loi thi chan, khong cho di qua
                LogSystem.Error(ex);
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_ThongTinGiaoDichKhongHopLe);
                return false;
            }
        }
    }
}
