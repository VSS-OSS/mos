using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisProductInfo
{
    partial class HisProductInfoGet : BusinessBase
    {
        internal HisProductInfoGet()
            : base()
        {

        }

        internal HisProductInfoGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_PRODUCT_INFO> Get(HisProductInfoFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisProductInfoDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PRODUCT_INFO GetById(long id)
        {
            try
            {
                return GetById(id, new HisProductInfoFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PRODUCT_INFO GetById(long id, HisProductInfoFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisProductInfoDAO.GetById(id, filter.Query());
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
