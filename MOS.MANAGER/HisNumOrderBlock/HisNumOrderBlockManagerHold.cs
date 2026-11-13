using Inventec.Common.Logging;
using Inventec.Core;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisNumOrderIssue;
using MOS.SDO;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisNumOrderBlock
{
    /// <summary>
    /// Giu cho khung gio kham (viec 54282)
    /// </summary>
    public partial class HisNumOrderBlockManager : BusinessBase
    {
        /// <summary>
        /// Giu tam mot block trong N phut, chua tao y lenh.
        /// HoldMinute = 0 trong ket qua nghia la tinh nang dang tat.
        /// </summary>
        [Logger]
        public ApiResultObject<HisNumOrderBlockHoldResultSDO> Hold(HisNumOrderBlockHoldSDO data)
        {
            ApiResultObject<HisNumOrderBlockHoldResultSDO> result = new ApiResultObject<HisNumOrderBlockHoldResultSDO>(null);

            try
            {
                HisNumOrderBlockHoldResultSDO resultData = null;
                bool isSuccess = false;
                if (data != null)
                {
                    isSuccess = new HisNumOrderIssueHoldUtil(param).Hold(data, ref resultData);
                }
                result = this.PackResult(resultData, isSuccess);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }

            return result;
        }

        /// <summary>
        /// Nha block dang giu tam. Bat bien: nha lai lan nua van tra true.
        /// </summary>
        [Logger]
        public ApiResultObject<bool> Release(HisNumOrderBlockReleaseSDO data)
        {
            ApiResultObject<bool> result = new ApiResultObject<bool>(false);

            try
            {
                bool resultData = false;
                if (data != null && data.NumOrderIssueId > 0)
                {
                    resultData = new HisNumOrderIssueHoldUtil(param).Release(data.NumOrderIssueId, data.HoldOwner);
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

        /// <summary>
        /// Tra so phut giu cho dang cau hinh va gio may chu, de moi kenh dem nguoc giong nhau.
        /// </summary>
        [Logger]
        public ApiResultObject<HisNumOrderBlockHoldSettingSDO> GetHoldSetting()
        {
            ApiResultObject<HisNumOrderBlockHoldSettingSDO> result = null;

            try
            {
                HisNumOrderIssueHoldUtil util = new HisNumOrderIssueHoldUtil(param);
                HisNumOrderBlockHoldSettingSDO resultData = new HisNumOrderBlockHoldSettingSDO();
                resultData.HoldMinute = HisNumOrderIssueHoldUtil.GetHoldMinute();
                resultData.ServerTime = util.GetServerTime();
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
