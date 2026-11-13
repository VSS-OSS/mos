using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisRegimenTemp
{
    public class HisRegimenTempFilterQuery : HisRegimenTempFilter
    {
        public HisRegimenTempFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<HIS_REGIMEN_TEMP, bool>>> listHisRegimenTempExpression = new List<System.Linq.Expressions.Expression<Func<HIS_REGIMEN_TEMP, bool>>>();



        internal HisRegimenTempSO Query()
        {
            HisRegimenTempSO search = new HisRegimenTempSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listHisRegimenTempExpression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IDs != null)
                {
                    listHisRegimenTempExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listHisRegimenTempExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listHisRegimenTempExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listHisRegimenTempExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listHisRegimenTempExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listHisRegimenTempExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listHisRegimenTempExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listHisRegimenTempExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listHisRegimenTempExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.IS_PUBLIC.HasValue && this.IS_PUBLIC.Value && this.IS_PUBLIC_IN_DEPARTMENT.HasValue && this.IS_PUBLIC_IN_DEPARTMENT.Value && this.DEPARTMENT_ID.HasValue)
                {
                    listHisRegimenTempExpression.Add(o => (o.IS_PUBLIC.HasValue && o.IS_PUBLIC == Constant.IS_TRUE) || (o.DEPARTMENT_ID.HasValue && (o.DEPARTMENT_ID == this.DEPARTMENT_ID.Value) && o.IS_PUBLIC_IN_DEPARTMENT == Constant.IS_TRUE));
                }
                else
                {
                    if (this.IS_PUBLIC.HasValue)
                    {
                        if (this.IS_PUBLIC.Value)
                            listHisRegimenTempExpression.Add(o => o.IS_PUBLIC.HasValue && o.IS_PUBLIC == Constant.IS_TRUE);
                        else
                            listHisRegimenTempExpression.Add(o => !o.IS_PUBLIC.HasValue || o.IS_PUBLIC != Constant.IS_TRUE);
                    }
                    if (this.IS_PUBLIC_IN_DEPARTMENT.HasValue)
                    {
                        if (this.IS_PUBLIC_IN_DEPARTMENT.Value)
                            listHisRegimenTempExpression.Add(o => o.IS_PUBLIC_IN_DEPARTMENT.HasValue && o.IS_PUBLIC_IN_DEPARTMENT == Constant.IS_TRUE);
                        else
                            listHisRegimenTempExpression.Add(o => !o.IS_PUBLIC_IN_DEPARTMENT.HasValue || o.IS_PUBLIC_IN_DEPARTMENT != Constant.IS_TRUE);
                    }
                    if (this.DEPARTMENT_ID.HasValue)
                    {
                        listHisRegimenTempExpression.Add(o => o.DEPARTMENT_ID == this.DEPARTMENT_ID.Value);
                    }
                    if (this.DEPARTMENT_IDs != null)
                    {
                        listHisRegimenTempExpression.Add(o => o.DEPARTMENT_ID.HasValue && this.DEPARTMENT_IDs.Contains(o.DEPARTMENT_ID.Value));
                    }
                }
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.Trim().ToLower();
                    listHisRegimenTempExpression.Add(o =>
                        o.REGIMEN_TEMP_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.REGIMEN_TEMP_NAME.ToLower().Contains(this.KEY_WORD)
                        );
                }

                search.listHisRegimenTempExpression.AddRange(listHisRegimenTempExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listHisRegimenTempExpression.Clear();
                search.listHisRegimenTempExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
