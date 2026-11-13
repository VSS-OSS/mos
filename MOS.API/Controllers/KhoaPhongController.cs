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
    public class KhoaPhongController : BaseApiController
    {
        // GET /api/khoa-phong/giuong-hiendien
        [HttpGet]
        [ActionName("giuong-hiendien")]
        [AllowAnonymous]
        public ApiResult GiuongHienDien()
        {
            try
            {
                CommonParam CommonParam = new CommonParam();
                HisTreatmentManager mng = new HisTreatmentManager(CommonParam);
                var apiResult = mng.GetGiuongHienDien();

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
