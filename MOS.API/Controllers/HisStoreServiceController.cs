using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.Filter;
using MOS.MANAGER.HisStoreService;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;

namespace MOS.API.Controllers
{
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    public class HisStoreServiceController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisStoreServiceReportFilter>), "param")]
        [ActionName("ReportGet")]
        public ApiResult ReportGet(ApiParam<HisStoreServiceReportFilter> param)
        {
            try
            {
                ApiResultObject<List<HisStoreServiceReportSDO>> result = new ApiResultObject<List<HisStoreServiceReportSDO>>(null);
                if (param != null)
                {
                    HisStoreServiceManager mng = new HisStoreServiceManager(param.CommonParam);
                    result = mng.ReportGet(param.ApiData);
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
        [ActionName("ReportCategoryGet")]
        public ApiResult ReportCategoryGet()
        {
            try
            {
                ApiResultObject<List<HisStoreServiceReportCategorySDO>> result = new ApiResultObject<List<HisStoreServiceReportCategorySDO>>(null);
                HisStoreServiceManager mng = new HisStoreServiceManager();
                result = mng.ReportCategoryGet();
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<string>), "param")]
        [ActionName("ReportGetDetail")]
        public ApiResult ReportGetDetail(ApiParam<string> param)
        {
            try
            {
                ApiResultObject<HisStoreServiceReportDetailSDO> result = new ApiResultObject<HisStoreServiceReportDetailSDO>(null);
                if (param != null)
                {
                    HisStoreServiceManager mng = new HisStoreServiceManager(param.CommonParam);
                    result = mng.ReportGetDetail(param.ApiData);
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
        [ActionName("ReportDownload")]
        public ApiResult ReportDownload(ApiParam<HisStoreServiceReportBuyInputSDO> param)
        {
            try
            {
                ApiResultObject<HisStoreServiceReportBuySDO> result = new ApiResultObject<HisStoreServiceReportBuySDO>(null);
                if (param != null)
                {
                    HisStoreServiceManager mng = new HisStoreServiceManager(param.CommonParam);
                    result = mng.ReportDownload(param.ApiData);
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
        [ActionName("ReportReview")]
        public ApiResult ReportReview(ApiParam<ReportReviewInputSDO> param)
        {
            try
            {
                ApiResultObject<ReportReviewResultSDO> result = new ApiResultObject<ReportReviewResultSDO>(null);
                if (param != null)
                {
                    HisStoreServiceManager mng = new HisStoreServiceManager(param.CommonParam);
                    result = mng.ReportReview(param.ApiData);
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
        [ActionName("ReportComment")]
        public ApiResult ReportComment(ApiParam<ReportCommentInputSDO> param)
        {
            try
            {
                ApiResultObject<ReportCommentResultSDO> result = new ApiResultObject<ReportCommentResultSDO>(null);
                if (param != null)
                {
                    HisStoreServiceManager mng = new HisStoreServiceManager(param.CommonParam);
                    result = mng.ReportComment(param.ApiData);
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
        [ActionName("ReportCommentLike")]
        public ApiResult ReportCommentLike(ApiParam<ReportCommentLikeInputSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisStoreServiceManager mng = new HisStoreServiceManager(param.CommonParam);
                    result = mng.ReportCommentLike(param.ApiData);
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
        [ApiParamFilter(typeof(ApiParam<ReportCommentGetPagingFilter>), "param")]
        [ActionName("ReportCommentGetPaging")]
        public ApiResult ReportGet(ApiParam<ReportCommentGetPagingFilter> param)
        {
            try
            {
                ApiResultObject<List<ReportCommentGetPagingResultSDO>> result = new ApiResultObject<List<ReportCommentGetPagingResultSDO>>(null);
                if (param != null)
                {
                    HisStoreServiceManager mng = new HisStoreServiceManager(param.CommonParam);
                    result = mng.ReportCommentGetPaging(param.ApiData);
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