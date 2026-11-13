using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.EmrIntegrate
{
    public partial class DocumentStatusManager : BusinessBase
    {
        /// <summary>
        /// Doi URL van ban EMR trong HIS_TRACKING / HIS_INFUSION, khong doi trang thai ky.
        /// Success = true khi moi cap deu xu ly khong loi (ke ca cap khong co dong nao can doi).
        /// </summary>
        [Logger]
        public ApiResultObject<List<EmrDocumentUrlChangeResultSDO>> DocumentUrlUpdate(List<EmrDocumentUrlChangeSDO> data)
        {
            ApiResultObject<List<EmrDocumentUrlChangeResultSDO>> result = new ApiResultObject<List<EmrDocumentUrlChangeResultSDO>>(null);

            try
            {
                List<EmrDocumentUrlChangeResultSDO> items = null;
                bool isSuccess = false;
                if (IsNotNull(param))
                {
                    items = new DocumentUrlUpdate(param).Run(data);
                    isSuccess = items != null && items.Count > 0 && items.TrueForAll(o => o.Success);
                }
                result = this.PackResult(items, isSuccess);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }
    }
}
