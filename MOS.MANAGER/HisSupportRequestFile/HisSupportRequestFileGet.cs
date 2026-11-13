using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequestFile
{
    partial class HisSupportRequestFileGet : BusinessBase
    {
        internal HisSupportRequestFileGet()
            : base()
        {

        }

        internal HisSupportRequestFileGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SUPPORT_REQUEST_FILE> Get(HisSupportRequestFileFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupportRequestFileDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SUPPORT_REQUEST_FILE GetById(long id)
        {
            try
            {
                return GetById(id, new HisSupportRequestFileFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SUPPORT_REQUEST_FILE GetById(long id, HisSupportRequestFileFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupportRequestFileDAO.GetById(id, filter.Query());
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
