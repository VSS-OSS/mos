using Inventec.Core;
using Inventec.Common.Logging;
using MOS.API.Base;
using MOS.MANAGER.HisAnticipate;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    /// <summary>
    /// Quy trinh cung ung: lap / gui duyet / Duoc xac nhan / duyet / khong duyet phieu du tru, so tham khao
    /// </summary>
    public partial class HisAnticipateController : BaseApiController
    {
        [HttpPost]
        [ActionName("SupplySave")]
        public ApiResult SupplySave(ApiParam<HisAnticipateSupplySaveSDO> param)
        {
            try
            {
                ApiResultObject<HisAnticipateSupplyResultSDO> result = new ApiResultObject<HisAnticipateSupplyResultSDO>(null);
                if (param != null)
                {
                    HisAnticipateManager mng = new HisAnticipateManager(param.CommonParam);
                    result = mng.SupplySave(param.ApiData);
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
        [ActionName("SupplySubmit")]
        public ApiResult SupplySubmit(ApiParam<HisAnticipateSupplyActionSDO> param)
        {
            try
            {
                ApiResultObject<HisAnticipateSupplyResultSDO> result = new ApiResultObject<HisAnticipateSupplyResultSDO>(null);
                if (param != null)
                {
                    HisAnticipateManager mng = new HisAnticipateManager(param.CommonParam);
                    result = mng.SupplySubmit(param.ApiData);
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
        [ActionName("SupplyPharmacyConfirm")]
        public ApiResult SupplyPharmacyConfirm(ApiParam<HisAnticipateSupplyActionSDO> param)
        {
            try
            {
                ApiResultObject<HisAnticipateSupplyResultSDO> result = new ApiResultObject<HisAnticipateSupplyResultSDO>(null);
                if (param != null)
                {
                    HisAnticipateManager mng = new HisAnticipateManager(param.CommonParam);
                    result = mng.SupplyPharmacyConfirm(param.ApiData);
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
        [ActionName("SupplyApprove")]
        public ApiResult SupplyApprove(ApiParam<HisAnticipateSupplyApproveSDO> param)
        {
            try
            {
                ApiResultObject<HisAnticipateSupplyResultSDO> result = new ApiResultObject<HisAnticipateSupplyResultSDO>(null);
                if (param != null)
                {
                    HisAnticipateManager mng = new HisAnticipateManager(param.CommonParam);
                    result = mng.SupplyApprove(param.ApiData);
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
        [ActionName("SupplyReturn")]
        public ApiResult SupplyReturn(ApiParam<HisAnticipateSupplyReturnSDO> param)
        {
            try
            {
                ApiResultObject<HisAnticipateSupplyResultSDO> result = new ApiResultObject<HisAnticipateSupplyResultSDO>(null);
                if (param != null)
                {
                    HisAnticipateManager mng = new HisAnticipateManager(param.CommonParam);
                    result = mng.SupplyReturn(param.ApiData);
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
        [ActionName("GetSupplyReference")]
        public ApiResult GetSupplyReference(ApiParam<HisAnticipateSupplyReferenceFilter> param)
        {
            try
            {
                ApiResultObject<List<HisAnticipateSupplyReferenceSDO>> result = new ApiResultObject<List<HisAnticipateSupplyReferenceSDO>>(null);
                if (param != null)
                {
                    HisAnticipateManager mng = new HisAnticipateManager(param.CommonParam);
                    result = mng.GetSupplyReference(param.ApiData);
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
