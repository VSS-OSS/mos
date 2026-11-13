using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskProDriver
{
    partial class HisKskProDriverGet : BusinessBase
    {
        internal HisKskProDriverGet()
            : base()
        {

        }

        internal HisKskProDriverGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_KSK_PRO_DRIVER> Get(HisKskProDriverFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskProDriverDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_PRO_DRIVER GetById(long id)
        {
            try
            {
                return GetById(id, new HisKskProDriverFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_PRO_DRIVER GetById(long id, HisKskProDriverFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskProDriverDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_KSK_PRO_DRIVER> GetByServiceReqId(long serviceReqId)
        {
            try
            {
                HisKskProDriverFilterQuery filter = new HisKskProDriverFilterQuery();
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
