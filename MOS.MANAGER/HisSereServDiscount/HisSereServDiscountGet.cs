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
        internal HisSereServDiscountGet()
            : base()
        {

        }

        internal HisSereServDiscountGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SERE_SERV_DISCOUNT> Get(HisSereServDiscountFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSereServDiscountDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERE_SERV_DISCOUNT GetById(long id)
        {
            try
            {
                return GetById(id, new HisSereServDiscountFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SERE_SERV_DISCOUNT GetById(long id, HisSereServDiscountFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSereServDiscountDAO.GetById(id, filter.Query());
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
