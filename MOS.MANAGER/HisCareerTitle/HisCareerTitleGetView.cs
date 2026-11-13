using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCareerTitle
{
    partial class HisCareerTitleGet : BusinessBase
    {
        internal List<V_HIS_CAREER_TITLE> GetView(HisCareerTitleViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCareerTitleDAO.GetView(filter.Query(), param);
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
