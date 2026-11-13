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
        internal HIS_MIMS_MAPPING GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisMimsMappingFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_MIMS_MAPPING GetByCode(string code, HisMimsMappingFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsMappingDAO.GetByCode(code, filter.Query());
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
