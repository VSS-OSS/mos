using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.HisServiceReq;
using MOS.SDO;
using MOS.TDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    public partial class HisServiceReqController : BaseApiController
    {
        /// <summary>
        /// Hoi truoc phong xu ly du kien cho cac dich vu dang duoc chon tren man chi dinh.
        /// Chi DOC, khong tao y lenh. Client goi luc bac si tick chon dich vu de hien ngay phong.
        /// Phai gui CA NHOM dich vu trong 1 lan goi, gui le tung dich vu se mat tac dung gom nhom.
        /// </summary>
        [HttpPost]
        [ActionName("GetSuggestRoom")]
        public ApiResult GetSuggestRoom(ApiParam<SuggestRoomSDO> param)
        {
            try
            {
                ApiResultObject<List<SuggestRoomResultSDO>> result = new ApiResultObject<List<SuggestRoomResultSDO>>(null);
                if (param != null)
                {
                    HisServiceReqManager mng = new HisServiceReqManager(param.CommonParam);
                    result = mng.GetSuggestRoom(param.ApiData);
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
        [ActionName("AssignService")]
        public ApiResult AssignService(ApiParam<AssignServiceSDO> param)
        {
            try
            {
                ApiResultObject<HisServiceReqListResultSDO> result = new ApiResultObject<HisServiceReqListResultSDO>(null);
                if (param != null)
                {
                    HisServiceReqManager mng = new HisServiceReqManager(param.CommonParam);
                    result = mng.AssignService(param.ApiData);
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
        [ActionName("AssignServiceByInstructionTimes")]
        public ApiResult AssignServiceByInstructionTimes(ApiParam<AssignServiceSDO> param)
        {
            try
            {
                ApiResultObject<HisServiceReqListResultSDO> result = new ApiResultObject<HisServiceReqListResultSDO>(null);
                if (param != null)
                {
                    HisServiceReqManager mng = new HisServiceReqManager(param.CommonParam);
                    result = mng.AssignServiceByInstructionTimes(param.ApiData);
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
        [ActionName("AssignTestForBlood")]
        public ApiResult AssignTestForBlood(ApiParam<AssignTestForBloodSDO> param)
        {
            try
            {
                ApiResultObject<HisServiceReqListResultSDO> result = new ApiResultObject<HisServiceReqListResultSDO>(null);
                if (param != null)
                {
                    HisServiceReqManager mng = new HisServiceReqManager(param.CommonParam);
                    result = mng.AssignTestForBlood(param.ApiData);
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
        [ActionName("AssignNoneMediService")]
        public ApiResult AssignNoneMediService(ApiParam<HisNoneMediServiceReqSDO> param)
        {
            try
            {
                ApiResultObject<HisNoneMediServiceReqResultSDO> result = new ApiResultObject<HisNoneMediServiceReqResultSDO>(null);
                if (param != null)
                {
                    HisServiceReqManager mng = new HisServiceReqManager(param.CommonParam);
                    result = mng.AssignNoneMediService(param.ApiData);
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
        [ActionName("AssignServiceExternalBlood")]
        public ApiResult AssignServiceExternalBlood(ApiParam<HisServiceExternalBloodSDO> param)
        {
            try
            {
                ApiResultObject<HIS_SERVICE_REQ> result = new ApiResultObject<HIS_SERVICE_REQ>(null);
                if (param != null)
                {
                    HisServiceReqManager mng = new HisServiceReqManager(param.CommonParam);
                    result = mng.AssignServiceExternalBlood(param.ApiData);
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
        //[ApiParamFilter(typeof(ApiParam<long>), "param")]
        [ActionName("AssignServiceLoad")]
        public ApiResult AssignServiceLoad(ApiParam<AssignServiceLoadSDO> param)
        {
            try
            {
                ApiResultObject<AssignServiceLoadResultSDO> result = new ApiResultObject<AssignServiceLoadResultSDO>(null);
                if (param != null)
                {
                    HisServiceReqManager mng = new HisServiceReqManager(param.CommonParam);
                    result = mng.AssignServiceLoad(param.ApiData);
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
