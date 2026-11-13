using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisRecordInspectionImpSO : StagingObjectBase
    {
        public HisRecordInspectionImpSO()
        {

        }

        public List<System.Linq.Expressions.Expression<Func<HIS_RECORD_INSPECTION_IMP, bool>>> listHisRecordInspectionImpExpression = new List<System.Linq.Expressions.Expression<Func<HIS_RECORD_INSPECTION_IMP, bool>>>();
    }
}
