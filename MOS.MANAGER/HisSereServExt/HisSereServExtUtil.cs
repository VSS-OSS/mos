using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.EventLogUtil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisSereServExt
{
    class HisSereServExtUtil
    {
        public static void SetTdl(HIS_SERE_SERV_EXT ssExt, HIS_SERVICE_REQ serviceReq)
        {
            if (ssExt != null && serviceReq != null)
            {
                ssExt.TDL_SERVICE_REQ_ID = serviceReq.ID;
                ssExt.TDL_TREATMENT_ID = serviceReq.TREATMENT_ID;
            }
        }

        public static void SetTdl(HIS_SERE_SERV_EXT ssExt, HIS_SERE_SERV sereServ)
        {
            if (ssExt != null && sereServ != null)
            {
                ssExt.SERE_SERV_ID = sereServ.ID;
                ssExt.TDL_SERVICE_REQ_ID = sereServ.SERVICE_REQ_ID;
                ssExt.TDL_TREATMENT_ID = sereServ.TDL_TREATMENT_ID;
            }
        }

        /// <summary>
        /// Ky tu ngan cach danh sach may trong MACHINE_IDS, MACHINE_CODES.
        /// May tram ghi bang dau CHAM PHAY, van chap nhan dau phay de doc duoc du lieu cu.
        /// </summary>
        private static readonly char[] MACHINE_SEPARATORS = new char[] { ';', ',' };

        /// <summary>
        /// Tach chuoi ID may (vd "12;15") thanh danh sach id, bo trung va bo gia tri khong hop le.
        /// </summary>
        public static List<long> ParseMachineIds(string machineIds)
        {
            List<long> result = new List<long>();
            try
            {
                if (string.IsNullOrWhiteSpace(machineIds))
                {
                    return result;
                }

                string[] tokens = machineIds.Split(MACHINE_SEPARATORS, StringSplitOptions.RemoveEmptyEntries);
                foreach (string token in tokens)
                {
                    long machineId;
                    if (long.TryParse(token.Trim(), out machineId) && machineId > 0 && !result.Contains(machineId))
                    {
                        result.Add(machineId);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// Cac may ma 1 ban ghi HIS_SERE_SERV_EXT dang dat, theo dung thu tu nguoi dung da chon.
        /// Uu tien MACHINE_IDS (dat nhieu may), chua co thi lay MACHINE_ID (du lieu cu, 1 may).
        /// </summary>
        public static List<long> GetMachineIds(HIS_SERE_SERV_EXT ssExt)
        {
            List<long> result = new List<long>();
            if (ssExt == null)
            {
                return result;
            }

            result = ParseMachineIds(ssExt.MACHINE_IDS);
            if (result.Count == 0 && ssExt.MACHINE_ID.HasValue && ssExt.MACHINE_ID.Value > 0)
            {
                result.Add(ssExt.MACHINE_ID.Value);
            }
            return result;
        }

        public static void Log(HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ, HIS_SERE_SERV_EXT sereServExt)
        {
            try
            {
                if (sereServ != null && sereServExt != null)
                {
                    HIS_MACHINE machine = MOS.MANAGER.Config.HisMachineCFG.DATA.FirstOrDefault(o => o.ID == sereServExt.MACHINE_ID);
                    string machineName = sereServExt.MACHINE_CODE;
                    if (machine != null)
                    {
                        machineName = machine.MACHINE_CODE + " - " + machine.MACHINE_NAME;
                    }

                    new EventLogGenerator(EventLog.Enum.HisSereServExt_TraKetQua, sereServExt.SUBCLINICAL_RESULT_LOGINNAME, sereServExt.SUBCLINICAL_RESULT_USERNAME, sereServExt.SUBCLINICAL_NURSE_LOGINNAME, sereServExt.SUBCLINICAL_NURSE_USERNAME, sereServ.TDL_SERVICE_NAME, machineName, sereServExt.DESCRIPTION, sereServExt.CONCLUDE, sereServExt.NOTE, sereServExt.RESULT_READ_TIME).TreatmentCode(sereServ.TDL_TREATMENT_CODE).ServiceReqCode(sereServ.TDL_SERVICE_REQ_CODE).Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }


        /// <summary>
        /// Log PTTT machine change (add / change / remove / remove all) of one service.
        /// Compare by set of machine ids, order-only change is not logged.
        /// Never throws: logging failure must not rollback business data.
        /// </summary>
        /// <param name="oldMachineIds">Machine ids saved in DB before update (empty when ext did not exist)</param>
        /// <param name="newExt">Ext saved from request</param>
        public static void LogPtttMachineChange(HIS_SERVICE_REQ serviceReq, HIS_SERE_SERV sereServ, List<long> oldMachineIds, HIS_SERE_SERV_EXT newExt)
        {
            try
            {
                if (serviceReq == null || sereServ == null || newExt == null)
                {
                    return;
                }

                List<long> oldIds = oldMachineIds ?? new List<long>();
                List<long> newIds = GetMachineIds(newExt);
                // Machine lists have only a few items so Contains is acceptable
                List<long> addedIds = newIds.Where(o => !oldIds.Contains(o)).ToList();
                List<long> removedIds = oldIds.Where(o => !newIds.Contains(o)).ToList();
                if (addedIds.Count == 0 && removedIds.Count == 0)
                {
                    return;
                }

                new EventLogGenerator(EventLog.Enum.HisServiceReq_PtttCapNhatMayThucHien,
                        sereServ.TDL_SERVICE_NAME,
                        GetMachineDisplay(oldIds),
                        GetMachineDisplay(newIds),
                        GetMachineDisplay(addedIds),
                        GetMachineDisplay(removedIds))
                    .TreatmentCode(serviceReq.TDL_TREATMENT_CODE)
                    .ServiceReqCode(serviceReq.SERVICE_REQ_CODE)
                    .Run();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Format "(CODE - NAME, ...)" keeping user-selected order.
        /// Machine not found in cache (deleted) is shown by its id.
        /// </summary>
        private static string GetMachineDisplay(List<long> machineIds)
        {
            if (machineIds == null || machineIds.Count == 0)
            {
                return "()";
            }

            Dictionary<long, HIS_MACHINE> dicMachine = new Dictionary<long, HIS_MACHINE>();
            if (MOS.MANAGER.Config.HisMachineCFG.DATA != null)
            {
                foreach (HIS_MACHINE machine in MOS.MANAGER.Config.HisMachineCFG.DATA.Where(o => machineIds.Contains(o.ID)))
                {
                    dicMachine[machine.ID] = machine;
                }
            }

            List<string> names = new List<string>();
            foreach (long id in machineIds)
            {
                HIS_MACHINE machine;
                names.Add(dicMachine.TryGetValue(id, out machine)
                    ? machine.MACHINE_CODE + " - " + machine.MACHINE_NAME
                    : id.ToString());
            }
            return "(" + String.Join(", ", names) + ")";
        }
    }
}
