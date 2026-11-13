using Inventec.Core;
using MOS.API.Base;
using MOS.MANAGER.HisTreatment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace MOS.API.Controllers
{
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    public class BenhNhanController : BaseApiController
    {
        // GET /api/benh-nhan/hanh-chanh?mabn={mabn}
        [HttpGet]
        [ActionName("hanh-chanh")]
        [AllowAnonymous]
        public ApiResult HanhChanh([FromUri]string mabn = null)
        {
            try
            {
                CommonParam CommonParam = new CommonParam();
                HisTreatmentManager mng = new HisTreatmentManager(CommonParam);
                var apiResult = mng.GetHanhChanhBenhNhan(mabn);

                return new ApiResult(apiResult.Data, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }
    }
}
