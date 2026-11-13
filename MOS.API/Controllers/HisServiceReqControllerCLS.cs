using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.MANAGER.HisServiceReq;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisServiceReqController : BaseApiController
    {
        /// <summary>
        /// Lay danh sach dich vu Can lam sang (CLS) phuc vu chuc nang Dieu phoi CLS.
        /// </summary>
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisServiceReqViewFilterQuery>), "param")]
        [ActionName("GetServiceReqCLS")]
        public ApiResult GetServiceReqCLS(ApiParam<HisServiceReqViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HisServiceReqGetServiceReqCLSSDO>> result = new ApiResultObject<List<HisServiceReqGetServiceReqCLSSDO>>(null);
                if (param != null)
                {
                    HisServiceReqManager mng = new HisServiceReqManager(param.CommonParam);
                    result = mng.GetServiceReqCLS(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Cap nhat huong xu ly (dieu phoi CLS) cho y lenh.
        /// </summary>
        [HttpPost]
        [ActionName("UpdateCoordination")]
        public ApiResult UpdateCoordination(ApiParam<HisServiceReqUpdateCoordinationSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisServiceReqManager mng = new HisServiceReqManager(param.CommonParam);
                    result = mng.UpdateCoordination(param.ApiData);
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
