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
        /// <summary>
        /// Tra cuu danh sach yeu cau ho tro. Phan trang qua CommonParam.Start/Limit, tong so ban ghi o Param.Count va Data.Count
        /// </summary>
        [HttpPost]
        [ActionName("GetView")]
        public ApiResult GetView(ApiParam<HisSupportRequestViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<HisSupportRequestViewResultSDO> result = new ApiResultObject<HisSupportRequestViewResultSDO>(null);
                if (param != null)
                {
                    HisSupportRequestManager mng = new HisSupportRequestManager(param.CommonParam);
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
    }
}
