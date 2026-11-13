using Inventec.Common.Logging;
using Inventec.Core;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDiseaseDetailResult
{
    partial class HisDiseaseDetailResultGet : BusinessBase
    {
        internal HisDiseaseDetailResultGet()
            : base()
        {

        }

        internal HisDiseaseDetailResultGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        /// <summary>Lay HIS_DISEASE_DETAIL_RESULT (dang hoat dong) neo theo cac ban ghi kham tong quat (KSK_GENERAL_ID).</summary>
        internal List<HIS_DISEASE_DETAIL_RESULT> GetByKskGeneralIds(List<long> kskGeneralIds)
        {
            try
            {
                if (!IsNotNullOrEmpty(kskGeneralIds))
                {
                    return new List<HIS_DISEASE_DETAIL_RESULT>();
                }
                HisDiseaseDetailResultSO so = new HisDiseaseDetailResultSO();
                so.listHisDiseaseDetailResultExpression.Add(o => o.IS_ACTIVE == 1);
                so.listHisDiseaseDetailResultExpression.Add(o => o.KSK_GENERAL_ID.HasValue && kskGeneralIds.Contains(o.KSK_GENERAL_ID.Value));
                return DAOWorker.HisDiseaseDetailResultDAO.Get(so, param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal List<HIS_DISEASE_DETAIL_RESULT> Get(HisDiseaseDetailResultFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDiseaseDetailResultDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DISEASE_DETAIL_RESULT GetById(long id)
        {
            try
            {
                return GetById(id, new HisDiseaseDetailResultFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DISEASE_DETAIL_RESULT GetById(long id, HisDiseaseDetailResultFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDiseaseDetailResultDAO.GetById(id, filter.Query());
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
