using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisFundAllocation
{
    partial class HisFundAllocationGet : BusinessBase
    {
        internal HisFundAllocationGet()
            : base()
        {

        }

        internal HisFundAllocationGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_FUND_ALLOCATION> Get(HisFundAllocationFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisFundAllocationDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_FUND_ALLOCATION GetById(long id)
        {
            try
            {
                return GetById(id, new HisFundAllocationFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_FUND_ALLOCATION GetById(long id, HisFundAllocationFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisFundAllocationDAO.GetById(id, filter.Query());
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
