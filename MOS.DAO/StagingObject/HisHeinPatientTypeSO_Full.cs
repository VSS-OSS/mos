using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisHeinPatientTypeSO : StagingObjectBase
    {
        public HisHeinPatientTypeSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_HEIN_PATIENT_TYPE, bool>>> listHisHeinPatientTypeExpression = new List<System.Linq.Expressions.Expression<Func<HIS_HEIN_PATIENT_TYPE, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_HEIN_PATIENT_TYPE, bool>>> listVHisHeinPatientTypeExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_HEIN_PATIENT_TYPE, bool>>>();
    }
}
