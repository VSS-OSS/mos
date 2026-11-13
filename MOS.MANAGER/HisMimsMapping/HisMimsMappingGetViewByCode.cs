using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMimsMapping
{
    partial class HisMimsMappingGet : BusinessBase
    {
        internal V_HIS_MIMS_MAPPING GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisMimsMappingViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_MIMS_MAPPING GetViewByCode(string code, HisMimsMappingViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsMappingDAO.GetViewByCode(code, filter.Query());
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
