using Inventec.Common.Logging;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentBedRoom
{
    public class HisTreatmentBedRoomView2FilterQuery : HisTreatmentBedRoomView2Filter
    {
        public HisTreatmentBedRoomView2FilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_TREATMENT_BED_ROOM_2, bool>>> listVHisTreatmentBedRoom2Expression = new List<System.Linq.Expressions.Expression<Func<V_HIS_TREATMENT_BED_ROOM_2, bool>>>();

        internal HisTreatmentBedRoomSO Query()
        {
            HisTreatmentBedRoomSO search = new HisTreatmentBedRoomSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IDs != null)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.TREATMENT_ID.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.TREATMENT_ID == this.TREATMENT_ID.Value);
                }
                if (this.TREATMENT_IDs != null)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => this.TREATMENT_IDs.Contains(o.TREATMENT_ID));
                }
                if (this.BED_ROOM_ID.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.BED_ROOM_ID == this.BED_ROOM_ID.Value);
                }
                if (this.BED_ROOM_IDs != null)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => this.BED_ROOM_IDs.Contains(o.BED_ROOM_ID));
                }
                if (this.BED_ID.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.BED_ID.HasValue && o.BED_ID.Value == this.BED_ID.Value);
                }
                if (this.BED_IDs != null)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.BED_ID.HasValue && this.BED_IDs.Contains(o.BED_ID.Value));
                }
                if (this.DEPARTMENT_ID.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.DEPARTMENT_ID == this.DEPARTMENT_ID.Value);
                }
                if (this.DEPARTMENT_IDs != null)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => this.DEPARTMENT_IDs.Contains(o.DEPARTMENT_ID));
                }
                if (this.HOSPITALIZE_DEPARTMENT_ID.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.HOSPITALIZE_DEPARTMENT_ID.HasValue && o.HOSPITALIZE_DEPARTMENT_ID.Value == this.HOSPITALIZE_DEPARTMENT_ID.Value);
                }
                if (this.ADD_TIME_FROM.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.ADD_TIME >= this.ADD_TIME_FROM.Value);
                }
                if (this.ADD_TIME_TO.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.ADD_TIME <= this.ADD_TIME_TO.Value);
                }
                if (this.REMOVE_TIME_FROM.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => !o.REMOVE_TIME.HasValue || o.REMOVE_TIME.Value >= this.REMOVE_TIME_FROM.Value);
                }
                if (this.IN_TIME_FROM.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.IN_TIME >= this.IN_TIME_FROM.Value);
                }
                if (this.IN_TIME_TO.HasValue)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.IN_TIME <= this.IN_TIME_TO.Value);
                }
                if (this.IS_IN_ROOM.HasValue && this.IS_IN_ROOM.Value)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => !o.REMOVE_TIME.HasValue);
                }
                if (this.IS_IN_ROOM.HasValue && !this.IS_IN_ROOM.Value)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.REMOVE_TIME.HasValue);
                }
                if (this.IS_PAUSE.HasValue && this.IS_PAUSE.Value)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.IS_PAUSE.HasValue && o.IS_PAUSE.Value == Constant.IS_TRUE);
                }
                if (this.IS_PAUSE.HasValue && !this.IS_PAUSE.Value)
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => !o.IS_PAUSE.HasValue || o.IS_PAUSE.Value != Constant.IS_TRUE);
                }
                if (this.HAS_CO_TREATMENT_ID.HasValue)
                {
                    if (this.HAS_CO_TREATMENT_ID.Value)
                    {
                        listVHisTreatmentBedRoom2Expression.Add(o => o.CO_TREATMENT_ID.HasValue);
                    }
                    else
                    {
                        listVHisTreatmentBedRoom2Expression.Add(o => !o.CO_TREATMENT_ID.HasValue);
                    }
                }
                if (this.IS_APPROVE_FINISH.HasValue)
                {
                    if (this.IS_APPROVE_FINISH.Value)
                    {
                        listVHisTreatmentBedRoom2Expression.Add(o => o.IS_APPROVE_FINISH.HasValue && o.IS_APPROVE_FINISH.Value == Constant.IS_TRUE);
                    }
                    else
                    {
                        listVHisTreatmentBedRoom2Expression.Add(o => !o.IS_APPROVE_FINISH.HasValue || o.IS_APPROVE_FINISH.Value != Constant.IS_TRUE);
                    }
                }
                if (!String.IsNullOrWhiteSpace(this.TREATMENT_CODE__EXACT))
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.TREATMENT_CODE == this.TREATMENT_CODE__EXACT);
                }
                if (!String.IsNullOrWhiteSpace(this.TDL_PATIENT_CODE__EXACT))
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.TDL_PATIENT_CODE == this.TDL_PATIENT_CODE__EXACT);
                }
                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.Trim().ToLower();
                    listVHisTreatmentBedRoom2Expression.Add(o =>
                        o.BED_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.BED_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.BED_ROOM_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.BED_ROOM_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.TREATMENT_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.TDL_PATIENT_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.TDL_PATIENT_NAME.ToLower().Contains(this.KEY_WORD) ||
                        o.DEPARTMENT_CODE.ToLower().Contains(this.KEY_WORD) ||
                        o.DEPARTMENT_NAME.ToLower().Contains(this.KEY_WORD));
                }
                if (!String.IsNullOrEmpty(this.KEYWORD__PATIENT_NAME__TREATMENT_CODE__BED_NAME__PATIENT_CODE))
                {
                    this.KEYWORD__PATIENT_NAME__TREATMENT_CODE__BED_NAME__PATIENT_CODE = this.KEYWORD__PATIENT_NAME__TREATMENT_CODE__BED_NAME__PATIENT_CODE.Trim().ToLower();
                    listVHisTreatmentBedRoom2Expression.Add(o =>
                        o.BED_NAME.ToLower().Contains(this.KEYWORD__PATIENT_NAME__TREATMENT_CODE__BED_NAME__PATIENT_CODE)
                        || o.TREATMENT_CODE.ToLower().Contains(this.KEYWORD__PATIENT_NAME__TREATMENT_CODE__BED_NAME__PATIENT_CODE)
                        || o.TDL_PATIENT_NAME.ToLower().Contains(this.KEYWORD__PATIENT_NAME__TREATMENT_CODE__BED_NAME__PATIENT_CODE)
                        || o.TDL_PATIENT_CODE.ToLower().Contains(this.KEYWORD__PATIENT_NAME__TREATMENT_CODE__BED_NAME__PATIENT_CODE));
                }

                #region bo sung dieu kien loc mac dinh tranh cao tai he thong
                if (!ExpressionPropertySuffixChecker.AnyExpressionHasSuffix(listVHisTreatmentBedRoom2Expression) && !ExpressionPropertySuffixChecker.AnyExpressionHasSuffix(search.listVHisTreatmentBedRoom2Expression))
                {
                    listVHisTreatmentBedRoom2Expression.Add(o => o.ID == NEGATIVE_ID);
                }
                #endregion
                search.listVHisTreatmentBedRoom2Expression.AddRange(listVHisTreatmentBedRoom2Expression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisTreatmentBedRoom2Expression.Clear();
                search.listVHisTreatmentBedRoom2Expression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
