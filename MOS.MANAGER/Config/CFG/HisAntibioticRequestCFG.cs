using Inventec.Common.Logging;
using System;
namespace MOS.MANAGER.Config
{
    class HisAntibioticRequestCFG
    {
        //Cac option sinh so ra vien
        public enum PolicyOption
        {
            OPTION1 = 1,
            OPTION2 = 2,
        }

        //Cac option sinh so ra vien
        public enum GetByDateOption
        {
            OPTION1 = 1,
            OPTION2 = 2,
        }

        private const string ALLOW_TO_UPDATE_APPROVED_REQUEST_CFG = "MOS.HIS_ANTIBIOTIC_REQUEST.ALLOW_TO_UPDATE_APPROVED_REQUEST";
        private const string POLICY_OPTION_CFG = "MOS.HIS_ANTIBIOTIC_REQUEST.POLICY_OPTION";
        private const string GET_BY_DATE_CFG = "MOS.HIS_ANTIBIOTIC_REQ.GET_BY_DATE";
        private const string ALLOW_APPROVE_WHEN_EMERGENCY_CFG = "MOS.HIS_ANTIBIOTIC_REQUEST.AllowApproveWhenEmergency";

        private static bool? isAllowApproveWhenEmergency;
        public static bool IS_ALLOW_APPROVE_WHEN_EMERGENCY
        {
            get
            {
                if (!isAllowApproveWhenEmergency.HasValue)
                {
                    isAllowApproveWhenEmergency = ConfigUtil.GetIntConfig(ALLOW_APPROVE_WHEN_EMERGENCY_CFG) == 1;
                }
                return isAllowApproveWhenEmergency.Value;
            }
        }

        private static GetByDateOption getByDateOption;
        public static GetByDateOption GET_BY_DATE_OPTION
        {
            get
            {
                if (getByDateOption == 0)
                {
                    getByDateOption = (GetByDateOption)ConfigUtil.GetIntConfig(GET_BY_DATE_CFG);
                }
                return getByDateOption;
            }
        }
       

        private static bool? isAllowToUpdateApprovedRequest;
        public static bool IS_ALLOW_TO_UPDATE_APPROVED_REQUEST
        {
            get
            {
                if (!isAllowToUpdateApprovedRequest.HasValue)
                {
                    isAllowToUpdateApprovedRequest = ConfigUtil.GetIntConfig(ALLOW_TO_UPDATE_APPROVED_REQUEST_CFG) == 1;
                }
                return isAllowToUpdateApprovedRequest.Value;
            }
        }

        private static PolicyOption policyOption;
        public static PolicyOption POLICY_OPTION
        {
            get
            {
                if (policyOption == 0)
                {
                    try
                    {
                        policyOption = (PolicyOption)ConfigUtil.GetIntConfig(POLICY_OPTION_CFG);
                    }
                    catch (Exception ex)
                    {
                        LogSystem.Error(ex);
                    }
                }
                return policyOption;
            }
        }

        public static void Reload()
        {
            isAllowToUpdateApprovedRequest = ConfigUtil.GetIntConfig(ALLOW_TO_UPDATE_APPROVED_REQUEST_CFG) == 1;
            policyOption = (PolicyOption)ConfigUtil.GetIntConfig(POLICY_OPTION_CFG);
            getByDateOption = (GetByDateOption)ConfigUtil.GetIntConfig(GET_BY_DATE_CFG);
            isAllowApproveWhenEmergency = ConfigUtil.GetIntConfig(ALLOW_APPROVE_WHEN_EMERGENCY_CFG) == 1;

        }
    }
}
