using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisMachineInspection
{
    partial class HisMachineInspectionGet : EntityBase
    {
        public HIS_MACHINE_INSPECTION GetByCode(string code, HisMachineInspectionSO search)
        {
            HIS_MACHINE_INSPECTION result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(code);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_MACHINE_INSPECTION.AsQueryable().Where(p => p.MACHINE_INSPECTION_CODE == code);
                        if (search.listHisMachineInspectionExpression != null && search.listHisMachineInspectionExpression.Count > 0)
                        {
                            foreach (var item in search.listHisMachineInspectionExpression)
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
