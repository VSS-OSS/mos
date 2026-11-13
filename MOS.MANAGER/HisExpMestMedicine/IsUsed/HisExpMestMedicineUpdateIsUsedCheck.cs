using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using MOS.MANAGER.Config;


namespace MOS.MANAGER.HisExpMestMedicine
{
    class HisExpMestMedicineUpdateIsUsedCheck : BusinessBase
    {
        internal HisExpMestMedicineUpdateIsUsedCheck()
            : base()
        {

        }

        internal HisExpMestMedicineUpdateIsUsedCheck(CommonParam paramCheck)
            : base(paramCheck)
        {

        }

        internal bool IsExported(HIS_EXP_MEST_MEDICINE data)
        {
            bool valid = true;
            try
            {
                if (data.IS_EXPORT != Constant.IS_TRUE)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisExpMestMedicine_ThuocChuaThucXuat);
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

        internal bool CheckPhaseID(HisExpMestMedicineIsUsedSDO data, HIS_EXP_MEST_MEDICINE expMestMedicine)
        {
            bool valid = true;
            try
            {
                if (data.PhaseIsUsed.HasValue)
                {
                    if (data.PhaseIsUsed == HisExpMestMedicineCFG.PHASE_OPTION_MORNING && (String.IsNullOrWhiteSpace(expMestMedicine.MORNING) || double.Parse(expMestMedicine.MORNING) == null || double.Parse(expMestMedicine.MORNING) <= 0 ))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisExpMestMedicine_ThuocChuaThucXuat);
                        return false;
                    }
                    if (data.PhaseIsUsed == HisExpMestMedicineCFG.PHASE_OPTION_NOON && (String.IsNullOrWhiteSpace(expMestMedicine.NOON) || double.Parse(expMestMedicine.NOON) == null || double.Parse(expMestMedicine.NOON) <= 0))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisExpMestMedicine_ThuocChuaThucXuat);
                        return false;
                    }
                    if (data.PhaseIsUsed == HisExpMestMedicineCFG.PHASE_OPTION_AFTERNOON && (String.IsNullOrWhiteSpace(expMestMedicine.AFTERNOON) || double.Parse(expMestMedicine.AFTERNOON) == null || double.Parse(expMestMedicine.AFTERNOON) <= 0))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisExpMestMedicine_ThuocChuaThucXuat);
                        return false;
                    }
                    if (data.PhaseIsUsed == HisExpMestMedicineCFG.PHASE_OPTION_EVENING && (String.IsNullOrWhiteSpace(expMestMedicine.EVENING) || double.Parse(expMestMedicine.EVENING) == null || double.Parse(expMestMedicine.EVENING) <= 0))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisExpMestMedicine_ThuocChuaThucXuat);
                        return false;
                    }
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
