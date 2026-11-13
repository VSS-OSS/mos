using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisHivGroupPatient
{
    public class HisHivGroupPatientFilterQuery : HisHivGroupPatientFilter
    {
        public HisHivGroupPatientFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_HIV_GROUP_PATIENT, bool>>> listHisHivGroupPatientExpression = new List<System.Linq.Expressions.Expression<Func<HIS_HIV_GROUP_PATIENT, bool>>>();

        

        internal HisHivGroupPatientSO Query()
        {
            HisHivGroupPatientSO search = new HisHivGroupPatientSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisHivGroupPatientExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisHivGroupPatientExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisHivGroupPatientExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisHivGroupPatientExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisHivGroupPatientExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisHivGroupPatientExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisHivGroupPatientExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisHivGroupPatientExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisHivGroupPatientExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisHivGroupPatientExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisHivGroupPatientExpression.Add(o => o.GROUP_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.HIV_GROUP_PATIENT_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.HIV_GROUP_PATIENT_NAME.ToLower().Contains(this.KEY_WORD)
                        );
                }
                search.listHisHivGroupPatientExpression.AddRange(listHisHivGroupPatientExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisHivGroupPatientExpression.Clear();
                search.listHisHivGroupPatientExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
