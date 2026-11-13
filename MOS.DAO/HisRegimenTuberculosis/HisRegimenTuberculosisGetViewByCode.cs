using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisRegimenTuberculosis
{
    partial class HisRegimenTuberculosisGet : EntityBase
    {
        public V_HIS_REGIMEN_TUBERCULOSIS GetViewByCode(string code, HisRegimenTuberculosisSO search)
        {
            V_HIS_REGIMEN_TUBERCULOSIS result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_REGIMEN_TUBERCULOSIS.AsQueryable().Where(p => p.REGIMEN_TUBERCULOSIS_CODE == code);
                        if (search.listVHisRegimenTuberculosisExpression != null && search.listVHisRegimenTuberculosisExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisRegimenTuberculosisExpression)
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
