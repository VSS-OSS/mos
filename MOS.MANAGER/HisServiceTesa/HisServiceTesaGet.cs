using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceTesa
{
    partial class HisServiceTesaGet : BusinessBase
    {
        internal HisServiceTesaGet()
            : base()
        {

        }

        internal HisServiceTesaGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SERVICE_TESA> Get(HisServiceTesaFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisServiceTesaDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERVICE_TESA GetById(long id)
        {
            try
            {
                return GetById(id, new HisServiceTesaFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERVICE_TESA GetById(long id, HisServiceTesaFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisServiceTesaDAO.GetById(id, filter.Query());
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
