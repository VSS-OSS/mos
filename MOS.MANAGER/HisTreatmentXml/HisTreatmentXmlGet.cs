using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentXml
{
    partial class HisTreatmentXmlGet : BusinessBase
    {
        internal HisTreatmentXmlGet()
            : base()
        {

        }

        internal HisTreatmentXmlGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_TREATMENT_XML> Get(HisTreatmentXmlFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentXmlDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TREATMENT_XML GetById(long id)
        {
            try
            {
                return GetById(id, new HisTreatmentXmlFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TREATMENT_XML GetById(long id, HisTreatmentXmlFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentXmlDAO.GetById(id, filter.Query());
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
