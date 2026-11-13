using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisRegimenTemp
{
    partial class HisRegimenTempGet : BusinessBase
    {
        internal HisRegimenTempGet()
            : base()
        {

        }

        internal HisRegimenTempGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_REGIMEN_TEMP> Get(HisRegimenTempFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisRegimenTempDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_REGIMEN_TEMP GetById(long id)
        {
            try
            {
                return GetById(id, new HisRegimenTempFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_REGIMEN_TEMP GetById(long id, HisRegimenTempFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisRegimenTempDAO.GetById(id, filter.Query());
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
