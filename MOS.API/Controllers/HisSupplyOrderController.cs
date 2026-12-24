using Inventec.Core;
using Inventec.Common.Logging;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisSupplyOrder;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    /// <summary>
    /// Don dat hang nha cung cap (quy trinh cung ung). Khong mo Create/Update/ChangeLock sinh san: moi thay doi di qua api nghiep vu
    /// </summary>
    public partial class HisSupplyOrderController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisSupplyOrderViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult GetView(ApiParam<HisSupplyOrderViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_SUPPLY_ORDER>> result = new ApiResultObject<List<V_HIS_SUPPLY_ORDER>>(null);
                if (param != null)
                {
                    HisSupplyOrderManager mng = new HisSupplyOrderManager(param.CommonParam);
                    result = mng.GetView(param.ApiData);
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
        [ActionName("GetBalance")]
        public ApiResult GetBalance(ApiParam<HisSupplyOrderBalanceFilter> param)
        {
            try
            {
                ApiResultObject<List<HisSupplyOrderBalanceSDO>> result = new ApiResultObject<List<HisSupplyOrderBalanceSDO>>(null);
                if (param != null)
                {
                    HisSupplyOrderManager mng = new HisSupplyOrderManager(param.CommonParam);
                    result = mng.GetBalance(param.ApiData);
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
        [ActionName("SaveDraft")]
        public ApiResult SaveDraft(ApiParam<HisSupplyOrderSaveDraftSDO> param)
        {
            try
            {
                ApiResultObject<List<HisSupplyOrderResultSDO>> result = new ApiResultObject<List<HisSupplyOrderResultSDO>>(null);
                if (param != null)
                {
                    HisSupplyOrderManager mng = new HisSupplyOrderManager(param.CommonParam);
                    result = mng.SaveDraft(param.ApiData);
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
        [ActionName("Confirm")]
        public ApiResult Confirm(ApiParam<HisSupplyOrderConfirmSDO> param)
        {
            try
            {
                ApiResultObject<HisSupplyOrderConfirmResultSDO> result = new ApiResultObject<HisSupplyOrderConfirmResultSDO>(null);
                if (param != null)
                {
                    HisSupplyOrderManager mng = new HisSupplyOrderManager(param.CommonParam);
                    result = mng.Confirm(param.ApiData);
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
        public ApiResult Cancel(ApiParam<HisSupplyOrderCancelSDO> param)
        {
            try
            {
                ApiResultObject<HisSupplyOrderResultSDO> result = new ApiResultObject<HisSupplyOrderResultSDO>(null);
                if (param != null)
                {
                    HisSupplyOrderManager mng = new HisSupplyOrderManager(param.CommonParam);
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
        [ActionName("Delete")]
        public ApiResult Delete(ApiParam<HisSupplyOrderVersionSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisSupplyOrderManager mng = new HisSupplyOrderManager(param.CommonParam);
                    result = mng.DeleteDraft(param.ApiData);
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
        [ActionName("SendMail")]
        public ApiResult SendMail(ApiParam<HisSupplyOrderSendMailSDO> param)
        {
            try
            {
                ApiResultObject<HisSupplyOrderResultSDO> result = new ApiResultObject<HisSupplyOrderResultSDO>(null);
                if (param != null)
                {
                    HisSupplyOrderManager mng = new HisSupplyOrderManager(param.CommonParam);
                    result = mng.SendMail(param.ApiData);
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
        [ActionName("GetItemOfStock")]
        public ApiResult GetItemOfStock(ApiParam<HisSupplyOrderItemOfStockFilter> param)
        {
            try
            {
                ApiResultObject<List<HisSupplyOrderItemOfStockSDO>> result = new ApiResultObject<List<HisSupplyOrderItemOfStockSDO>>(null);
                if (param != null)
                {
                    HisSupplyOrderManager mng = new HisSupplyOrderManager(param.CommonParam);
                    result = mng.GetItemOfStock(param.ApiData);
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
        [ActionName("Change")]
        public ApiResult Change(ApiParam<HisSupplyOrderChangeSDO> param)
        {
            try
            {
                ApiResultObject<HisSupplyOrderConfirmResultSDO> result = new ApiResultObject<HisSupplyOrderConfirmResultSDO>(null);
                if (param != null)
                {
                    HisSupplyOrderManager mng = new HisSupplyOrderManager(param.CommonParam);
                    result = mng.Change(param.ApiData);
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
        [ActionName("GetMailSender")]
        public ApiResult GetMailSender(ApiParam<object> param)
        {
            try
            {
                ApiResultObject<HisSupplyOrderMailSenderSDO> result = new ApiResultObject<HisSupplyOrderMailSenderSDO>(null);
                if (param != null)
                {
                    HisSupplyOrderManager mng = new HisSupplyOrderManager(param.CommonParam);
                    result = mng.GetMailSender();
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
        [ActionName("GetMailLog")]
        public ApiResult GetMailLog(ApiParam<HisSupplyOrderMailLogFilter> param)
        {
            try
            {
                ApiResultObject<List<HIS_SUPPLY_ORDER_MAIL>> result = new ApiResultObject<List<HIS_SUPPLY_ORDER_MAIL>>(null);
                if (param != null)
                {
                    HisSupplyOrderManager mng = new HisSupplyOrderManager(param.CommonParam);
                    result = mng.GetMailLog(param.ApiData);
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
