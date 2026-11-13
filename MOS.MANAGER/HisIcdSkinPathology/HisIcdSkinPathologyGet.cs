using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisIcdSkinPathology
{
    partial class HisIcdSkinPathologyGet : BusinessBase
    {
        internal HisIcdSkinPathologyGet()
            : base()
        {

        }

        internal HisIcdSkinPathologyGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_ICD_SKIN_PATHOLOGY> Get(HisIcdSkinPathologyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisIcdSkinPathologyDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ICD_SKIN_PATHOLOGY GetById(long id)
        {
            try
            {
                return GetById(id, new HisIcdSkinPathologyFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ICD_SKIN_PATHOLOGY GetById(long id, HisIcdSkinPathologyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisIcdSkinPathologyDAO.GetById(id, filter.Query());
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
