using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisFundAllocationDt
{
    partial class HisFundAllocationDtGet : BusinessBase
    {
        internal HisFundAllocationDtGet()
            : base()
        {

        }

        internal HisFundAllocationDtGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_FUND_ALLOCATION_DT> Get(HisFundAllocationDtFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisFundAllocationDtDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_FUND_ALLOCATION_DT GetById(long id)
        {
            try
            {
                return GetById(id, new HisFundAllocationDtFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_FUND_ALLOCATION_DT GetById(long id, HisFundAllocationDtFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisFundAllocationDtDAO.GetById(id, filter.Query());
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
