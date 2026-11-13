using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisSpecialistExamSO : StagingObjectBase
    {
        public HisSpecialistExamSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_SPECIALIST_EXAM, bool>>> listHisSpecialistExamExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SPECIALIST_EXAM, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_SPECIALIST_EXAM, bool>>> listVHisSpecialistExamExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SPECIALIST_EXAM, bool>>>();
    }
}
