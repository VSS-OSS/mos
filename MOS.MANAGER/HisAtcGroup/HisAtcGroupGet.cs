using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAtcGroup
{
    partial class HisAtcGroupGet : BusinessBase
    {
        internal HisAtcGroupGet()
            : base()
        {

        }

        internal HisAtcGroupGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_ATC_GROUP> Get(HisAtcGroupFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAtcGroupDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ATC_GROUP GetById(long id)
        {
            try
            {
                return GetById(id, new HisAtcGroupFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ATC_GROUP GetById(long id, HisAtcGroupFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAtcGroupDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ATC_GROUP GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisAtcGroupFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ATC_GROUP GetByCode(string code, HisAtcGroupFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAtcGroupDAO.GetByCode(code, filter.Query());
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
