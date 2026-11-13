using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisServiceExclusive;
using MOS.MANAGER.HisServiceReq.AssignService;
using MOS.MANAGER.HisServiceReq.CheckSurg.Quota;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.AssignService
{
    class HisServiceReqAssignServiceCreateCheck : BusinessBase
    {
        internal HisServiceReqAssignServiceCreateCheck()
            : base()
        {

        }

        internal HisServiceReqAssignServiceCreateCheck(CommonParam paramCheck)
            : base(paramCheck)
        {

        }

        internal bool AllowUseBhytByParent(AssignServiceSDO data, ref HIS_SERVICE_REQ parent)
        {
            bool valid = true;
            try
            {
                if (data.ParentServiceReqId.HasValue)
                {
                    parent = new HisServiceReqGet().GetById(data.ParentServiceReqId.Value);
                    if (parent == null)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        LogSystem.Warn("data.ParentServiceReqId ko ton tai");
                        return false;
                    }

                    if (parent.IS_NOT_USE_BHYT == Constant.IS_TRUE && data.ServiceReqDetails != null && data.ServiceReqDetails.Exists(o => o.PatientTypeId == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT || o.PrimaryPatientTypeId == HisPatientTypeCFG.PATIENT_TYPE_ID__BHYT))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_YLenhPhatSinhTuChiDinhDuocCheckKhongHuongBhyt, parent.SERVICE_REQ_CODE);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool IsValidEkipInfoForService(AssignServiceSDO data)
        {
            bool valid = true;
            try
            {
                if (data != null && IsNotNullOrEmpty(data.ServiceReqDetails))
                {
                    List<ServiceReqDetailSDO> serviceDetailsHasEkips = data.ServiceReqDetails.Where(o => IsNotNullOrEmpty(o.EkipInfos)).ToList();
                    if (IsNotNullOrEmpty(serviceDetailsHasEkips))
                    {
                        List<EkipSDO> ekipInfos = serviceDetailsHasEkips.SelectMany(o => o.EkipInfos).ToList();
                        if (IsNotNullOrEmpty(ekipInfos) && (ekipInfos.Exists(o => o.ExecuteRoleId <= 0) || ekipInfos.Exists(o => string.IsNullOrWhiteSpace(o.LoginName))))
                        {
                            MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                            LogSystem.Warn("data.ServiceReqDetails.ekipInfos loi du lieu dau vao");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool VerifySurgQuota(List<ServiceReqDetailSDO> ServiceReqDetails)
        {
            bool result = true;
            try
            {
                if (IsNotNullOrEmpty(ServiceReqDetails))
                {
                    foreach (var item in ServiceReqDetails)
                    {
                        CheckSurgQuotaSDO checkData = new CheckSurgQuotaSDO();
                        checkData.ServiceId = item.ServiceId;
                        checkData.PTTTGroupId = null;
                        if (IsNotNullOrEmpty(item.EkipInfos))
                        {
                            checkData.EkipInfo = new List<EkipInfoSDO>();
                            List<long> lstExcuteRoleId = item.EkipInfos.Select(o => o.ExecuteRoleId).Distinct().ToList();
                            if (IsNotNullOrEmpty(lstExcuteRoleId))
                            {
                                foreach (var role in lstExcuteRoleId)
                                {
                                    EkipInfoSDO sdo = new EkipInfoSDO();
                                    sdo.ExecuteRoleId = role;
                                    sdo.ExecuteRoleCount = item.EkipInfos.Where(o => o.ExecuteRoleId == role).Count();
                                    checkData.EkipInfo.Add(sdo);
                                }
                            }
                        }
                        result = new CheckSurgQuotaProcessor(param).Check(checkData);
                        if (!result) return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
            return result;
        }

        /// <summary>
        /// Luoi an toan "dich vu khong duoc chi dinh dong thoi" muc Chan (viec 57452 / tai lieu 3342)
        /// - logic dung chung o HisServiceExclusiveBlockCheck. Danh muc rong -> thoat ngay, khong phat sinh xu ly nao.
        /// </summary>
        /// <param name="serviceReqDetails">Cac dich vu dang chi dinh</param>
        /// <param name="services">Danh sach dich vu da nap o tang tren (de lay ten dich vu, khong truy van them)</param>
        /// <param name="existedSereServs">Dich vu cua dot dieu tri, da loai bo y lenh sap bi xoa khi sua chi dinh (quy tac 11)</param>
        internal bool VerifyExclusiveServices(List<ServiceReqDetailSDO> serviceReqDetails, List<V_HIS_SERVICE> services, List<HIS_SERE_SERV> existedSereServs)
        {
            try
            {
                if (!IsNotNullOrEmpty(serviceReqDetails) || !HisServiceExclusiveBlockCheck.IsEnabled) return true;

                //bo qua dong hao phi (quy tac 10)
                List<long> assigningIds = serviceReqDetails
                    .Where(o => o.IsExpend != Constant.IS_TRUE)
                    .Select(o => o.ServiceId)
                    .Distinct()
                    .ToList();
                return new HisServiceExclusiveBlockCheck(param).Verify(assigningIds, existedSereServs, null, services);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }
    }
}
