using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisHivGroupPatientSO : StagingObjectBase
    {
        public HisHivGroupPatientSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_HIV_GROUP_PATIENT, bool>>> listHisHivGroupPatientExpression = new List<System.Linq.Expressions.Expression<Func<HIS_HIV_GROUP_PATIENT, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_HIV_GROUP_PATIENT, bool>>> listVHisHivGroupPatientExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_HIV_GROUP_PATIENT, bool>>>();
    }
}
