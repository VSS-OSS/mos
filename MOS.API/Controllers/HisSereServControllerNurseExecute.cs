using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisSereServ;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    /// <summary>
    /// PTTK_XXXXX_Thuc_Hien_Y_Lenh_CLS_Man_Hinh_Buong_Benh — dieu duong buong benh danh dau / go dau
    /// "da thuc hien y lenh" cho dich vu can lam sang. Goi tu plugin HIS.Desktop.Plugins.ClsIsExecutedPatient.
    /// </summary>
    public partial class HisSereServController : BaseApiController
    {
        [HttpPost]
        [ActionName("UpdateNurseExecute")]
        public ApiResult UpdateNurseExecute(ApiParam<List<HisSereServNurseExecuteSDO>> param)
        {
            try
            {
                ApiResultObject<List<HIS_SERE_SERV>> result = new ApiResultObject<List<HIS_SERE_SERV>>(null);
                if (param != null && param.ApiData != null)
                {
                    HisSereServManager mng = new HisSereServManager(param.CommonParam);
                    result = mng.UpdateNurseExecute(param.ApiData);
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
