using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidMetyAdjust
{
    partial class HisBidMetyAdjustGet : BusinessBase
    {
        internal HisBidMetyAdjustGet()
            : base()
        {

        }

        internal HisBidMetyAdjustGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_BID_METY_ADJUST> Get(HisBidMetyAdjustFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBidMetyAdjustDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BID_METY_ADJUST GetById(long id)
        {
            try
            {
                return GetById(id, new HisBidMetyAdjustFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BID_METY_ADJUST GetById(long id, HisBidMetyAdjustFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBidMetyAdjustDAO.GetById(id, filter.Query());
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
