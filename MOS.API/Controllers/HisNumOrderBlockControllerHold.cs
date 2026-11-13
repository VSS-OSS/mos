using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.MANAGER.HisNumOrderBlock;
using MOS.SDO;
using System;
using System.Web.Http;

namespace MOS.API.Controllers
{
    /// <summary>
    /// Giu cho khung gio kham (viec 54282) — dung chung cho HIS, Web, App, Zalo
    /// </summary>
    public partial class HisNumOrderBlockController : BaseApiController
    {
        [HttpPost]
        [ActionName("Hold")]
        public ApiResult Hold(ApiParam<HisNumOrderBlockHoldSDO> param)
        {
            try
            {
                ApiResultObject<HisNumOrderBlockHoldResultSDO> result = new ApiResultObject<HisNumOrderBlockHoldResultSDO>(null);
                if (param != null)
                {
                    HisNumOrderBlockManager mng = new HisNumOrderBlockManager(param.CommonParam);
                    result = mng.Hold(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("Release")]
        public ApiResult Release(ApiParam<HisNumOrderBlockReleaseSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisNumOrderBlockManager mng = new HisNumOrderBlockManager(param.CommonParam);
                    result = mng.Release(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ActionName("GetHoldSetting")]
        public ApiResult GetHoldSetting()
        {
            try
            {
                HisNumOrderBlockManager mng = new HisNumOrderBlockManager(new CommonParam());
                ApiResultObject<HisNumOrderBlockHoldSettingSDO> result = mng.GetHoldSetting();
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
