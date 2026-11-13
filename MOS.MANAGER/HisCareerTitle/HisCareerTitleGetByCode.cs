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
        internal HIS_CAREER_TITLE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisCareerTitleFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CAREER_TITLE GetByCode(string code, HisCareerTitleFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCareerTitleDAO.GetByCode(code, filter.Query());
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
