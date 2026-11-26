using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatmentOutPaper
{
    partial class HisTreatmentOutPaperDelete : BusinessBase
    {
        internal HisTreatmentOutPaperDelete()
            : base()
        {

        }

        internal HisTreatmentOutPaperDelete(CommonParam paramDelete)
            : base(paramDelete)
        {

        }

        internal bool Delete(HIS_TREATMENT_OUT_PAPER data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTreatmentOutPaperCheck checker = new HisTreatmentOutPaperCheck(param);
                valid = valid && IsNotNull(data);
                HIS_TREATMENT_OUT_PAPER raw = null;
                valid = valid && checker.VerifyId(data.ID, ref raw);
                valid = valid && checker.IsUnLock(raw);
                if (valid)
                {
                    result = DAOWorker.HisTreatmentOutPaperDAO.Delete(data);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool DeleteList(List<HIS_TREATMENT_OUT_PAPER> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisTreatmentOutPaperCheck checker = new HisTreatmentOutPaperCheck(param);
                List<HIS_TREATMENT_OUT_PAPER> listRaw = new List<HIS_TREATMENT_OUT_PAPER>();
                List<long> listId = listData.Select(o => o.ID).ToList();
                valid = valid && checker.VerifyIds(listId, listRaw);
                valid = valid && checker.IsUnLock(listRaw);
                if (valid)
                {
                    result = DAOWorker.HisTreatmentOutPaperDAO.DeleteList(listData);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }
    }
}
