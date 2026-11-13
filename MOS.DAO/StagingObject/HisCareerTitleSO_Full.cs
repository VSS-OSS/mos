using MOS.DAO.Base;
using MOS.EFMODEL.DataModels;
using System;
using System.Collections.Generic;

namespace MOS.DAO.StagingObject
{
    public class HisCareerTitleSO : StagingObjectBase
    {
        public HisCareerTitleSO()
        {
        }

        public List<System.Linq.Expressions.Expression<Func<HIS_CAREER_TITLE, bool>>> listHisCareerTitleExpression = new List<System.Linq.Expressions.Expression<Func<HIS_CAREER_TITLE, bool>>>();
        public List<System.Linq.Expressions.Expression<Func<V_HIS_CAREER_TITLE, bool>>> listVHisCareerTitleExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_CAREER_TITLE, bool>>>();
    }
}
