using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisTreatment
{
    partial class HisTreatmentGet : EntityBase
    {
        public List<V_HIS_TREATMENT_FEE> GetFeeView(HisTreatmentSO search, CommonParam param)
        {
            List<V_HIS_TREATMENT_FEE> list = new List<V_HIS_TREATMENT_FEE>();
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                if (valid)
                {
                    using (var ctx = new AppContextView())
                    {
                        var query = ctx.V_HIS_TREATMENT_FEE.AsNoTracking().AsQueryable();
                        if (search.listVHisTreatmentFeeExpression != null && search.listVHisTreatmentFeeExpression.Count > 0)
                        {
                            foreach (var item in search.listVHisTreatmentFeeExpression)
                            {
                                query = query.Where(item);
                            }
                        }
                        
                        
                        //TK-651: chi lay ho so da hoan thanh 100% dich vu ky thuat.
                        //Dat truoc Count() de tong so dong va so trang deu dung.
                        if (search.IS_EXECUTE_SERVICE_DONE.HasValue && search.IS_EXECUTE_SERVICE_DONE.Value
                            && search.EXECUTE_SERVICE_TYPE_IDs != null && search.EXECUTE_SERVICE_TYPE_IDs.Count > 0)
                        {
                            const long SERVICE_REQ_STT_ID__DA_HOAN_THANH = 3;
                            List<long> executeServiceTypeIds = search.EXECUTE_SERVICE_TYPE_IDs;
                            query = query.Where(o => ctx.V_HIS_SERE_SERV_5.Any(s => s.TDL_TREATMENT_ID == o.ID
                                    && executeServiceTypeIds.Contains(s.TDL_SERVICE_TYPE_ID)
                                    && (s.IS_EXPEND == null || s.IS_EXPEND != 1)
                                    && (s.IS_NO_EXECUTE == null || s.IS_NO_EXECUTE != 1)
                                    && s.AMOUNT > 0)
                                && !ctx.V_HIS_SERE_SERV_5.Any(s => s.TDL_TREATMENT_ID == o.ID
                                    && executeServiceTypeIds.Contains(s.TDL_SERVICE_TYPE_ID)
                                    && (s.IS_EXPEND == null || s.IS_EXPEND != 1)
                                    && (s.IS_NO_EXECUTE == null || s.IS_NO_EXECUTE != 1)
                                    && s.AMOUNT > 0
                                    && s.SERVICE_REQ_STT_ID != SERVICE_REQ_STT_ID__DA_HOAN_THANH));
                        }

                        if (!string.IsNullOrWhiteSpace(search.OrderField) && !string.IsNullOrWhiteSpace(search.OrderDirection)) { if (!param.Start.HasValue || !param.Limit.HasValue) { list = query.OrderByProperty(search.OrderField, search.OrderDirection).ToList(); } else { param.Count = (from r in query select r).Count(); query = query.OrderByProperty(search.OrderField, search.OrderDirection); if (param.Count <= param.Limit.Value && param.Start.Value == 0) { list = query.ToList(); } else { list = query.Skip(param.Start.Value).Take(param.Limit.Value).ToList(); } } } else { list = query.ToList(); }
                        
                    }
                }
            }
            catch (Exception ex)
            {
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search) + Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => param), param), LogType.Error);
                LogSystem.Error(ex);
                list.Clear();
            }
            return list;
        }
    }
}
