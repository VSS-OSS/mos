using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSupportRequest
{
    public partial class HisSupportRequestManager : BusinessBase
    {
        public HisSupportRequestManager()
            : base()
        {

        }

        public HisSupportRequestManager(CommonParam param)
            : base(param)
        {

        }

        [Logger]
        public ApiResultObject<HIS_SUPPORT_REQUEST> Create(HisSupportRequestSDO data)
        {
            ApiResultObject<HIS_SUPPORT_REQUEST> result = new ApiResultObject<HIS_SUPPORT_REQUEST>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SUPPORT_REQUEST resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupportRequestCreateByUser(param).Run(data, ref resultData);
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
        public ApiResultObject<HIS_SUPPORT_REQUEST> Update(HisSupportRequestUpdateSDO data)
        {
            ApiResultObject<HIS_SUPPORT_REQUEST> result = new ApiResultObject<HIS_SUPPORT_REQUEST>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SUPPORT_REQUEST resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupportRequestUpdateByUser(param).Run(data, ref resultData);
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
                    resultData = new HisSupportRequestDeleteByUser(param).Run(id);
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
        public ApiResultObject<HIS_SUPPORT_REQUEST> Receive(long id)
        {
            ApiResultObject<HIS_SUPPORT_REQUEST> result = new ApiResultObject<HIS_SUPPORT_REQUEST>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SUPPORT_REQUEST resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupportRequestReceive(param).Run(id, ref resultData);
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
        public ApiResultObject<HIS_SUPPORT_REQUEST> Finish(HisSupportRequestFinishSDO data)
        {
            ApiResultObject<HIS_SUPPORT_REQUEST> result = new ApiResultObject<HIS_SUPPORT_REQUEST>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SUPPORT_REQUEST resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupportRequestFinish(param).Run(data, ref resultData);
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
        public ApiResultObject<HIS_SUPPORT_REQUEST> Forward(HisSupportRequestForwardSDO data)
        {
            ApiResultObject<HIS_SUPPORT_REQUEST> result = new ApiResultObject<HIS_SUPPORT_REQUEST>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SUPPORT_REQUEST resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupportRequestForward(param).Run(data, ref resultData);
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
        public ApiResultObject<HIS_SUPPORT_REQUEST> Transfer(HisSupportRequestTransferSDO data)
        {
            ApiResultObject<HIS_SUPPORT_REQUEST> result = new ApiResultObject<HIS_SUPPORT_REQUEST>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SUPPORT_REQUEST resultData = null;
                bool isSuccess = false;
                if (valid)
                {
                    isSuccess = new HisSupportRequestTransfer(param).Run(data, ref resultData);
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
    }
}
