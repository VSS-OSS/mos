using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisLocationNode
{
    partial class HisLocationNodeGet : BusinessBase
    {
        internal HisLocationNodeGet()
            : base()
        {

        }

        internal HisLocationNodeGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_LOCATION_NODE> Get(HisLocationNodeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisLocationNodeDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_LOCATION_NODE GetById(long id)
        {
            try
            {
                return GetById(id, new HisLocationNodeFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_LOCATION_NODE GetById(long id, HisLocationNodeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisLocationNodeDAO.GetById(id, filter.Query());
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
