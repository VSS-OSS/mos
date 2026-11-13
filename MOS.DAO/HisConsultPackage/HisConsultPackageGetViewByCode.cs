using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisConsultPackage
{
    partial class HisConsultPackageGet : EntityBase
    {
        public V_HIS_CONSULT_PACKAGE GetViewByCode(string code, HisConsultPackageSO search)
        {
            V_HIS_CONSULT_PACKAGE result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_CONSULT_PACKAGE.AsQueryable().Where(p => p.CONSULT_PACKAGE_CODE == code);
                        if (search.listVHisConsultPackageExpression != null && search.listVHisConsultPackageExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisConsultPackageExpression)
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
