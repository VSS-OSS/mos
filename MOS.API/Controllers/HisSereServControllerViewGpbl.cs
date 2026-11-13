using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisSereServ;
using MOS.SDO;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisSereServController : BaseApiController
    {
        /// <summary>
        /// Lay danh sach benh nhan cho xu ly Giai phau benh.
        /// Endpoint: api/HisSereServ/GetViewGpbl
        ///
        /// LUU Y KHI GOI: bat buoc truyen it nhat mot dieu kien loc co hau to
        /// ID / IDs / _EXACT / _CODE / _TIME / _DATE / _MONTH, neu khong API se
        /// tra ve RONG ma khong bao loi (co che chong cao tai, xem
        /// MOS.DAO\Base\ExpressionPropertySuffixChecker.cs).
        /// Thuc te man hinh luon truyen TDL_SERVICE_TYPE_ID = 15 (Giai phau benh)
        /// nen luon thoa dieu kien nay.
        /// </summary>
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisSereServViewGpblFilterQuery>), "param")]
        [ActionName("GetViewGpbl")]
        public ApiResult GetViewGpbl(ApiParam<HisSereServViewGpblFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_SERE_SERV_GPBL>> result = null;
                if (param != null)
                {
                    HisSereServManager mng = new HisSereServManager(param.CommonParam);
                    result = mng.GetViewGpbl(param.ApiData);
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
