using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequestCmt
{
    partial class HisSupportRequestCmtGet : BusinessBase
    {
        internal HisSupportRequestCmtGet()
            : base()
        {

        }

        internal HisSupportRequestCmtGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SUPPORT_REQUEST_CMT> Get(HisSupportRequestCmtFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupportRequestCmtDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SUPPORT_REQUEST_CMT GetById(long id)
        {
            try
            {
                return GetById(id, new HisSupportRequestCmtFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SUPPORT_REQUEST_CMT GetById(long id, HisSupportRequestCmtFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSupportRequestCmtDAO.GetById(id, filter.Query());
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
