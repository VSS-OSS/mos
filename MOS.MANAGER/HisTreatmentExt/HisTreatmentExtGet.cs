using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentExt
{
    partial class HisTreatmentExtGet : BusinessBase
    {
        internal HisTreatmentExtGet()
            : base()
        {

        }

        internal HisTreatmentExtGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_TREATMENT_EXT> Get(HisTreatmentExtFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentExtDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TREATMENT_EXT GetById(long id)
        {
            try
            {
                return GetById(id, new HisTreatmentExtFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TREATMENT_EXT GetById(long id, HisTreatmentExtFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentExtDAO.GetById(id, filter.Query());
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
