using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisServiceReq
{
    public partial class HisServiceReqManager : BusinessBase
    {
        /// <summary>
        /// Lay danh sach dich vu Can lam sang (CLS) phuc vu chuc nang Dieu phoi CLS.
        /// api/HisServiceReq/GetServiceReqCLS (GET)
        /// </summary>
        [Logger]
        public ApiResultObject<List<HisServiceReqGetServiceReqCLSSDO>> GetServiceReqCLS(HisServiceReqViewFilterQuery filter)
        {
            ApiResultObject<List<HisServiceReqGetServiceReqCLSSDO>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HisServiceReqGetServiceReqCLSSDO> resultData = null;
                if (valid)
                {
                    resultData = new HisServiceReqGet(param).GetServiceReqCLS(filter);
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

        /// <summary>
        /// Cap nhat huong xu ly (dieu phoi CLS) cho y lenh.
        /// api/HisServiceReq/UpdateCoordination (POST)
        /// </summary>
        [Logger]
        public ApiResultObject<bool> UpdateCoordination(HisServiceReqUpdateCoordinationSDO data)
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
                    resultData = new HisServiceReqUpdate(param).UpdateCoordination(data);
                }
                result = this.PackResult(resultData, resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }
    }
}
