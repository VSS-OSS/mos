using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentOutPaper
{
    partial class HisTreatmentOutPaperGet : BusinessBase
    {
        internal HisTreatmentOutPaperGet()
            : base()
        {

        }

        internal HisTreatmentOutPaperGet(CommonParam paramGet)
            : base(paramGet)
        {

        }

        internal List<HIS_TREATMENT_OUT_PAPER> Get(HisTreatmentOutPaperFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentOutPaperDAO.Get(filter.Query(), param);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TREATMENT_OUT_PAPER GetById(long id)
        {
            try
            {
                return GetById(id, new HisTreatmentOutPaperFilterQuery());
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TREATMENT_OUT_PAPER GetByTreatmentId(long treatmentId)
        {
            try
            {
                HisTreatmentOutPaperFilterQuery filter = new HisTreatmentOutPaperFilterQuery();
                filter.TREATMENT_ID = treatmentId;
                List<HIS_TREATMENT_OUT_PAPER> data = this.Get(filter);
                return data != null && data.Count > 0 ? data[0] : null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return null;
            }
        }

        internal HIS_TREATMENT_OUT_PAPER GetById(long id, HisTreatmentOutPaperFilterQuery filter)
        {
            try
            {
                return DAOWorker.HisTreatmentOutPaperDAO.GetById(id, filter.Query());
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
