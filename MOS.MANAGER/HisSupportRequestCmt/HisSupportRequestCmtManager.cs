using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequestCmt
{
    public partial class HisSupportRequestCmtManager : BusinessBase
    {
        public HisSupportRequestCmtManager()
            : base()
        {

        }

        public HisSupportRequestCmtManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<List<HisSupportRequestCmtViewSDO>> GetView(HisSupportRequestCmtFilterQuery filter)
        {
            ApiResultObject<List<HisSupportRequestCmtViewSDO>> result = new ApiResultObject<List<HisSupportRequestCmtViewSDO>>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                List<HisSupportRequestCmtViewSDO> resultData = null;
                if (valid)
                {
                    resultData = new HisSupportRequestCmtGetByUser(param).Run(filter);
                }
                result = this.PackResult(resultData, resultData != null);
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                param.HasException = true;
            }
            return result;
        }

        [Logger]
        public ApiResultObject<HIS_SUPPORT_REQUEST_CMT> Create(HisSupportRequestCmtSDO data)
        {
            ApiResultObject<HIS_SUPPORT_REQUEST_CMT> result = new ApiResultObject<HIS_SUPPORT_REQUEST_CMT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SUPPORT_REQUEST_CMT resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupportRequestCmtCreateByUser(param).Run(data, ref resultData);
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
        public ApiResultObject<HIS_SUPPORT_REQUEST_CMT> Update(HisSupportRequestCmtSDO data)
        {
            ApiResultObject<HIS_SUPPORT_REQUEST_CMT> result = new ApiResultObject<HIS_SUPPORT_REQUEST_CMT>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SUPPORT_REQUEST_CMT resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupportRequestCmtUpdateByUser(param).Run(data, ref resultData);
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
        public ApiResultObject<bool> Delete(long id)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                bool resultData = false;
                if (valid)
                {
                    resultData = new HisSupportRequestCmtDeleteByUser(param).Run(id);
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
    }
}
