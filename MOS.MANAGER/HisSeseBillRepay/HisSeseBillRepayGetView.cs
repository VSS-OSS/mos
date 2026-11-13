using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSeseBillRepay
{
    partial class HisSeseBillRepayGet : BusinessBase
    {
        internal List<V_HIS_SESE_BILL_REPAY> GetView(HisSeseBillRepayViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSeseBillRepayDAO.GetView(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }


        internal List<V_HIS_SESE_BILL_REPAY> GetViewByRepayId(long repayId)
        {
            try
            {
                HisSeseBillRepayViewFilterQuery filter = new HisSeseBillRepayViewFilterQuery();
                filter.REPAY_ID = repayId;
                return this.GetView(filter);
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
