using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSpecialistExam
{
    public class HisSpecialistExamViewFilterQuery : HisSpecialistExamViewFilter
    {
        public HisSpecialistExamViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_SPECIALIST_EXAM, bool>>> listVHisSpecialistExamExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SPECIALIST_EXAM, bool>>>();

        

        internal HisSpecialistExamSO Query()
        {
            HisSpecialistExamSO search = new HisSpecialistExamSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisSpecialistExamExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisSpecialistExamExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisSpecialistExamExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisSpecialistExamExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisSpecialistExamExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisSpecialistExamExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisSpecialistExamExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisSpecialistExamExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisSpecialistExamExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisSpecialistExamExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listVHisSpecialistExamExpression.Add(o =>
                        o.TREATMENT_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.PATIENT_CODE.ToLower().Contains(this.KEY_WORD) || 
                        o.TDL_PATIENT_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.INVITE_CONTENT.ToLower().Contains(this.KEY_WORD)
                        );
                }
                if (this.INVITE_TIME_FROM.HasValue)
                {
                    listVHisSpecialistExamExpression.Add(o => o.INVITE_TIME >= this.INVITE_TIME_FROM);
                }
                if (this.INVITE_TIME_TO.HasValue)
                {
                    listVHisSpecialistExamExpression.Add(o => o.INVITE_TIME <= this.INVITE_TIME_TO);
                }
                if (this.INVITE_DEPARMENT_ID.HasValue)
                {
                    listVHisSpecialistExamExpression.Add(o => o.INVITE_DEPARMENT_ID == this.INVITE_DEPARMENT_ID);
                }
                if (this.EXAM_EXECUTE_DEPARMENT_ID.HasValue)
                {
                    listVHisSpecialistExamExpression.Add(o => o.EXAM_EXECUTE_DEPARMENT_ID == this.EXAM_EXECUTE_DEPARMENT_ID.Value);
                }
                if (this.IS_APPROVAL.HasValue)
                {
                    if (this.IS_APPROVAL.Value == 0)
                    {
                        listVHisSpecialistExamExpression.Add(o => !o.IS_APPROVAL.HasValue);
                    }
                    else if (this.IS_APPROVAL == 1 || this.IS_APPROVAL == 2)
                    {
                        listVHisSpecialistExamExpression.Add(o => o.IS_APPROVAL.HasValue && o.IS_APPROVAL == this.IS_APPROVAL);
                    }
                }
                if (!string.IsNullOrWhiteSpace(this.TREATMENT_CODE))
                {
                    listVHisSpecialistExamExpression.Add(o => o.TREATMENT_CODE == this.TREATMENT_CODE);
                }
                if (!string.IsNullOrWhiteSpace(this.PATIENT_CODE))
                {
                    listVHisSpecialistExamExpression.Add(o => o.PATIENT_CODE == this.PATIENT_CODE);
                }
                if (this.INVITE_TYPE.HasValue)
                {
                    listVHisSpecialistExamExpression.Add(o => o.INVITE_TYPE == this.INVITE_TYPE.Value);
                }

                //Muc do khan: 1 - Thuong (lay ca cac ban ghi chua chon muc do), 2 - Khan.
                //Gia tri khac 1/2 duoc bo qua (khong phat sinh dieu kien loc)
                if (this.URGENCY_LEVEL.HasValue)
                {
                    if (this.URGENCY_LEVEL.Value == 1)
                    {
                        listVHisSpecialistExamExpression.Add(o => !o.URGENCY_LEVEL.HasValue || o.URGENCY_LEVEL == 1);
                    }
                    else if (this.URGENCY_LEVEL.Value == 2)
                    {
                        listVHisSpecialistExamExpression.Add(o => o.URGENCY_LEVEL == 2);
                    }
                }
                search.listVHisSpecialistExamExpression.AddRange(listVHisSpecialistExamExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisSpecialistExamExpression.Clear();
                search.listVHisSpecialistExamExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
