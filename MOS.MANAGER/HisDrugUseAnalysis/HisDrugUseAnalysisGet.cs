using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDrugUseAnalysis
{
    partial class HisDrugUseAnalysisGet : BusinessBase
    {
        internal HisDrugUseAnalysisGet()
            : base()
        {

        }

        internal HisDrugUseAnalysisGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_DRUG_USE_ANALYSIS> Get(HisDrugUseAnalysisFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDrugUseAnalysisDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DRUG_USE_ANALYSIS GetById(long id)
        {
            try
            {
                return GetById(id, new HisDrugUseAnalysisFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DRUG_USE_ANALYSIS GetById(long id, HisDrugUseAnalysisFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDrugUseAnalysisDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
        internal List<HIS_DRUG_USE_ANALYSIS> GetByTrackingId(long trackingId)
        {
            try
            {
                HisDrugUseAnalysisFilterQuery filter = new HisDrugUseAnalysisFilterQuery();
                filter.TRACKING_ID = trackingId;
                return this.Get(filter);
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
