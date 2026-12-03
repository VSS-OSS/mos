using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.MANAGER.HisRoom;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Web.Http;
using System.Web.Http.Description;

namespace MOS.API.Controllers
{
    public partial class HisRoomController : BaseApiController
    {
        /// <summary>
        /// Lấy danh mục phòng (TK-270, cho LABCONN mapping phòng chỉ định)
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ActionName("List")]
        [AllowAnonymous]
        [ResponseType(typeof(ApiResultObject<List<HisRoomTDO>>))]
        public ApiResult List()
        {
            try
            {
                ApiResultObject<List<HisRoomTDO>> result = new ApiResultObject<List<HisRoomTDO>>(null);
                HisRoomManager mng = new HisRoomManager(new CommonParam());
                result = mng.GetTdo();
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