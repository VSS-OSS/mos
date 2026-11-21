using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisAppointment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Http;
using System.Net.Http;
using System.Linq;
using System.Net;

namespace MOS.API.Controllers
{
    public partial class HisAppointmentController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisAppointmentFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisAppointmentFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_APPOINTMENT>> result = new ApiResultObject<List<HIS_APPOINTMENT>>(null);
                if (param != null)
                {
                    HisAppointmentManager mng = new HisAppointmentManager(param.CommonParam);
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

        [HttpPost]
        [ActionName("Create")]
        public ApiResult Create(ApiParam<HIS_APPOINTMENT> param)
        {
            try
            {
                ApiResultObject<HIS_APPOINTMENT> result = new ApiResultObject<HIS_APPOINTMENT>(null);
                if (param != null)
                {
                    HisAppointmentManager mng = new HisAppointmentManager(param.CommonParam);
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
        public ApiResult Update(ApiParam<HIS_APPOINTMENT> param)
        {
            try
            {
                ApiResultObject<HIS_APPOINTMENT> result = new ApiResultObject<HIS_APPOINTMENT>(null);
                if (param != null)
                {
                    HisAppointmentManager mng = new HisAppointmentManager(param.CommonParam);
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
                    HisAppointmentManager mng = new HisAppointmentManager(param.CommonParam);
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

        [HttpPost]
        [ActionName("ChangeLock")]
        public ApiResult ChangeLock(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<HIS_APPOINTMENT> result = new ApiResultObject<HIS_APPOINTMENT>(null);
                if (param != null && param.ApiData != null)
                {
                    HisAppointmentManager mng = new HisAppointmentManager(param.CommonParam);
                    result = mng.ChangeLock(param.ApiData);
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
        [ActionName("Lock")]
        public ApiResult Lock(ApiParam<long> param)
        {
            ApiResultObject<HIS_APPOINTMENT> result = null;
            if (param != null && param.ApiData != null)
            {
                HisAppointmentManager mng = new HisAppointmentManager(param.CommonParam);
                result = mng.Lock(param.ApiData);
            }
            return new ApiResult(result, this.ActionContext);
        }

        private static string apiKey = ConfigurationManager.AppSettings["MOS.MANAGER.Appointment.ApiKey"];
        [HttpPost]
        [AllowAnonymous]
        [ActionName("Register")]
        public IHttpActionResult Register(HisAppointmentRegisterSDO data)
        {
            try
            {
                IEnumerable<string> values = base.Request.Headers.GetValues("x-api-key");
                if (!values.Any((string a) => a == apiKey))
                {
                    LogSystem.Warn("ApiKey invalid: " + values.FirstOrDefault());
                    return new ApiForbiddenResult(base.Request, "api key không chính xác");
                }
                ApiResultObject<HisAppointmentRegisterResultSDO> apiResultObject = new ApiResultObject<HisAppointmentRegisterResultSDO>(null);
                HisAppointmentManager hisAppointmentManager = new HisAppointmentManager(new CommonParam());
                apiResultObject = hisAppointmentManager.Register(data);
                return new ApiResult(apiResultObject, base.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpPost]
        [ActionName("Process")]
        public ApiResult Process(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<HIS_APPOINTMENT> result = new ApiResultObject<HIS_APPOINTMENT>(null);
                if (param != null && param.ApiData != null)
                {
                    HisAppointmentManager mng = new HisAppointmentManager(param.CommonParam);
                    result = mng.Process(param.ApiData);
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
        public ApiResult Cancel(ApiParam<AppointmentCancelSDO> param)
        {
            try
            {
                ApiResultObject<HIS_APPOINTMENT> result = new ApiResultObject<HIS_APPOINTMENT>(null);
                if (param != null && param.ApiData != null)
                {
                    HisAppointmentManager mng = new HisAppointmentManager(param.CommonParam);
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

        [HttpPost]
        [ActionName("Undo")]
        public ApiResult Undo(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<HIS_APPOINTMENT> result = new ApiResultObject<HIS_APPOINTMENT>(null);
                if (param != null && param.ApiData != null)
                {
                    HisAppointmentManager mng = new HisAppointmentManager(param.CommonParam);
                    result = mng.Undo(param.ApiData);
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
