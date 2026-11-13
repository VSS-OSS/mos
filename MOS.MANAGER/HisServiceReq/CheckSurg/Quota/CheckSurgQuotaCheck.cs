using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisService;
using MOS.MANAGER.HisSurgQuota;
using MOS.MANAGER.HisSurgQuotaDetail;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.CheckSurg.Quota
{
    class CheckSurgQuotaCheck : BusinessBase
    {
        internal CheckSurgQuotaCheck()
            : base()
        {
        }

        internal CheckSurgQuotaCheck(CommonParam param)
            : base(param)
        {
        }

        internal bool VerifyRequireField(CheckSurgQuotaSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (data.ServiceId == null || data.ServiceId <= 0) throw new ArgumentNullException("data.ServiceId");
            }
            catch (ArgumentNullException ex)
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        internal bool IsServiceHasPTTTGroup(CheckSurgQuotaSDO data, ref V_HIS_SERVICE service)
        {
            bool result = false;
            try
            {

                if (!data.PTTTGroupId.HasValue)
                {
                    service = HisServiceCFG.DATA_VIEW.Where(o => o.ID == data.ServiceId).FirstOrDefault();
                    if (service.PTTT_GROUP_ID.HasValue) return true;
                }
                else return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }

            return result;
        }

        internal bool IsHasEkipInfo(CheckSurgQuotaSDO data)
        {
            bool result = false;
            try
            {
                if (IsNotNullOrEmpty(data.EkipInfo)) return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }

            return result;
        }

        internal bool IsServiceHasBHYT(CheckSurgQuotaSDO data, ref V_HIS_SERVICE service)
        {
            bool result = false;
            try
            {
                if (!IsNotNull(service))
                {
                    service = new V_HIS_SERVICE();
                    service = HisServiceCFG.DATA_VIEW.Where(o => o.ID == data.ServiceId).FirstOrDefault();
                }
                if (!String.IsNullOrWhiteSpace(service.HEIN_SERVICE_BHYT_CODE)) return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }

            return result;
        }

        internal bool IsHasHisSurgQuota(CheckSurgQuotaSDO data, V_HIS_SERVICE service, ref List<V_HIS_SURG_QUOTA> lstHisSurgQuota)
        {
            bool result = false;
            try
            {
                HisSurgQuotaViewFilterQuery filter = new HisSurgQuotaViewFilterQuery();
                filter.IS_ACTIVE = 1;
                filter.SERVICE_TYPE_ID = service.SERVICE_TYPE_ID;
                filter.PTTT_GROUP_ID = data.PTTTGroupId.HasValue ? data.PTTTGroupId.Value : service.PTTT_GROUP_ID;
                filter.HEIN_SERVICE_BHYT_CODE = service.HEIN_SERVICE_BHYT_CODE;
                lstHisSurgQuota = new HisSurgQuotaGet().GetView(filter);
                if (IsNotNullOrEmpty(lstHisSurgQuota))
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }

            return result;
        }

        internal bool IsHasHisSurgQuotaDetail(List<V_HIS_SURG_QUOTA> lstHisSurgQuota, ref V_HIS_SURG_QUOTA hisSurgQuota, ref List<HIS_SURG_QUOTA_DETAIL> lstHisSurgQuotaDetail)
        {
            bool result = false;
            try
            {
                if (IsNotNullOrEmpty(lstHisSurgQuota))
                {
                    hisSurgQuota = new V_HIS_SURG_QUOTA();
                    hisSurgQuota = lstHisSurgQuota.Where(o => !String.IsNullOrWhiteSpace(o.SPECIALITY_KEY)).OrderByDescending(o => o.SPECIALITY_KEY.Length).FirstOrDefault();
                    if (IsNotNull(hisSurgQuota))
                    {
                        HisSurgQuotaDetailFilterQuery filter = new HisSurgQuotaDetailFilterQuery();
                        filter.IS_ACTIVE = 1;
                        filter.SURG_QUOTA_ID = hisSurgQuota.ID;
                        lstHisSurgQuotaDetail = new HisSurgQuotaDetailGet().Get(filter);
                        if (IsNotNullOrEmpty(lstHisSurgQuotaDetail))
                        {
                            return true;
                        }

                    }
                }

                if (!IsNotNull(hisSurgQuota) || !IsNotNullOrEmpty(lstHisSurgQuotaDetail))
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSurgQuota_DinhMucNhanLucPTTTThieuThongTin, hisSurgQuota.PTTT_GROUP_NAME, hisSurgQuota.SPECIALITY_KEY);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }

            return result;
        }

        internal bool VerifyExcuteRoleEkipInfo(List<EkipInfoSDO> lstEkipInfo, V_HIS_SERVICE service, List<HIS_SURG_QUOTA_DETAIL> lstHisSurgQuotaDetail)
        {
            bool result = false;
            try
            {
                string message = getMessage(lstHisSurgQuotaDetail);
                
                foreach (var item in lstEkipInfo)
                {
                    HIS_SURG_QUOTA_DETAIL detail = lstHisSurgQuotaDetail.Where(o => o.EXECUTE_ROLE_ID == item.ExecuteRoleId).FirstOrDefault();
                    if (!IsNotNull(detail))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSurgQuota_KipThucHienNhapVuotQuaDinhMucNhanLuc, service.SERVICE_NAME, message);
                        return result;
                    }
                    if (item.ExecuteRoleCount - detail.QUOTA_COUNT > 0)
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSurgQuota_KipThucHienNhapVuotQuaDinhMucNhanLuc, service.SERVICE_NAME, message);
                        return result;
                    }
                }
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }

            return result;
        }

        internal string getMessage(List<HIS_SURG_QUOTA_DETAIL> lstHisSurgQuotaDetail)
        {
            List<string> lstMess = new List<string>();
            foreach (var item in lstHisSurgQuotaDetail)
            {
                HIS_EXECUTE_ROLE role = HisExecuteRoleCFG.DATA.Where(o => o.ID == item.EXECUTE_ROLE_ID).FirstOrDefault();
                lstMess.Add(String.Format("{0} {1}",  item.QUOTA_COUNT.ToString(), IsNotNull(role) ? role.EXECUTE_ROLE_NAME : ""));
            }
            string message = String.Join(",", lstMess);
            return message;
        }
    }
}
