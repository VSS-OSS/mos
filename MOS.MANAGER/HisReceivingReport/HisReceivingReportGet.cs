using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisReceivingReport
{
    partial class HisReceivingReportGet : BusinessBase
    {
        internal HisReceivingReportGet()
            : base()
        {

        }

        internal HisReceivingReportGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_RECEIVING_REPORT> Get(HisReceivingReportFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisReceivingReportDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_RECEIVING_REPORT GetById(long id)
        {
            try
            {
                return GetById(id, new HisReceivingReportFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_RECEIVING_REPORT GetById(long id, HisReceivingReportFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisReceivingReportDAO.GetById(id, filter.Query());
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
