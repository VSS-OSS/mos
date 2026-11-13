using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTuberculosisTreat
{
    partial class HisTuberculosisTreatGet : EntityBase
    {
        public V_HIS_TUBERCULOSIS_TREAT GetViewById(long id, HisTuberculosisTreatSO search)
        {
            V_HIS_TUBERCULOSIS_TREAT result = null;
            try
            {
                bool valid = true;
                valid = valid && IsGreaterThanZero(id);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_TUBERCULOSIS_TREAT.AsQueryable().Where(p => p.ID == id);
                        if (search.listVHisTuberculosisTreatExpression != null && search.listVHisTuberculosisTreatExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisTuberculosisTreatExpression)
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
