using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskMental
{
    partial class HisKskMentalGet : BusinessBase
    {
        internal HisKskMentalGet()
            : base()
        {

        }

        internal HisKskMentalGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_KSK_MENTAL> Get(HisKskMentalFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskMentalDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_MENTAL GetById(long id)
        {
            try
            {
                return GetById(id, new HisKskMentalFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_MENTAL GetById(long id, HisKskMentalFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskMentalDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_KSK_MENTAL> GetByServiceReqId(long serviceReqId)
        {
            try
            {
                HisKskMentalFilterQuery filter = new HisKskMentalFilterQuery();
                filter.SERVICE_REQ_ID = serviceReqId;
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
