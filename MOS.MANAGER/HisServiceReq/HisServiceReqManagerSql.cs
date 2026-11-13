using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.Filter;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceReq
{
    public partial class HisServiceReqManager : BusinessBase
    {
        [Logger]
        public ApiResultObject<List<D_HIS_SERVICE_REQ_2>> GetDHisServiceReq2(DHisServiceReq2Filter filter)
        {
            ApiResultObject<List<D_HIS_SERVICE_REQ_2>> result = null;

            try
            {
                List<D_HIS_SERVICE_REQ_2> resultData = null;
                resultData = new HisServiceReqGet(param).GetDHisServiceReq2(filter);
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<long> GetCount(HisServiceReqCountFilter filter)
        {
            ApiResultObject<long> result = null;

            try
            {
                long resultData = new HisServiceReqGet(param).GetCount(filter);
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }

            return result;
        }

        /// <summary>
        /// Thoi gian du kien den luot kham (phut) = A x B
        ///     A = Thoi gian du kien cua dich vu kham (HIS_SERVICE.ESTIMATE_DURATION)
        ///     B = So y lenh kham chua xu ly dung truoc benh nhan
        /// Tra ve null khi B = 0 (den luot ngay) hoac A rong/bang 0 (dich vu chua cau hinh)
        /// </summary>
        [Logger]
        public ApiResultObject<List<HisServiceReqEstimateWaitingSDO>> GetEstimateWaiting(HisServiceReqEstimateWaitingFilter filter)
        {
            ApiResultObject<List<HisServiceReqEstimateWaitingSDO>> result = null;

            try
            {
                List<HisServiceReqEstimateWaitingSDO> resultData = new HisServiceReqGet(param).GetEstimateWaiting(filter);
                if (resultData != null && resultData.Count > 0)
                {
                    foreach (HisServiceReqEstimateWaitingSDO sdo in resultData)
                    {
                        sdo.ESTIMATE_WAITING_MINUTE = null;
                        if (sdo.WAITING_NUM > 0 && sdo.ESTIMATE_DURATION.HasValue && sdo.ESTIMATE_DURATION.Value > 0)
                        {
                            sdo.ESTIMATE_WAITING_MINUTE = (long)Math.Round(sdo.ESTIMATE_DURATION.Value * sdo.WAITING_NUM, MidpointRounding.AwayFromZero);
                        }
                    }
                }

                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }

            return result;
        }

        [Logger]
        public ApiResultObject<List<HisServiceReqMaxNumOrderSDO>> GetMaxNumOrder(HisServiceReqMaxNumOrderFilter filter)
        {
            ApiResultObject<List<HisServiceReqMaxNumOrderSDO>> result = null;

            try
            {
                List<HisServiceReqMaxNumOrderSDO> resultData = new HisServiceReqGet(param).GetMaxNumOrder(filter);
                result = this.PackSuccess(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = null;
            }

            return result;
        }
    }
}
