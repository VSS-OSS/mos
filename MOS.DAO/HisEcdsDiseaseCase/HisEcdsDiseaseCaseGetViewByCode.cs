using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisEcdsDiseaseCase
{
    partial class HisEcdsDiseaseCaseGet : EntityBase
    {
        public V_HIS_ECDS_DISEASE_CASE GetViewByCode(string code, HisEcdsDiseaseCaseSO search)
        {
            V_HIS_ECDS_DISEASE_CASE result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_ECDS_DISEASE_CASE.AsQueryable().Where(p => p.ECDS_DISEASE_CASE_CODE == code);
                        if (search.listVHisEcdsDiseaseCaseExpression != null && search.listVHisEcdsDiseaseCaseExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisEcdsDiseaseCaseExpression)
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
