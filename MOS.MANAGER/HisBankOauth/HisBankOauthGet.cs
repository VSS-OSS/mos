using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBankOauth
{
    partial class HisBankOauthGet : BusinessBase
    {
        internal HisBankOauthGet()
            : base()
        {

        }

        internal HisBankOauthGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_BANK_OAUTH> Get(HisBankOauthFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBankOauthDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BANK_OAUTH GetById(long id)
        {
            try
            {
                return GetById(id, new HisBankOauthFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BANK_OAUTH GetById(long id, HisBankOauthFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBankOauthDAO.GetById(id, filter.Query());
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
