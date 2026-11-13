using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidForm
{
    partial class HisBidFormGet : BusinessBase
    {
        internal HisBidFormGet()
            : base()
        {

        }

        internal HisBidFormGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_BID_FORM> Get(HisBidFormFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBidFormDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BID_FORM GetById(long id)
        {
            try
            {
                return GetById(id, new HisBidFormFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BID_FORM GetById(long id, HisBidFormFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBidFormDAO.GetById(id, filter.Query());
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
