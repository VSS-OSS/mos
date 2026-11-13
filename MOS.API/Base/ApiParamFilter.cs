using Inventec.Common.Logging;
using MOS.API.Base.FilterGuard;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Text;
using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace MOS.API.Base
{
    public class ApiParamFilter : ActionFilterAttribute
    {
        Type _type;
        string _queryStringKey;
        string _paramKey;
        public ApiParamFilter(Type type, string queryStringKey)
        {
            _type = type;
            _queryStringKey = queryStringKey;
        }

        public ApiParamFilter(Type type, string queryStringKey,string paramKey)
        {
            _type = type;
            _queryStringKey = queryStringKey;
            _paramKey = paramKey;
        }
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            try
            {
                LogSystem.Debug(string.Format("User: {0}, Controller: {1}, Action: {2}", Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName(), actionContext.ControllerContext.ControllerDescriptor.ControllerName, actionContext.ActionDescriptor.ActionName));
                var json = HttpUtility.ParseQueryString(actionContext.Request.RequestUri.Query)[_queryStringKey];
                if (json != null)
                {
                    json = json.Replace(' ', '+');
                    json = Encoding.UTF8.GetString(Convert.FromBase64String(json));
                    LogSystem.Debug(string.Format("Input: {0}", json));
                    JsonSerializerSettings setting = new JsonSerializerSettings { Error = HandleDeserializationError };
                    string argumentKey = !String.IsNullOrEmpty(_paramKey) ? _paramKey : _queryStringKey;
                    object apiParam = JsonConvert.DeserializeObject(json, _type, setting);
                    actionContext.ActionArguments[argumentKey] = apiParam;

                    //Bat buoc cac api GET cua bang nghiep vu phai co dieu kien loc: filter rong
                    //dong nghia voi quet toan bang. Xem MOS.API\Base\FilterGuard\GetFilterGuard.cs
                    //va App_Data\GetFilterGuard.json.
                    GuardResult guard = GetFilterGuard.Inspect(
                        apiParam,
                        actionContext.ControllerContext.ControllerDescriptor.ControllerName,
                        actionContext.ActionDescriptor.ActionName);
                    if (guard != null)
                    {
                        actionContext.Request.Properties[GetFilterGuard.RequestPropertyKey] = guard;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw ex;
            }
        }

        public static void HandleDeserializationError(object sender, ErrorEventArgs errorArgs)
        {
            errorArgs.ErrorContext.Handled = true;
        }
    }
}