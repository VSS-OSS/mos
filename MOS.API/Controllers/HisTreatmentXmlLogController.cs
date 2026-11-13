using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisTreatmentXmlLog;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    /// <summary>
    /// vCong60263: Nhat ky gui XML 130 len Cong giam dinh BHYT.
    /// </summary>
    public partial class HisTreatmentXmlLogController : BaseApiController
    {
        [HttpPost]
        [ActionName("GetView")]
        public ApiResult GetView(ApiParam<HisTreatmentXmlLogFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT_XML_LOG>> result = new ApiResultObject<List<HIS_TREATMENT_XML_LOG>>(null);
                if (param != null)
                {
                    HisTreatmentXmlLogManager mng = new HisTreatmentXmlLogManager(param.CommonParam);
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

        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisTreatmentXmlLogFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisTreatmentXmlLogFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT_XML_LOG>> result = new ApiResultObject<List<HIS_TREATMENT_XML_LOG>>(null);
                if (param != null)
                {
                    HisTreatmentXmlLogManager mng = new HisTreatmentXmlLogManager(param.CommonParam);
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

        /// <summary>
        /// Don nhat ky qua han theo so ngay luu khai o cau hinh may chu (xoa mem IS_DELETE = 1).
        /// Man Xuat XML 130 goi mot lan moi ngay o luot gui tu dong dau tien.
        /// </summary>
        [HttpPost]
        [ActionName("DeleteExpired")]
        public ApiResult DeleteExpired(ApiParam<object> param)
        {
            try
            {
                ApiResultObject<long> result = new ApiResultObject<long>(0);
                if (param != null)
                {
                    HisTreatmentXmlLogManager mng = new HisTreatmentXmlLogManager(param.CommonParam);
                    result = mng.DeleteExpired();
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
