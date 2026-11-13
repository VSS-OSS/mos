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
        internal V_HIS_CAREER_TITLE GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisCareerTitleViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_CAREER_TITLE GetViewByCode(string code, HisCareerTitleViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCareerTitleDAO.GetViewByCode(code, filter.Query());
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
