using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisDiseaseDetailResult
{
    partial class HisDiseaseDetailResultGet : EntityBase
    {
        public V_HIS_DISEASE_DETAIL_RESULT GetViewByCode(string code, HisDiseaseDetailResultSO search)
        {
            V_HIS_DISEASE_DETAIL_RESULT result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_DISEASE_DETAIL_RESULT.AsQueryable().Where(p => p.DISEASE_DETAIL_RESULT_CODE == code);
                        if (search.listVHisDiseaseDetailResultExpression != null && search.listVHisDiseaseDetailResultExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisDiseaseDetailResultExpression)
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
