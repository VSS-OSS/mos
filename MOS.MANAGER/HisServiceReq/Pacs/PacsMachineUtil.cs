using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Config;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq.Pacs
{
    /// <summary>
    /// Tim may thuc hien trong danh muc HIS_MACHINE theo ma/ten PACS gui ve.
    /// Thu tu uu tien: khop chinh xac ma may -> khop chinh xac ten may -> chua (Contains) ma/ten.
    /// O moi buoc, may dang hoat dong (IS_ACTIVE = 1) duoc lay truoc may da khoa.
    /// Truoc day cac luong doc file (Sancy, Bach Khoa) chi dung Contains + FirstOrDefault nen ma "043"
    /// khop nham may cu "600043" da khoa (viec 63510), XML3 ra sai/trong ma may.
    /// </summary>
    class PacsMachineUtil
    {
        /// <summary>
        /// Tim may theo ma hoac ten PACS gui (dung cho luong doc file ORU: Sancy, Bach Khoa).
        /// </summary>
        internal static HIS_MACHINE FindByCodeOrName(string machine)
        {
            HIS_MACHINE result = null;
            try
            {
                if (String.IsNullOrWhiteSpace(machine))
                {
                    return null;
                }
                string key = machine.Trim();
                List<HIS_MACHINE> machines = HisMachineCFG.DATA;
                if (machines == null || machines.Count == 0)
                {
                    return null;
                }

                result = PreferActive(machines.Where(o => IsEqual(o.MACHINE_CODE, key)));
                if (result == null)
                {
                    result = PreferActive(machines.Where(o => IsEqual(o.MACHINE_NAME, key)));
                }
                if (result == null)
                {
                    result = PreferActive(machines.Where(o => IsContains(o.MACHINE_CODE, key) || IsContains(o.MACHINE_NAME, key)));
                    if (result != null)
                    {
                        LogSystem.Warn(string.Format("PACS gui ma may '{0}' khong khop chinh xac danh muc, lay theo khop gan dung: ID={1}, MACHINE_CODE={2}, MACHINE_NAME={3}, IS_ACTIVE={4}", key, result.ID, result.MACHINE_CODE, result.MACHINE_NAME, result.IS_ACTIVE));
                    }
                }
                if (result == null)
                {
                    LogSystem.Warn(string.Format("PACS gui ma may '{0}' khong khop may nao trong danh muc HIS_MACHINE, khong ghi may thuc hien", key));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        /// <summary>
        /// Tim may theo ma chinh xac (dung cho luong API UpdateResult / UpdateResultHl7).
        /// Giu nguyen nghia khop chinh xac nhu truoc, chi them uu tien may dang hoat dong khi trung ma.
        /// </summary>
        internal static HIS_MACHINE FindByCode(string machineCode)
        {
            HIS_MACHINE result = null;
            try
            {
                if (String.IsNullOrWhiteSpace(machineCode))
                {
                    return null;
                }
                List<HIS_MACHINE> machines = HisMachineCFG.DATA;
                if (machines == null || machines.Count == 0)
                {
                    return null;
                }
                result = PreferActive(machines.Where(o => o.MACHINE_CODE == machineCode));
                if (result == null)
                {
                    LogSystem.Warn(string.Format("PACS gui ma may '{0}' khong khop may nao trong danh muc HIS_MACHINE, khong ghi may thuc hien", machineCode));
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = null;
            }
            return result;
        }

        private static HIS_MACHINE PreferActive(IEnumerable<HIS_MACHINE> candidates)
        {
            if (candidates == null)
            {
                return null;
            }
            List<HIS_MACHINE> list = candidates.ToList();
            if (list.Count == 0)
            {
                return null;
            }
            HIS_MACHINE active = list.FirstOrDefault(o => o.IS_ACTIVE == 1);
            return active ?? list.First();
        }

        private static bool IsEqual(string value, string key)
        {
            return !String.IsNullOrWhiteSpace(value) && String.Equals(value.Trim(), key, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsContains(string value, string key)
        {
            return !String.IsNullOrWhiteSpace(value) && value.ToLower().Contains(key.ToLower());
        }
    }
}
