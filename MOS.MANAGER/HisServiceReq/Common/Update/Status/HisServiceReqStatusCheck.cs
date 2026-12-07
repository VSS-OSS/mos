using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisEmployee;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Common.Update.Status
{
    class HisServiceReqStatusCheck : BusinessBase
    {
        internal HisServiceReqStatusCheck()
            : base()
        {

        }

        internal HisServiceReqStatusCheck(CommonParam paramCheck)
            : base(paramCheck)
        {

        }

        internal static bool IsNeedToVerifyTreatment(HIS_SERVICE_REQ serviceReq)
        {
            //Y lệnh có dịch vụ được check “Không bắt buộc hoàn thành”
            if (serviceReq.IS_NOT_REQUIRED_COMPLETE == Constant.IS_TRUE)
            {
                return false;
            }
            //Neu co cau hinh "cho phep xu ly dich vu CLS sau khi khoa ho so" va y lenh thuoc loai la CLS
            //thi cung ko can check ho so
            if (HisServiceReqCFG.IS_ALLOWING_PROCESSING_SUBCLINICAL_AFTER_LOCKING_TREATMENT
                && HisServiceReqTypeCFG.SUBCLINICAL_TYPE_IDs.Contains(serviceReq.SERVICE_REQ_TYPE_ID))
            {
                return false;
            }
            //Neu co cau hinh "cho phep xu ly PTTT sau khi khoa ho so" va y lenh thuoc loai la PTTT
            //thi cung ko can phai check ho so
            if (HisServiceReqCFG.ALLOW_UPDATE_SURG_INFO_AFTER_LOCKING_TREATMENT
                && (serviceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PT
                || serviceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TT))
            {
                return false;
            }

            //if (serviceReq.EXE_SERVICE_MODULE_ID == IMSys.DbConfig.HIS_RS.HIS_EXE_SERVICE_MODULE.ID__DOTHILUC)
            //{
            //    return false;
            //}
            return true;
        }

        /// <summary>
        /// Kiem tra quyen huy ket thuc / huy bat dau y lenh tai phong CLS va PTTT.
        /// - Chi ap dung voi y lenh thuoc loai CLS hoac PTTT (phau thuat, thu thuat).
        /// - Chi chan khi cau hinh = 2 (ONLY_PERMITTED). Khong khai key (=0) hoac = 1 thi giu nguyen hanh vi cu.
        /// - Tai khoan quan tri van duoc huy.
        /// </summary>
        /// <param name="serviceReq"></param>
        /// <returns></returns>
        internal bool IsAllowUnfinishUnstartCls(HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                if (serviceReq == null)
                {
                    return true;
                }
                if (HisServiceReqCFG.UNFINISH_UNSTART_PERMISSION_MODE != HisServiceReqCFG.UnfinishUnstartPermissionOption.ONLY_PERMITTED)
                {
                    return true;
                }
                //52744: ngoai CLS, y lenh PTTT (phau thuat, thu thuat) cung phai co quyen moi duoc huy ket thuc / huy bat dau
                bool isPttt = serviceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PT
                    || serviceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TT;
                if (!HisServiceReqTypeCFG.SUBCLINICAL_TYPE_IDs.Contains(serviceReq.SERVICE_REQ_TYPE_ID) && !isPttt)
                {
                    return true;
                }

                string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                if (HisEmployeeUtil.IsAllowUnfinishUnstartSereReq(loginName) || HisEmployeeUtil.IsAdmin(loginName))
                {
                    return true;
                }

                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_TaiKhoanKhongCoQuyenHuyKetThucHuyBatDauYLenh);
                return false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        internal bool IsValidSrTypeCodeAndExeServiceModuleId(HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                if (serviceReq != null)
                {
                    if (IsNotNullOrEmpty(HisServiceReqCFG.AUTO_ADD_EXCUTE_ROLE__SERVICE_REQ_TYPE_ID)
                        && HisServiceReqCFG.AUTO_ADD_EXCUTE_ROLE__SERVICE_REQ_TYPE_ID.Contains(serviceReq.SERVICE_REQ_TYPE_ID)
                        && serviceReq.EXE_SERVICE_MODULE_ID == IMSys.DbConfig.HIS_RS.HIS_EXE_SERVICE_MODULE.ID__XULYDV)
                    {
                        return true;
                    }
                }

                return false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }
    }
}
