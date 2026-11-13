using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisTreatmentXmlLog
{
    /// <summary>
    /// vCong60263: Nhat ky gui XML (HIS_TREATMENT_XML_LOG).
    /// So ghi them - moi lan gui cua moi ho so la mot dong, khong ghi de.
    /// </summary>
    public partial class HisTreatmentXmlLogManager : BusinessBase
    {
        public HisTreatmentXmlLogManager()
            : base()
        {

        }

        public HisTreatmentXmlLogManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<List<HIS_TREATMENT_XML_LOG>> Get(HisTreatmentXmlLogFilterQuery filter)
        {
            ApiResultObject<List<HIS_TREATMENT_XML_LOG>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_TREATMENT_XML_LOG> resultData = null;
                if (valid)
                {
                    resultData = new HisTreatmentXmlLogGet(param).Get(filter);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<long> DeleteExpired()
        {
            ApiResultObject<long> result = new ApiResultObject<long>(0);
            try
            {
                long deleted = new HisTreatmentXmlLogDeleteExpired(param).DeleteExpired();
                result = this.PackSuccess(deleted);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }
    }
}
