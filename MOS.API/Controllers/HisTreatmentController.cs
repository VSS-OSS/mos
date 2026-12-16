using Inventec.Common.Logging;
using Inventec.Core;
using MOS.API.Base;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Web.Http;

namespace MOS.API.Controllers
{
    [System.Web.Http.Description.ApiExplorerSettings(IgnoreApi = true)]
    public partial class HisTreatmentController : BaseApiController
    {
        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisTreatmentFilterQuery>), "param")]
        [ActionName("Get")]
        public ApiResult Get(ApiParam<HisTreatmentFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT>> result = new ApiResultObject<List<HIS_TREATMENT>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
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
        [ApiParamFilter(typeof(ApiParam<HisTreatmentViewFilterQuery>), "param")]
        [ActionName("GetView")]
        public ApiResult GetView(ApiParam<HisTreatmentViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_TREATMENT>> result = new ApiResultObject<List<V_HIS_TREATMENT>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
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

        [HttpGet]
        [ApiParamFilter(typeof(ApiParam<HisTreatmentFeeViewFilterQuery>), "param")]
        [ActionName("GetFeeView")]
        public ApiResult GetFeeView(ApiParam<HisTreatmentFeeViewFilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_TREATMENT_FEE>> result = new ApiResultObject<List<V_HIS_TREATMENT_FEE>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.GetFeeView(param.ApiData);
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
        [ApiParamFilter(typeof(ApiParam<HisTreatmentPaylaterFeeFilter>), "param")]
        [ActionName("GetPaylaterFeeStatus")]
        public ApiResult GetPaylaterFeeStatus(ApiParam<HisTreatmentPaylaterFeeFilter> param)
        {
            try
            {
                ApiResultObject<HisTreatmentPaylaterFeeSDO> result = new ApiResultObject<HisTreatmentPaylaterFeeSDO>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.GetPaylaterFeeStatus(param.ApiData);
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
        [ApiParamFilter(typeof(ApiParam<HisTreatmentFeeView1FilterQuery>), "param")]
        [ActionName("GetFeeView1")]
        public ApiResult GetFeeView1(ApiParam<HisTreatmentFeeView1FilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_TREATMENT_FEE_1>> result = new ApiResultObject<List<V_HIS_TREATMENT_FEE_1>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.GetFeeView1(param.ApiData);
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
        [ApiParamFilter(typeof(ApiParam<string>), "param")]
        [ActionName("GetKioskInformation")]
        public ApiResult GetKioskInformation(ApiParam<string> param)
        {
            try
            {
                ApiResultObject<List<KioskInformationSDO>> result = new ApiResultObject<List<KioskInformationSDO>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.GetKioskInformation(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }

        //Chi can truyen vao gia tri id va patient_id
        [HttpPost]
        [ActionName("UpdatePatient")]
        public ApiResult UpdatePatient(ApiParam<HisTreatmentUpdatePatiSDO> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT>> result = new ApiResultObject<List<HIS_TREATMENT>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.ChangePatient(param.ApiData);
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
        [ActionName("UpdateAppointmentInfo")]
        public ApiResult UpdateAppointmentInfo(ApiParam<TreatmentAppointmentInfoSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateAppointmentInfo(param.ApiData);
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
        [ActionName("UpdateExtraEndInfo")]
        public ApiResult UpdateExtraEndInfo(ApiParam<HisTreatmentExtraEndInfoSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateExtraEndInfo(param.ApiData);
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
        [ActionName("UpdateTranPatiInfo")]
        public ApiResult UpdateTranPatiInfo(ApiParam<HisTreatmentTranPatiSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateTranPatiInfo(param.ApiData);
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
        [ActionName("UpdateDeathInfo")]
        public ApiResult UpdateDeathInfo(ApiParam<HIS_TREATMENT> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateDeathInfo(param.ApiData);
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
        [ActionName("UpdateJsonPrintId")]
        public ApiResult UpdateJsonPrintId(ApiParam<HIS_TREATMENT> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateJsonPrintId(param.ApiData);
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
        [ActionName("UpdateJsonForm")]
        public ApiResult UpdateJsonForm(ApiParam<HIS_TREATMENT> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateJsonForm(param.ApiData);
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
        [ActionName("UpdateIncode")]
        public ApiResult UpdateIncode(ApiParam<HIS_TREATMENT> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateIncode(param.ApiData);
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
        [ActionName("UpdateCommonInfo")]
        public ApiResult UpdateCommonInfo(ApiParam<HIS_TREATMENT> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateCommonInfo(param.ApiData);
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
        [ActionName("UpdateCommonInfoSdo")]
        public ApiResult UpdateCommonInfoSdo(ApiParam<HisTreatmentCommonInfoUpdateSDO> param)
        {
            try
            {
                ApiResultObject<HisTreatmentCommonInfoUpdateSDO> result = new ApiResultObject<HisTreatmentCommonInfoUpdateSDO>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateCommonInfo(param.ApiData);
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
        [ActionName("UpdateCompensation")]
        public ApiResult UpdateCompensation(ApiParam<HisTreatmentUpdateCompensationSDO> param)
        {
            try
            {
                ApiResultObject<HisTreatmentUpdateCompensationSDO> result = new ApiResultObject<HisTreatmentUpdateCompensationSDO>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateCompensation(param.ApiData);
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
        [ActionName("UpdateListDataStoreId")]
        public ApiResult UpdateListDataStoreId(ApiParam<List<HIS_TREATMENT>> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT>> result = new ApiResultObject<List<HIS_TREATMENT>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateListDataStoreId(param.ApiData);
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
        [ActionName("UpdateDataStoreId")]
        public ApiResult UpdateDataStoreId(ApiParam<HIS_TREATMENT> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateDataStoreId(param.ApiData);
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
        [ActionName("UpdateEpidemiologyInfo")]
        public ApiResult UpdateEpidemiologyInfo(ApiParam<EpidemiologyInfoSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateEpidemiologyInfo(param.ApiData);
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
        [ActionName("SetChronic")]
        public ApiResult SetChronic(ApiParam<HisTreatmentSetChronicSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.SetChronic(param.ApiData);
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
        [ActionName("Finish")]
        public ApiResult Finish(ApiParam<HisTreatmentFinishSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.Finish(param.ApiData);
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
        [ActionName("SetEndCode")]
        public ApiResult SetEndCode(ApiParam<HisTreatmentSetEndCodeSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.SetEndCode(param.ApiData);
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
        [ActionName("Unfinish")]
        public ApiResult Unfinish(ApiParam<HisTreatmentUnfinishSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.Unfinish(param.ApiData);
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
        [ActionName("RequestUnfinish")]
        public ApiResult RequestUnfinish(ApiParam<HisTreatmentRequestUnfinishSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.RequestUnfinish(param.ApiData);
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
        [ActionName("ConfirmUnfinish")]
        public ApiResult ConfirmUnfinish(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.ConfirmUnfinish(param.ApiData);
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
        [ActionName("UnlockHein")]
        public ApiResult UnlockHein(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UnlockHein(param.ApiData);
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
        [ActionName("LockHein")]
        public ApiResult LockHein(ApiParam<HisTreatmentLockHeinSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.LockHein(param.ApiData);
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
        public ApiResult Delete(ApiParam<HIS_TREATMENT> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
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
        [ActionName("HeinApproval")]
        public ApiResult HeinApproval(ApiParam<HisTreatmentHeinApprovalSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.HeinApproval(param.ApiData);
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
        public ApiResult Lock(ApiParam<HisTreatmentLockSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null && param.ApiData != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.Lock(param.ApiData);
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
        [ActionName("Unlock")]
        public ApiResult Unlock(ApiParam<HisTreatmentLockSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null && param.ApiData != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.Unlock(param.ApiData);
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
        [ActionName("TemporaryLock")]
        public ApiResult TemporaryLock(ApiParam<HisTreatmentTemporaryLockSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null && param.ApiData != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.TemporaryLock(param.ApiData);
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
        [ActionName("CancelTemporaryLock")]
        public ApiResult CancelTemporaryLock(ApiParam<HisTreatmentTemporaryLockSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null && param.ApiData != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.CancelTemporaryLock(param.ApiData);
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
        [ActionName("DeleteTestData")]
        public ApiResult DeleteTestData(ApiParam<HIS_TREATMENT> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.DeleteTestData(param.ApiData);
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
        [ActionName("CheckDataStore")]
        public ApiResult CheckDataStore(ApiParam<List<long>> param)
        {
            try
            {
                ApiResultObject<HisTreatmentCheckDataStoreSDO> result = new ApiResultObject<HisTreatmentCheckDataStoreSDO>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.CheckDataStore(param.ApiData);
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
        [ApiParamFilter(typeof(ApiParam<HisTreatmentFeeView2FilterQuery>), "param")]
        [ActionName("GetFeeView2")]
        public ApiResult GetFeeView2(ApiParam<HisTreatmentFeeView2FilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_TREATMENT_FEE_2>> result = new ApiResultObject<List<V_HIS_TREATMENT_FEE_2>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.GetFeeView2(param.ApiData);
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
        [ActionName("UpdateFundPayTime")]
        public ApiResult UpdateFundPayTime(ApiParam<List<HIS_TREATMENT>> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT>> result = new ApiResultObject<List<HIS_TREATMENT>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateFundPayTime(param.ApiData);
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
        [ActionName("CancelFundPayTime")]
        public ApiResult CancelFundPayTime(ApiParam<List<HIS_TREATMENT>> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT>> result = new ApiResultObject<List<HIS_TREATMENT>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.CancelFundPayTime(param.ApiData);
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
        /// Viec 61363: lay so phieu bang ke cua ho so dieu tri, chua co thi cap.
        /// Goi khi in bang ke tong hop 697 (Mps000512). Tra null neu ho so khong duoc cap so.
        /// </summary>
        [HttpPost]
        [ActionName("IssueExamOrder")]
        public ApiResult IssueExamOrder(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<long?> result = new ApiResultObject<long?>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.IssueExamOrder(param.ApiData);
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
        [ActionName("CheckExistsTreatmentOrder")]
        public ApiResult CheckExistsTreatmentOrder(ApiParam<HisTreatmentOrderSDO> param)
        {
            try
            {
                ApiResultObject<HisTreatmentOrderSDO> result = new ApiResultObject<HisTreatmentOrderSDO>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.CheckExistsTreatmentOrder(param.ApiData);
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
        [ActionName("UpdateFundInfo")]
        public ApiResult UpdateFundInfo(ApiParam<HIS_TREATMENT> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateFundInfo(param.ApiData);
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
        [ActionName("UploadEmr")]
        public ApiResult UploadEmr(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UploadEmr(param.ApiData);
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
        [ActionName("OutOfMediRecord")]
        public ApiResult OutOfMediRecord(ApiParam<HIS_TREATMENT> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.OutOfMediRecord(param.ApiData);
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
        [ActionName("Store")]
        public ApiResult Store(ApiParam<HisTreatmentStoreSDO> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT>> result = new ApiResultObject<List<HIS_TREATMENT>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.Store(param.ApiData);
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
        [ActionName("UpdateXmlResult")]
        public ApiResult UpdateXmlResult(ApiParam<HisTreatmentXmlResultSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateXmlResult(param.ApiData);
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
        [ActionName("UpdateCollinearXmlResult")]
        public ApiResult UpdateCollinearXmlResult(ApiParam<HisTreatmentXmlResultSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateCollinearXmlResult(param.ApiData);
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
        [ActionName("RejectStore")]
        public ApiResult RejectStore(ApiParam<HisTreatmentRejectStoreSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.RejectStore(param.ApiData);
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
        [ActionName("UnrejectStore")]
        public ApiResult UnrejectStore(ApiParam<HisTreatmentRejectStoreSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UnrejectStore(param.ApiData);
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
        [ActionName("HandledRejectStore")]
        public ApiResult HandledRejectStore(ApiParam<HisTreatmentRejectStoreSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.HandledRejectStore(param.ApiData);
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
        [ActionName("SaveRejectStoreDraft")]
        public ApiResult SaveRejectStoreDraft(ApiParam<HisTreatmentRejectStoreDraftSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.SaveRejectStoreDraft(param.ApiData);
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
        [ActionName("ApproveFinish")]
        public ApiResult ApproveFinish(ApiParam<HisTreatmentApproveFinishSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.ApproveFinish(param.ApiData);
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
        /// Day lai dong bo CSDL 4750 thu cong (man hinh quan ly xuat XML)
        /// </summary>
        [HttpPost]
        [ActionName("SyncCsdl4750")]
        public ApiResult SyncCsdl4750(ApiParam<HisTreatmentSyncCsdl4750SDO> param)
        {
            try
            {
                ApiResultObject<List<HisTreatmentCsdl4750StatusSDO>> result = new ApiResultObject<List<HisTreatmentCsdl4750StatusSDO>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.SyncCsdl4750(param.ApiData);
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
        /// Luu ket qua kiem tra loi ho so XML (man hinh Xuat XML 130)
        /// </summary>
        [HttpPost]
        [ActionName("UpdateXmlPrecheckResult")]
        public ApiResult UpdateXmlPrecheckResult(ApiParam<HisTreatmentUpdateXmlPrecheckResultSDO> param)
        {
            try
            {
                ApiResultObject<HisTreatmentXmlPrecheckSaveResultSDO> result = new ApiResultObject<HisTreatmentXmlPrecheckSaveResultSDO>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateXmlPrecheckResult(param.ApiData);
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
        /// Lay ket qua kiem tra da luu cua ho so (man hinh Xuat XML 130)
        /// </summary>
        [HttpPost]
        [ActionName("GetXmlPrecheckDetail")]
        public ApiResult GetXmlPrecheckDetail(ApiParam<HisTreatmentGetXmlPrecheckDetailSDO> param)
        {
            try
            {
                ApiResultObject<List<HisTreatmentXmlPrecheckDetailADO>> result = new ApiResultObject<List<HisTreatmentXmlPrecheckDetailADO>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.GetXmlPrecheckDetail(param.ApiData);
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
        /// Ghi ket qua tu dong xuat XML khi benh nhan vao khoa dieu tri du 48 gio (man hinh Xuat XML 130)
        /// </summary>
        [HttpPost]
        [ActionName("UpdateXml48hResult")]
        public ApiResult UpdateXml48hResult(ApiParam<List<HisTreatmentXml48hResultSDO>> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateXml48hResult(param.ApiData);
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
        /// Ghi ket qua khai bao luu tru len he thong Bo Cong an (man Tiep nhan vao buong, man Danh sach khai bao luu tru)
        /// </summary>
        [HttpPost]
        [ActionName("UpdateKbttResult")]
        public ApiResult UpdateKbttResult(ApiParam<List<HisTreatmentKbttResultSDO>> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateKbttResult(param.ApiData);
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
        [ActionName("UnapproveFinish")]
        public ApiResult UnapproveFinish(ApiParam<HisTreatmentApproveFinishSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UnapproveFinish(param.ApiData);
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
        [ActionName("KskApprove")]
        public ApiResult KskApprove(ApiParam<List<long>> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT>> result = new ApiResultObject<List<HIS_TREATMENT>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.KskApprove(param.ApiData);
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
        [ActionName("KskUnapprove")]
        public ApiResult KskUnapprove(ApiParam<List<long>> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT>> result = new ApiResultObject<List<HIS_TREATMENT>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.KskUnapprove(param.ApiData);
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
        [ActionName("UpdateExportedXml2076")]
        public ApiResult UpdateExportedXml2076(ApiParam<List<long>> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false, false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateExportedXml2076(param.ApiData);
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
        [ActionName("ApprovalStore")]
        public ApiResult ApprovalStore(ApiParam<List<long>> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT>> result = new ApiResultObject<List<HIS_TREATMENT>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.ApprovalStore(param.ApiData);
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
        [ActionName("UnapprovalStore")]
        public ApiResult UnapprovalStore(ApiParam<List<long>> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT>> result = new ApiResultObject<List<HIS_TREATMENT>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UnapprovalStore(param.ApiData);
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
        [ActionName("CheckStore")]
        public ApiResult CheckStore(ApiParam<List<long>> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT>> result = new ApiResultObject<List<HIS_TREATMENT>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.CheckStore(param.ApiData);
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
        [ActionName("UpdateEmrCover")]
        public ApiResult UpdateEmrCover(ApiParam<HisTreatmentEmrCoverSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateEmrCover(param.ApiData);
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
        [ApiParamFilter(typeof(ApiParam<HisTreatmentFeeView3FilterQuery>), "param")]
        [ActionName("GetFeeView3")]
        public ApiResult GetFeeView3(ApiParam<HisTreatmentFeeView3FilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_TREATMENT_FEE_3>> result = new ApiResultObject<List<V_HIS_TREATMENT_FEE_3>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.GetFeeView3(param.ApiData);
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
        [ApiParamFilter(typeof(ApiParam<HisTreatmentFeeView4FilterQuery>), "param")]
        [ActionName("GetFeeView4")]
        public ApiResult GetFeeView4(ApiParam<HisTreatmentFeeView4FilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_TREATMENT_FEE_4>> result = new ApiResultObject<List<V_HIS_TREATMENT_FEE_4>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.GetFeeView4(param.ApiData);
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
        [ApiParamFilter(typeof(ApiParam<HisTreatmentFeeView5FilterQuery>), "param")]
        [ActionName("GetFeeView5")]
        public ApiResult GetFeeView5(ApiParam<HisTreatmentFeeView5FilterQuery> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_TREATMENT_FEE_5>> result = new ApiResultObject<List<V_HIS_TREATMENT_FEE_5>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.GetFeeView5(param.ApiData);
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
        [ActionName("OutOfMediRecordList")]
        public ApiResult OutOfMediRecordList(ApiParam<List<long>> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT>> result = new ApiResultObject<List<HIS_TREATMENT>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.OutOfMediRecordList(param.ApiData);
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
        [ActionName("RecordInspectionApprove")]
        public ApiResult RecordInspectionApprove(ApiParam<List<long>> param)
        {
            try
            {
                ApiResultObject<List<HIS_TREATMENT>> result = new ApiResultObject<List<HIS_TREATMENT>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.RecordInspectionApprove(param.ApiData);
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
        [ActionName("RecordInspectionUnapprove")]
        public ApiResult RecordInspectionUnapprove(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.RecordInspectionUnapprove(param.ApiData);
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
        [ActionName("RecordInspectionUnreject")]
        public ApiResult RecordInspectionUnreject(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.RecordInspectionUnreject(param.ApiData);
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
        [ActionName("RecordInspectionReject")]
        public ApiResult RecordInspectionReject(ApiParam<RecordInspectionRejectSdo> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.RecordInspectionReject(param.ApiData);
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
        [ActionName("SetTranPatiBookInfo")]
        public ApiResult SetTranPatiBookInfo(ApiParam<HisTreatmentSetTranPatiBookSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.SetTranPatiBookInfo(param.ApiData);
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
        [ActionName("ClearTranPatiBookInfo")]
        public ApiResult ClearTranPatiBookInfo(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.ClearTranPatiBookInfo(param.ApiData);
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
        [ActionName("DocumentViewCount")]
        public ApiResult DocumentViewCount(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null && param.ApiData != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.DocumentViewCount(param.ApiData);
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
        [ActionName("TreatmentFinishCheck")]
        public ApiResult TreatmentFinishCheck(ApiParam<HisTreatmentFinishSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.TreatmentFinishCheck(param.ApiData);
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
        [ApiParamFilter(typeof(ApiParam<GetStoreBordereauCodeSDO>), "param")]
        [ActionName("GetNextStoreBordereauCode")]
        public ApiResult GetNextStoreBordereauCode(ApiParam<GetStoreBordereauCodeSDO> param)
        {
            try
            {
                ApiResultObject<StoreBordereauCodeResultSDO> result = new ApiResultObject<StoreBordereauCodeResultSDO>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.GetNextStoreBordereauCode(param.ApiData);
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
        [ActionName("SetStoreBordereauCode")]
        public ApiResult SetStoreBordereauCode(ApiParam<StoreBordereauCodeSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.SetStoreBordereauCode(param.ApiData);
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
        [ActionName("UpdateTuberculosisIssuedInfo")]
        public ApiResult UpdateTuberculosisIssuedInfo(ApiParam<HisTreatmentTuberculosisIssuedInfoSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateTuberculosisIssuedInfo(param.ApiData);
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
        [ActionName("ExportXML4210")]
        public ApiResult ExportXML4210(ApiParam<List<long>> param)
        {
            try
            {
                ApiResultObject<List<V_HIS_TREATMENT_1>> result = new ApiResultObject<List<V_HIS_TREATMENT_1>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.ExportXML4210(param.ApiData);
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
        [ActionName("SyncDeath")]
        public ApiResult SyncDeath(ApiParam<List<DeathSyncSDO>> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.SyncDeath(param.ApiData);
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
        [ActionName("DeleteEndInfo")]
        public ApiResult DeleteEndInfo(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null && param.ApiData != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.DeleteEndInfo(param.ApiData);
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
        [ActionName("UpdateXml130Info")]
        public ApiResult UpdateXml130Info(ApiParam<HisTreatmentXmlResultSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateXml130Info(param.ApiData);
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
        [ActionName("UpdateCsdl4750FinishInfo")]
        public ApiResult UpdateCsdl4750FinishInfo(ApiParam<List<HisTreatmentCsdl4750FinishSDO>> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateCsdl4750FinishInfo(param.ApiData);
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
        [ActionName("AppointmentRemind")]
        public ApiResult AppointmentRemind(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.AppointmentRemind(param.ApiData);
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
        [ActionName("AppointmentUnremind")]
        public ApiResult AppointmentUnremind(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.AppointmentUnremind(param.ApiData);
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
        [ActionName("SendAppointmentZalo")]
        public ApiResult SendAppointmentZalo(ApiParam<SendAppointmentZaloSDO> param)
        {
            try
            {
                ApiResultObject<SendAppointmentZaloResultSDO> result = new ApiResultObject<SendAppointmentZaloResultSDO>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.SendAppointmentZalo(param.ApiData);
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
        [ApiParamFilter(typeof(ApiParam<string>), "param")]
        [ActionName("GetZaloTemplates")]
        public ApiResult GetZaloTemplates(ApiParam<string> param)
        {
            try
            {
                ApiResultObject<List<ZaloTemplateItemSDO>> result = new ApiResultObject<List<ZaloTemplateItemSDO>>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.GetZaloTemplates();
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
        [ActionName("UpdateDoctorInfo")]
        public ApiResult UpdateDoctorInfo(ApiParam<UpdateDoctorInfoSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateDoctorInfo(param.ApiData);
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
        [ActionName("CheckServiceFollow")]
        public ApiResult CheckServiceFollow(ApiParam<long> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    long treatmentId = param.ApiData;
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.CheckServiceFollow(treatmentId);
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
        [ActionName("UpdateNcdWhoStatus")]
        public ApiResult UpdateNcdWhoStatus(ApiParam<NcdWhoStatusSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateNcdWhoStatus(param.ApiData);
                }
                return new ApiResult(result, this.ActionContext);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }
        //[HttpGet]
        //[ApiParamFilter(typeof(ApiParam<HisTreatmentViewFilterQuery>), "param")]
        //[ActionName("GetView")]
        //public ApiResult GetAllOfPres(ApiParam<HisTreatmentViewFilterQuery> param)
        //{
        //    try
        //    {
        //        ApiResultObject<AllDataOfPresSDO> result = new ApiResultObject<AllDataOfPresSDO>(null);
        //        if (param != null)
        //        {
        //            HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
        //            result = mng.GetView(param.ApiData);
        //        }
        //        return new ApiResult(result, this.ActionContext);
        //    }
        //    catch (Exception ex)
        //    {
        //        LogSystem.Error(ex);
        //        return null;
        //    }
        //}        


        [HttpPost]
        [ActionName("UpdateGuaranteeInfo")]
        public ApiResult UpdateGuaranteeInfo(ApiParam<UpdateGuaranteeInfoSDO> param)
        {
            try
            {
                ApiResultObject<HIS_TREATMENT> result = new ApiResultObject<HIS_TREATMENT>(null);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateGuaranteeInfo(param.ApiData);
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
        [ActionName("UpdateCareLevel")]
        public ApiResult UpdateCareLevel(ApiParam<HisTreatmentUpdateCareLevelSDO> param)
        {
            try
            {
                ApiResultObject<bool> result = new ApiResultObject<bool>(false);
                if (param != null)
                {
                    HisTreatmentManager mng = new HisTreatmentManager(param.CommonParam);
                    result = mng.UpdateCareLevel(param.ApiData);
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
