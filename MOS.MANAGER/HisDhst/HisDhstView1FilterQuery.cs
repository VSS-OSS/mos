using MOS.DAO.StagingObject;
using MOS.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MOS.EFMODEL;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using Inventec.Common.Logging;

namespace MOS.MANAGER.HisDhst
{
    public class HisDhstView1FilterQuery: HisDhstView1Filter
    {
        public HisDhstView1FilterQuery()
            : base()
        {

        }

        internal List<System.Linq.Expressions.Expression<Func<V_HIS_DHST_1, bool>>> listVHisDhst1Expression = new List<System.Linq.Expressions.Expression<Func<V_HIS_DHST_1, bool>>>();



        internal HisDhstSO Query()
        {
            HisDhstSO search = new HisDhstSO();
            try
            {
                #region Abstract Base
                if (this.ID.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.ID == this.ID.Value);
                }
                if (this.IDs != null)
                {
                    listVHisDhst1Expression.Add(o => this.IDs.Contains(o.ID));
                }
                if (this.IS_ACTIVE.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.IS_ACTIVE == this.IS_ACTIVE.Value);
                }
                if (this.CREATE_TIME_FROM.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.CREATE_TIME.Value >= this.CREATE_TIME_FROM.Value);
                }
                if (this.CREATE_TIME_TO.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.CREATE_TIME.Value <= this.CREATE_TIME_TO.Value);
                }
                if (this.MODIFY_TIME_FROM.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.MODIFY_TIME.Value >= this.MODIFY_TIME_FROM.Value);
                }
                if (this.MODIFY_TIME_TO.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.MODIFY_TIME.Value <= this.MODIFY_TIME_TO.Value);
                }
                if (!String.IsNullOrEmpty(this.CREATOR))
                {
                    listVHisDhst1Expression.Add(o => o.CREATOR == this.CREATOR);
                }
                if (!String.IsNullOrEmpty(this.MODIFIER))
                {
                    listVHisDhst1Expression.Add(o => o.MODIFIER == this.MODIFIER);
                }
                if (!String.IsNullOrEmpty(this.GROUP_CODE))
                {
                    listVHisDhst1Expression.Add(o => o.GROUP_CODE == this.GROUP_CODE);
                }
                #endregion

                if (this.TREATMENT_ID.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.TREATMENT_ID == this.TREATMENT_ID.Value);
                }

                if (!String.IsNullOrEmpty(this.KEY_WORD))
                {
                    this.KEY_WORD = this.KEY_WORD.ToLower().Trim();
                    listVHisDhst1Expression.Add(o =>
                        o.EXECUTE_LOGINNAME.ToLower().Contains(this.KEY_WORD) ||
                        o.EXECUTE_USERNAME.ToLower().Contains(this.KEY_WORD)
                        );
                }

                if (this.TRACKING_ID.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.TRACKING_ID.HasValue && o.TRACKING_ID.Value == this.TRACKING_ID.Value);
                }
                if (this.TRACKING_IDs != null)
                {
                    listVHisDhst1Expression.Add(o => o.TRACKING_ID.HasValue && this.TRACKING_IDs.Contains(o.TRACKING_ID.Value));
                }
                if (this.TREATMENT_IDs != null)
                {
                    listVHisDhst1Expression.Add(o => this.TREATMENT_IDs.Contains(o.TREATMENT_ID));
                }
                if (this.CARE_ID.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.CARE_ID.HasValue && o.CARE_ID == this.CARE_ID.Value);
                }
                if (this.CARE_IDs != null)
                {
                    listVHisDhst1Expression.Add(o => o.CARE_ID.HasValue && this.CARE_IDs.Contains(o.CARE_ID.Value));
                }
                if (this.DHST_SUM_ID.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.DHST_SUM_ID.HasValue && o.DHST_SUM_ID.Value == this.DHST_SUM_ID.Value);
                }
                if (this.DHST_SUM_IDs != null)
                {
                    listVHisDhst1Expression.Add(o => o.DHST_SUM_ID.HasValue && this.DHST_SUM_IDs.Contains(o.DHST_SUM_ID.Value));
                }
                if (this.EXECUTE_DEPARTMENT_ID.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.EXECUTE_DEPARTMENT_ID.HasValue && o.EXECUTE_DEPARTMENT_ID.Value == this.EXECUTE_DEPARTMENT_ID.Value);
                }
                if (this.EXECUTE_DEPARTMENT_IDs != null)
                {
                    listVHisDhst1Expression.Add(o => o.EXECUTE_DEPARTMENT_ID.HasValue && this.EXECUTE_DEPARTMENT_IDs.Contains(o.EXECUTE_DEPARTMENT_ID.Value));
                }
                if (this.EXECUTE_ROOM_ID.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.EXECUTE_ROOM_ID.HasValue && o.EXECUTE_ROOM_ID.Value == this.EXECUTE_ROOM_ID.Value);
                }
                if (this.EXECUTE_ROOM_IDs != null)
                {
                    listVHisDhst1Expression.Add(o => o.EXECUTE_ROOM_ID.HasValue && this.EXECUTE_ROOM_IDs.Contains(o.EXECUTE_ROOM_ID.Value));
                }

                if (this.EXECUTE_TIME_FROM.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.EXECUTE_TIME.HasValue && o.EXECUTE_TIME.Value >= this.EXECUTE_TIME_FROM.Value);
                }
                if (this.EXECUTE_TIME_TO.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.EXECUTE_TIME.HasValue && o.EXECUTE_TIME.Value <= this.EXECUTE_TIME_TO.Value);
                }
                if (this.HAS_CARE_ID.HasValue)
                {
                    if (this.HAS_CARE_ID.Value)
                    {
                        listVHisDhst1Expression.Add(o => o.CARE_ID.HasValue);
                    }
                    else
                    {
                        listVHisDhst1Expression.Add(o => !o.CARE_ID.HasValue);
                    }
                }
                if (this.HAS_TRACKING_ID.HasValue)
                {
                    if (this.HAS_TRACKING_ID.Value)
                    {
                        listVHisDhst1Expression.Add(o => o.TRACKING_ID.HasValue);
                    }
                    else
                    {
                        listVHisDhst1Expression.Add(o => !o.TRACKING_ID.HasValue);
                    }
                }
                if (this.HAS_CARE_OR_TRACKING_ID.HasValue)
                {
                    if (this.HAS_CARE_OR_TRACKING_ID.Value)
                    {
                        listVHisDhst1Expression.Add(o => o.CARE_ID.HasValue || o.TRACKING_ID.HasValue);
                    }
                    else
                    {
                        listVHisDhst1Expression.Add(o => !o.CARE_ID.HasValue && !o.TRACKING_ID.HasValue);
                    }
                }
                if (this.RECORD_TYPE_BELONGs != null && this.RECORD_TYPE_BELONGs.Count > 0)
                {
                    var searchPredicate = PredicateBuilder.False<V_HIS_DHST_1>();

                    foreach (RecordTypeBelong t in this.RECORD_TYPE_BELONGs)
                    {
                        if (t == RecordTypeBelong.CARE)
                        {
                            searchPredicate =
                              searchPredicate.Or(o => o.CARE_ID.HasValue);
                        }
                        else if (t == RecordTypeBelong.TRACKING)
                        {
                            searchPredicate =
                              searchPredicate.Or(o => o.TRACKING_ID.HasValue);
                        }
                    }

                    search.listVHisDhst1Expression.Add(searchPredicate);
                }
                if (this.VACCINATION_EXAM_ID.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.VACCINATION_EXAM_ID.HasValue && o.VACCINATION_EXAM_ID.Value == this.VACCINATION_EXAM_ID.Value);
                }
                if (this.VACCINATION_EXAM_IDs != null)
                {
                    listVHisDhst1Expression.Add(o => o.VACCINATION_EXAM_ID.HasValue && this.VACCINATION_EXAM_IDs.Contains(o.VACCINATION_EXAM_ID.Value));
                }

                if (this.HAS_HEIGHT_OR_WEIGHT.HasValue)
                {
                    if (this.HAS_HEIGHT_OR_WEIGHT.Value)
                    {
                        listVHisDhst1Expression.Add(o => o.HEIGHT.HasValue || o.WEIGHT.HasValue);
                    }
                    else
                    {
                        listVHisDhst1Expression.Add(o => !o.HEIGHT.HasValue && !o.WEIGHT.HasValue);
                    }
                }

                if (this.PATIENT_ID.HasValue)
                {
                    listVHisDhst1Expression.Add(o => o.PATIENT_ID.HasValue && o.PATIENT_ID.Value == this.PATIENT_ID.Value);
                }

                #region bo sung dieu kien loc mac dinh tranh cao tai he thong
                if (!ExpressionPropertySuffixChecker.AnyExpressionHasSuffix(listVHisDhst1Expression) && !ExpressionPropertySuffixChecker.AnyExpressionHasSuffix(search.listVHisDhst1Expression))
                {
                    listVHisDhst1Expression.Add(o => o.ID == NEGATIVE_ID);
                }
                #endregion
                search.listVHisDhst1Expression.AddRange(listVHisDhst1Expression);
                search.OrderField = ORDER_FIELD;
                search.OrderDirection = ORDER_DIRECTION;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                search.listVHisDhst1Expression.Clear();
                listVHisDhst1Expression.Add(o => o.ID == NEGATIVE_ID);
            }
            return search;
        }
    }
}
