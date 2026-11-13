using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskUnderSix
{
    partial class HisKskUnderSixGet : BusinessBase
    {
        internal HisKskUnderSixGet()
            : base()
        {

        }

        internal HisKskUnderSixGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_KSK_UNDER_SIX> Get(HisKskUnderSixFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskUnderSixDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_UNDER_SIX GetById(long id)
        {
            try
            {
                return GetById(id, new HisKskUnderSixFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_UNDER_SIX GetById(long id, HisKskUnderSixFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskUnderSixDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_KSK_UNDER_SIX> GetByServiceReqId(long serviceReqId)
        {
            try
            {
                HisKskUnderSixFilterQuery filter = new HisKskUnderSixFilterQuery();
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
