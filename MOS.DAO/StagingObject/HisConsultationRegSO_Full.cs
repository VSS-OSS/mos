using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisConsultationRegSO : StagingObjectBase
    {
        public HisConsultationRegSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_CONSULTATION_REG, bool>>> listHisConsultationRegExpression = new List<System.Linq.Expressions.Expression<Func<HIS_CONSULTATION_REG, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_CONSULTATION_REG, bool>>> listVHisConsultationRegExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_CONSULTATION_REG, bool>>>();
    }
}
