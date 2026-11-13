using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisIcdSkinPathology
{
    partial class HisIcdSkinPathologyGet : EntityBase
    {
        public V_HIS_ICD_SKIN_PATHOLOGY GetViewByCode(string code, HisIcdSkinPathologySO search)
        {
            V_HIS_ICD_SKIN_PATHOLOGY result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_ICD_SKIN_PATHOLOGY.AsQueryable().Where(p => p.ICD_SKIN_PATHOLOGY_CODE == code);
                        if (search.listVHisIcdSkinPathologyExpression != null && search.listVHisIcdSkinPathologyExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisIcdSkinPathologyExpression)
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
