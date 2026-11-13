using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisInteractionReason
{
    partial class HisInteractionReasonGet : BusinessBase
    {
        internal HisInteractionReasonGet()
            : base()
        {

        }

        internal HisInteractionReasonGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_INTERACTION_REASON> Get(HisInteractionReasonFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisInteractionReasonDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_INTERACTION_REASON GetById(long id)
        {
            try
            {
                return GetById(id, new HisInteractionReasonFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_INTERACTION_REASON GetById(long id, HisInteractionReasonFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisInteractionReasonDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_INTERACTION_REASON GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisInteractionReasonFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_INTERACTION_REASON GetByCode(string code, HisInteractionReasonFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisInteractionReasonDAO.GetByCode(code, filter.Query());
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
