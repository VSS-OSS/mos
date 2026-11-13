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
        internal HIS_PREPARATIONS_BLOOD GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisPreparationsBloodFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PREPARATIONS_BLOOD GetByCode(string code, HisPreparationsBloodFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPreparationsBloodDAO.GetByCode(code, filter.Query());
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
