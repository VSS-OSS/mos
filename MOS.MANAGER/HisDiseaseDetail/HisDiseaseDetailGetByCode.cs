using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisDiseaseDetail
{
    partial class HisDiseaseDetailGet : BusinessBase
    {
        internal HIS_DISEASE_DETAIL GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisDiseaseDetailFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DISEASE_DETAIL GetByCode(string code, HisDiseaseDetailFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDiseaseDetailDAO.GetByCode(code, filter.Query());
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
