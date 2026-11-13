using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSeseBillRepay
{
    public class HisSeseBillRepayViewFilterQuery : HisSeseBillRepayViewFilter
    {
        public HisSeseBillRepayViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_SESE_BILL_REPAY, bool>>> listVHisSeseBillRepayExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_SESE_BILL_REPAY, bool>>>();



        internal HisSeseBillRepaySO Query()
        {
            HisSeseBillRepaySO search = new HisSeseBillRepaySO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisSeseBillRepayExpression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IDs != null)
                {
                    listVHisSeseBillRepayExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisSeseBillRepayExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisSeseBillRepayExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisSeseBillRepayExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisSeseBillRepayExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisSeseBillRepayExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisSeseBillRepayExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisSeseBillRepayExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisSeseBillRepayExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.REPAY_ID.HasValue)
                {
                    listVHisSeseBillRepayExpression.Add(o => o.REPAY_ID == this.REPAY_ID.Value);
                }
                if (this.REPAY_IDs != null)
                {
                    listVHisSeseBillRepayExpression.Add(o => this.REPAY_IDs.Contains(o.REPAY_ID));
                }
                if (this.SERE_SERV_BILL_ID.HasValue)
                {
                    listVHisSeseBillRepayExpression.Add(o => o.SERE_SERV_BILL_ID == this.SERE_SERV_BILL_ID.Value);
                }
                if (this.SERE_SERV_BILL_IDs != null)
                {
                    listVHisSeseBillRepayExpression.Add(o => this.SERE_SERV_BILL_IDs.Contains(o.SERE_SERV_BILL_ID));
                }
                if (this.IS_CANCEL.HasValue)
                {
                    if (this.IS_CANCEL.Value)
                    {
                        listVHisSeseBillRepayExpression.Add(o => o.IS_CANCEL.HasValue && o.IS_CANCEL.Value == MOS.UTILITY.Constant.IS_TRUE);
                    }
                    else
                    {
                        listVHisSeseBillRepayExpression.Add(o => !o.IS_CANCEL.HasValue || o.IS_CANCEL.Value != MOS.UTILITY.Constant.IS_TRUE);
                    }
                }
                if (this.TDL_BILL_ID.HasValue)
                {
                    listVHisSeseBillRepayExpression.Add(o => o.TDL_BILL_ID == this.TDL_BILL_ID.Value);
                }
                if (this.TDL_BILL_IDs != null)
                {
                    listVHisSeseBillRepayExpression.Add(o => this.TDL_BILL_IDs.Contains(o.TDL_BILL_ID));
                }
                if (this.TDL_SERE_SERV_ID.HasValue)
                {
                    listVHisSeseBillRepayExpression.Add(o => o.TDL_SERE_SERV_ID == this.TDL_SERE_SERV_ID.Value);
                }
                if (this.TDL_SERE_SERV_IDs != null)
                {
                    listVHisSeseBillRepayExpression.Add(o => this.TDL_SERE_SERV_IDs.Contains(o.TDL_SERE_SERV_ID));
                }
                if (this.TDL_TREATMENT_ID.HasValue)
                {
                    listVHisSeseBillRepayExpression.Add(o => o.TDL_TREATMENT_ID == this.TDL_TREATMENT_ID.Value);
                }
                if (this.TDL_TREATMENT_IDs != null)
                {
                    listVHisSeseBillRepayExpression.Add(o => this.TDL_TREATMENT_IDs.Contains(o.TDL_TREATMENT_ID));
                }


                search.listVHisSeseBillRepayExpression.AddRange(listVHisSeseBillRepayExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisSeseBillRepayExpression.Clear();
                search.listVHisSeseBillRepayExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
