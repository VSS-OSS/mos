using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Config;
using MOS.MANAGER.Base;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisBedLog
{
    public class HisBedLogUtil : BusinessBase
    {
        /// <summary>
        /// TK-609: amount of a bed service having BED_AMOUNT_GROUP.
        /// Blocks = ceiling(minutes / 720), at least 1; amount = blocks x ratio of the group (HisSereServCFG.BED_GROUP_AMOUNT_PER_12H).
        /// Returns null when the group is invalid or a time is missing.
        /// </summary>
        internal static decimal? CalculateBedAmountByGroup(long? bedAmountGroup, long? startTime, long? finishTime)
        {
            decimal? result = null;
            try
            {
                if (!bedAmountGroup.HasValue || bedAmountGroup.Value < HisSereServCFG.BED_AMOUNT_GROUP__MIN || bedAmountGroup.Value > HisSereServCFG.BED_AMOUNT_GROUP__MAX
                    || !startTime.HasValue || !finishTime.HasValue)
                {
                    return null;
                }
                DateTime? start = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(startTime.Value);
                DateTime? finish = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(finishTime.Value);
                if (!start.HasValue || !finish.HasValue)
                {
                    return null;
                }
                long minutes = (long)Math.Floor((finish.Value - start.Value).TotalMinutes);
                long blocks = minutes <= 0 ? 1 : (minutes + 719) / 720;
                decimal ratio = HisSereServCFG.BED_GROUP_AMOUNT_PER_12H[(int)(bedAmountGroup.Value - HisSereServCFG.BED_AMOUNT_GROUP__MIN)];
                result = blocks * ratio;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        /// <summary>
        /// TK-609: true when the service is a bed service having BED_AMOUNT_GROUP (amount by group formula, not by bed temp)
        /// </summary>
        internal static bool IsBedAmountGroupService(long serviceId)
        {
            bool result = false;
            try
            {
                V_HIS_SERVICE service = HisServiceCFG.DATA_VIEW != null ? HisServiceCFG.DATA_VIEW.FirstOrDefault(o => o.ID == serviceId) : null;
                result = service != null && service.BED_AMOUNT_GROUP.HasValue && service.SERVICE_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__G;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// TK-609: set Amount of bed services having BED_AMOUNT_GROUP by the group formula.
        /// Admin accounts (HIS_EMPLOYEE.IS_ADMIN) keep the amount they sent.
        /// startTime/finishTime are used when a detail has no BedStartTime/BedFinishTime of its own.
        /// </summary>
        internal static void ApplyBedAmountGroup(List<MOS.SDO.ServiceReqDetailSDO> details, long? startTime, long? finishTime)
        {
            try
            {
                if (details == null || details.Count == 0 || HisServiceCFG.DATA_VIEW == null)
                {
                    return;
                }
                if (MOS.MANAGER.HisEmployee.HisEmployeeUtil.IsAdmin())
                {
                    return;
                }
                foreach (MOS.SDO.ServiceReqDetailSDO detail in details)
                {
                    V_HIS_SERVICE service = HisServiceCFG.DATA_VIEW.FirstOrDefault(o => o.ID == detail.ServiceId);
                    if (service == null || !service.BED_AMOUNT_GROUP.HasValue || service.SERVICE_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__G)
                    {
                        continue;
                    }
                    long? start = detail.BedStartTime.HasValue ? detail.BedStartTime : startTime;
                    long? finish = detail.BedFinishTime.HasValue ? detail.BedFinishTime : finishTime;
                    decimal? amount = CalculateBedAmountByGroup(service.BED_AMOUNT_GROUP, start, finish);
                    if (amount.HasValue)
                    {
                        detail.Amount = amount.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        internal static decimal? CalculateBedAmount(List<HIS_SERVICE_REQ> serviceReqs, HIS_SERVICE_REQ X1, HIS_BED_LOG newBedLog, long reqDepartmentId, DateTime dtStart, DateTime dtIntruc, DateTime dtIncome)
        {
            decimal? K = null;
            try
            {
                K = HisBedLogUtil.CalculateBedAmount(serviceReqs, X1, newBedLog, reqDepartmentId, dtStart, dtIntruc, dtIncome, false);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }

            return K;
        }

        internal static decimal? CalculateBedAmount(List<HIS_SERVICE_REQ> serviceReqs, HIS_SERVICE_REQ X1, HIS_BED_LOG newBedLog, long reqDepartmentId, DateTime dtStart, DateTime dtIntruc, DateTime dtIncome, bool isDeleted)
        {
            decimal? K = null;
            try
            {
                // Lay ra y lenh co thoi gian y lenh lon hon thoi gian y lenh dang can tinh va la thoi gian y lenh nho nhat
                // Neu da xoa cac y lenh co intruction lon hon ket thuc thi khong lay ra x2
                HIS_SERVICE_REQ X2 = isDeleted ? null : serviceReqs.Where(o => o.INTRUCTION_TIME > X1.INTRUCTION_TIME).OrderBy(o => o.INTRUCTION_TIME).FirstOrDefault();

                long T;
                if (X2 == null)
                {
                    T = newBedLog.FINISH_TIME.Value;
                }
                else
                {
                    T = X2.INTRUCTION_TIME;
                }

                DateTime dtT = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(T).Value;

                if (dtStart.Date == dtIncome.Date)
                {
                    K = (dtT - dtIntruc).TotalHours < 4 ? 0 : (decimal)0.5;
                }
                else if (dtStart.Date > dtIncome.Date)
                {
                    HIS_DEPARTMENT reqDepartment = HisDepartmentCFG.DATA.FirstOrDefault(o => o.ID == reqDepartmentId);

                    if (reqDepartment != null && reqDepartment.IS_EMERGENCY != Constant.IS_TRUE)
                    {
                        K = (dtT - dtIntruc).TotalHours < 24 ? (decimal)0.5 : 1;
                    }
                    else
                    {
                        if ((dtT - dtIntruc).TotalHours < 4)
                            K = 0;
                        else if (4 < (dtT - dtIntruc).TotalHours && (dtT - dtIntruc).TotalHours < 24)
                            K = (decimal)0.5;
                        else
                            K = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }

            return K;
        }
    }
}