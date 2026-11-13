using MOS.DAO.Base;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using Inventec.Common.Logging;
using Inventec.Core;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.DAO.HisHealthVaccination
{
    partial class HisHealthVaccinationGet : EntityBase
    {
        public List<HIS_HEALTH_VACCINATION> Get(HisHealthVaccinationSO search, CommonParam param)
        {
            List<HIS_HEALTH_VACCINATION> list = new List<HIS_HEALTH_VACCINATION>();
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                if (valid)
                {
                    using (var ctx = new AppContext())
                    {
                        var query = ctx.HIS_HEALTH_VACCINATION.AsNoTracking().AsQueryable();
                        if (search.listHisHealthVaccinationExpression != null && search.listHisHealthVaccinationExpression.Count > 0)
                        {
                            foreach (var item in search.listHisHealthVaccinationExpression)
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

        public HIS_HEALTH_VACCINATION GetById(long id, HisHealthVaccinationSO search)
        {
            HIS_HEALTH_VACCINATION result = null;
            try
            {
                if (IsGreaterThanZero(id))
                {
                    using (var ctx = new AppContext())
                    {
                        result = ctx.HIS_HEALTH_VACCINATION.AsQueryable().Where(p => p.ID == id).SingleOrDefault();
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
