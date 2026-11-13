using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentXmlLog
{
    //vCong60263: Dieu kien tra cuu Nhat ky gui XML
    public class HisTreatmentXmlLogFilterQuery : HisTreatmentXmlLogFilter
    {
        public HisTreatmentXmlLogFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_TREATMENT_XML_LOG, bool>>> listHisTreatmentXmlLogExpression = new List<System.Linq.Expressions.Expression<Func<HIS_TREATMENT_XML_LOG, bool>>>();

        internal HisTreatmentXmlLogSO Query()
        {
            HisTreatmentXmlLogSO search = new HisTreatmentXmlLogSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IDs != null)
                {
                    listHisTreatmentXmlLogExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                //Mac dinh khong lay dong da xoa mem (tac vu don nhat ky qua han danh dau IS_DELETE = 1)
                if (!this.IS_INCLUDE_DELETED)
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.IS_DELETE == null || o.IS_DELETE == 0);
                }

                if (this.XML_TYPE.HasValue)
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.XML_TYPE == this.XML_TYPE.Value);
                }
                if (this.TREATMENT_ID.HasValue)
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.TREATMENT_ID == this.TREATMENT_ID.Value);
                }
                if (!String.IsNullOrEmpty(this.TREATMENT_CODE))
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.TREATMENT_CODE == this.TREATMENT_CODE);
                }
                if (this.SEND_TIME_FROM.HasValue)
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.SEND_TIME >= this.SEND_TIME_FROM.Value);
                }
                if (this.SEND_TIME_TO.HasValue)
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.SEND_TIME <= this.SEND_TIME_TO.Value);
                }
                if (this.SEND_MODE.HasValue)
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.SEND_MODE == this.SEND_MODE.Value);
                }
                if (this.SEND_RESULT.HasValue)
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.SEND_RESULT == this.SEND_RESULT.Value);
                }
                if (!String.IsNullOrEmpty(this.SEND_ROUND_CODE))
                {
                    listHisTreatmentXmlLogExpression.Add(o => o.SEND_ROUND_CODE == this.SEND_ROUND_CODE);
                }

                search.listHisTreatmentXmlLogExpression.AddRange(listHisTreatmentXmlLogExpression);
                //Nhat ky luon xem theo thoi diem gui moi nhat truoc, tru khi nguoi goi chi dinh khac
                search.OrderField = String.IsNullOrWhiteSpace(ORDER_FIELD) ? "SEND_TIME" : ORDER_FIELD;
                search.OrderDirection = String.IsNullOrWhiteSpace(ORDER_DIRECTION) ? "DESC" : ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisTreatmentXmlLogExpression.Clear();
                search.listHisTreatmentXmlLogExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
