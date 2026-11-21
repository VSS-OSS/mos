using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisAppointment;
using MOS.SDO;
using System;
using System.Web.Http;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace MOS.API.Controllers
{
    /// <summary>
    /// api/HisAppointment/Approve - Duyet kham lich hen (vCong 62017).
    /// Tach file rieng vi HisAppointmentController.cs dang luu bang ma cu (khong phai UTF-8).
    /// </summary>
    public partial class HisAppointmentController
    {
        [HttpPost]
        [ActionName("Approve")]
        public ApiResult Approve(ApiParam<HisAppointmentApproveSDO> param)
        {
            try
            {
                ApiResultObject<HIS_APPOINTMENT> result = new ApiResultObject<HIS_APPOINTMENT>(null);
                if (param != null && param.ApiData != null)
                {
                    HisAppointmentManager mng = new HisAppointmentManager(param.CommonParam);
                    result = mng.Approve(param.ApiData);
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
