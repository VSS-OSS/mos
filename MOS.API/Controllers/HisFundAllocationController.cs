using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisFundAllocation;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisFundAllocationController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisFundAllocationViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult GetView(ApiParam<HisFundAllocationViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_FUND_ALLOCATION>> result = new ApiResultObject<List<V_HIS_FUND_ALLOCATION>>(null);
                if (param != null)
                {
                    HisFundAllocationManager mng = new HisFundAllocationManager(param.CommonParam);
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

        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<long>), "param")]
        [ActionName("GetDetail")]
        public ApiResult GetDetail(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<HisFundAllocationDetailSDO> result = new ApiResultObject<HisFundAllocationDetailSDO>(null);
                if (param != null)
                {
                    HisFundAllocationManager mng = new HisFundAllocationManager(param.CommonParam);
                    result = mng.GetDetail(param.ApiData);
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
        [ActionName("Save")]
        public ApiResult Save(ApiParam<HisFundAllocationSaveSDO> param)
        {
            try
            {
                ApiResultObject<V_HIS_FUND_ALLOCATION> result = new ApiResultObject<V_HIS_FUND_ALLOCATION>(null);
                if (param != null)
                {
                    HisFundAllocationManager mng = new HisFundAllocationManager(param.CommonParam);
                    result = mng.Save(param.ApiData);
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
        public ApiResult Finish(ApiParam<HisFundAllocationActionSDO> param)
        {
            try
            {
                ApiResultObject<V_HIS_FUND_ALLOCATION> result = new ApiResultObject<V_HIS_FUND_ALLOCATION>(null);
                if (param != null)
                {
                    HisFundAllocationManager mng = new HisFundAllocationManager(param.CommonParam);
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
        [ActionName("Reopen")]
        public ApiResult Reopen(ApiParam<HisFundAllocationActionSDO> param)
        {
            try
            {
                ApiResultObject<V_HIS_FUND_ALLOCATION> result = new ApiResultObject<V_HIS_FUND_ALLOCATION>(null);
                if (param != null)
                {
                    HisFundAllocationManager mng = new HisFundAllocationManager(param.CommonParam);
                    result = mng.Reopen(param.ApiData);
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
        [ActionName("Cancel")]
        public ApiResult Cancel(ApiParam<HisFundAllocationActionSDO> param)
        {
            try
            {
                ApiResultObject<V_HIS_FUND_ALLOCATION> result = new ApiResultObject<V_HIS_FUND_ALLOCATION>(null);
                if (param != null)
                {
                    HisFundAllocationManager mng = new HisFundAllocationManager(param.CommonParam);
                    result = mng.Cancel(param.ApiData);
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
