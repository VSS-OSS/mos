using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPreparationsBlood
{
    partial class HisPreparationsBloodGet : BusinessBase
    {
        internal V_HIS_PREPARATIONS_BLOOD GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisPreparationsBloodViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_PREPARATIONS_BLOOD GetViewByCode(string code, HisPreparationsBloodViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPreparationsBloodDAO.GetViewByCode(code, filter.Query());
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
