using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisConsultResultType
{
    partial class HisConsultResultTypeGet : BusinessBase
    {
        internal HisConsultResultTypeGet()
            : base()
        {

        }

        internal HisConsultResultTypeGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_CONSULT_RESULT_TYPE> Get(HisConsultResultTypeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisConsultResultTypeDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CONSULT_RESULT_TYPE GetById(long id)
        {
            try
            {
                return GetById(id, new HisConsultResultTypeFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CONSULT_RESULT_TYPE GetById(long id, HisConsultResultTypeFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisConsultResultTypeDAO.GetById(id, filter.Query());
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
