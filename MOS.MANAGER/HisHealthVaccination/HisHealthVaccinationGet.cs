using Inventec.Common.Logging;
using Inventec.Core;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHealthVaccination
{
    partial class HisHealthVaccinationGet : BusinessBase
    {
        internal HisHealthVaccinationGet()
            : base()
        {

        }

        internal HisHealthVaccinationGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        /// <summary>Lay HIS_HEALTH_VACCINATION (dang hoat dong) neo theo cac y lenh (SERVICE_REQ_ID).</summary>
        internal List<HIS_HEALTH_VACCINATION> GetByServiceReqIds(List<long> serviceReqIds)
        {
            try
            {
                if (!IsNotNullOrEmpty(serviceReqIds))
                {
                    return new List<HIS_HEALTH_VACCINATION>();
                }
                HisHealthVaccinationSO so = new HisHealthVaccinationSO();
                so.listHisHealthVaccinationExpression.Add(o => o.IS_ACTIVE == 1);
                so.listHisHealthVaccinationExpression.Add(o => o.SERVICE_REQ_ID.HasValue && serviceReqIds.Contains(o.SERVICE_REQ_ID.Value));
                return DAOWorker.HisHealthVaccinationDAO.Get(so, param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>Lay HIS_HEALTH_VACCINATION theo danh sach ID (dung lay before-image cho rollback).</summary>
        internal List<HIS_HEALTH_VACCINATION> GetByIds(List<long> ids)
        {
            try
            {
                if (!IsNotNullOrEmpty(ids))
                {
                    return new List<HIS_HEALTH_VACCINATION>();
                }
                HisHealthVaccinationSO so = new HisHealthVaccinationSO();
                so.listHisHealthVaccinationExpression.Add(o => ids.Contains(o.ID));
                return DAOWorker.HisHealthVaccinationDAO.Get(so, param);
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
