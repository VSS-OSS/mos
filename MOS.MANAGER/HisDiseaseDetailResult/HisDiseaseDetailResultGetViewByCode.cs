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
        internal V_HIS_DISEASE_DETAIL_RESULT GetViewByCode(string code)
        {
            try
            {
                return GetViewByCode(code, new HisDiseaseDetailResultViewFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal V_HIS_DISEASE_DETAIL_RESULT GetViewByCode(string code, HisDiseaseDetailResultViewFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDiseaseDetailResultDAO.GetViewByCode(code, filter.Query());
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
