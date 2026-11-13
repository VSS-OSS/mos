using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisHemodialysisSchedule
{
    partial class HisHemodialysisScheduleGet : EntityBase
    {
        public V_HIS_HEMODIALYSIS_SCHEDULE GetViewById(long id, HisHemodialysisScheduleSO search)
        {
            V_HIS_HEMODIALYSIS_SCHEDULE result = null;
            try
            {
                bool valid = true;
                valid = valid && IsGreaterThanZero(id);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_HEMODIALYSIS_SCHEDULE.AsQueryable().Where(p => p.ID == id);
                        if (search.listVHisHemodialysisScheduleExpression != null && search.listVHisHemodialysisScheduleExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisHemodialysisScheduleExpression)
                            {
                                query = query.Where(item);
                            }
                        }
                        result = query.SingleOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => id), id) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search), LogType.Error);
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
