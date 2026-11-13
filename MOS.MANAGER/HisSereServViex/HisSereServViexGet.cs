using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereServViex
{
    partial class HisSereServViexGet : BusinessBase
    {
        internal HisSereServViexGet()
            : base()
        {

        }

        internal HisSereServViexGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SERE_SERV_VIEX> Get(HisSereServViexFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSereServViexDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERE_SERV_VIEX GetById(long id)
        {
            try
            {
                return GetById(id, new HisSereServViexFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERE_SERV_VIEX GetById(long id, HisSereServViexFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSereServViexDAO.GetById(id, filter.Query());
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
