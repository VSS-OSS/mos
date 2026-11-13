using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisEcdsDiseaseCase
{
    partial class HisEcdsDiseaseCaseGet : BusinessBase
    {
        internal HisEcdsDiseaseCaseGet()
            : base()
        {

        }

        internal HisEcdsDiseaseCaseGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_ECDS_DISEASE_CASE> Get(HisEcdsDiseaseCaseFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisEcdsDiseaseCaseDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ECDS_DISEASE_CASE GetById(long id)
        {
            try
            {
                return GetById(id, new HisEcdsDiseaseCaseFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ECDS_DISEASE_CASE GetById(long id, HisEcdsDiseaseCaseFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisEcdsDiseaseCaseDAO.GetById(id, filter.Query());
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
