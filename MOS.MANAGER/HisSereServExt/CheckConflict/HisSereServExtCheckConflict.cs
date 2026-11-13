using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisMachine;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServExt.CheckConflict
{
    class HisSereServExtCheckConflict : BusinessBase
    {
        /// <summary>
        /// Ky tu ngan cach danh sach may trong MACHINE_IDS, MACHINE_CODES.
        /// Du lieu that duoc man Xu ly dich vu CLS va man Xu ly PTTT ghi bang dau CHAM PHAY,
        /// nhung van chap nhan ca dau phay de doc duoc du lieu cu.
        /// </summary>
        private static readonly char[] MACHINE_SEPARATORS = new char[] { ';', ',' };

        internal HisSereServExtCheckConflict()
            : base()
        {
        }

        internal HisSereServExtCheckConflict(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(List<HIS_SERE_SERV_EXT> inputData, ref HisSereServExtConflictResultSDO result)
        {
            bool success = false;
            try
            {
                result = new HisSereServExtConflictResultSDO
                {
                    ConflictDetails = new List<ConflictDetailSDO>()
                };

                if (!IsNotNullOrEmpty(inputData))
                    return true;

                // Lay toan bo may cua du lieu dau vao.
                // TH1: chi 1 may => khong co MACHINE_IDS, lay theo MACHINE_ID
                // TH2: nhieu may => MACHINE_IDS chua toan bo may, bao gom ca may hien tai MACHINE_ID
                List<long> machineIds = GetDistinctMachineIds(inputData);

                if (!IsNotNullOrEmpty(machineIds))
                    return true;

                List<HIS_MACHINE> machines = new HisMachineGet().GetByIds(machineIds);
                if (!IsNotNullOrEmpty(machines))
                    return true;

                // Lọc chỉ các machine có config conflict
                var validMachines = machines.Where(m => m.CONFIG_TIME_CONFLICT == 1 || m.CONFIG_TIME_CONFLICT == 2).ToList();
                if (!IsNotNullOrEmpty(validMachines))
                    return true;

                var machineMap = validMachines.ToDictionary(o => o.ID);
                var validMachineIds = validMachines.Select(m => m.ID).ToList();
                var validMachineIdSet = new HashSet<long>(validMachineIds);
                var allExtsForMachines = LoadAllExtsForMachines(validMachineIds, inputData);
                if (!IsNotNullOrEmpty(allExtsForMachines))
                    return true;
                List<long> allSereServIds = allExtsForMachines.Select(o => o.SERE_SERV_ID).Distinct().ToList();
                List<HIS_SERE_SERV> allSereServs = new HisSereServGet().GetByIds(allSereServIds);

                if (!IsNotNullOrEmpty(allSereServs))
                    return true;

                var sereServMap = allSereServs.ToDictionary(o => o.ID);
                // Lọc các sereServ hợp lệ (không bị xóa, không phải expend)
                var validSereServIds = new HashSet<long>(allSereServs.Where(o => o.IS_DELETE != IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE && o.IS_EXPEND != IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE).Select(o => o.ID));
                List<long> allServiceReqIds = allSereServs.Where(o => o.SERVICE_REQ_ID.HasValue).Select(o => o.SERVICE_REQ_ID.Value).Distinct().ToList();

                Dictionary<long, HIS_SERVICE_REQ> serviceReqMap = new Dictionary<long, HIS_SERVICE_REQ>();
                if (IsNotNullOrEmpty(allServiceReqIds))
                {
                    List<HIS_SERVICE_REQ> allServiceReqs = new HisServiceReqGet().GetByIds(allServiceReqIds);
                    if (IsNotNullOrEmpty(allServiceReqs))
                    {
                        serviceReqMap = allServiceReqs.ToDictionary(o => o.ID);
                    }
                }

                // 1 ban ghi co the chiem nhieu may => trai ban ghi ra tung may de so trung gio theo tung may
                var extsGroupByMachine = GroupByMachine(
                    allExtsForMachines.Where(ext => ext.BEGIN_TIME.HasValue && ext.END_TIME.HasValue && validSereServIds.Contains(ext.SERE_SERV_ID)),
                    validMachineIdSet);
                var groupedByMachine = GroupByMachine(inputData, validMachineIdSet);

                foreach (var machineGroup in groupedByMachine)
                {
                    long machineId = machineGroup.Key;

                    HIS_MACHINE machine;
                    if (!machineMap.TryGetValue(machineId, out machine))
                        continue;

                    List<HIS_SERE_SERV_EXT> machineExts;
                    if (!extsGroupByMachine.TryGetValue(machineId, out machineExts) || !IsNotNullOrEmpty(machineExts))
                        continue;

                    ConflictDetailSDO conflictDetail = null;
                    // Sử dụng HashSet để kiểm tra trùng nhanh hơn
                    var existingIds = new HashSet<long>();

                    foreach (var inputExt in machineGroup.Value)
                    {
                        if (!inputExt.BEGIN_TIME.HasValue || !inputExt.END_TIME.HasValue)
                            continue;

                        // Tìm conflict trong memory thay vì query database
                        List<HIS_SERE_SERV_EXT> conflictingExts = FindConflictingServicesInMemory(
                            inputExt, machineExts, validSereServIds, sereServMap);

                        if (!IsNotNullOrEmpty(conflictingExts))
                            continue;

                        if (conflictDetail == null)
                        {
                            conflictDetail = result.ConflictDetails.FirstOrDefault(o => o.MachineId == machineId);
                            if (conflictDetail == null)
                            {
                                conflictDetail = new ConflictDetailSDO
                                {
                                    MachineId = machineId,
                                    MachineCode = machine.MACHINE_CODE,
                                    MachineName = machine.MACHINE_NAME,
                                    ConfigTimeConflict = machine.CONFIG_TIME_CONFLICT,
                                    ConflictSereServExts = new List<ConflictSereServExtSDO>()
                                };
                                result.ConflictDetails.Add(conflictDetail);
                            }

                            foreach (var exist in conflictDetail.ConflictSereServExts)
                            {
                                existingIds.Add(exist.ID);
                            }
                        }

                        foreach (var conflict in conflictingExts)
                        {
                            if (existingIds.Contains(conflict.ID))
                                continue;

                            HIS_SERE_SERV sereServ;
                            sereServMap.TryGetValue(conflict.SERE_SERV_ID, out sereServ);

                            HIS_SERVICE_REQ serviceReq = null;
                            if (sereServ != null && sereServ.SERVICE_REQ_ID.HasValue)
                            {
                                serviceReqMap.TryGetValue(sereServ.SERVICE_REQ_ID.Value, out serviceReq);
                            }

                            conflictDetail.ConflictSereServExts.Add(new ConflictSereServExtSDO
                            {
                                ID = conflict.ID,
                                MACHINE_ID = conflict.MACHINE_ID,
                                MACHINE_CODE = conflict.MACHINE_CODE,
                                MACHINE_IDS = conflict.MACHINE_IDS,
                                MACHINE_CODES = conflict.MACHINE_CODES,
                                TDL_SERVICE_REQ_ID = sereServ != null ? sereServ.SERVICE_REQ_ID : conflict.TDL_SERVICE_REQ_ID,
                                SERVICE_REQ_CODE = serviceReq != null ? serviceReq.SERVICE_REQ_CODE : null,
                                BEGIN_TIME = conflict.BEGIN_TIME,
                                END_TIME = conflict.END_TIME
                            });

                            existingIds.Add(conflict.ID);
                        }
                    }
                }

                if (IsNotNullOrEmpty(result.ConflictDetails))
                {
                    result.HasConflict = true;
                    result.HasBlock = result.ConflictDetails.Any(o => o.ConfigTimeConflict == 2);
                    result.HasWarning = result.ConflictDetails.Any(o => o.ConfigTimeConflict == 1) && !result.HasBlock;
                }

                success = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                success = false;
            }

            return success;
        }

        /// <summary>
        /// Lay danh sach may ma 1 ban ghi HIS_SERE_SERV_EXT dang chiem giu.
        /// TH1: chi 1 may => khong co MACHINE_IDS, lay theo MACHINE_ID.
        /// TH2: nhieu may => MACHINE_IDS chua toan bo may (da bao gom may hien tai MACHINE_ID).
        /// </summary>
        private List<long> GetMachineIds(HIS_SERE_SERV_EXT ext)
        {
            List<long> machineIds = new List<long>();
            if (ext == null)
                return machineIds;

            if (!string.IsNullOrWhiteSpace(ext.MACHINE_IDS))
            {
                string[] tokens = ext.MACHINE_IDS.Split(MACHINE_SEPARATORS, StringSplitOptions.RemoveEmptyEntries);
                foreach (string token in tokens)
                {
                    long machineId;
                    if (long.TryParse(token.Trim(), out machineId) && !machineIds.Contains(machineId))
                    {
                        machineIds.Add(machineId);
                    }
                }
            }

            // Du lieu nhieu may luon co may hien tai, van bo sung de phong du lieu cu/khong dong bo
            if (ext.MACHINE_ID.HasValue && !machineIds.Contains(ext.MACHINE_ID.Value))
            {
                machineIds.Add(ext.MACHINE_ID.Value);
            }

            return machineIds;
        }

        /// <summary>
        /// Lay danh sach id may khong trung nhau cua toan bo du lieu dau vao
        /// </summary>
        private List<long> GetDistinctMachineIds(List<HIS_SERE_SERV_EXT> exts)
        {
            List<long> machineIds = new List<long>();
            HashSet<long> added = new HashSet<long>();
            foreach (var ext in exts)
            {
                foreach (long machineId in GetMachineIds(ext))
                {
                    if (added.Add(machineId))
                    {
                        machineIds.Add(machineId);
                    }
                }
            }
            return machineIds;
        }

        /// <summary>
        /// Trai cac ban ghi theo tung may, 1 ban ghi nhieu may se xuat hien o tat ca cac may cua no
        /// </summary>
        private Dictionary<long, List<HIS_SERE_SERV_EXT>> GroupByMachine(IEnumerable<HIS_SERE_SERV_EXT> exts, HashSet<long> validMachineIds)
        {
            var result = new Dictionary<long, List<HIS_SERE_SERV_EXT>>();
            foreach (var ext in exts)
            {
                foreach (long machineId in GetMachineIds(ext))
                {
                    if (!validMachineIds.Contains(machineId))
                        continue;

                    List<HIS_SERE_SERV_EXT> machineExts;
                    if (!result.TryGetValue(machineId, out machineExts))
                    {
                        machineExts = new List<HIS_SERE_SERV_EXT>();
                        result.Add(machineId, machineExts);
                    }
                    machineExts.Add(ext);
                }
            }
            return result;
        }

        /// <summary>
        /// Load tất cả HIS_SERE_SERV_EXT cho nhiều machine trong 1 query
        /// </summary>
        private List<HIS_SERE_SERV_EXT> LoadAllExtsForMachines(List<long> machineIds, List<HIS_SERE_SERV_EXT> inputData)
        {
            List<HIS_SERE_SERV_EXT> result = new List<HIS_SERE_SERV_EXT>();
            try
            {
                long? minBeginTime = inputData.Where(o => o.BEGIN_TIME.HasValue).Min(o => (long?)o.BEGIN_TIME.Value);
                long? maxEndTime = inputData.Where(o => o.END_TIME.HasValue).Max(o => (long?)o.END_TIME.Value);
                if (minBeginTime.HasValue && maxEndTime.HasValue)
                {
                    // lay danh sach SS_EXT theo ID may truyen len, xu ly DIC cho tang toc do xu ly, dung sql lay voi dieu kien co begintime <
                    // ban ghi dat nhieu may thi may nam trong MACHINE_IDS nen phai lay them theo truong nay.
                    // MACHINE_IDS duoc ghi bang dau CHAM PHAY nen phai doi ve dau phay truoc khi do bang INSTR,
                    // neu do thang bang dau phay thi bo sot toan bo ban ghi nhieu may.
                    string machineIdsCondition = string.Join(" OR ", machineIds.Select(o => string.Format("INSTR(',' || REPLACE(MACHINE_IDS, ';', ',') || ',', ',{0},') > 0", o)).ToList());
                    string query = "SELECT * FROM HIS_SERE_SERV_EXT WHERE 1=1";
                    query += " AND IS_ACTIVE = 1 AND IS_DELETE = 0";
                    query += string.Format(" AND ((MACHINE_ID IS NOT NULL AND MACHINE_ID IN ({0})) OR (MACHINE_IDS IS NOT NULL AND ({1})))", string.Join(", ", machineIds), machineIdsCondition);
                    query += string.Format(" AND (BEGIN_TIME IS NOT NULL AND BEGIN_TIME < {0} AND END_TIME IS NOT NULL AND END_TIME > {1})", maxEndTime.Value, minBeginTime.Value);
                    LogSystem.Info("Query ssExtMachineAlls is taken:" + query);
                    result = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV_EXT>(query);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// Tìm conflict trong memory thay vì query database
        /// </summary>
        private List<HIS_SERE_SERV_EXT> FindConflictingServicesInMemory(
            HIS_SERE_SERV_EXT inputExt,
            List<HIS_SERE_SERV_EXT> machineExts,
            HashSet<long> validSereServIds,
            Dictionary<long, HIS_SERE_SERV> sereServMap)
        {
            List<HIS_SERE_SERV_EXT> result = new List<HIS_SERE_SERV_EXT>();

            try
            {
                long inputBeginTime = inputExt.BEGIN_TIME.Value;
                long inputEndTime = inputExt.END_TIME.Value;

                foreach (var ext in machineExts)
                {
                    // Đã lọc validSereServIds và có BEGIN_TIME, END_TIME khi tạo machineExts
                    // Bo qua chinh ban ghi dang duoc kiem tra (truong hop sua lai lich da luu)
                    if (inputExt.ID != 0 && ext.ID == inputExt.ID)
                        continue;

                    // Kiểm tra overlap: không overlap nếu ext kết thúc trước input bắt đầu hoặc ext bắt đầu sau input kết thúc
                    if (ext.BEGIN_TIME.Value >= inputEndTime || ext.END_TIME.Value <= inputBeginTime)
                        continue;

                    // Kiểm tra không phải cùng service request
                    HIS_SERE_SERV sereServ;
                    if (sereServMap.TryGetValue(ext.SERE_SERV_ID, out sereServ))
                    {
                        if (sereServ.SERVICE_REQ_ID == inputExt.TDL_SERVICE_REQ_ID)
                            continue;
                    }

                    result.Add(ext);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }

            return result;
        }
    }
}
