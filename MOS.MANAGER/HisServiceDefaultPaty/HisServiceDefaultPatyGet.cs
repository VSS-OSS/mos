using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceDefaultPaty
{
    partial class HisServiceDefaultPatyGet : BusinessBase
    {
        internal HisServiceDefaultPatyGet()
            : base()
        {

        }

        internal HisServiceDefaultPatyGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SERVICE_DEFAULT_PATY> Get(HisServiceDefaultPatyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisServiceDefaultPatyDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERVICE_DEFAULT_PATY GetById(long id)
        {
            try
            {
                return GetById(id, new HisServiceDefaultPatyFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERVICE_DEFAULT_PATY GetById(long id, HisServiceDefaultPatyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisServiceDefaultPatyDAO.GetById(id, filter.Query());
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
