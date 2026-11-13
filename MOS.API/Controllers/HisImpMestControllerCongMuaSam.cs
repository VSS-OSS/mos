using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.MANAGER.CongMuaSam;
using MOS.SDO;
using System;
using System.Web.Http;

namespace MOS.API.Controllers
{
    // Tich hop Cong mua sam (vCong 58605): man hinh hoi truoc de khoa nut Sua, Xoa, Huy kem ly do.

    public partial class HisImpMestController : BaseApiController
    {
        [HttpPost]
        [ActionName("CheckCongMuaSam")]
        public ApiResult CheckCongMuaSam(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<CongMuaSamCheckResultSDO> result = new ApiResultObject<CongMuaSamCheckResultSDO>(null);
                if (param != null)
                {
                    CongMuaSamManager mng = new CongMuaSamManager(param.CommonParam);
                    result = mng.CheckImpMest(param.ApiData);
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

    public partial class HisExpMestController : BaseApiController
    {
        [HttpPost]
        [ActionName("CheckCongMuaSam")]
        public ApiResult CheckCongMuaSam(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<CongMuaSamCheckResultSDO> result = new ApiResultObject<CongMuaSamCheckResultSDO>(null);
                if (param != null)
                {
                    CongMuaSamManager mng = new CongMuaSamManager(param.CommonParam);
                    result = mng.CheckExpMest(param.ApiData);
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
