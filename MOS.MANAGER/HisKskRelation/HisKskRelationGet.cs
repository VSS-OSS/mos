using Inventec.Common.Logging;
using Inventec.Core;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisKskRelation
{
    partial class HisKskRelationGet : BusinessBase
    {
        internal HisKskRelationGet()
            : base()
        {

        }

        internal HisKskRelationGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        /// <summary>Lay HIS_KSK_RELATION (dang hoat dong) neo theo cac ho so KSK (KSK_PROFILE_ID).</summary>
        internal List<HIS_KSK_RELATION> GetByProfileIds(List<long> profileIds)
        {
            try
            {
                if (!IsNotNullOrEmpty(profileIds))
                {
                    return new List<HIS_KSK_RELATION>();
                }
                HisKskRelationSO so = new HisKskRelationSO();
                so.listHisKskRelationExpression.Add(o => o.IS_ACTIVE == 1);
                so.listHisKskRelationExpression.Add(o => o.KSK_PROFILE_ID.HasValue && profileIds.Contains(o.KSK_PROFILE_ID.Value));
                return DAOWorker.HisKskRelationDAO.Get(so, param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        /// <summary>Lay HIS_KSK_RELATION theo danh sach ID (dung lay before-image cho rollback).</summary>
        internal List<HIS_KSK_RELATION> GetByIds(List<long> ids)
        {
            try
            {
                if (!IsNotNullOrEmpty(ids))
                {
                    return new List<HIS_KSK_RELATION>();
                }
                HisKskRelationSO so = new HisKskRelationSO();
                so.listHisKskRelationExpression.Add(o => ids.Contains(o.ID));
                return DAOWorker.HisKskRelationDAO.Get(so, param);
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
