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
        internal HIS_ECDS_DISEASE_CASE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisEcdsDiseaseCaseFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ECDS_DISEASE_CASE GetByCode(string code, HisEcdsDiseaseCaseFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisEcdsDiseaseCaseDAO.GetByCode(code, filter.Query());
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
