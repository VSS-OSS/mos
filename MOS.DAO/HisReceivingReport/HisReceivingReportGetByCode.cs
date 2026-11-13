using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisReceivingReport
{
    partial class HisReceivingReportGet : EntityBase
    {
        public HIS_RECEIVING_REPORT GetByCode(string code, HisReceivingReportSO search)
        {
            HIS_RECEIVING_REPORT result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_RECEIVING_REPORT.AsQueryable().Where(p => p.RECEIVING_REPORT_CODE == code);
                        if (search.listHisReceivingReportExpression != null && search.listHisReceivingReportExpression.Count > 0)
                        {
                            foreach (var item in search.listHisReceivingReportExpression)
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
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => code), code) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search), LogType.Error);
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
