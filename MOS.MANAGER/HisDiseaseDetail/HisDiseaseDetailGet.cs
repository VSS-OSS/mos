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
        internal HisDiseaseDetailGet()
            : base()
        {

        }

        internal HisDiseaseDetailGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_DISEASE_DETAIL> Get(HisDiseaseDetailFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDiseaseDetailDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DISEASE_DETAIL GetById(long id)
        {
            try
            {
                return GetById(id, new HisDiseaseDetailFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_DISEASE_DETAIL GetById(long id, HisDiseaseDetailFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisDiseaseDetailDAO.GetById(id, filter.Query());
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
