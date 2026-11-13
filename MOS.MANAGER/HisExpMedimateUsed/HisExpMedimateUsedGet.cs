using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisExpMedimateUsed
{
    partial class HisExpMedimateUsedGet : BusinessBase
    {
        internal HisExpMedimateUsedGet()
            : base()
        {

        }

        internal HisExpMedimateUsedGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_EXP_MEDIMATE_USED> Get(HisExpMedimateUsedFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisExpMedimateUsedDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_EXP_MEDIMATE_USED GetById(long id)
        {
            try
            {
                return GetById(id, new HisExpMedimateUsedFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_EXP_MEDIMATE_USED GetById(long id, HisExpMedimateUsedFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisExpMedimateUsedDAO.GetById(id, filter.Query());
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
