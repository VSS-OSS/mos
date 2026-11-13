using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisReceivingDetail
{
    partial class HisReceivingDetailGet : BusinessBase
    {
        internal HIS_RECEIVING_DETAIL GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisReceivingDetailFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_RECEIVING_DETAIL GetByCode(string code, HisReceivingDetailFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisReceivingDetailDAO.GetByCode(code, filter.Query());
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
