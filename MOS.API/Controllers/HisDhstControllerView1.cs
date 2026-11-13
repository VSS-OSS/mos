using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisDhst;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisDhstController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisDhstView1FilterQuery>), "param")]
        [ActionName("GetView1")]
        public ApiResult GetView1(ApiParam<HisDhstView1FilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_DHST_1>> result = new ApiResultObject<List<V_HIS_DHST_1>>(null);
                if (param != null)
                {
                    HisDhstManager mng = new HisDhstManager(param.CommonParam);
                    result = mng.GetView1(param.ApiData);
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
        [ActionName("GetLastByPatient")]
        public ApiResult GetLastByPatient(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<V_HIS_DHST_1> result = new ApiResultObject<V_HIS_DHST_1>();
                if (param != null)
                {
                    HisDhstManager mng = new HisDhstManager(param.CommonParam);
                    result = mng.GetLastByPatient(param.ApiData);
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