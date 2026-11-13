using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisKskRelation
{
    partial class HisKskRelationGet : EntityBase
    {
        public List<HIS_KSK_RELATION> Get(HisKskRelationSO search, CommonParam param)
        {
            List<HIS_KSK_RELATION> list = new List<HIS_KSK_RELATION>();
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_KSK_RELATION.AsNoTracking().AsQueryable();
                        if (search.listHisKskRelationExpression != null && search.listHisKskRelationExpression.Count > 0)
                        {
                            foreach (var item in search.listHisKskRelationExpression)
                            {
                                query = query.Where(item);
                            }
                        }

                        if (!string.IsNullOrWhiteSpace(search.OrderField) && !string.IsNullOrWhiteSpace(search.OrderDirection))
                        {
                            list = query.OrderByProperty(search.OrderField, search.OrderDirection).ToList();
                        }
                        else
                        {
                            list = query.ToList();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logging(Inventec.Common.Logging.LogUtil.TraceData(Inventec.Common.Logging.LogUtil.GetMemberName(() => search), search), LogType.Error);
                LogSystem.Error(ex);
                list.Clear();
            }
            return list;
        }

        public HIS_KSK_RELATION GetById(long id, HisKskRelationSO search)
        {
            HIS_KSK_RELATION result = null;
            try
            {
                if (IsGreaterThanZero(id))
                {
                    using (var ctx = new AppContext())
                    {
                        result = ctx.HIS_KSK_RELATION.AsQueryable().Where(p => p.ID == id).SingleOrDefault();
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }
    }
}
