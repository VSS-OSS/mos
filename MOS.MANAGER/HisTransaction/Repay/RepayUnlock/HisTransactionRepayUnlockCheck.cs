using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatientBankAccount;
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

namespace MOS.MANAGER.HisTransaction.Repay.RepayUnlock
{
    class HisTransactionRepayUnlockCheck : BusinessBase
    {
        internal HisTransactionRepayUnlockCheck()
            : base()
        {

        }

        internal HisTransactionRepayUnlockCheck(CommonParam param)
            : base(param)
        {

        }

        public bool IsValidData(TransactionRepayUnlockSDO data)
        {
            bool valid = true;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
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


        public bool VerifyTransaction(TransactionRepayUnlockSDO data, ref HIS_TRANSACTION transaction)
        {
            bool valid = true;
            try
            {
                transaction = new HisTransactionGet().GetById(data.TransactionId);
                if (transaction == null)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichKhongChinhXac);
                    LogSystem.Warn("Thong tin giao dich khong chinh xac");
                    return false;
                }
                if (transaction.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichKhongPhaiHoanUng);
                    LogSystem.Warn("Khong phai giao dich hoan ung");
                    return false;
                }
                if (transaction.IS_ACTIVE == Constant.IS_TRUE)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichDangTrongTrangThaiMoKhoa);
                    LogSystem.Warn("Giao dịch đang trong trạng thái mở khóa");
                    return false;
                }

                if (transaction.IS_CANCEL == Constant.IS_TRUE)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_TonTaiGiaoDichDaBiHuy, transaction.TRANSACTION_CODE);
                    LogSystem.Warn("Giao dịch đã bị hủy");
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return valid;
        }

        public bool VerifyPaymentInquire(HIS_TRANSACTION transaction)
        {
            bool valid = true;
            try
            {
                //if (!string.IsNullOrWhiteSpace(transaction.BANK_TRANSACTION_CODE))
                //{
                //    PaymentInquireBody body = new PaymentInquireBody();
                //    body.listPaymentId = transaction.BANK_TRANSACTION_CODE;
                //    List<PaymentInquireResponse> response = new List<PaymentInquireResponse>();
                //    OpenCommonRequest<PaymentInquireBody> dataRequest = new OpenCommonRequest<PaymentInquireBody>();
                //    dataRequest.body = body;
                //    BIDVProcessor processor = new BIDVProcessor(new CommonParam());
                //    HisTransReqCFG.ConfigBIDVInfo configBIDVInfo = MOS.MANAGER.Config.HisTransReqCFG.CONFIG_BIDV_INFO;
                //    if (!IsNotNull(configBIDVInfo) ||
                //        (string.IsNullOrWhiteSpace(configBIDVInfo.MerchantCode) ||
                //        string.IsNullOrWhiteSpace(configBIDVInfo.TerminalLabel) ||
                //        string.IsNullOrWhiteSpace(configBIDVInfo.Channel)))
                //    {
                //        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransReq_ThieuThongTinCauHinhTaiKhoanNganHang, param.LanguageCode);
                //        Inventec.Common.Logging.LogSystem.Error("Thiếu thông tin cấu hình tài khoản ngân hàng");
                //        return false;
                //    }
                //    if (!processor.PaymentInquire(dataRequest, configBIDVInfo, ref response))
                //    {
                //        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransaction_KiemTraGiaoDichHoanUngThatBai, param.LanguageCode);
                //        Inventec.Common.Logging.LogSystem.Error("Kiem tra giao dich that bai");
                //        return false;
                //    }
                //    if (response.Any(o => o.stateCode != processor.PaymentStatusCodeSuccess))
                //    {
                //        MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisTransaction_GiaoDichChuaHoanThanh, param.LanguageCode);
                //        Inventec.Common.Logging.LogSystem.Error("Giao dich chua hoan thanh vui long thu lai sau");
                //        return false;
                //    }
                //}

            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return valid;
        }
    }
}
