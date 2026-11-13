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
        internal HIS_EXP_MEDIMATE_USED GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisExpMedimateUsedFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_EXP_MEDIMATE_USED GetByCode(string code, HisExpMedimateUsedFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisExpMedimateUsedDAO.GetByCode(code, filter.Query());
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
