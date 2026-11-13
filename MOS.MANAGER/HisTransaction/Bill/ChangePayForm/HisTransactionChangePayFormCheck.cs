using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServBill;
using MOS.MANAGER.HisSereServDebt;
using MOS.MANAGER.HisTransReq;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransaction.Bill.ChangePayForm
{
    class HisTransactionChangePayFormCheck : BusinessBase
    {
        internal HisTransactionChangePayFormCheck()
            : base()
        {

        }

        internal HisTransactionChangePayFormCheck(CommonParam param)
            : base(param)
        {

        }

        public bool IsValidData(TransactionChangePayFormSDO data)
        {
            bool valid = true;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                if (!IsNotNullOrEmpty(data.TransactionIds)) throw new ArgumentNullException("data.TransactionIds");
                if (data.PayFormId == null || data.PayFormId <= 0) throw new ArgumentNullException("data.PayFormId");
            }
            catch (ArgumentNullException ex)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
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


        public bool VerifyTransaction(TransactionChangePayFormSDO data, ref List<HIS_TRANSACTION> lstHisTransaction)
        {
            bool valid = true;
            try
            {
                lstHisTransaction = new HisTransactionGet().GetByIds(data.TransactionIds);
                if (!IsNotNullOrEmpty(lstHisTransaction) || lstHisTransaction.Count != data.TransactionIds.Count)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichKhongChinhXac);
                    LogSystem.Warn("Thong tin giao dich khong chinh xac");
                    return false;
                }
                if (lstHisTransaction.Select(o => o.TREATMENT_ID).Distinct().ToList().Count > 1)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_CacGiaoDichKhongCungHoSoDieuTri);
                    LogSystem.Warn("Các giao dịch không cùng một hồ sơ điều trị");
                    return false;
                }
                List<HIS_TRANSACTION> lstTransactionCancel = lstHisTransaction.Where(o => o.IS_CANCEL == 1).ToList();
                if (IsNotNullOrEmpty(lstTransactionCancel))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_TonTaiGiaoDichDaBiHuy, String.Join(", ", lstTransactionCancel.Select(t => t.TRANSACTION_CODE)));
                    LogSystem.Warn("Tồn tại giao dịch đã bị hủy");
                    return false;
                }
                if (lstHisTransaction.Any(t => t.CASHIER_LOGINNAME != Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName()))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_ChiChoPhepDoiHinhThucVoiCacGiaoDichDoBanXuLy);
                    LogSystem.Warn("Chỉ cho phép đổi hình thức với các giao dịch do bạn xử lý");
                    return false;
                }
                if (lstHisTransaction.Any(t => t.PAY_FORM_ID != IMSys.DbConfig.HIS_RS.HIS_PAY_FORM.ID__QR))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_ChiChoPhepThayDoiVoiGiaoDichQRCode);
                    LogSystem.Warn("Chỉ cho phép thay đổi với giao dịch QR code");
                    return false;
                }
                if (lstHisTransaction.Any(t => t.PAY_FORM_ID == data.PayFormId))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_HinhThucMoiTrungVoiHinhThucCuaGiaoDich);
                    LogSystem.Warn("Hình thức mới trùng với hình thức của giao dịch");
                    return false;
                }
                if (data.IsNeedUnlock && lstHisTransaction.Any(t => t.IS_ACTIVE == Constant.IS_TRUE))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichDangTrongTrangThaiMoKhoa);
                    LogSystem.Warn("Giao dịch đang trong trạng thái mở khóa");
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return valid;
        }

        public bool VerifyTransReq(List<HIS_TRANSACTION> lstHisTransaction)
        {
            bool valid = true;
            try
            {
                List<long> lstTransReqID = lstHisTransaction.Where(o => o.TRANS_REQ_ID.HasValue).Select(o => o.TRANS_REQ_ID.Value).Distinct().ToList();
                if (IsNotNullOrEmpty(lstTransReqID))
                {
                    if (lstTransReqID.Count > 1)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_ThongTinGiaoDichKhongHopLe);
                        LogSystem.Warn("Thông tin giao dịch không hợp lệ");
                        return false;
                    }
                    HIS_TRANS_REQ hisTransReq = new HisTransReqGet().GetById(lstTransReqID.FirstOrDefault());
                    if (!IsNotNull(hisTransReq))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_ThongTinGiaoDichKhongHopLe);
                        LogSystem.Warn("Thông tin giao dịch không hợp lệ");
                        return false;
                    }
                    if (hisTransReq.TRANS_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_TRANS_REQ_STT.ID__FINISHED)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichThanhToanQRDaHoanThanhKhongChoSuaHinhThuc);
                        LogSystem.Warn("Trạng thái của giao dịch QR là hoàn thành");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return valid;
        }
    }
}
