using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisMachine;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisSereServTein;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisSereServ.UpdateMachine
{
    internal class HisSereServUpdateMachine : BusinessBase
    {
        private HisSereServExtUpdate hisSSExtUpdate { get; set; }
        private HisSereServTeinUpdate hisSSTeinUpdate { get; set; }
        private HisServiceReqUpdate hisServiceReqUpdate { get; set; }
        private HisSereServExtCreate hisSereServExtCreate { get; set; }
        internal HisSereServUpdateMachine()
            : base()
        {
            this.Init();
        }

        internal HisSereServUpdateMachine(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisSSExtUpdate = new HisSereServExtUpdate(param);
            this.hisSSTeinUpdate = new HisSereServTeinUpdate(param);
            this.hisServiceReqUpdate = new HisServiceReqUpdate(param);
            this.hisSereServExtCreate = new HisSereServExtCreate(param);
        }

        internal bool Run(List<HisSereServUpdateMachineSDO> data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                if (!IsNotNullOrEmpty(data))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("HisSereServUpdateMachineSDO ko hop le");
                    return false;
                }
                List<long> serviceReqIds = data.Select(o => o.ServiceReqID).Distinct().ToList();
                List<HIS_SERVICE_REQ> serviceReqAlls = new HisServiceReqGet().GetByIds(serviceReqIds);

                HisSereServUpdateMachineCheck checker = new HisSereServUpdateMachineCheck(param);
                valid = valid && checker.IsValidUpdateMachine(serviceReqAlls);

                if (valid)
                {
                    List<long> machineIds = data.Select(o => o.MachineId).Distinct().ToList();
                    List<long> sereServIds = data.Select(o => o.SereServID ?? 0).Distinct().ToList();
                    sereServIds.Remove(0);

                    List<HIS_SERE_SERV_EXT> ssExtAlls = new HisSereServExtGet().GetByServiceReqIds(serviceReqIds);
                    if (IsNotNullOrEmpty(ssExtAlls))
                    {
                        List<long> machineIdExts = ssExtAlls.Select(o => o.MACHINE_ID ?? 0).ToList();
                        machineIdExts.Remove(0);
                        if (IsNotNullOrEmpty(machineIdExts))
                            machineIds.AddRange(machineIdExts);
                    }

                    List<HIS_MACHINE> machineAlls = new HisMachineGet().GetByIds(machineIds);
                    List<HIS_SERE_SERV_TEIN> ssTeinAlls = new HisSereServTeinGet().GetViewByServiceReqIds(serviceReqIds);
                    List<HIS_SERE_SERV> sereServAlls = null;
                    List<HIS_SERE_SERV_EXT> ssExtCreates = new List<HIS_SERE_SERV_EXT>();
                    List<HIS_SERE_SERV> sereServCre = new List<HIS_SERE_SERV>();

                    if (IsNotNullOrEmpty(sereServIds))
                    {
                        sereServAlls = new HisSereServGet().GetByIds(sereServIds);
                    }
                    if (!IsNotNullOrEmpty(ssExtAlls))
                    {
                        sereServCre = new HisSereServGet().GetByServiceReqIds(serviceReqAlls.Select(o => o.ID).ToList());
                    }
                    else
                    {

                        if (!IsNotNullOrEmpty(sereServAlls))
                        {
                            List<long> serviceReqIdssExts = ssExtAlls.Select(o => o.TDL_SERVICE_REQ_ID ?? 0).Distinct().ToList();
                            serviceReqIdssExts.Remove(0);

                            List<HIS_SERVICE_REQ> serviceReqErrors = serviceReqAlls.Where(o => !serviceReqIdssExts.Contains(o.ID)).ToList();
                            if (IsNotNullOrEmpty(serviceReqErrors))
                            {
                                sereServCre = new HisSereServGet().GetByServiceReqIds(serviceReqErrors.Select(o => o.ID).ToList());
                            }
                        }
                        else
                        {
                            List<long> sereServIdssExts = ssExtAlls.Select(o => o.SERE_SERV_ID).Distinct().ToList();
                            sereServIdssExts.Remove(0);

                            List<HIS_SERE_SERV> sereServError = sereServAlls.Where(o => !sereServIdssExts.Contains(o.ID)).ToList();
                            if (IsNotNullOrEmpty(sereServError))
                            {
                                sereServCre = sereServError;
                            }
                        }
                    }
                    if (IsNotNullOrEmpty(sereServCre))
                    {
                        foreach (var item in sereServCre)
                        {
                            HIS_SERE_SERV_EXT extCreate = new HIS_SERE_SERV_EXT();
                            extCreate.SERE_SERV_ID = item.ID;
                            extCreate.TDL_SERVICE_REQ_ID = item.SERVICE_REQ_ID;
                            extCreate.TDL_TREATMENT_ID = item.TDL_TREATMENT_ID;

                            ssExtCreates.Add(extCreate);
                        }
                    }
                    if (IsNotNullOrEmpty(ssExtCreates))
                    {
                        if (!this.hisSereServExtCreate.CreateList(ssExtCreates))
                        {
                            throw new Exception("Tao moi HIS_SERE_SERV_EXT that bai. Ket thuc nghiep vu");
                        }
                        ssExtAlls.AddRange(ssExtCreates);
                    }
                    if (!IsNotNullOrEmpty(machineAlls))
                    {
                        LogSystem.Warn("machineAlls null");
                        return false;
                    }

                    List<HIS_SERE_SERV_EXT> ExtUpdates = new List<HIS_SERE_SERV_EXT>();
                    List<HIS_SERE_SERV_TEIN> TeinUpdates = new List<HIS_SERE_SERV_TEIN>();
                    List<HIS_SERVICE_REQ> hisServiceReqUpdates = new List<HIS_SERVICE_REQ>();
                    List<HIS_SERE_SERV_EXT> ssExtMachineAlls = null;
                    bool ssId = false;
                    List<string> logs = new List<string>();
                    long? minBeginTime = ssExtAlls.Where(o => o.BEGIN_TIME.HasValue).Min(o => (long?)o.BEGIN_TIME.Value);
                    long? maxEndTime = ssExtAlls.Where(o => o.END_TIME.HasValue).Max(o => (long?)o.END_TIME.Value);
                    if (minBeginTime.HasValue && maxEndTime.HasValue)
                    {
                        // lay danh sach SS_EXT theo ID may truyen len, xu ly DIC cho tang toc do xu ly, dung sql lay voi dieu kien co begintime <
                        string query = "SELECT * FROM HIS_SERE_SERV_EXT WHERE 1=1";
                        query += " AND IS_ACTIVE = 1 AND IS_DELETE = 0";
                        query += string.Format(" AND MACHINE_ID IS NOT NULL AND MACHINE_ID IN ({0})", string.Join(", ", data.Select(o => o.MachineId).ToList()));
                        query += string.Format(" AND (BEGIN_TIME IS NOT NULL AND BEGIN_TIME > {0} AND END_TIME IS NOT NULL AND END_TIME < {1})", minBeginTime.Value, maxEndTime.Value);
                        LogSystem.Info("Query ssExtMachineAlls is taken:" + query);
                        ssExtMachineAlls = DAOWorker.SqlDAO.GetSql<HIS_SERE_SERV_EXT>(query);
                    }

                    //List<HIS_SERE_SERV_EXT> ssExtMachineAlls = new HisSereServExtGet().GetByMachineIds(data.Select(o => o.MachineId).ToList());
                    if (IsNotNullOrEmpty(ssExtMachineAlls))
                    {
                        Inventec.Common.Logging.LogSystem.Info("HisSereServUpdateMachine ssExtMachineAlls: " + ssExtMachineAlls.Count());

                        long? beginTime = ssExtMachineAlls.Where(o => o.BEGIN_TIME.HasValue).Min(o => (long?)o.BEGIN_TIME.Value);
                        long? endTime = ssExtMachineAlls.Where(o => o.END_TIME.HasValue).Max(o => (long?)o.END_TIME.Value);
                        if (beginTime.HasValue)
                        {
                            Inventec.Common.Logging.LogSystem.Info("HisSereServUpdateMachine ssExtMachineAlls beginTime min: " + beginTime.ToString());
                        }
                        if (endTime.HasValue)
                        {
                            Inventec.Common.Logging.LogSystem.Info("HisSereServUpdateMachine ssExtMachineAlls endTime min: " + endTime.ToString());
                        }
                    }
                    Dictionary<long, List<HIS_SERE_SERV_EXT>> dicSsExtMachineId = IsNotNullOrEmpty(ssExtMachineAlls)
                        ? ssExtMachineAlls
                            .Where(o => o.MACHINE_ID.HasValue) // Chỉ lấy các bản ghi có ID máy
                            .GroupBy(o => o.MACHINE_ID.Value)  // Nhóm theo ID máy
                            .ToDictionary(g => g.Key, g => g.ToList()) // Chuyển Group thành Dictionary
                        : new Dictionary<long, List<HIS_SERE_SERV_EXT>>();
                    
                    //su dung hashset
                    List<long> ssIdsForConflict = IsNotNullOrEmpty(ssExtMachineAlls) ? new HashSet<long>(ssExtMachineAlls.Select(o => o.SERE_SERV_ID)).ToList() : new List<long>();
                    List<HIS_SERE_SERV> lstSereServAllsForConflict = IsNotNullOrEmpty(ssIdsForConflict) ? new HisSereServGet().GetByIds(ssIdsForConflict) : new List<HIS_SERE_SERV>();

                    foreach (var item in data)
                    {
                        HIS_MACHINE hisMachine = machineAlls.FirstOrDefault(o => o.ID == item.MachineId);
                        if (hisMachine == null)
                            continue;
                        //List<HIS_SERE_SERV_EXT> ssExtMachineAlls = new HisSereServExtGet().GetByMachineId(hisMachine.ID);
                        List<HIS_SERE_SERV_EXT> lstSSextMachine = null;
                        if (dicSsExtMachineId.TryGetValue(hisMachine.ID, out lstSSextMachine))
                        {
                            //List<long> ssIdsForConflict = lstSSextMachine.Select(o => o.SERE_SERV_ID).Distinct().ToList();
                            //su dung hashset
                            List<long> lstSsIdsForConflict = new HashSet<long>(lstSSextMachine.Select(o => o.SERE_SERV_ID)).ToList();
                            //List<HIS_SERE_SERV> sereServAllsForConflict = IsNotNullOrEmpty(ssIdsForConflict) ? new HisSereServGet().GetByIds(ssIdsForConflict) : new List<HIS_SERE_SERV>();
                            List<HIS_SERE_SERV> sereServAllsForConflict = IsNotNullOrEmpty(lstSereServAllsForConflict) ? lstSereServAllsForConflict.Where(o => lstSsIdsForConflict.Contains(o.ID)).ToList() : new List<HIS_SERE_SERV>();
                            List<HIS_SERE_SERV_EXT> currentExts = item.SereServID == null ? ssExtAlls.Where(o => o.TDL_SERVICE_REQ_ID == item.ServiceReqID).ToList() : ssExtAlls.Where(o => o.SERE_SERV_ID == item.SereServID).ToList();

                            foreach (var currentExt in currentExts)
                            {
                                if ((hisMachine.CONFIG_TIME_CONFLICT == 1 || hisMachine.CONFIG_TIME_CONFLICT == 2) && currentExt.BEGIN_TIME != null && currentExt.END_TIME != null)
                                {
                                    var conflictExts = lstSSextMachine.Where(o => o.MACHINE_ID == hisMachine.ID && o.TDL_SERVICE_REQ_ID != currentExt.TDL_SERVICE_REQ_ID && o.BEGIN_TIME < currentExt.END_TIME && o.END_TIME > currentExt.BEGIN_TIME).ToList();

                                    var conflictValidExts = conflictExts.Where(o =>
                                    {
                                        var ss = sereServAllsForConflict.FirstOrDefault(x => x.ID == o.SERE_SERV_ID);
                                        return ss != null && ss.IS_DELETE != 1;
                                    }).ToList();

                                    if (IsNotNullOrEmpty(conflictValidExts))
                                    {
                                        List<string> conflictMsgs = new List<string>();
                                        foreach (var ext in conflictValidExts)
                                        {
                                            //goi api nay bi du, chi can kiem tra TDL_SERVICE_REQ_ID co du lieu khong
                                            //var sr = new HisServiceReqGet().GetById(ext.TDL_SERVICE_REQ_ID ?? 0);
                                            if (ext.TDL_SERVICE_REQ_ID.HasValue)
                                            {
                                                HIS_SERE_SERV ss = sereServAllsForConflict.Where(o => o.ID == ext.SERE_SERV_ID).FirstOrDefault();
                                                var beginTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(ext.BEGIN_TIME ?? 0);
                                                var endTime = Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(ext.END_TIME ?? 0);
                                                conflictMsgs.Add(string.Format("Máy {0} trùng thời gian xử lý dịch vụ: {1} [{2} - {3}]", hisMachine.MACHINE_NAME, ss != null ? ss.TDL_SERVICE_REQ_CODE : "", beginTime.HasValue ? beginTime.Value.ToString("dd/MM/yyyy HH:mm") : "", endTime.HasValue ? endTime.Value.ToString("dd/MM/yyyy HH:mm") : ""));
                                            }
                                        }
                                        string msg = string.Join("\n", conflictMsgs);
                                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSereSev_MayTrungThoiGiann, msg);
                                        throw new Exception(msg);
                                    }
                                }

                                currentExt.MACHINE_ID = hisMachine.ID;
                                currentExt.MACHINE_CODE = hisMachine.MACHINE_CODE;
                                //doi may = dat lai DUNG 1 may, phai ghi de ca danh sach nhieu may dang luu,
                                //neu khong thi XML3 van doc MACHINE_IDS cu va day ra may da bi doi
                                currentExt.MACHINE_IDS = hisMachine.ID.ToString();
                                currentExt.MACHINE_CODES = hisMachine.MACHINE_CODE;
                                ExtUpdates.Add(currentExt);
                            }
                        }
                        

                        if (IsNotNullOrEmpty(ssTeinAlls))
                        {
                            var teins = item.SereServID == null
                                ? ssTeinAlls.Where(o => o.TDL_SERVICE_REQ_ID == item.ServiceReqID).ToList()
                                : ssTeinAlls.Where(o => o.SERE_SERV_ID == item.SereServID).ToList();

                            foreach (var tein in teins)
                            {
                                tein.MACHINE_ID = hisMachine.ID;
                                TeinUpdates.Add(tein);
                            }
                        }

                        ssId = item.SereServID != null;
                    }

                    if (ssId)
                    {
                        foreach (var sr in serviceReqAlls)
                        {
                            List<HIS_SERE_SERV_EXT> hisSSExtServiceReqs = ssExtAlls.Where(o => o.TDL_SERVICE_REQ_ID == sr.ID).ToList();
                            List<string> machineNames = new List<string>();
                            List<string> sereServIdLogs = new List<string>();
                            HIS_SERE_SERV hisSereServ = null;
                            foreach (var ssExt in hisSSExtServiceReqs)
                            {
                                List<HIS_MACHINE> lstMachine = new List<HIS_MACHINE>();
                                HIS_MACHINE machine = machineAlls.FirstOrDefault(o => o.ID == ssExt.MACHINE_ID);
                                //may khong tra duoc trong danh muc thi bo qua, khong them null vao danh sach
                                if (machine != null) lstMachine.Add(machine);
                                if (!string.IsNullOrWhiteSpace(ssExt.MACHINE_IDS))
                                {
                                    List<string> lstMachineId = ssExt.MACHINE_IDS.Split(';').ToList();
                                    List<HIS_MACHINE> lstMachineS = machineAlls.Where(o => o.ID != ssExt.MACHINE_ID && lstMachineId.Contains(o.ID.ToString())).ToList();
                                    lstMachine.AddRange(lstMachineS);
                                }
                                if (IsNotNullOrEmpty(lstMachine))
                                {
                                    machineNames.AddRange(lstMachine.Select(o => o.MACHINE_NAME));
                                    hisSereServ = sereServAlls.FirstOrDefault(o => o.ID == ssExt.SERE_SERV_ID);
                                    if (hisSereServ != null)
                                    {
                                        string ssIdLog = String.Format("SERE_SERV_ID: {0}({1})", hisSereServ.ID, machine != null ? machine.MACHINE_NAME : "");
                                        sereServIdLogs.Add(ssIdLog);
                                    }
                                }
                            }

                            sr.MACHINE_NAMES = string.Join(",", machineNames);
                            hisServiceReqUpdates.Add(sr);

                            if (hisSereServ != null)
                            {
                                string log2 = String.Format("TREATMENT_CODE: {0}. SERVICE_REQ_CODE: {1}. {2}", hisSereServ.TDL_TREATMENT_CODE, hisSereServ.TDL_SERVICE_REQ_CODE, string.Join(".", sereServIdLogs));
                                logs.Add(log2);
                            }
                        }

                    }

                    if (IsNotNullOrEmpty(ssExtAlls) && IsNotNullOrEmpty(ExtUpdates))
                    {
                        if (!this.hisSSExtUpdate.UpdateList(ExtUpdates, ssExtAlls))
                        {
                            throw new Exception("Cap nhat HIS_SERE_SERV_EXT that bai. Ket thuc nghiep vu");
                        }
                    }

                    if (IsNotNullOrEmpty(ssTeinAlls) && IsNotNullOrEmpty(TeinUpdates))
                    {
                        if (!this.hisSSTeinUpdate.UpdateList(TeinUpdates, ssTeinAlls))
                        {
                            throw new Exception("Cap nhat HIS_SERE_SERV_TEIN that bai. Ket thuc nghiep vu");
                        }
                    }
                    if (IsNotNullOrEmpty(serviceReqAlls))
                    {
                        if (!this.hisServiceReqUpdate.UpdateList(hisServiceReqUpdates, serviceReqAlls))
                        {
                            throw new Exception("Cap nhat HIS_SERVICE_REQ that bai. Ket thuc nghiep vu");
                        }
                    }
                    new EventLogGenerator(EventLog.Enum.ThayDoiMayXuLyChoDichVu, logs).Run();
                    result = true;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
            }
            return result;
        }

        private void RollbackData()
        {
            this.hisSSExtUpdate.RollbackData();
            this.hisServiceReqUpdate.RollbackData();
            this.hisSSTeinUpdate.RollbackData();
        }
    }
}
