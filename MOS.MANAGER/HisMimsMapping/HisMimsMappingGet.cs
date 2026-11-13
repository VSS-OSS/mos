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
        internal HisMimsMappingGet()
            : base()
        {

        }

        internal HisMimsMappingGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_MIMS_MAPPING> Get(HisMimsMappingFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsMappingDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_MIMS_MAPPING GetById(long id)
        {
            try
            {
                return GetById(id, new HisMimsMappingFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_MIMS_MAPPING GetById(long id, HisMimsMappingFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisMimsMappingDAO.GetById(id, filter.Query());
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
