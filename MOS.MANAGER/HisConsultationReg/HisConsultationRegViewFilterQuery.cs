using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisConsultationReg
{
    public class HisConsultationRegViewFilterQuery : HisConsultationRegViewFilter
    {
        public HisConsultationRegViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_CONSULTATION_REG, bool>>> listVHisConsultationRegExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_CONSULTATION_REG, bool>>>();

        

        internal HisConsultationRegSO Query()
        {
            HisConsultationRegSO search = new HisConsultationRegSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisConsultationRegExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisConsultationRegExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisConsultationRegExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisConsultationRegExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisConsultationRegExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisConsultationRegExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisConsultationRegExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisConsultationRegExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisConsultationRegExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisConsultationRegExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (!String.IsNullOrEmpty(this.CONSULTATION_REG_CODE))
                {
                    listVHisConsultationRegExpression.Add(o => o.CONSULTATION_REG_CODE == this.CONSULTATION_REG_CODE);
                }
                if (this.REGISTER_DATE_FROM.HasValue)
                {
                    listVHisConsultationRegExpression.Add(o => o.VIR_REGISTER_DATE.Value >= this.REGISTER_DATE_FROM.Value);
                }
                if (this.REGISTER_DATE_TO.HasValue)
                {
                    listVHisConsultationRegExpression.Add(o => o.VIR_REGISTER_DATE.Value <= this.REGISTER_DATE_TO.Value);
                }
                if (this.EXECUTE_DATE_FROM.HasValue)
                {
                    listVHisConsultationRegExpression.Add(o => o.VIR_EXECUTE_DATE.Value >= this.EXECUTE_DATE_FROM.Value);
                }
                if (this.EXECUTE_DATE_TO.HasValue)
                {
                    listVHisConsultationRegExpression.Add(o => o.VIR_EXECUTE_DATE.Value <= this.EXECUTE_DATE_TO.Value);
                }
                if (this.REGISTER_STT_ID.HasValue)
                {
                    listVHisConsultationRegExpression.Add(o => o.REGISTER_STT_ID == this.REGISTER_STT_ID.Value);
                }
                if (this.PATIENT_ID.HasValue)
                {
                    listVHisConsultationRegExpression.Add(o => o.PATIENT_ID == this.PATIENT_ID.Value);
                }
                if (this.REGISTER_STT_IDs != null && this.REGISTER_STT_IDs.Count > 0)
                {
                    listVHisConsultationRegExpression.Add(o => o.REGISTER_STT_ID.HasValue && this.REGISTER_STT_IDs.Contains(o.REGISTER_STT_ID.Value));
                }
                if (!String.IsNullOrEmpty(this.EXECUTE_LOGINNAME))
                {
                    listVHisConsultationRegExpression.Add(o => o.EXECUTE_LOGINNAME == this.EXECUTE_LOGINNAME);
                }
                if (!String.IsNullOrEmpty(this.PATIENT_CODE))
                {
                    listVHisConsultationRegExpression.Add(o => o.PATIENT_CODE == this.PATIENT_CODE);
                }
                if (!String.IsNullOrEmpty(this.PERSON_CODE))
                {
                    listVHisConsultationRegExpression.Add(o => o.PERSON_CODE == this.PERSON_CODE);
                }
                if (!String.IsNullOrEmpty(this.MOBILE))
                {
                    listVHisConsultationRegExpression.Add(o => o.MOBILE == this.MOBILE);
                }
                if (!String.IsNullOrEmpty(this.CMND_OR_CCCD))
                {
                    listVHisConsultationRegExpression.Add(o => (!String.IsNullOrEmpty(o.CMND_NUMBER) && o.CMND_NUMBER == this.CMND_OR_CCCD) 
                        || (!String.IsNullOrEmpty(o.CCCD_NUMBER) && o.CCCD_NUMBER == this.CMND_OR_CCCD));
                }
                if (this.BRANCH_ID.HasValue)
                {
                    listVHisConsultationRegExpression.Add(o => o.BRANCH_ID == this.BRANCH_ID.Value);
                }
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listVHisConsultationRegExpression.Add(o =>
                        (o.COMMUNE_CODE != null && o.COMMUNE_CODE.ToLower().Contains(this.KEY_WORD)) ||
                        (o.COMMUNE_NAME != null && o.COMMUNE_NAME.ToLower().Contains(this.KEY_WORD)) ||
                        (o.CREATOR != null && o.CREATOR.ToLower().Contains(this.KEY_WORD)) ||
                        (o.MODIFIER != null && o.MODIFIER.ToLower().Contains(this.KEY_WORD))||
                        (o.CONSULTATION_REG_CODE != null && o.CONSULTATION_REG_CODE.ToLower().Contains(this.KEY_WORD)) ||
                        (o.DISTRICT_CODE != null && o.DISTRICT_CODE.ToLower().Contains(this.KEY_WORD)) ||
                        (o.DISTRICT_NAME != null && o.DISTRICT_NAME.ToLower().Contains(this.KEY_WORD)) ||
                        (o.EXECUTE_USERNAME != null && o.EXECUTE_USERNAME.ToLower().Contains(this.KEY_WORD)) ||
                        (o.GENDER_CODE != null && o.GENDER_CODE.ToLower().Contains(this.KEY_WORD)) ||
                        (o.GENDER_NAME != null && o.GENDER_NAME.ToLower().Contains(this.KEY_WORD)) ||
                        (o.MOBILE != null && o.MOBILE.ToLower().Contains(this.KEY_WORD)) ||
                        (o.PATIENT_CODE != null && o.PATIENT_CODE.ToLower().Contains(this.KEY_WORD)) ||
                        (o.PERSON_CODE != null && o.PERSON_CODE.ToLower().Contains(this.KEY_WORD)) ||
                        (o.PROVINCE_CODE != null && o.PROVINCE_CODE.ToLower().Contains(this.KEY_WORD)) ||
                        (o.PROVINCE_NAME != null && o.PROVINCE_NAME.ToLower().Contains(this.KEY_WORD)) ||
                        (o.VIR_ADDRESS != null && o.VIR_ADDRESS.ToLower().Contains(this.KEY_WORD)) ||
                        (o.VIR_PATIENT_NAME != null && o.VIR_PATIENT_NAME.ToLower().Contains(this.KEY_WORD)) ||
                        (o.EXECUTE_LOGINNAME != null && o.EXECUTE_LOGINNAME.ToLower().Contains(this.KEY_WORD))
                        );
                }
                search.listVHisConsultationRegExpression.AddRange(listVHisConsultationRegExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisConsultationRegExpression.Clear();
                search.listVHisConsultationRegExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
