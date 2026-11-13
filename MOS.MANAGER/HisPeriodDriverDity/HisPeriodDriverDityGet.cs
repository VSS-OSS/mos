using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPeriodDriverDity
{
    partial class HisPeriodDriverDityGet : BusinessBase
    {
        internal HisPeriodDriverDityGet()
            : base()
        {

        }

        internal HisPeriodDriverDityGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_PERIOD_DRIVER_DITY> Get(HisPeriodDriverDityFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPeriodDriverDityDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PERIOD_DRIVER_DITY GetById(long id)
        {
            try
            {
                return GetById(id, new HisPeriodDriverDityFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PERIOD_DRIVER_DITY GetById(long id, HisPeriodDriverDityFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPeriodDriverDityDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_PERIOD_DRIVER_DITY> GetByKskPeriodDriverId(long kskPeriodDriverId)
        {
            try
            {
                HisPeriodDriverDityFilterQuery filter = new HisPeriodDriverDityFilterQuery();
                filter.KSK_PERIOD_DRIVER_ID = kskPeriodDriverId;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_PERIOD_DRIVER_DITY> GetByKskOverEighteenId(long kskOverEighteenId)
        {
            try
            {
                HisPeriodDriverDityFilterQuery filter = new HisPeriodDriverDityFilterQuery();
                filter.KSK_OVER_EIGHTEEN_ID = kskOverEighteenId;
                return this.Get(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>Cau tra loi tien su cua giay KSK dinh ky lai xe o to - Mau 06 TT 25/2026.</summary>
        internal List<HIS_PERIOD_DRIVER_DITY> GetByKskProDriverId(long kskProDriverId)
        {
            try
            {
                HisPeriodDriverDityFilterQuery filter = new HisPeriodDriverDityFilterQuery();
                filter.KSK_PRO_DRIVER_ID = kskProDriverId;
                return this.Get(filter);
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
