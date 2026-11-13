using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisOverdoseReason
{
    partial class HisOverdoseReasonGet : BusinessBase
    {
        internal HisOverdoseReasonGet()
            : base()
        {

        }

        internal HisOverdoseReasonGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_OVERDOSE_REASON> Get(HisOverdoseReasonFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisOverdoseReasonDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_OVERDOSE_REASON GetById(long id)
        {
            try
            {
                return GetById(id, new HisOverdoseReasonFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_OVERDOSE_REASON GetById(long id, HisOverdoseReasonFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisOverdoseReasonDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_OVERDOSE_REASON GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisOverdoseReasonFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_OVERDOSE_REASON GetByCode(string code, HisOverdoseReasonFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisOverdoseReasonDAO.GetByCode(code, filter.Query());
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
