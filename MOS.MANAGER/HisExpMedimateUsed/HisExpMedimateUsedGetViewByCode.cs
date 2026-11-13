using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisExpMedimateUsed
{
    partial class HisExpMedimateUsedGet : BusinessBase
    {
        internal V_HIS_EXP_MEDIMATE_USED GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisExpMedimateUsedViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_EXP_MEDIMATE_USED GetViewByCode(string code, HisExpMedimateUsedViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisExpMedimateUsedDAO.GetViewByCode(code, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
