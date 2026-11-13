using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisAccountBook;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisSereServDeposit;
using MOS.MANAGER.HisTransReq.BIDV;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransReq.CreateSdo
{
    //Loại yêu cầu
    public enum TransReqTypeOption
    {
        /// <summary>
        /// Yeu cau thanh toan theo so tien con thieu (co gan voi dich vu)
        /// </summary>
        BY_SERIVCE = 2,

        /// <summary>
        /// Yeu cau thanh toan theo tong so tien con thieu (khong gan voi dich vu)
        /// </summary>
        BY_NOT_SERIVCE = 3,

        /// <summary>
        /// Yeu cau thanh toan theo phieu yeu cau tam ung
        /// </summary>
        BY_DEPOSIT = 4,

        /// <summary>
        /// Yeu cau thanh toan theo giao dich
        /// </summary>
        BY_TRANSACTION = 5,

        /// <summary>
        /// Yeu cau hoan tien theo giao dich
        /// </summary>
        BY_REPAY_BY_TRANSACTION = 6,

        /// <summary>
        /// Yeu cau hoan tien
        /// </summary>
        BY_REPAY_REQ = 7,
    }

    partial class HisTransReqCreateSdoCheck: BusinessBase
    {
        internal HisTransReqCreateSdoCheck()
            : base()
        {

        }

        internal HisTransReqCreateSdoCheck(CommonParam paramCheck)
            : base(paramCheck) 
        {

        }
        internal bool VerifyRequireField(TransReqCreateSDO sdo)
        {
            bool valid = true;
            try
            {
                if (sdo == null) throw new ArgumentNullException("sdo");
                if (!IsGreaterThanZero(sdo.TransReqType)) throw new ArgumentNullException("sdo.TransReqType");
                if (sdo.TransReqType != (long)TransReqTypeOption.BY_TRANSACTION)
                {
                    if (!sdo.TreatmentId.HasValue) throw new ArgumentNullException("sdo.TreatmentId");
                }
                if (sdo.TransReqType == (long)TransReqTypeOption.BY_TRANSACTION)
                {
                    if (!sdo.TransactionId.HasValue && !IsNotNullOrEmpty(sdo.TransactionIds)) throw new ArgumentNullException("sdo.TransactionId va sdo.TransactionIds null");
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
        internal bool IsValidCheck(TransReqCreateSDO sdo, ref List<HIS_SERE_SERV> sereServs, ref decimal noVienPhi, HIS_DEPOSIT_REQ depositReq, List<HIS_TRANSACTION> transactions)
        {
            bool valid = true;
            try
            {
                if (sdo.DepositReqId.HasValue && sdo.TransactionId.HasValue)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Error("đồng thời có cả 2 thông tin yêu cầu tạm ứng(DepositReqId khác null) và giao dịch(TransactionId khác null)");
                    return false;
                }
                if (sdo.TransReqType == (long)TransReqTypeOption.BY_SERIVCE)
                {
                    if (!IsNotNullOrEmpty(sdo.SereServIds))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_KhongCoDichVuNaoCanThanhToanHoacTamUng);
                        throw new Exception("TransReqType = 2 bắt buộc có danh sách dịch vụ(SereServIds khác null)");
                    }
                    else
                    {
                        HisSereServFilterQuery ssFilter = new HisSereServFilterQuery();
                        ssFilter.IDs = sdo.SereServIds;
                        ssFilter.TREATMENT_ID = sdo.TreatmentId;
                        sereServs = new HisSereServGet().Get(ssFilter);

                        if (sereServs == null || sereServs.Count != sdo.SereServIds.Count)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_KhongCoDichVuNaoCanThanhToanHoacTamUngHoacKhacSL);
                            throw new Exception("so luong dich vu sereServs lay duoc khong bang so luong dich vu gui len" + LogUtil.TraceData("sdo.SereServIds", string.Join(",", sdo.SereServIds)));
                        }
                        else
                        {
                            //Dịch vụ đã được thanh toán
                            HisSereServBillFilterQuery ssBillFilter = new HisSereServBillFilterQuery();
                            ssBillFilter.SERE_SERV_IDs = sdo.SereServIds;
                            ssBillFilter.IS_NOT_CANCEL = true;
                            List<HIS_SERE_SERV_BILL> ssBills = new HisSereServBillGet().Get(ssBillFilter);

                            //Dịch vụ đã được tạm ứng
                            HisSereServDepositFilterQuery ssDepositFilter = new HisSereServDepositFilterQuery();
                            ssDepositFilter.SERE_SERV_IDs = sdo.SereServIds;
                            ssDepositFilter.IS_CANCEL = false;
                            List<HIS_SERE_SERV_DEPOSIT> ssDeposits = new HisSereServDepositGet().Get(ssDepositFilter);

                            if (IsNotNullOrEmpty(ssBills) || IsNotNullOrEmpty(ssDeposits))
                            {
                                List<string> serviceNames = sereServs.Where(a => a.TDL_SERVICE_NAME != null).Select(o => o.TDL_SERVICE_NAME).ToList();
                                if (IsNotNullOrEmpty(serviceNames))
                                {
                                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereServ_DichVuDaDuocThanhToanHoacTamUng, string.Join(",", serviceNames));
                                    return false;
                                }
                            }

                            decimal totalAmount = HisTransReqUtil.RoundAmount(sereServs.Where(a => a.VIR_TOTAL_PATIENT_PRICE.HasValue).Sum(s => s.VIR_TOTAL_PATIENT_PRICE.Value));
                            if (totalAmount <= 0)
                            {
                                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_SoTienBenhNhanCanThanhToanHoacTamUngNhoHonBang0);
                                throw new Exception("Tổng số tiền bệnh nhân phải thanh toán ứng với toàn bộ dịch vụ(tổng VIR_TOTAL_PATIENT_PRICE trong HIS_SERE_SERV) <= 0" + LogUtil.TraceData("totalAmount", totalAmount));
                            }
                        }
                    }
                }
                else if (sdo.TransReqType == (long)TransReqTypeOption.BY_NOT_SERIVCE)
                {
                    V_HIS_TREATMENT_FEE treatFee = new HisTreatmentGet().GetFeeViewById(sdo.TreatmentId.Value);
                    if (treatFee != null)
                    {
                        noVienPhi = (treatFee.TOTAL_PATIENT_PRICE ?? 0) - (treatFee.TOTAL_DEPOSIT_AMOUNT ?? 0) - (treatFee.TOTAL_DEBT_AMOUNT ?? 0) - (treatFee.TOTAL_BILL_AMOUNT ?? 0) + (treatFee.TOTAL_BILL_TRANSFER_AMOUNT ?? 0) + (treatFee.TOTAL_REPAY_AMOUNT ?? 0);

                        if (noVienPhi <= 0)
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoKhongNoVienPhi, treatFee.TREATMENT_CODE);
                            return false;
                        }
                    }
                }
                else if (sdo.TransReqType == (long)TransReqTypeOption.BY_DEPOSIT)
                {
                    if (sdo.Amount == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_BatBuocCoSoTienYeuCau);
                        throw new Exception("TransReqType có giá trị 4 Bắt buộc có số tiền yêu cầu(Amount khác null)");
                    }
                    if (depositReq != null && depositReq.DEPOSIT_ID.HasValue)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisDepositReq_YeuCauDaDuocTamUng);
                        throw new Exception("Yêu cầu đã được tạm ứng HIS_DEPOSIT_REQ có DEPOSIT_ID khác null" + LogUtil.TraceData("depositReq", depositReq));
                    }
                }
                else if (sdo.TransReqType == (long)TransReqTypeOption.BY_TRANSACTION)
                {
                    if (IsNotNullOrEmpty(transactions))
                    {
                        List<long> treatIds = transactions.Where(a => a.TREATMENT_ID.HasValue).Select(o => o.TREATMENT_ID.Value).Distinct().ToList();
                        if (IsNotNullOrEmpty(treatIds) && treatIds.Count != 1)
                        {
                            MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                            throw new Exception("các giao dịch có thông tin hồ sơ điều trị khác nhau(TREATMEN_ID khác nhau)" + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => transactions), transactions));
                        }
                        if (transactions.Exists(o => o.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TU && o.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichKhongPhaiThanhToanHoacTamUng);
                            throw new Exception("giao dịch có loại giao dịch không phải thanh toán hoặc tạm ứng(TRANSACTION_TYPE_ID khác 1 và 3)" + LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => transactions),transactions));
                        }

                        if (transactions.Exists(o => o.PAY_FORM_ID != IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__QR))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichKhongPhaiThanhToanQR);
                            throw new Exception("giao dịch có hình thức thanh toán không phải là QR(PAY_FORM_ID khác 8)" + LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => transactions), transactions));
                        }


                        if (transactions.Exists(o => !string.IsNullOrWhiteSpace(o.BANK_TRANSACTION_CODE) || o.IS_ACTIVE == Constant.IS_TRUE))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichDaHoanThanh);
                            throw new Exception("giao dịch có thông tin mã giao dịch ngân hàng(BANK_TRANSACTION_CODE khác null) hoặc đã được mở khóa(IS_ACTIVE = 1)" + LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => transactions), transactions));
                        }

                        if (transactions.All(t => (t.AMOUNT - (t.KC_AMOUNT ?? 0) - (t.TDL_BILL_FUND_AMOUNT ?? 0) - (t.EXEMPTION ?? 0)) <= 0))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichKhongPhatSinhChiPhi);
                            throw new Exception("Số tiền thực thu của giao dịch nhỏ hơn hoặc bằng 0(AMOUNT - KC_AMOUNT - TDL_BILL_FUND_AMOUNT - EXEMPTION ≤ 0)" + LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => transactions), transactions));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }


        internal bool ValidConfig(TransReqCreateSDO sdo)
        {
            bool valid = true;
            try
            {
                if (sdo == null) throw new ArgumentNullException("TransReqCreateSDO null");
                if (sdo.TransReqType == (long)TransReqTypeOption.BY_SERIVCE)
                {
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_CauHinhHeThongKhaiBaoKhongHopLe, "MOS.HIS_TRANSACTION.QR_PAYMENT.DEPOSIT_INFO");
                        throw new Exception("MOS.HIS_TRANSACTION.QR_PAYMENT.DEPOSIT_INFO null");
                    }
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_CauHinhHeThongKhaiBaoKhongHopLe, "MOS.HIS_TRANSACTION.QR_PAYMENT.DEPOSIT_INFO");
                        throw new Exception("QRPAYMENT_DEPOSIT_INFO.AccountBook null");
                    }
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.CashierRoom == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_CauHinhHeThongKhaiBaoKhongHopLe, "MOS.HIS_TRANSACTION.QR_PAYMENT.DEPOSIT_INFO");
                        throw new Exception("QRPAYMENT_DEPOSIT_INFO.CashierRoom null");
                    }
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_CauHinhHeThongKhaiBaoKhongHopLe, "MOS.HIS_TRANSACTION.QR_PAYMENT.DEPOSIT_INFO");
                        throw new Exception("QRPAYMENT_DEPOSIT_INFO.Loginname null");
                    }
                    var cashierBill = HisEmployeeCFG.DATA.Where(o => o.LOGINNAME == HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.Loginname);
                    if (cashierBill == null || cashierBill.Count() != 1)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_CauHinhHeThongKhaiBaoKhongHopLe, "MOS.HIS_TRANSACTION.QR_PAYMENT.DEPOSIT_INFO");
                        throw new Exception("QRPAYMENT_DEPOSIT_INFO.Loginname is not valid");
                    }
                    if (HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook.IS_NOT_GEN_TRANSACTION_ORDER == Constant.IS_TRUE)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_CauHinhHeThongKhaiBaoKhongHopLe, "MOS.HIS_TRANSACTION.QR_PAYMENT.DEPOSIT_INFO");
                        throw new Exception(String.Format("So thu {0} khong tu dong tao so", HisTransReqCFG.QRPAYMENT_DEPOSIT_INFO.AccountBook.ACCOUNT_BOOK_CODE));
                    }
                }
                else
                {
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_CauHinhHeThongKhaiBaoKhongHopLe, "MOS.HIS_TRANSACTION.QR_PAYMENT.BILL_INFO");
                        throw new Exception("MOS.HIS_TRANSACTION.QR_PAYMENT.BILL_INFO null");
                    }
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_CauHinhHeThongKhaiBaoKhongHopLe, "MOS.HIS_TRANSACTION.QR_PAYMENT.BILL_INFO");
                        throw new Exception("QRPAYMENT_BILL_INFO.AccountBook null");
                    }
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.CashierRoom == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_CauHinhHeThongKhaiBaoKhongHopLe, "MOS.HIS_TRANSACTION.QR_PAYMENT.BILL_INFO");
                        throw new Exception("QRPAYMENT_BILL_INFO.CashierRoom null");
                    }
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.Loginname == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_CauHinhHeThongKhaiBaoKhongHopLe, "MOS.HIS_TRANSACTION.QR_PAYMENT.BILL_INFO");
                        throw new Exception("QRPAYMENT_BILL_INFO.Loginname null");
                    }
                    var cashierBill = HisEmployeeCFG.DATA.Where(o => o.LOGINNAME == HisTransReqCFG.QRPAYMENT_BILL_INFO.Loginname);
                    if (cashierBill == null || cashierBill.Count() != 1)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_CauHinhHeThongKhaiBaoKhongHopLe, "MOS.HIS_TRANSACTION.QR_PAYMENT.BILL_INFO");
                        throw new Exception("QRPAYMENT_BILL_INFO.Loginname is not valid");
                    }
                    if (HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook.IS_NOT_GEN_TRANSACTION_ORDER == Constant.IS_TRUE)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_CauHinhHeThongKhaiBaoKhongHopLe, "MOS.HIS_TRANSACTION.QR_PAYMENT.BILL_INFO");
                        throw new Exception(String.Format("So thu {0} khong tu dong tao so", HisTransReqCFG.QRPAYMENT_BILL_INFO.AccountBook.ACCOUNT_BOOK_CODE));
                    }
                }
                V_HIS_ROOM requestRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == sdo.RequestRoomId);
                if (requestRoom == null)
                {
                    Inventec.Common.Logging.LogSystem.Error("Không xác định phòng tạo yêu cầu thanh toán (REQUEST_ROOM_ID): " + sdo.RequestRoomId ?? "null");
                    return false;
                }
                if (HisTransReqCFG.QRPAYMENT_CASHIER_ROOM_OPTION == HisTransReqCFG.QrCashierRoomOption.BY_CASHIER_ROOM)
                {
                    if (requestRoom.ROOM_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_ROOM_TYPE.ID__TN && requestRoom.DEFAULT_CASHIER_ROOM_ID == null)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_PhongTaoChuaThietLapThongTinPhongThuNganMacDinh, requestRoom.ROOM_CODE, requestRoom.ROOM_NAME);
                        return false;
                    }
                }
                if (requestRoom != null && requestRoom.QR_ACCOUNT_BOOK_ID.HasValue)
                {
                    HIS_ACCOUNT_BOOK accountBook = new HisAccountBookGet().GetById(requestRoom.QR_ACCOUNT_BOOK_ID.Value);
                    if (accountBook != null)
                    {
                        if (accountBook.IS_ACTIVE != Constant.IS_TRUE
                            || accountBook.IS_NOT_GEN_TRANSACTION_ORDER == Constant.IS_TRUE
                            || (sdo.TransReqType == (long)TransReqTypeOption.BY_NOT_SERIVCE && accountBook.IS_FOR_BILL != Constant.IS_TRUE)
                            || ((sdo.TransReqType == (long)TransReqTypeOption.BY_SERIVCE || sdo.TransReqType == (long)TransReqTypeOption.BY_DEPOSIT) && accountBook.IS_FOR_DEPOSIT != Constant.IS_TRUE))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_SoBienLaiThietLapTaiPhongKhongHopLe, accountBook.ACCOUNT_BOOK_CODE, requestRoom.ROOM_NAME);
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                valid = false;
            }
            return valid;
        }
    }
}
