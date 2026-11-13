using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisAlertDepartment
{
    partial class HisAlertDepartmentGet : EntityBase
    {
        public V_HIS_ALERT_DEPARTMENT GetViewByCode(string code, HisAlertDepartmentSO search)
        {
            V_HIS_ALERT_DEPARTMENT result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_ALERT_DEPARTMENT.AsQueryable().Where(p => p.ALERT_DEPARTMENT_CODE == code);
                        if (search.listVHisAlertDepartmentExpression != null && search.listVHisAlertDepartmentExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisAlertDepartmentExpression)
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
