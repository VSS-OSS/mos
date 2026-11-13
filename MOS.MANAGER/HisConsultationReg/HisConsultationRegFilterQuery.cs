using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisConsultationReg
{
    public class HisConsultationRegFilterQuery : HisConsultationRegFilter
    {
        public HisConsultationRegFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_CONSULTATION_REG, bool>>> listHisConsultationRegExpression = new List<System.Linq.Expressions.Expression<Func<HIS_CONSULTATION_REG, bool>>>();

        

        internal HisConsultationRegSO Query()
        {
            HisConsultationRegSO search = new HisConsultationRegSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisConsultationRegExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisConsultationRegExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisConsultationRegExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisConsultationRegExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisConsultationRegExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisConsultationRegExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisConsultationRegExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisConsultationRegExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisConsultationRegExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisConsultationRegExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (!String.IsNullOrEmpty(this.CONSULTATION_REG_CODE))
                {
                    listHisConsultationRegExpression.Add(o => o.CONSULTATION_REG_CODE == this.CONSULTATION_REG_CODE);
                }
                if (this.REGISTER_DATE_FROM.HasValue)
                {
                    listHisConsultationRegExpression.Add(o => o.VIR_REGISTER_DATE.Value >= this.REGISTER_DATE_FROM.Value);
                }
                if (this.REGISTER_DATE_TO.HasValue)
                {
                    listHisConsultationRegExpression.Add(o => o.VIR_REGISTER_DATE.Value <= this.REGISTER_DATE_TO.Value);
                }
                if (this.EXECUTE_DATE_FROM.HasValue)
                {
                    listHisConsultationRegExpression.Add(o => o.VIR_EXECUTE_DATE.Value >= this.EXECUTE_DATE_FROM.Value);
                }
                if (this.EXECUTE_DATE_TO.HasValue)
                {
                    listHisConsultationRegExpression.Add(o => o.VIR_EXECUTE_DATE.Value <= this.EXECUTE_DATE_TO.Value);
                }
                if (this.REGISTER_STT_ID.HasValue)
                {
                    listHisConsultationRegExpression.Add(o => o.REGISTER_STT_ID == this.REGISTER_STT_ID.Value);
                }
                if (this.PATIENT_ID.HasValue)
                {
                    listHisConsultationRegExpression.Add(o => o.PATIENT_ID == this.PATIENT_ID.Value);
                }
                if (this.REGISTER_STT_IDs != null && this.REGISTER_STT_IDs.Count > 0)
                {
                    listHisConsultationRegExpression.Add(o => o.REGISTER_STT_ID.HasValue && this.REGISTER_STT_IDs.Contains(o.REGISTER_STT_ID.Value));
                }
                if (!String.IsNullOrEmpty(this.EXECUTE_LOGINNAME))
                {
                    listHisConsultationRegExpression.Add(o => o.EXECUTE_LOGINNAME == this.EXECUTE_LOGINNAME);
                }
                if (this.BRANCH_ID.HasValue)
                {
                    listHisConsultationRegExpression.Add(o => o.BRANCH_ID == this.BRANCH_ID.Value);
                }

                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listHisConsultationRegExpression.Add(o =>
                        (o.CREATOR != null && o.CREATOR.ToLower().Contains(this.KEY_WORD)) ||
                        (o.MODIFIER != null && o.MODIFIER.ToLower().Contains(this.KEY_WORD)) ||
                        (o.CONSULTATION_REG_CODE != null && o.CONSULTATION_REG_CODE.ToLower().Contains(this.KEY_WORD)) ||
                        (o.EXECUTE_USERNAME != null && o.EXECUTE_USERNAME.ToLower().Contains(this.KEY_WORD)) ||
                        (o.EXECUTE_LOGINNAME != null && o.EXECUTE_LOGINNAME.ToLower().Contains(this.KEY_WORD))
                        );
                }
                search.listHisConsultationRegExpression.AddRange(listHisConsultationRegExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisConsultationRegExpression.Clear();
                search.listHisConsultationRegExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
