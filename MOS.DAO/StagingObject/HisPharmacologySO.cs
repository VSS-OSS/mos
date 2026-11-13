using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisPharmacologySO : StagingObjectBase
    {
        public HisPharmacologySO()
        {
            
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_PHARMACOLOGY, bool>>> listHisPharmacologyExpression = new List<System.Linq.Expressions.Expression<Func<HIS_PHARMACOLOGY, bool>>>();
    }
}
