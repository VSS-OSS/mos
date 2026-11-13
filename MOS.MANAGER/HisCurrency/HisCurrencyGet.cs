using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCurrency
{
    partial class HisCurrencyGet : BusinessBase
    {
        internal HisCurrencyGet()
            : base()
        {

        }

        internal HisCurrencyGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_CURRENCY> Get(HisCurrencyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCurrencyDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CURRENCY GetById(long id)
        {
            try
            {
                return GetById(id, new HisCurrencyFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CURRENCY GetById(long id, HisCurrencyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCurrencyDAO.GetById(id, filter.Query());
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
