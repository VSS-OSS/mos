using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisDepartmentTran;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisMediRecord;
using MOS.MANAGER.HisProgram;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisTransaction;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisTreatment.Update.Unfinish
{
    class HisTreatmentUnfinishCheck : BusinessBase
    {
        internal HisTreatmentUnfinishCheck()
            : base()
        {
        }

        internal HisTreatmentUnfinishCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool IsNotStored(HIS_TREATMENT treatment)
        {
            bool valid = true;
            try
            {
                if (treatment.MEDI_RECORD_ID.HasValue)
                {
                    HIS_MEDI_RECORD mediRecord = new HisMediRecordGet().GetById(treatment.MEDI_RECORD_ID.Value);
                    if (mediRecord != null && mediRecord.IS_NOT_STORED != Constant.IS_TRUE)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_BenhAnDaLuuTru, mediRecord.STORE_CODE);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        internal bool HasNoTreatmentDebt(long treatmentId)
        {
            bool valid = true;
            try
            {
                HisTransactionFilterQuery filter = new HisTransactionFilterQuery();
                filter.TREATMENT_ID = treatmentId;
                filter.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__NO;
                filter.DEBT_TYPE = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION.DEBT_TYPE__TREAT;
                filter.IS_CANCEL = false;

                List<HIS_TRANSACTION> transactions = new HisTransactionGet().Get(filter);
                if (IsNotNullOrEmpty(transactions))
                {
                    List<string> transactionCodes = transactions.Select(o => o.TRANSACTION_CODE).ToList();
                    string transactionCodeStr = string.Join(",", transactionCodes);
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoDaDuocChotNo, transactionCodeStr);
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

        internal bool IsAllow(long? treatmentTypeId)
        {
            bool valid = true;
            try
            {
                HIS_TREATMENT_TYPE treatmentType = HisTreatmentTypeCFG.DATA.Where(o => o.ID == treatmentTypeId).FirstOrDefault();
                if (treatmentType != null && treatmentType.IS_NOT_ALLOW_UNPAUSE == Constant.IS_TRUE && !HisEmployeeUtil.IsAdmin())
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_ChiChoPhepQuanTriHeThongMo, treatmentType.TREATMENT_TYPE_NAME);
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

        internal bool IsMustConfirmWhenUnlock(HIS_TREATMENT treatment)
        {
            bool valid = true;
            try
            {
                if (HisTreatmentCFG.MUST_CONFIRM_WHEN_UNFINISH && treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM && (!treatment.IS_CONFIRM_UNFINISH.HasValue || treatment.IS_CONFIRM_UNFINISH != Constant.IS_TRUE))
                {
                    HisExpMestFilterQuery expFilter = new HisExpMestFilterQuery();
                    expFilter.EXP_MEST_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__THPK;
                    expFilter.EXP_MEST_STT_IDs = new List<long>() { IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DRAFT, IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE};
                    expFilter.TDL_TREATMENT_ID = treatment.ID;
                    List<HIS_EXP_MEST> expMests = new HisExpMestGet().Get(expFilter);
                    if (expMests != null && expMests.Count > 0)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_HoSoCanBoPhanDuocXacNhanMoKhoa);
                        return false;
                    }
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
