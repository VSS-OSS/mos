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
        internal HIS_SERE_SERV_DISCOUNT GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisSereServDiscountFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERE_SERV_DISCOUNT GetByCode(string code, HisSereServDiscountFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSereServDiscountDAO.GetByCode(code, filter.Query());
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
