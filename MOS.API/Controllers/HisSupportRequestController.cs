using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisSupportRequest;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisSupportRequestController : BaseApiController
    {
        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<HisSupportRequestSDO> param)
        {
            try
            {
                ApiResultObject<HIS_SUPPORT_REQUEST> result = new ApiResultObject<HIS_SUPPORT_REQUEST>(null);
                if (param != null)
                {
                    HisSupportRequestManager mng = new HisSupportRequestManager(param.CommonParam);
                    result = mng.Create(param.ApiData);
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
        [ActionName("Update")]
        public ApiResult Update(ApiParam<HisSupportRequestUpdateSDO> param)
        {
            try
            {
                ApiResultObject<HIS_SUPPORT_REQUEST> result = new ApiResultObject<HIS_SUPPORT_REQUEST>(null);
                if (param != null)
                {
                    HisSupportRequestManager mng = new HisSupportRequestManager(param.CommonParam);
                    result = mng.Update(param.ApiData);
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
        [ActionName("Delete")]
        public ApiResult Delete(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisSupportRequestManager mng = new HisSupportRequestManager(param.CommonParam);
                    result = mng.Delete(param.ApiData);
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
        [ActionName("Receive")]
        public ApiResult Receive(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<HIS_SUPPORT_REQUEST> result = new ApiResultObject<HIS_SUPPORT_REQUEST>(null);
                if (param != null)
                {
                    HisSupportRequestManager mng = new HisSupportRequestManager(param.CommonParam);
                    result = mng.Receive(param.ApiData);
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
        [ActionName("Finish")]
        public ApiResult Finish(ApiParam<HisSupportRequestFinishSDO> param)
        {
            try
            {
                ApiResultObject<HIS_SUPPORT_REQUEST> result = new ApiResultObject<HIS_SUPPORT_REQUEST>(null);
                if (param != null)
                {
                    HisSupportRequestManager mng = new HisSupportRequestManager(param.CommonParam);
                    result = mng.Finish(param.ApiData);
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
        [ActionName("Forward")]
        public ApiResult Forward(ApiParam<HisSupportRequestForwardSDO> param)
        {
            try
            {
                ApiResultObject<HIS_SUPPORT_REQUEST> result = new ApiResultObject<HIS_SUPPORT_REQUEST>(null);
                if (param != null)
                {
                    HisSupportRequestManager mng = new HisSupportRequestManager(param.CommonParam);
                    result = mng.Forward(param.ApiData);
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
        [ActionName("Transfer")]
        public ApiResult Transfer(ApiParam<HisSupportRequestTransferSDO> param)
        {
            try
            {
                ApiResultObject<HIS_SUPPORT_REQUEST> result = new ApiResultObject<HIS_SUPPORT_REQUEST>(null);
                if (param != null)
                {
                    HisSupportRequestManager mng = new HisSupportRequestManager(param.CommonParam);
                    result = mng.Transfer(param.ApiData);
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
