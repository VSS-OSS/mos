using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisSupportRequestFile;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisSupportRequestFileController : BaseApiController
    {
        /// <summary>
        /// Danh sach tep dinh kem cua 1 yeu cau (bat buoc SUPPORT_REQUEST_ID), chi nguoi tao yeu cau hoac quan tri xem duoc
        /// </summary>
        [HttpPost]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisSupportRequestFileFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_SUPPORT_REQUEST_FILE>> result = new ApiResultObject<List<HIS_SUPPORT_REQUEST_FILE>>(null);
                if (param != null)
                {
                    HisSupportRequestFileManager mng = new HisSupportRequestFileManager(param.CommonParam);
                    result = mng.Get(param.ApiData);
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
