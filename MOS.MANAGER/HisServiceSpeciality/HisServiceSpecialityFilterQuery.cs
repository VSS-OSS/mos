using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceSpeciality
{
    public class HisServiceSpecialityFilterQuery : HisServiceSpecialityFilter
    {
        public HisServiceSpecialityFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_SERVICE_SPECIALITY, bool>>> listHisServiceSpecialityExpression = new List<System.Linq.Expressions.Expression<Func<HIS_SERVICE_SPECIALITY, bool>>>();



        internal HisServiceSpecialitySO Query()
        {
            HisServiceSpecialitySO search = new HisServiceSpecialitySO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisServiceSpecialityExpression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IDs != null)
                {
                    listHisServiceSpecialityExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisServiceSpecialityExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisServiceSpecialityExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisServiceSpecialityExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisServiceSpecialityExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisServiceSpecialityExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisServiceSpecialityExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisServiceSpecialityExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisServiceSpecialityExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.SPECIALITY_ID.HasValue)
                {
                    listHisServiceSpecialityExpression.Add(o => o.SPECIALITY_ID == this.SPECIALITY_ID.Value);
                }
                if (this.SPECIALITY_IDs != null && this.SPECIALITY_IDs.Count > 0)
                {
                    listHisServiceSpecialityExpression.Add(o => this.SPECIALITY_IDs.Contains(o.SPECIALITY_ID));
                }
                if (this.SERVICE_ID.HasValue)
                {
                    listHisServiceSpecialityExpression.Add(o => o.SERVICE_ID == this.SERVICE_ID.Value);
                }
                if (this.SERVICE_IDs != null && this.SERVICE_IDs.Count > 0)
                {
                    listHisServiceSpecialityExpression.Add(o => this.SERVICE_IDs.Contains(o.SERVICE_ID));
                }
                search.listHisServiceSpecialityExpression.AddRange(listHisServiceSpecialityExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisServiceSpecialityExpression.Clear();
                search.listHisServiceSpecialityExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
