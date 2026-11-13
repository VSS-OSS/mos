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
    public class HsbaSoVaoVienController : BaseApiController
    {
        [HttpGet]
        [ActionName("Get")]
        [AllowAnonymous]
        public ApiResult Get([FromUri]string sovaovien = null)
        {
            try
            {
                CommonParam CommonParam = new CommonParam();
                HisTreatmentManager mng = new HisTreatmentManager(CommonParam);
                var apiResult = mng.GetHanhChinhSoVaoVien(sovaovien);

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
