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
        internal V_HIS_RECEIVING_DETAIL GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisReceivingDetailViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_RECEIVING_DETAIL GetViewByCode(string code, HisReceivingDetailViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisReceivingDetailDAO.GetViewByCode(code, filter.Query());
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
