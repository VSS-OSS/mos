using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransaction.Bill.UpdatePayformDetails
{
    class HisTransactionUpdatePayformDetailsCheck : BusinessBase
    {
        internal HisTransactionUpdatePayformDetailsCheck()
            : base()
        {

        }

        internal HisTransactionUpdatePayformDetailsCheck(CommonParam param)
            : base(param)
        {

        }

        public bool IsValidData(HisTransactionUpdatePayformDetailsSDO data)
        {
            bool valid = true;
            try
            {
                if (!IsNotNull(data)) throw new ArgumentNullException("data");
                if (data.TransactionId <= 0) throw new ArgumentNullException("data.TransactionId");
                if (data.RequestRoomId <= 0) throw new ArgumentNullException("data.RequestRoomId");
                if (!IsNotNullOrEmpty(data.PayformDetails)) throw new ArgumentNullException("data.PayformDetails");
                foreach (var item in data.PayformDetails)
                {
                    if (item == null || item.PayFormId <= 0) throw new ArgumentNullException("data.PayformDetails.PayFormId");
                }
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

        /// <summary>
        /// Giao dich phai ton tai va chua bi huy
        /// </summary>
        public bool VerifyTransaction(HisTransactionUpdatePayformDetailsSDO data, ref HIS_TRANSACTION hisTransaction)
        {
            bool valid = true;
            try
            {
                hisTransaction = new HisTransactionGet().GetById(data.TransactionId);
                if (!IsNotNull(hisTransaction))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_KhongTimThayGiaoDich);
                    LogSystem.Warn("Khong tim thay giao dich. TransactionId = " + data.TransactionId);
                    return false;
                }
                if (hisTransaction.IS_CANCEL == 1)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichDaHuyKhongTheSuaHinhThucThanhToan);
                    LogSystem.Warn("Giao dich da huy, khong the sua hinh thuc thanh toan. TransactionId = " + data.TransactionId);
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        /// <summary>
        /// Tong thanh tien (TotalAmount) cua danh sach moi phai bang so tien giao dich goc
        /// </summary>
        public bool VerifyTotalAmount(HisTransactionUpdatePayformDetailsSDO data, HIS_TRANSACTION hisTransaction)
        {
            bool valid = true;
            try
            {
                decimal sumTotalAmount = data.PayformDetails.Sum(o => o.TotalAmount);
                if (sumTotalAmount != hisTransaction.AMOUNT)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_TongThanhTienPhaiBangSoTienGiaoDichGoc);
                    LogSystem.Warn(String.Format("Tong thanh tien khong bang so tien giao dich goc. Sum = {0}, AMOUNT = {1}", sumTotalAmount, hisTransaction.AMOUNT));
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }
    }
}
