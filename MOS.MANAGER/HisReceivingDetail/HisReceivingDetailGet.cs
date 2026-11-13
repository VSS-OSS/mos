using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisReceivingDetail
{
    partial class HisReceivingDetailGet : BusinessBase
    {
        internal HisReceivingDetailGet()
            : base()
        {

        }

        internal HisReceivingDetailGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_RECEIVING_DETAIL> Get(HisReceivingDetailFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisReceivingDetailDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_RECEIVING_DETAIL GetById(long id)
        {
            try
            {
                return GetById(id, new HisReceivingDetailFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_RECEIVING_DETAIL GetById(long id, HisReceivingDetailFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisReceivingDetailDAO.GetById(id, filter.Query());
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
