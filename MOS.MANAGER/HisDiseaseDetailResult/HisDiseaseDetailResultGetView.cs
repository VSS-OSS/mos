using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDiseaseDetailResult
{
    partial class HisDiseaseDetailResultGet : BusinessBase
    {
        internal List<V_HIS_DISEASE_DETAIL_RESULT> GetView(HisDiseaseDetailResultViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDiseaseDetailResultDAO.GetView(filter.Query(), param);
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
