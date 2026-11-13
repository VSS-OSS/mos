using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentXmlLog
{
    partial class HisTreatmentXmlLogGet : BusinessBase
    {
        internal HisTreatmentXmlLogGet()
            : base()
        {

        }

        internal HisTreatmentXmlLogGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_TREATMENT_XML_LOG> Get(HisTreatmentXmlLogFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentXmlLogDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TREATMENT_XML_LOG GetById(long id)
        {
            try
            {
                return DAOWorker.HisTreatmentXmlLogDAO.GetById(id, new HisTreatmentXmlLogFilterQuery().Query());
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
