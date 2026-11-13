using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisMachineInspection
{
    public class HisMachineInspectionViewFilterQuery : HisMachineInspectionViewFilter
    {
        public HisMachineInspectionViewFilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_MACHINE_INSPECTION, bool>>> listVHisMachineInspectionExpression = new List<System.Linq.Expressions.Expression<Func<V_HIS_MACHINE_INSPECTION, bool>>>();

        

        internal HisMachineInspectionSO Query()
        {
            HisMachineInspectionSO search = new HisMachineInspectionSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisMachineInspectionExpression.Add(o => o.ID == this.ID.Value);
                }
				if (this.IDs != null)
                {
                    listVHisMachineInspectionExpression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisMachineInspectionExpression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisMachineInspectionExpression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisMachineInspectionExpression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisMachineInspectionExpression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisMachineInspectionExpression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisMachineInspectionExpression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisMachineInspectionExpression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisMachineInspectionExpression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.MACHINE_ID.HasValue)
                {
                    listVHisMachineInspectionExpression.Add(o => o.MACHINE_ID == this.MACHINE_ID.Value);
                }
                if (!String.IsNullOrEmpty(this.MACHINE_CODE))
                {
                    listVHisMachineInspectionExpression.Add(o => o.MACHINE_CODE == this.MACHINE_CODE);
                }

                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listVHisMachineInspectionExpression.Add(o => o.CERT_NUMBER.ToLower().Contains(this.KEY_WORD)
                        || o.INSPECTION_ORG.ToLower().Contains(this.KEY_WORD)
                        || o.CREATOR.ToLower().Contains(this.KEY_WORD)
                        || o.MODIFIER.ToLower().Contains(this.KEY_WORD)
                        || o.MACHINE_CODE.ToLower().Contains(this.KEY_WORD)
                        || o.MACHINE_NAME.ToLower().Contains(this.KEY_WORD));
                }
                search.listVHisMachineInspectionExpression.AddRange(listVHisMachineInspectionExpression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisMachineInspectionExpression.Clear();
                search.listVHisMachineInspectionExpression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
