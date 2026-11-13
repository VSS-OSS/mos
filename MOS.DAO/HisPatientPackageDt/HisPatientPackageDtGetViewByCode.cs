using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisPatientPackageDt
{
    partial class HisPatientPackageDtGet : EntityBase
    {
        public V_HIS_PATIENT_PACKAGE_DT GetViewByCode(string code, HisPatientPackageDtSO search)
        {
            V_HIS_PATIENT_PACKAGE_DT result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_PATIENT_PACKAGE_DT.AsQueryable().Where(p => p.PATIENT_PACKAGE_DT_CODE == code);
                        if (search.listVHisPatientPackageDtExpression != null && search.listVHisPatientPackageDtExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisPatientPackageDtExpression)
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
