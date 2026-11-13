using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHolidayPolicies
{
    partial class HisHolidayPoliciesGet : BusinessBase
    {
        internal HisHolidayPoliciesGet()
            : base()
        {

        }

        internal HisHolidayPoliciesGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_HOLIDAY_POLICIES> Get(HisHolidayPoliciesFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHolidayPoliciesDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_HOLIDAY_POLICIES GetById(long id)
        {
            try
            {
                return GetById(id, new HisHolidayPoliciesFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_HOLIDAY_POLICIES GetById(long id, HisHolidayPoliciesFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisHolidayPoliciesDAO.GetById(id, filter.Query());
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
