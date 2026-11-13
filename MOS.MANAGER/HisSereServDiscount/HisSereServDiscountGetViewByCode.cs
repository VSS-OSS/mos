using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereServDiscount
{
    partial class HisSereServDiscountGet : BusinessBase
    {
        internal V_HIS_SERE_SERV_DISCOUNT GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisSereServDiscountViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_SERE_SERV_DISCOUNT GetViewByCode(string code, HisSereServDiscountViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSereServDiscountDAO.GetViewByCode(code, filter.Query());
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
