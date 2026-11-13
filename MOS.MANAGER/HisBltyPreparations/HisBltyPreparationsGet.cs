using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisBltyPreparations
{
    partial class HisBltyPreparationsGet : BusinessBase
    {
        internal HisBltyPreparationsGet()
            : base()
        {

        }

        internal HisBltyPreparationsGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_BLTY_PREPARATIONS> Get(HisBltyPreparationsFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBltyPreparationsDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BLTY_PREPARATIONS GetById(long id)
        {
            try
            {
                return GetById(id, new HisBltyPreparationsFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_BLTY_PREPARATIONS GetById(long id, HisBltyPreparationsFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisBltyPreparationsDAO.GetById(id, filter.Query());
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
