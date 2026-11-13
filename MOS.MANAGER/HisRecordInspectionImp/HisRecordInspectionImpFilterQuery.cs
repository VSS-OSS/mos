using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisRecordInspectionImp
{
    public class HisRecordInspectionImpFilterQuery : HisRecordInspectionImpFilter
    {
        public HisRecordInspectionImpFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_RECORD_INSPECTION_IMP, bool>>> listHisRecordInspectionImpExpression = new List<System.Linq.Expressions.Expression<Func<HIS_RECORD_INSPECTION_IMP, bool>>>();

        internal HisRecordInspectionImpSO Query()
        {
            HisRecordInspectionImpSO search = new HisRecordInspectionImpSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisRecordInspectionImpExpression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IDs != null && this.IDs.Count > 0)
                {
                    listHisRecordInspectionImpExpression.Add(InClausePredicate.Build<HIS_RECORD_INSPECTION_IMP, long>(this.IDs, chunk => o => chunk.Contains(o.ID)));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisRecordInspectionImpExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisRecordInspectionImpExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisRecordInspectionImpExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisRecordInspectionImpExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisRecordInspectionImpExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisRecordInspectionImpExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisRecordInspectionImpExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisRecordInspectionImpExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                //Chi lay ban ghi tiep nhan chua bi xoa
                listHisRecordInspectionImpExpression.Add(o => !o.IS_DELETE.HasValue || o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE);

                if (this.TREATMENT_IDs != null && this.TREATMENT_IDs.Count > 0)
                {
                    listHisRecordInspectionImpExpression.Add(InClausePredicate.Build<HIS_RECORD_INSPECTION_IMP, long>(this.TREATMENT_IDs, chunk => o => o.TREATMENT_ID.HasValue && chunk.Contains(o.TREATMENT_ID.Value)));
                }
                if (this.IMPORT_TIME_FROM.HasValue)
                {
                    listHisRecordInspectionImpExpression.Add(o => o.IMPORT_TIME.HasValue && o.IMPORT_TIME.Value >= this.IMPORT_TIME_FROM.Value);
                }
                if (this.IMPORT_TIME_TO.HasValue)
                {
                    listHisRecordInspectionImpExpression.Add(o => o.IMPORT_TIME.HasValue && o.IMPORT_TIME.Value <= this.IMPORT_TIME_TO.Value);
                }

                search.listHisRecordInspectionImpExpression.AddRange(listHisRecordInspectionImpExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisRecordInspectionImpExpression.Clear();
                search.listHisRecordInspectionImpExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
