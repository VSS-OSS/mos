using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisEcdsMalariaMedicineSO : StagingObjectBase
    {
        public HisEcdsMalariaMedicineSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_ECDS_MALARIA_MEDICINE, bool>>> listHisEcdsMalariaMedicineExpression = new List<System.Linq.Expressions.Expression<Func<HIS_ECDS_MALARIA_MEDICINE, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_ECDS_MALARIA_MEDICINE, bool>>> listVHisEcdsMalariaMedicineExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_ECDS_MALARIA_MEDICINE, bool>>>();
    }
}
