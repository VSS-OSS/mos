using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.MANAGER.EmrIntegrate;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class EmrIntegrateController : BaseApiController
    {
        /// <summary>
        /// Doi URL van ban EMR ma HIS dang luu (HIS_TRACKING, HIS_INFUSION). Khong doi trang thai ky.
        /// Route: POST api/EmrIntegrate/DocumentUrlUpdate
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        [ActionName("DocumentUrlUpdate")]
        public ApiResult DocumentUrlUpdate(ApiParam<List<EmrDocumentUrlChangeSDO>> param)
        {
            try
            {
                ApiResultObject<List<EmrDocumentUrlChangeResultSDO>> result = new ApiResultObject<List<EmrDocumentUrlChangeResultSDO>>(null);
                if (param != null)
                {
                    if (param.CommonParam == null) param.CommonParam = new CommonParam();
                    DocumentStatusManager mng = new DocumentStatusManager(param.CommonParam);
                    result = mng.DocumentUrlUpdate(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }
    }
}
