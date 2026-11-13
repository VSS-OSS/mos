using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisHivGroupPatient
{
    partial class HisHivGroupPatientGet : EntityBase
    {
        public HIS_HIV_GROUP_PATIENT GetByCode(string code, HisHivGroupPatientSO search)
        {
            HIS_HIV_GROUP_PATIENT result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_HIV_GROUP_PATIENT.AsQueryable().Where(p => p.HIV_GROUP_PATIENT_CODE == code);
                        if (search.listHisHivGroupPatientExpression != null && search.listHisHivGroupPatientExpression.Count > 0)
                        {
                            foreach (var item in search.listHisHivGroupPatientExpression)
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
