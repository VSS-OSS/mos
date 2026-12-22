using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using System;
using System.Linq;
using System.Collections.Generic;
using MOS.UTILITY;

namespace MOS.MANAGER.HisEmployee
{
    partial class HisEmployeeUtil : BusinessBase
    {
        public static string GetTitle(string loginName)
        {
            HIS_EMPLOYEE employee = HisEmployeeUtil.GetEmployee(loginName);
            return employee != null ? employee.TITLE : null;
        }

        public static HIS_EMPLOYEE GetEmployee(string loginName)
        {
            return HisEmployeeCFG.DATA != null && !string.IsNullOrWhiteSpace(loginName) ?
                HisEmployeeCFG.DATA.Where(o => o.LOGINNAME == loginName).FirstOrDefault() : null;
        }

        public static HIS_EMPLOYEE GetEmployee()
        {
            string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
            return GetEmployee(loginName);
        }

        public static bool IsAdmin()
        {
            try
            {
                string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                return IsAdmin(loginName);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        public static bool IsAdmin(string loginname)
        {
            try
            {
                return HisEmployeeCFG.DATA != null
                    && !string.IsNullOrWhiteSpace(loginname)
                    && HisEmployeeCFG.DATA.Exists(o => o.LOGINNAME == loginname && o.IS_ADMIN == Constant.IS_TRUE);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Kiem tra tai khoan co duoc phep huy ket thuc / huy bat dau y lenh CLS hay khong
        /// (co HIS_EMPLOYEE.ALLOW_UNFINISH_UNSTART_SEREREQ)
        /// </summary>
        /// <param name="loginname"></param>
        /// <returns></returns>
        public static bool IsAllowUnfinishUnstartSereReq(string loginname)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(loginname))
                {
                    return false;
                }
                if (HisEmployeeCFG.DATA != null
                    && HisEmployeeCFG.DATA.Exists(o => o.LOGINNAME == loginname && o.ALLOW_UNFINISH_UNSTART_SEREREQ == Constant.IS_TRUE))
                {
                    return true;
                }

                //52744: bo dem HisEmployeeCFG chi nap luc khoi dong/Tai lai cau hinh (va moi MOS slave giu ban rieng),
                //nen tai khoan vua duoc tich quyen van bi chan. Bo dem bao chua co quyen thi doc lai DB theo loginname.
                HisEmployeeFilterQuery filter = new HisEmployeeFilterQuery();
                filter.LOGINNAME__EXACT = loginname;
                List<HIS_EMPLOYEE> employees = new HisEmployeeGet().Get(filter);
                return employees != null && employees.Exists(o => o.ALLOW_UNFINISH_UNSTART_SEREREQ == Constant.IS_TRUE);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Kiem tra co phai tai khoan quan tri ko, co tra ve thong bao
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public static bool CheckAdmin(CommonParam param)
        {
            bool result = true;
            try
            {
                if (!HisEmployeeUtil.IsAdmin())
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.BanKhongPhaiLaQuanTri);
                    return false;
                }
            }
            catch (Exception ex)
            {
                result = false;
                param.HasException = true;
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        public static bool IsDoctor()
        {
            try
            {
                string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                return IsDoctor(loginName);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        public static bool IsDoctor(string loginname)
        {
            try
            {
                return HisEmployeeCFG.DATA != null
                    && !string.IsNullOrWhiteSpace(loginname)
                    && HisEmployeeCFG.DATA.Exists(o => o.LOGINNAME == loginname && o.IS_DOCTOR == Constant.IS_TRUE);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        public static bool HasDiploma()
        {
            try
            {
                string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                return HasDiploma(loginName);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        public static bool HasDiploma(string loginname)
        {
            try
            {
                return HisEmployeeCFG.DATA != null
                    && !string.IsNullOrWhiteSpace(loginname)
                    && HisEmployeeCFG.DATA.Exists(o => o.LOGINNAME == loginname && !string.IsNullOrWhiteSpace(o.DIPLOMA));
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        public static bool IsSampleDepartment(string creator)
        {
            try
            {
                string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                return IsSampleDepartment(creator, loginName);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        public static bool IsSampleDepartment(string creator, string loginname)
        {
            try
            {
                bool valid = true;

                valid = valid && HisEmployeeCFG.DATA != null;
                valid = valid && !string.IsNullOrWhiteSpace(creator);
                valid = valid && !string.IsNullOrWhiteSpace(loginname);

                if (valid)
                {
                    HIS_EMPLOYEE crt = HisEmployeeCFG.DATA.FirstOrDefault(o => o.LOGINNAME == creator && o.DEPARTMENT_ID.HasValue);
                    HIS_EMPLOYEE ln = HisEmployeeCFG.DATA.FirstOrDefault(o => o.LOGINNAME == loginname && o.DEPARTMENT_ID.HasValue);

                    valid = valid && crt != null && ln != null && crt.DEPARTMENT_ID == ln.DEPARTMENT_ID;
                }

                return valid;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Normalizes the sharing mode of a sample record (service group, prescription template...).
        /// The client only sends the IS_PUBLIC / IS_PUBLIC_IN_DEPARTMENT flags; MOS owns DEPARTMENT_ID
        /// so a client can never share a sample into a department its account does not belong to.
        /// Rules:
        ///  - IS_PUBLIC = 1 wins: IS_PUBLIC_IN_DEPARTMENT and DEPARTMENT_ID are cleared.
        ///  - IS_PUBLIC_IN_DEPARTMENT = 1: DEPARTMENT_ID is taken from HIS_EMPLOYEE.DEPARTMENT_ID of the
        ///    record owner (creator when known, otherwise the logged in account). No department -> invalid.
        ///  - Neither flag: both IS_PUBLIC_IN_DEPARTMENT and DEPARTMENT_ID are cleared.
        /// </summary>
        /// <param name="isPublic">IS_PUBLIC of the record, adjusted in place.</param>
        /// <param name="isPublicInDepartment">IS_PUBLIC_IN_DEPARTMENT of the record, adjusted in place.</param>
        /// <param name="departmentId">DEPARTMENT_ID of the record, always assigned by this method.</param>
        /// <param name="owner">Login name of the record owner. Null or empty -> the logged in account.</param>
        /// <returns>False when the owner has no department but department sharing was asked for.</returns>
        public static bool ApplyPublicInDepartment(ref Nullable<short> isPublic, ref Nullable<short> isPublicInDepartment, ref Nullable<long> departmentId, string owner)
        {
            try
            {
                if (isPublic.HasValue && isPublic.Value == Constant.IS_TRUE)
                {
                    isPublicInDepartment = null;
                    departmentId = null;
                    return true;
                }

                if (!isPublicInDepartment.HasValue || isPublicInDepartment.Value != Constant.IS_TRUE)
                {
                    isPublicInDepartment = null;
                    departmentId = null;
                    return true;
                }

                string loginName = !string.IsNullOrWhiteSpace(owner)
                    ? owner
                    : Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                HIS_EMPLOYEE employee = GetEmployee(loginName);
                if (employee == null || !employee.DEPARTMENT_ID.HasValue)
                {
                    // Fall back to the logged in account when the creator is gone or has no department:
                    // on update the creator is the only account allowed to change the sharing mode anyway.
                    employee = GetEmployee();
                }

                if (employee == null || !employee.DEPARTMENT_ID.HasValue)
                {
                    LogSystem.Warn("Tai khoan chua khai bao khoa nen khong chia se theo khoa duoc. loginName=" + loginName);
                    return false;
                }

                departmentId = employee.DEPARTMENT_ID;
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }
    }
}
