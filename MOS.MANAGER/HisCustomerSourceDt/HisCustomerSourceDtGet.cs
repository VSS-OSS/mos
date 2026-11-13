using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCustomerSourceDt
{
    partial class HisCustomerSourceDtGet : BusinessBase
    {
        internal HisCustomerSourceDtGet()
            : base()
        {

        }

        internal HisCustomerSourceDtGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_CUSTOMER_SOURCE_DT> Get(HisCustomerSourceDtFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCustomerSourceDtDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CUSTOMER_SOURCE_DT GetById(long id)
        {
            try
            {
                return GetById(id, new HisCustomerSourceDtFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CUSTOMER_SOURCE_DT GetById(long id, HisCustomerSourceDtFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCustomerSourceDtDAO.GetById(id, filter.Query());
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
