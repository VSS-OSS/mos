using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisDepaPatientTypeSO : StagingObjectBase
    {
        public HisDepaPatientTypeSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_DEPA_PATIENT_TYPE, bool>>> listHisDepaPatientTypeExpression = new List<System.Linq.Expressions.Expression<Func<HIS_DEPA_PATIENT_TYPE, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_DEPA_PATIENT_TYPE, bool>>> listVHisDepaPatientTypeExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_DEPA_PATIENT_TYPE, bool>>>();
    }
}
