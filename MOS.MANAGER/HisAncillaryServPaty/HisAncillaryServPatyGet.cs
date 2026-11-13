using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAncillaryServPaty
{
    partial class HisAncillaryServPatyGet : BusinessBase
    {
        internal HisAncillaryServPatyGet()
            : base()
        {

        }

        internal HisAncillaryServPatyGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_ANCILLARY_SERV_PATY> Get(HisAncillaryServPatyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAncillaryServPatyDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ANCILLARY_SERV_PATY GetById(long id)
        {
            try
            {
                return GetById(id, new HisAncillaryServPatyFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_ANCILLARY_SERV_PATY GetById(long id, HisAncillaryServPatyFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisAncillaryServPatyDAO.GetById(id, filter.Query());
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
