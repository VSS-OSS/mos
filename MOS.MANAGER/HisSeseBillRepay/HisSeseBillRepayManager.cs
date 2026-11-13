using Inventec.Core;
using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSeseBillRepay
{
    public partial class HisSeseBillRepayManager : BusinessBase
    {
        public HisSeseBillRepayManager()
            : base()
        {

        }
        
        public HisSeseBillRepayManager(CommonParam param)
            : base(param)
        {

        }
		
		[Logger]
        public ApiResultObject<List<HIS_SESE_BILL_REPAY>> Get(HisSeseBillRepayFilterQuery filter)
        {
            ApiResultObject<List<HIS_SESE_BILL_REPAY>> result = null;
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(filter);
                List<HIS_SESE_BILL_REPAY> resultData = null;
                if (valid)
                {
                    resultData = new HisSeseBillRepayGet(param).Get(filter);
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
        public ApiResultObject<HIS_SESE_BILL_REPAY> Create(HIS_SESE_BILL_REPAY data)
        {
            ApiResultObject<HIS_SESE_BILL_REPAY> result = new ApiResultObject<HIS_SESE_BILL_REPAY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SESE_BILL_REPAY resultData = null;
                if (valid && new HisSeseBillRepayCreate(param).Create(data))
                {
                    resultData = data;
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
        public ApiResultObject<HIS_SESE_BILL_REPAY> Update(HIS_SESE_BILL_REPAY data)
        {
            ApiResultObject<HIS_SESE_BILL_REPAY> result = new ApiResultObject<HIS_SESE_BILL_REPAY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                valid = valid && IsNotNull(data);
                HIS_SESE_BILL_REPAY resultData = null;
                if (valid && new HisSeseBillRepayUpdate(param).Update(data))
                {
                    resultData = data;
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
        public ApiResultObject<HIS_SESE_BILL_REPAY> ChangeLock(long id)
        {
            ApiResultObject<HIS_SESE_BILL_REPAY> result = new ApiResultObject<HIS_SESE_BILL_REPAY>(null);
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SESE_BILL_REPAY resultData = null;
                if (valid)
                {
                    new HisSeseBillRepayLock(param).ChangeLock(id, ref resultData);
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
        public ApiResultObject<HIS_SESE_BILL_REPAY> Lock(long id)
        {
            ApiResultObject<HIS_SESE_BILL_REPAY> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SESE_BILL_REPAY resultData = null;
                if (valid)
                {
                    new HisSeseBillRepayLock(param).Lock(id, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }
		
		[Logger]
        public ApiResultObject<HIS_SESE_BILL_REPAY> Unlock(long id)
        {
            ApiResultObject<HIS_SESE_BILL_REPAY> result = null;
            
            try
            {
                bool valid = true;
                valid = valid && IsNotNull(param);
                HIS_SESE_BILL_REPAY resultData = null;
                if (valid)
                {
                    new HisSeseBillRepayLock(param).Unlock(id, ref resultData);
                }
                result = this.PackSingleResult(resultData);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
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
                    resultData = new HisSeseBillRepayTruncate(param).Truncate(id);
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
