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
        public HIS_PATIENT_PACKAGE_DT GetByCode(string code, HisPatientPackageDtSO search)
        {
            HIS_PATIENT_PACKAGE_DT result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_PATIENT_PACKAGE_DT.AsQueryable().Where(p => p.PATIENT_PACKAGE_DT_CODE == code);
                        if (search.listHisPatientPackageDtExpression != null && search.listHisPatientPackageDtExpression.Count > 0)
                        {
                            foreach (var item in search.listHisPatientPackageDtExpression)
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
