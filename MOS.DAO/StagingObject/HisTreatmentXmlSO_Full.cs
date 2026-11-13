using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisTreatmentXmlSO : StagingObjectBase
    {
        public HisTreatmentXmlSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_TREATMENT_XML, bool>>> listHisTreatmentXmlExpression = new List<System.Linq.Expressions.Expression<Func<HIS_TREATMENT_XML, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_TREATMENT_XML, bool>>> listVHisTreatmentXmlExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_TREATMENT_XML, bool>>>();
    }
}
