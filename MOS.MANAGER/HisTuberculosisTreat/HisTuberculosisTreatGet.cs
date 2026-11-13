using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTuberculosisTreat
{
    partial class HisTuberculosisTreatGet : BusinessBase
    {
        internal HisTuberculosisTreatGet()
            : base()
        {

        }

        internal HisTuberculosisTreatGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_TUBERCULOSIS_TREAT> Get(HisTuberculosisTreatFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTuberculosisTreatDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TUBERCULOSIS_TREAT GetById(long id)
        {
            try
            {
                return GetById(id, new HisTuberculosisTreatFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TUBERCULOSIS_TREAT GetById(long id, HisTuberculosisTreatFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTuberculosisTreatDAO.GetById(id, filter.Query());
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
