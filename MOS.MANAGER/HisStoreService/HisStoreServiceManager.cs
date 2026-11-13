using Inventec.Core;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisStoreService
{
    public class HisStoreServiceManager : BusinessBase
    {
         public HisStoreServiceManager()
            : base()
        {

        }

         public HisStoreServiceManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<List<HisStoreServiceReportSDO>> ReportGet(HisStoreServiceReportFilter filter)
        {
            ApiResultObject<List<HisStoreServiceReportSDO>> result = null;

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HisStoreServiceReportSDO> resultData = null;
                if (valid)
                {
                    resultData = new HisStoreServiceGet(param).ReportGet(filter);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<List<HisStoreServiceReportCategorySDO>> ReportCategoryGet()
        {
            ApiResultObject<List<HisStoreServiceReportCategorySDO>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                List<HisStoreServiceReportCategorySDO> resultData = null;
                if (valid)
                {
                    resultData = new HisStoreServiceGet(param).ReportCategoryGet();
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<HisStoreServiceReportDetailSDO> ReportGetDetail(string serviceCode)
        {
            ApiResultObject<HisStoreServiceReportDetailSDO> result = null;

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(serviceCode);
                HisStoreServiceReportDetailSDO resultData = null;
                if (valid)
                {
                    resultData = new HisStoreServiceGet(param).ReportGetDetail(serviceCode);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<HisStoreServiceReportBuySDO> ReportDownload(HisStoreServiceReportBuyInputSDO data)
        {
            ApiResultObject<HisStoreServiceReportBuySDO> result = new ApiResultObject<HisStoreServiceReportBuySDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HisStoreServiceReportBuySDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisStoreServiceReportBuy(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<ReportReviewResultSDO> ReportReview(ReportReviewInputSDO data)
        {
            ApiResultObject<ReportReviewResultSDO> result = new ApiResultObject<ReportReviewResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                ReportReviewResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisStoreServiceReportReview(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<ReportCommentResultSDO> ReportComment(ReportCommentInputSDO data)
        {
            ApiResultObject<ReportCommentResultSDO> result = new ApiResultObject<ReportCommentResultSDO>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                ReportCommentResultSDO resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisStoreServiceReportComment(param).Run(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<bool> ReportCommentLike(ReportCommentLikeInputSDO data)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                bool resultData = false;
                if (valid)
                {
                    resultData = new HisStoreServiceReportCommentLike(param).Run(data);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<List<ReportCommentGetPagingResultSDO>> ReportCommentGetPaging(ReportCommentGetPagingFilter filter)
        {
            ApiResultObject<List<ReportCommentGetPagingResultSDO>> result = null;

            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<ReportCommentGetPagingResultSDO> resultData = null;
                if (valid)
                {
                    resultData = new HisStoreServiceGet(param).ReportCommentGetPaging(filter);
                }
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }

            return result;
        }
    }
}
