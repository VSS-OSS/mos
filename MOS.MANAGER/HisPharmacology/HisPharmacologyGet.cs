using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPharmacology
{
    partial class HisPharmacologyGet : BusinessBase
    {
        internal HisPharmacologyGet()
            : base()
        {

        }

        internal HisPharmacologyGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_PHARMACOLOGY> Get(HisPharmacologyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPharmacologyDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PHARMACOLOGY GetById(long id)
        {
            try
            {
                return GetById(id, new HisPharmacologyFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PHARMACOLOGY GetById(long id, HisPharmacologyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPharmacologyDAO.GetById(id, filter.Query());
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
