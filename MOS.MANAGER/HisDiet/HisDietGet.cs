using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDiet
{
    partial class HisDietGet : BusinessBase
    {
        internal HisDietGet()
            : base()
        {

        }

        internal HisDietGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_DIET> Get(HisDietFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDietDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DIET GetById(long id)
        {
            try
            {
                return GetById(id, new HisDietFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DIET GetById(long id, HisDietFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDietDAO.GetById(id, filter.Query());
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
