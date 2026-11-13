using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisBltyPreparationsSO : StagingObjectBase
    {
        public HisBltyPreparationsSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_BLTY_PREPARATIONS, bool>>> listHisBltyPreparationsExpression = new List<System.Linq.Expressions.Expression<Func<HIS_BLTY_PREPARATIONS, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_BLTY_PREPARATIONS, bool>>> listVHisBltyPreparationsExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_BLTY_PREPARATIONS, bool>>>();
    }
}
