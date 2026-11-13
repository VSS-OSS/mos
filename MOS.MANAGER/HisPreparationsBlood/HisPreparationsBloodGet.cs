using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisPreparationsBlood
{
    partial class HisPreparationsBloodGet : BusinessBase
    {
        internal HisPreparationsBloodGet()
            : base()
        {

        }

        internal HisPreparationsBloodGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_PREPARATIONS_BLOOD> Get(HisPreparationsBloodFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPreparationsBloodDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PREPARATIONS_BLOOD GetById(long id)
        {
            try
            {
                return GetById(id, new HisPreparationsBloodFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PREPARATIONS_BLOOD GetById(long id, HisPreparationsBloodFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPreparationsBloodDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PREPARATIONS_BLOOD GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisPreparationsBloodFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_PREPARATIONS_BLOOD GetByCode(string code, HisPreparationsBloodFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisPreparationsBloodDAO.GetByCode(code, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }
    }
}
