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
        internal HIS_DISEASE_DETAIL_RESULT GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisDiseaseDetailResultFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DISEASE_DETAIL_RESULT GetByCode(string code, HisDiseaseDetailResultFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDiseaseDetailResultDAO.GetByCode(code, filter.Query());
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
