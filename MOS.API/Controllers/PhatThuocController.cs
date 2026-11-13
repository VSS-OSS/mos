using Inventec.Core;
using MOS.API.Base;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace MOS.API.Controllers
{
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    public class PhatThuocController : BaseApiController
    {
        // GET /api/phat-thuoc/benh-nhan?mabn={mabn}
        [HttpGet]
        [ActionName("benh-nhan")]
        [AllowAnonymous]
        public ApiResult BenhNhan([FromUri]string mabn = null, [FromUri]string ngay = null)
        {
            try
            {
                CommonParam CommonParam = new CommonParam();
                HisTreatmentManager mng = new HisTreatmentManager(CommonParam);
                var apiResult = mng.GetPhatThuocBenhNhan(mabn, ngay);

                return new ApiResult(apiResult.Data, this.ActionContext);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                return null;
            }
        }

        // POST /api/phat-thuoc/kiem-tra-trang-thai  body { "maql": [...] }
        [HttpPost]
        [ActionName("kiem-tra-trang-thai")]
        [AllowAnonymous]
        public ApiResult KiemTraTrangThai([FromBody]KiemTraTrangThaiPhatThuocReqSDO req)
        {
            try
            {
                List<string> maqls = req != null ? req.maql : null;
                CommonParam CommonParam = new CommonParam();
                HisTreatmentManager mng = new HisTreatmentManager(CommonParam);
                var apiResult = mng.GetTrangThaiPhatThuoc(maqls);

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
