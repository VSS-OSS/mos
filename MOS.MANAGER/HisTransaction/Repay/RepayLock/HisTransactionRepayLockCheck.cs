using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTransaction.Repay.RepayLock
{
    class HisTransactionRepayLockCheck : BusinessBase
    {
        internal HisTransactionRepayLockCheck()
            : base()
        {

        }

        internal HisTransactionRepayLockCheck(CommonParam param)
            : base(param)
        {

        }

        public bool VerifyTransaction(long id, ref HIS_TRANSACTION transaction)
        {
            bool valid = true;
            try
            {
                transaction = new HisTransactionGet().GetById(id);
                if (transaction == null)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.KXDDDuLieuCanXuLy);
                    LogSystem.Warn("Khong tim thay giao dich hoan ung voi id: " + id);
                    return false;
                }

                if (transaction.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_GiaoDichKhongPhaiHoanUng);
                    LogSystem.Warn("Khong phai giao dich hoan ung");
                    return false;
                }

                if (transaction.IS_ACTIVE != Constant.IS_TRUE)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.DuLieuDangBiKhoa);
                    LogSystem.Warn("Giao dich dang bi khoa");
                    return false;
                }

                if (transaction.IS_CANCEL == Constant.IS_TRUE)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_TonTaiGiaoDichDaBiHuy, transaction.TRANSACTION_CODE);
                    LogSystem.Warn("Giao dich da bi huy");
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }
    }
}
