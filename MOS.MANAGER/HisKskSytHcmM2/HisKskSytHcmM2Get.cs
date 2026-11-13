using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskSytHcmM2
{
    partial class HisKskSytHcmM2Get : BusinessBase
    {
        internal HisKskSytHcmM2Get()
            : base()
        {

        }

        internal HisKskSytHcmM2Get(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_KSK_SYT_HCM_M2> Get(HisKskSytHcmM2FilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskSytHcmM2DAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_SYT_HCM_M2 GetById(long id)
        {
            try
            {
                return GetById(id, new HisKskSytHcmM2FilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_SYT_HCM_M2 GetById(long id, HisKskSytHcmM2FilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskSytHcmM2DAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_KSK_SYT_HCM_M2> GetByKskUnderEighteenId(long kskUnderEighteenId)
        {
            try
            {
                HisKskSytHcmM2FilterQuery filter = new HisKskSytHcmM2FilterQuery();
                filter.KSK_UNDER_EIGHTEEN_ID = kskUnderEighteenId;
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
