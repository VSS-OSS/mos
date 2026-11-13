using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisSupportRequestCmt;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisSupportRequestCmtController : BaseApiController
    {
        [HttpPost]
        [ActionName("GetView")]
        public ApiResult GetView(ApiParam<HisSupportRequestCmtFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HisSupportRequestCmtViewSDO>> result = new ApiResultObject<List<HisSupportRequestCmtViewSDO>>(null);
                if (param != null)
                {
                    HisSupportRequestCmtManager mng = new HisSupportRequestCmtManager(param.CommonParam);
                    result = mng.GetView(param.ApiData);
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
        [ActionName("Create")]
        public ApiResult Create(ApiParam<HisSupportRequestCmtSDO> param)
        {
            try
            {
                ApiResultObject<HIS_SUPPORT_REQUEST_CMT> result = new ApiResultObject<HIS_SUPPORT_REQUEST_CMT>(null);
                if (param != null)
                {
                    HisSupportRequestCmtManager mng = new HisSupportRequestCmtManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HisSupportRequestCmtSDO> param)
        {
            try
            {
                ApiResultObject<HIS_SUPPORT_REQUEST_CMT> result = new ApiResultObject<HIS_SUPPORT_REQUEST_CMT>(null);
                if (param != null)
                {
                    HisSupportRequestCmtManager mng = new HisSupportRequestCmtManager(param.CommonParam);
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
                    HisSupportRequestCmtManager mng = new HisSupportRequestCmtManager(param.CommonParam);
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
    }
}
