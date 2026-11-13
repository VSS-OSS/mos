using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskSytHcm
{
    partial class HisKskSytHcmGet : BusinessBase
    {
        internal HisKskSytHcmGet()
            : base()
        {

        }

        internal HisKskSytHcmGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_KSK_SYT_HCM> Get(HisKskSytHcmFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskSytHcmDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_SYT_HCM GetById(long id)
        {
            try
            {
                return GetById(id, new HisKskSytHcmFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_SYT_HCM GetById(long id, HisKskSytHcmFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskSytHcmDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_KSK_SYT_HCM> GetByKskUnderEighteenId(long kskUnderEighteenId)
        {
            try
            {
                HisKskSytHcmFilterQuery filter = new HisKskSytHcmFilterQuery();
                filter.KSK_OVER_EIGHTEEN_ID = kskUnderEighteenId;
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
