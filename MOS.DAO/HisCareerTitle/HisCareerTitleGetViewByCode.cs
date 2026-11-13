using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisCareerTitle
{
    partial class HisCareerTitleGet : EntityBase
    {
        public V_HIS_CAREER_TITLE GetViewByCode(string code, HisCareerTitleSO search)
        {
            V_HIS_CAREER_TITLE result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_CAREER_TITLE.AsQueryable().Where(p => p.CAREER_TITLE_CODE == code);
                        if (search.listVHisCareerTitleExpression != null && search.listVHisCareerTitleExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisCareerTitleExpression)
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
