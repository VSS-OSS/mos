using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskProfile
{
    partial class HisKskProfileGet : BusinessBase
    {
        internal HisKskProfileGet()
            : base()
        {

        }

        internal HisKskProfileGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_KSK_PROFILE> Get(HisKskProfileFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskProfileDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_PROFILE GetById(long id)
        {
            try
            {
                return GetById(id, new HisKskProfileFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_KSK_PROFILE GetById(long id, HisKskProfileFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisKskProfileDAO.GetById(id, filter.Query());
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
