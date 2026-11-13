using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereNmse
{
    partial class HisSereNmseGet : BusinessBase
    {
        internal HisSereNmseGet()
            : base()
        {

        }

        internal HisSereNmseGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SERE_NMSE> Get(HisSereNmseFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSereNmseDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERE_NMSE GetById(long id)
        {
            try
            {
                return GetById(id, new HisSereNmseFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERE_NMSE GetById(long id, HisSereNmseFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSereNmseDAO.GetById(id, filter.Query());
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
