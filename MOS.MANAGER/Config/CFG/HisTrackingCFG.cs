using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.Config
{
    class HisTrackingCFG
    {
        private const string UpdateTreatmentIcdCFG = "HIS.Desktop.Plugins.TrackingCreate.UpdateTreatmentIcd";
        private const string SERVICE_REQ_ICD_OPTION_CFG = "HIS.HIS_TRACKING.SERVICE_REQ_ICD_OPTION";
        private const string READ_ONLY_SHEET_ORDER_CFG = "MOS.HIS_TRACKING.IS_READ_ONLY_SHEET_ORDER";
        private const string CREATE_FOR_EXAM_DEPARTMENT_CFG = "MOS.HIS_TRACKING.CREATE_FOR_EXAM_DEPARTMENT";
        private const string APPROVALE_DEBATE__WRITE_TRACKING_OPTION_CFG = "HIS.Desktop.Plugins.ApprovaleDebate.WriteTrackingOption";
        private const int APPROVALE_DEBATE__WRITE_TRACKING_OPTION__EXAM_ONLY = 3;
        //1: chi tai khoan duoc tich "La bac si" (HIS_EMPLOYEE.IS_DOCTOR) moi duoc tao moi to dieu tri
        private const string ONLY_DOCTOR_CAN_CREATE_CFG = "MOS.HIS_TRACKING.ONLY_DOCTOR_CAN_CREATE";

        private static bool? isOnlyDoctorCanCreate;
        public static bool IS_ONLY_DOCTOR_CAN_CREATE
        {
            get
            {
                if (!isOnlyDoctorCanCreate.HasValue)
                {
                    isOnlyDoctorCanCreate = ConfigUtil.GetIntConfig(ONLY_DOCTOR_CAN_CREATE_CFG) == 1;
                }
                return isOnlyDoctorCanCreate.Value;
            }
        }

        /// <summary>
        /// HIS.Desktop.Plugins.ApprovaleDebate.WriteTrackingOption = 3: duyet hoi chan chi luu Dien bien/PP xu ly tren phieu,
        /// khong ghi vao to dieu tri (khong sua to moi, khong tao to moi)
        /// </summary>
        private static bool? isDebateContentExamOnly;
        public static bool IS_DEBATE_CONTENT_EXAM_ONLY
        {
            get
            {
                if (!isDebateContentExamOnly.HasValue)
                {
                    isDebateContentExamOnly = ConfigUtil.GetIntConfig(APPROVALE_DEBATE__WRITE_TRACKING_OPTION_CFG) == APPROVALE_DEBATE__WRITE_TRACKING_OPTION__EXAM_ONLY;
                }
                return isDebateContentExamOnly.Value;
            }
        }

        private static bool? isCreateForExamDepartment;
        public static bool IS_CREATE_FOR_EXAM_DEPARTMENT
        {
            get
            {
                if (!isCreateForExamDepartment.HasValue)
                {
                    isCreateForExamDepartment = ConfigUtil.GetIntConfig(CREATE_FOR_EXAM_DEPARTMENT_CFG) == 1;
                }
                return isCreateForExamDepartment.Value;
            }
            set
            {
                updateTreatmentIcd = value;
            }
        }

        private static bool? isReadOnlySheetOrder;
        public static bool IS_READ_ONLY_SHEET_ORDER
        {
            get
            {
                if (!isReadOnlySheetOrder.HasValue)
                {
                    isReadOnlySheetOrder = ConfigUtil.GetIntConfig(READ_ONLY_SHEET_ORDER_CFG) == 1;
                }
                return isReadOnlySheetOrder.Value;
            }
            set
            {
                updateTreatmentIcd = value;
            }
        }

        private static bool? updateTreatmentIcd;
        public static bool UpdateTreatmentIcd
        {
            get
            {
                if (!updateTreatmentIcd.HasValue)
                {
                    updateTreatmentIcd = ConfigUtil.GetIntConfig(UpdateTreatmentIcdCFG) == 1;
                }
                return updateTreatmentIcd.Value;
            }
            set
            {
                updateTreatmentIcd = value;
            }
        }

        private static bool? ServiceReqIcdOption;
        public static bool SERVICE_REQ_ICD_OPTION
        {
            get
            {
                if (!ServiceReqIcdOption.HasValue)
                {
                    ServiceReqIcdOption = ConfigUtil.GetIntConfig(SERVICE_REQ_ICD_OPTION_CFG) == 1;
                }
                return ServiceReqIcdOption.Value;
            }
            set
            {
                ServiceReqIcdOption = value;
            }
        }


        public static void Reload()
        {
            updateTreatmentIcd = ConfigUtil.GetIntConfig(UpdateTreatmentIcdCFG) == 1;
            ServiceReqIcdOption = ConfigUtil.GetIntConfig(SERVICE_REQ_ICD_OPTION_CFG) == 1;
            isReadOnlySheetOrder = ConfigUtil.GetIntConfig(READ_ONLY_SHEET_ORDER_CFG) == 1;
            isCreateForExamDepartment = ConfigUtil.GetIntConfig(CREATE_FOR_EXAM_DEPARTMENT_CFG) == 1;
            isDebateContentExamOnly = ConfigUtil.GetIntConfig(APPROVALE_DEBATE__WRITE_TRACKING_OPTION_CFG) == APPROVALE_DEBATE__WRITE_TRACKING_OPTION__EXAM_ONLY;
            isOnlyDoctorCanCreate = ConfigUtil.GetIntConfig(ONLY_DOCTOR_CAN_CREATE_CFG) == 1;

        }
    }
}
