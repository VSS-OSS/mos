using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisCareerTitle
{
    partial class HisCareerTitleGet : BusinessBase
    {
        internal HisCareerTitleGet()
            : base()
        {

        }

        internal HisCareerTitleGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_CAREER_TITLE> Get(HisCareerTitleFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCareerTitleDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CAREER_TITLE GetById(long id)
        {
            try
            {
                return GetById(id, new HisCareerTitleFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CAREER_TITLE GetById(long id, HisCareerTitleFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCareerTitleDAO.GetById(id, filter.Query());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CAREER_TITLE GetByCode(string code)
        {
            try
            {
                return GetByCode(code, new HisCareerTitleFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_CAREER_TITLE GetByCode(string code, HisCareerTitleFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisCareerTitleDAO.GetByCode(code, filter.Query());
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
