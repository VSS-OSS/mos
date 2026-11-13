using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentXml
{
    public class HisTreatmentXmlFilterQuery : HisTreatmentXmlFilter
    {
        public HisTreatmentXmlFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_TREATMENT_XML, bool>>> listHisTreatmentXmlExpression = new List<System.Linq.Expressions.Expression<Func<HIS_TREATMENT_XML, bool>>>();

        

        internal HisTreatmentXmlSO Query()
        {
            HisTreatmentXmlSO search = new HisTreatmentXmlSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisTreatmentXmlExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listHisTreatmentXmlExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisTreatmentXmlExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisTreatmentXmlExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisTreatmentXmlExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisTreatmentXmlExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisTreatmentXmlExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisTreatmentXmlExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisTreatmentXmlExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisTreatmentXmlExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion
                if (this.XML_TYPE.HasValue)
                {
                    listHisTreatmentXmlExpression.Add(o => o.XML_TYPE == this.XML_TYPE.Value);
                }
                if (this.HAS_XML_URL.HasValue)
                {
                    if (this.HAS_XML_URL.Value)
                    {
                        listHisTreatmentXmlExpression.Add(o => o.XML_URL != null);
                    }
                    else
                    {
                        listHisTreatmentXmlExpression.Add(o => o.XML_URL == null);
                    }
                }
                if (this.TREATMENT_ID.HasValue)
                {
                    listHisTreatmentXmlExpression.Add(o => o.TREATMENT_ID == this.TREATMENT_ID.Value);
                }
                if (this.HAS_XML_RESULT.HasValue)
                {
                    if (this.HAS_XML_RESULT.Value)
                    {
                        listHisTreatmentXmlExpression.Add(o => o.XML_RESULT != null);
                    }
                    else
                    {
                        listHisTreatmentXmlExpression.Add(o => o.XML_RESULT == null);
                    }
                }
                if (this.HAS_IS_EXPORTED_XML.HasValue)
                {
                    if (this.HAS_IS_EXPORTED_XML.Value)
                    {
                        listHisTreatmentXmlExpression.Add(o => o.IS_EXPORTED_XML == MOS.UTILITY.Constant.IS_TRUE);
                    }
                    else
                    {
                        listHisTreatmentXmlExpression.Add(o => o.XML_RESULT == MOS.UTILITY.Constant.IS_FALSE);
                    }
                }
                search.listHisTreatmentXmlExpression.AddRange(listHisTreatmentXmlExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisTreatmentXmlExpression.Clear();
                search.listHisTreatmentXmlExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
