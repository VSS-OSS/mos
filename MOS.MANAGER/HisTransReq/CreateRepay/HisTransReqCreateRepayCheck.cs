using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransReq.CreateSdo;
using MOS.MANAGER.HisTransReq.QrPayment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisTransReq.CreateRepay
{
    class HisTransReqCreateRepayCheck : BusinessBase
    {
        internal HisTransReqCreateRepayCheck()
            : base()
        {

        }

        internal HisTransReqCreateRepayCheck(CommonParam paramCheck)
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
                if (sdo.TransReqType != (long)TransReqTypeOption.BY_REPAY_BY_TRANSACTION && sdo.TransReqType != (long)TransReqTypeOption.BY_REPAY_REQ)
                {
                    throw new ArgumentNullException("sdo.TransReqType");
                }
                if (!sdo.TreatmentId.HasValue) throw new ArgumentNullException("sdo.TreatmentId");
                if (String.IsNullOrWhiteSpace(sdo.BenAccount)) throw new ArgumentNullException("sdo.BenAccount");
                if (String.IsNullOrWhiteSpace(sdo.BenAccountName)) throw new ArgumentNullException("sdo.BenAccountName");
                if (String.IsNullOrWhiteSpace(sdo.BenBankCode)) throw new ArgumentNullException("sdo.BenBankCode");
                if (String.IsNullOrWhiteSpace(sdo.BankCode)) throw new ArgumentNullException("sdo.BankCode");
                if (!sdo.Amount.HasValue || (sdo.Amount.Value <= 0)) throw new ArgumentNullException("sdo.Amount");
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

        internal bool IsValidCheck(TransReqCreateSDO data, EFMODEL.DataModels.HIS_TRANSACTION transaction, HIS_BANK_OAUTH auth)
        {
            bool valid = true;
            try
            {
                if (!IsNotNull(auth) || String.IsNullOrWhiteSpace(auth.ACCESS_TOKEN) || auth.ACCESS_TOKEN_EXPIRY < Inventec.Common.DateTime.Get.Now())
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisBankOauth_ThongTinTokenKhongHopLe);
                    LogSystem.Error("auth is null");
                    return false;
                }

                // giao dịch phải là hoàn ứng
                if (data.TransReqType == (long)TransReqTypeOption.BY_REPAY_BY_TRANSACTION)
                {
                    if (!IsNotNull(transaction))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_ThongTinGiaoDichKhongTonTai);
                        LogSystem.Error("transaction is null");
                        return false;
                    }
                    if (transaction.TRANS_REQ_ID.HasValue)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_GiaoDichDaDuocThanhToanTruocDo);
                        LogSystem.Error("transaction TRANS_REQ_ID not null");
                        return false;
                    }
                    if (transaction.TRANSACTION_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__HU)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransReq_GiaoDichKhongHopLe);
                        LogSystem.Error("transaction TRANSACTION_TYPE_ID không phải hoàn ứng");
                        return false;
                    }
                }
                else if (data.TransReqType == (long)TransReqTypeOption.BY_REPAY_REQ)
                {
                    //tạo yêu cầu trước sau đó mới tạo giao dịch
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
    }
}
