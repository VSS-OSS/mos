using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBidMatyAdjust
{
    partial class HisBidMatyAdjustGet : BusinessBase
    {
        internal HisBidMatyAdjustGet()
            : base()
        {

        }

        internal HisBidMatyAdjustGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_BID_MATY_ADJUST> Get(HisBidMatyAdjustFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBidMatyAdjustDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BID_MATY_ADJUST GetById(long id)
        {
            try
            {
                return GetById(id, new HisBidMatyAdjustFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BID_MATY_ADJUST GetById(long id, HisBidMatyAdjustFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBidMatyAdjustDAO.GetById(id, filter.Query());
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
