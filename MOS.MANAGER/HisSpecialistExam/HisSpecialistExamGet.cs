using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSpecialistExam
{
    partial class HisSpecialistExamGet : BusinessBase
    {
        internal HisSpecialistExamGet()
            : base()
        {

        }

        internal HisSpecialistExamGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_SPECIALIST_EXAM> Get(HisSpecialistExamFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSpecialistExamDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SPECIALIST_EXAM GetById(long id)
        {
            try
            {
                return GetById(id, new HisSpecialistExamFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_SPECIALIST_EXAM GetById(long id, HisSpecialistExamFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisSpecialistExamDAO.GetById(id, filter.Query());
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
