using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCustomerSource
{
    partial class HisCustomerSourceGet : BusinessBase
    {
        internal HisCustomerSourceGet()
            : base()
        {

        }

        internal HisCustomerSourceGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_CUSTOMER_SOURCE> Get(HisCustomerSourceFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCustomerSourceDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CUSTOMER_SOURCE GetById(long id)
        {
            try
            {
                return GetById(id, new HisCustomerSourceFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CUSTOMER_SOURCE GetById(long id, HisCustomerSourceFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCustomerSourceDAO.GetById(id, filter.Query());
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
