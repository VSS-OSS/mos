using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisEkip;
using MOS.MANAGER.HisEkipUser;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServ.CheckExecuteTimes;
using MOS.MANAGER.HisSereServPttt;
using MOS.MANAGER.HisSereServSuin;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.CheckSurgSimultaneily;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.Token;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisSereServExt
{
    partial class HisSereServExtCreate : BusinessBase
    {
        private List<HIS_SERE_SERV_EXT> recentHisSereServExts = new List<HIS_SERE_SERV_EXT>();
        private HIS_EKIP recentEkip;
        private List<HIS_EKIP_USER> recentEkipUsers;
        private HIS_SERE_SERV recentSereServ;
        private HIS_SERVICE_REQ recentServiceReq;
        private HIS_SERE_SERV_PTTT recentSereServPttt;
        private List<HIS_SERE_SERV_SUIN> recentSereServSuin = new List<HIS_SERE_SERV_SUIN>();

        private HisEkipUserCreate hisEkipUserCreate;
        private HisEkipUserTruncate hisEkipUserTruncate;
        private HisEkipUserUpdate hisEkipUserUpdate;
        private HisEkipCreate hisEkipCreate;
        private HisSereServUpdate hisSereServUpdate;
        private HisServiceReqUpdate hisServiceReqUpdate;
        private HisSereServPtttCreate hisSereServPtttCreate;
        private HisSereServPtttUpdate hisSereServPtttUpdate;
        private HisSereServSuinCreate hisSereServSuinCreate;
        private HisSereServSuinUpdate hisSereServSuinUpdate;

        internal HisSereServExtCreate()
            : base()
        {

        }

        internal HisSereServExtCreate(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisEkipUserTruncate = new HisEkipUserTruncate(param);
            this.hisEkipUserUpdate = new HisEkipUserUpdate(param);
            this.hisEkipUserCreate = new HisEkipUserCreate(param);
            this.hisEkipCreate = new HisEkipCreate(param);
            this.hisSereServUpdate = new HisSereServUpdate(param);
            this.hisServiceReqUpdate = new HisServiceReqUpdate(param);
            this.hisSereServPtttCreate = new HisSereServPtttCreate(param);
            this.hisSereServPtttUpdate = new HisSereServPtttUpdate(param);
            this.hisSereServSuinCreate = new HisSereServSuinCreate(param);
            this.hisSereServSuinUpdate = new HisSereServSuinUpdate(param);
        }

        internal bool Create(HIS_SERE_SERV_EXT data)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisSereServExtCheck checker = new HisSereServExtCheck(param);
                valid = valid && checker.VerifyRequireField(data);
                if (valid)
                {
                    if (!DAOWorker.HisSereServExtDAO.Create(data))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServExt_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSereServExt that bai." + LogUtil.TraceData("data", data));
                    }
                    this.recentHisSereServExts.Add(data);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        internal bool Create(HisSereServExtSDO data, ref HisSereServExtWithFileSDO hisSereServExtWithFileSDO)
        {
            bool result = false;
            try
            {
                HIS_TREATMENT treatment = null;
                V_HIS_SERVICE service = null;
                bool valid = true;
                HisSereServExtCheck checker = new HisSereServExtCheck(param);
                HisSereServCheck sereServChecker = new HisSereServCheck(param);
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);
                CheckSurgSimultaneilyProcessor simultaneilyChecker = new CheckSurgSimultaneilyProcessor(param);
                CheckExecuteTimesProcessor executeTimesChecker = new CheckExecuteTimesProcessor(param);

                valid = valid && checker.VerifyRequireField(data.HisSereServExt);
                valid = valid && sereServChecker.VerifyId(data.HisSereServExt.SERE_SERV_ID, ref recentSereServ);
                valid = valid && treatmentChecker.CheckRecordInspection(recentSereServ.SERVICE_REQ_ID);
                valid = valid && recentSereServ.TDL_TREATMENT_ID.HasValue;
                valid = valid && treatmentChecker.VerifyId(recentSereServ.TDL_TREATMENT_ID.Value, ref treatment);
                //valid = valid && checker.IsValidLoginName(data, this.recentSereServ);
                valid = valid && checker.CheckSurgQuota(recentSereServ, data.HisEkipUsers);
                if (HisServiceReqCFG.IS_CHECK_SIMULTANEITY && data.HisSereServExt != null && data.HisSereServExt.BEGIN_TIME.HasValue && data.HisSereServExt.END_TIME.HasValue)
                {
                    service = HisServiceCFG.DATA_VIEW.FirstOrDefault(o => o.ID == recentSereServ.SERVICE_ID);
                    if (service != null && (!service.ALLOW_SIMULTANEITY.HasValue || service.ALLOW_SIMULTANEITY.Value != Constant.IS_TRUE))
                    {
                        SurgUpdateSDO sugr = new SurgUpdateSDO();
                        sugr.SereServId = recentSereServ.ID;
                        sugr.EkipUsers = data.HisEkipUsers;
                        sugr.SereServExt = data.HisSereServExt;

                        valid = valid && simultaneilyChecker.CheckConflig(sugr, treatment);
                    }
                }
                if (HisServiceReqCFG.ASSIGN_SERVICE_SIMULTANEITY_OPTION && data.HisSereServExt != null && data.HisSereServExt.BEGIN_TIME.HasValue && data.HisSereServExt.END_TIME.HasValue)
                {
                    List<string> loginnames = new List<string>();
                    if (IsNotNullOrEmpty(data.HisEkipUsers))
                    {
                        List<HIS_EXECUTE_ROLE> roles = HisExecuteRoleCFG.DATA.Where(o => o.ALLOW_SIMULTANEITY != Constant.IS_TRUE).ToList();
                        List<long> executeRoleIds = roles.Select(o => o.ID).ToList();
                        List<HIS_EKIP_USER> ekipUsers = data.HisEkipUsers.Where(o => executeRoleIds.Contains(o.EXECUTE_ROLE_ID)).ToList();

                        loginnames = ekipUsers.Select(o => o.LOGINNAME).ToList();
                    }
                    else
                    {
                        string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                        if (!string.IsNullOrWhiteSpace(loginname))
                        {
                            loginnames.Add(loginname);
                        }
                    }

                    HisSereServCheckExecuteTimesSDO sdo = new HisSereServCheckExecuteTimesSDO();
                    sdo.TreatmentId = treatment.ID;
                    sdo.Loginnames = loginnames;
                    sdo.ExecuteTime = new ExecuteTime();
                    sdo.ExecuteTime.BeginTime = data.HisSereServExt.BEGIN_TIME.Value;
                    sdo.ExecuteTime.EndTime = data.HisSereServExt.END_TIME.Value;

                    valid = valid && executeTimesChecker.CheckExecuteTimeLoginNames(sdo);
                }
                
                if (valid)
                {
                    List<HIS_SERE_SERV_SUIN> createSereServSuins = null;
                    List<HIS_SERE_SERV_SUIN> updateSereServSuins = null;
                    hisSereServExtWithFileSDO = new HisSereServExtWithFileSDO();
                    bool hasSelectedMachine = false;
                    bool hasChangedResultInfo = false;
                    this.ProcessSereServExt(data, ref hasSelectedMachine, ref hasChangedResultInfo);
                    this.ProcessSereServPttt(data);
                    this.ProcessEkip(data);
                    this.ProcessSereServ(data);
                    this.ProcessServiceReq(hasSelectedMachine, data, hasChangedResultInfo);
                    this.ProcessUpdateSereServSuin(data, this.recentServiceReq, ref updateSereServSuins);
                    this.CreateSereServSuin(data, this.recentServiceReq, ref createSereServSuins);
                    if (IsNotNullOrEmpty(createSereServSuins))
                    {
                        this.recentSereServSuin.AddRange(createSereServSuins);
                    }
                    if (IsNotNullOrEmpty(updateSereServSuins))
                    {
                        this.recentSereServSuin.AddRange(updateSereServSuins);
                    }
                    HisSereServExtUtil.Log(this.recentServiceReq, this.recentSereServ, data.HisSereServExt);
                    if (hasSelectedMachine)
                    {
                        new EventLogGenerator(EventLog.Enum.ChonMayXuLyChoDichVu, this.recentServiceReq.MACHINE_NAMES)
                        .TreatmentCode(this.recentServiceReq.TDL_TREATMENT_CODE)
                        .ServiceReqCode(this.recentServiceReq.SERVICE_REQ_CODE)
                        .Run();
                    }
                    
                    hisSereServExtWithFileSDO.SereServExt = this.recentHisSereServExts != null ? this.recentHisSereServExts.FirstOrDefault() : null;
                    hisSereServExtWithFileSDO.SereServPttt = this.recentSereServPttt;
                    hisSereServExtWithFileSDO.EkipUsers = this.recentEkipUsers;
                    hisSereServExtWithFileSDO.HisSereServSuins = this.recentSereServSuin;
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private void ProcessServiceReq(bool hasSelectedMachine, HisSereServExtSDO sdo, bool hasChangedResultInfo)
        {
            if (this.recentSereServ != null && this.recentSereServ.SERVICE_REQ_ID.HasValue)
            {
                string loginName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string userName = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                this.recentServiceReq = new HisServiceReqGet().GetById(this.recentSereServ.SERVICE_REQ_ID.Value);
                if (this.recentServiceReq != null)
                {
                    Mapper.CreateMap<HIS_SERVICE_REQ, HIS_SERVICE_REQ>();
                    HIS_SERVICE_REQ before = Mapper.Map<HIS_SERVICE_REQ>(this.recentServiceReq);
                    if (!HisServiceReqUtil.IsKeepExecuteLoginnameOfSubclinical(this.recentServiceReq))
                    {
                        this.recentServiceReq.EXECUTE_LOGINNAME = loginName;
                        this.recentServiceReq.EXECUTE_USERNAME = userName;
                    }
                    this.recentServiceReq.ICD_SKIN_PATHOLOGY_CODE = sdo.IcdSkinPathologyCode;
                    this.recentServiceReq.ICD_SKIN_PATHOLOGY_NAME = sdo.IcdSkinPathologyName;
                    this.recentServiceReq.EXE_WORKING_SHIFT_ID = TokenManager.GetWorkingShift();
                    if (hasSelectedMachine)
                        ChangeMachineNames();
                    //ghi chu/thoi gian thuc hien duoc nhap lan dau => danh dau y lenh can gui lai sang PACS
                    if (hasChangedResultInfo
                        && this.recentServiceReq.IS_SENT_EXT == Constant.IS_TRUE
                        && this.recentServiceReq.SERVICE_REQ_STT_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT
                        && (HisServiceReqTypeCFG.PACS_TYPE_IDs.Contains(this.recentServiceReq.SERVICE_REQ_TYPE_ID)
                            || this.recentServiceReq.ALLOW_SEND_PACS == Constant.IS_TRUE))
                    {
                        this.recentServiceReq.IS_UPDATED_EXT = Constant.IS_TRUE;
                    }
                    if (!this.hisServiceReqUpdate.Update(this.recentServiceReq, before, false))
                    {
                        throw new Exception("Cap nhat thong tin nguoi xu ly that bai");
                    }
                }
            }
        }

        private void ChangeMachineNames()
        {
            var SereServExts = new HisSereServExtGet().GetByServiceReqId(this.recentServiceReq.ID);
            if (!IsNotNullOrEmpty(SereServExts)) return;

            //1 dich vu co the dat NHIEU may (MACHINE_IDS), phai lay ten cua ca danh sach chu khong chi may dau tien
            List<List<long>> machineIdsByExt = new List<List<long>>();
            List<long> machineIds = new List<long>();
            foreach (var item in SereServExts)
            {
                List<long> idsOfExt = HisSereServExtUtil.GetMachineIds(item);
                machineIdsByExt.Add(idsOfExt);
                foreach (long machineId in idsOfExt)
                {
                    if (!machineIds.Contains(machineId))
                    {
                        machineIds.Add(machineId);
                    }
                }
            }

            List<HIS_MACHINE> machineAlls = new HisMachine.HisMachineGet().GetByIds(machineIds);
            List<string> machineNames = new List<string>();
            for (int i = 0; i < SereServExts.Count; i++)
            {
                foreach (long machineId in machineIdsByExt[i])
                {
                    HIS_MACHINE machine = machineAlls.FirstOrDefault(o => o.ID == machineId);
                    if (machine != null)
                    {
                        machineNames.Add(machine.MACHINE_NAME);
                    }
                }
            }
            if (IsNotNullOrEmpty(machineNames))
            {
                this.recentServiceReq.MACHINE_NAMES = string.Join(",", machineNames);
            }
        }

        void ProcessSereServExt(HisSereServExtSDO data, ref bool hasSelectedMachine, ref bool hasChangedResultInfo)
        {
            HisSereServExtUtil.SetTdl(data.HisSereServExt, this.recentSereServ);
            data.HisSereServExt.SUBCLINICAL_RESULT_LOGINNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
            data.HisSereServExt.SUBCLINICAL_RESULT_USERNAME = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
            data.HisSereServExt.SUBCLINICAL_NURSE_LOGINNAME = TokenManager.GetNurseLoginName();
            data.HisSereServExt.SUBCLINICAL_NURSE_USERNAME = TokenManager.GetNurseUserName();
            //Luu RESULT_READ_TIME = Ngay doc ket qua nguoi dung nhap
            data.HisSereServExt.RESULT_READ_TIME = data.HisSereServExt.RESULT_READ_TIME;

            var existedSereServExt = new HisSereServExtGet().GetBySereServId(this.recentSereServ.ID);
            if (this.recentSereServ != null && this.recentSereServ.IS_DELETE != 1
                && IsNotNull(existedSereServExt) && existedSereServExt.IS_DELETE == IMSys.DbConfig.HIS_RS.COMMON.IS_DELETE__TRUE)
            {
                DAOWorker.HisSereServExtDAO.Truncate(existedSereServExt);
            }
            if (data.HisSereServExt.MACHINE_ID.HasValue)
            {
                hasSelectedMachine = true;
            }

            //lan dau nhap ket qua: chua co ban ghi cu de so, chi can co du lieu la phai gui lai sang PACS
            if (!String.IsNullOrWhiteSpace(data.HisSereServExt.NOTE)
                || data.HisSereServExt.BEGIN_TIME.HasValue
                || data.HisSereServExt.END_TIME.HasValue)
            {
                hasChangedResultInfo = true;
            }

            if (!DAOWorker.HisSereServExtDAO.Create(data.HisSereServExt))
            {
                MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServExt_ThemMoiThatBai);
                throw new Exception("Them moi thong tin HisSereServExt that bai." + LogUtil.TraceData("SereServExt", data.HisSereServExt));
            }
            this.recentHisSereServExts.Add(data.HisSereServExt);
        }

        void CheckDuplicateEkipUser(List<HIS_EKIP_USER> ekipUsers)
        {
            if (IsNotNullOrEmpty(ekipUsers))
            {
                bool check = ekipUsers.GroupBy(o => new { o.LOGINNAME, o.EXECUTE_ROLE_ID }).Where(grp => grp.Count() > 1).Any();
                if (check)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisSurgServiceReq_TonTaiHaiDongDuLieuTrungNhau);
                    throw new Exception();
                }
            }
        }

        void ProcessEkip(HisSereServExtSDO data)
        {
            if (data.HisEkipUsers != null && this.recentSereServ != null)
            {
                this.CheckDuplicateEkipUser(data.HisEkipUsers);

                //Neu sere_serv chua co ekip_id va client co gui len thong tin ekip thi thi tao moi ekip
                if (!this.recentSereServ.EKIP_ID.HasValue && data.HisEkipUsers.Count > 0)
                {
                    //Neu sere_serv ko co ekip_id ma thong tin ekip_user lai co ekip_id ==> du lieu ko hop le
                    if (data.HisEkipUsers.Where(o => o.EKIP_ID > 0).Any())
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("ekip_users co thong tin ekip_id trong khi sere_serv chua co ekip_id." + LogUtil.TraceData("data", data));
                    }

                    HIS_EKIP ekip = new HIS_EKIP();
                    ekip.HIS_EKIP_USER = data.HisEkipUsers;
                    if (!this.hisEkipCreate.Create(ekip))
                    {
                        throw new Exception("Ket thuc nghiep vu. Rollback du lieu");
                    }
                    
                    this.recentEkip = ekip;

                    this.recentEkipUsers = new List<HIS_EKIP_USER>();
                    this.recentEkipUsers.AddRange(ekip.HIS_EKIP_USER);
                }
                else if (this.recentSereServ.EKIP_ID.HasValue)
                {
                    //Neu ton tai ekip_user co ekip_id khac voi ekip_id trong sere_serv ==> du lieu ko hop le
                    if (data.HisEkipUsers != null && data.HisEkipUsers.Where(o => o.EKIP_ID != this.recentSereServ.EKIP_ID.Value).Any())
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("ton tai ekip_user co ekip_id khac voi ekip_id trong sere_serv" + LogUtil.TraceData("data", data));
                    }

                    List<HIS_EKIP_USER> exists = new HisEkipUserGet().GetByEkipId(this.recentSereServ.EKIP_ID.Value);

                    //Danh sach can xoa la danh sach co trong exists nhung ko co trong danh sach client gui len
                    List<HIS_EKIP_USER> toTruncates = exists == null ? null : exists.Where(o => data.HisEkipUsers != null && !data.HisEkipUsers.Where(t => t.ID == o.ID).Any()).ToList();
                    //Danh sach can them moi la danh sach ko co ID
                    List<HIS_EKIP_USER> toInserts = data.HisEkipUsers == null ? null : data.HisEkipUsers.Where(o => o.ID <= 0).ToList();
                    //Danh sach can cap nhat la danh sach co ID
                    List<HIS_EKIP_USER> toUpdates = data.HisEkipUsers == null ? null : data.HisEkipUsers.Where(o => o.ID > 0).ToList();

                    if (IsNotNullOrEmpty(toTruncates))
                    {
                        if (!this.hisEkipUserTruncate.TruncateList(toTruncates))
                        {
                            throw new Exception("Ket thuc nghiep vu");
                        }
                    }

                    this.recentEkipUsers = new List<HIS_EKIP_USER>();
                    if (IsNotNullOrEmpty(toInserts))
                    {
                        if (!this.hisEkipUserCreate.CreateList(toInserts))
                        {
                            throw new Exception("Ket thuc nghiep vu");
                        }
                        this.recentEkipUsers.AddRange(toInserts);
                    }

                    if (IsNotNullOrEmpty(toUpdates))
                    {
                        if (!this.hisEkipUserUpdate.UpdateList(toUpdates))
                        {
                            throw new Exception("Ket thuc nghiep vu");
                        }
                        this.recentEkipUsers.AddRange(toUpdates);
                    }
                }
            }
        }

        void ProcessSereServ(HisSereServExtSDO data)
        {
            if (this.recentSereServ != null)
            {
                //Neu co tao moi thong tin kip thi cap nhat ekip_id cho sere_serv
                if (this.recentEkip != null)
                {
                    this.recentSereServ.EKIP_ID = this.recentEkip.ID;
                }

                HIS_SERE_SERV sereServ = null;
                //Thuc hien cap nhat cac thong tin cho sere_Serv
                if (!this.hisSereServUpdate.UpdateResult(this.recentSereServ, ref sereServ))
                {
                    throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                }
            }
        }
        
        private void ProcessSereServPttt(HisSereServExtSDO data)
        {
            try
            {
                if (data.HisSereServPttt != null)
                {
                    data.HisSereServPttt.TDL_TREATMENT_ID = this.recentSereServ.TDL_TREATMENT_ID;
                    data.HisSereServPttt.SERE_SERV_ID = this.recentSereServ.ID;

                    HIS_SERE_SERV_PTTT exist = new HisSereServPtttGet().GetBySereServId(this.recentSereServ.ID);

                    if (exist == null)
                    {
                        if (!hisSereServPtttCreate.Create(data.HisSereServPttt))
                        {
                            throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                        }
                    }
                    else
                    {
                        data.HisSereServPttt.ID = exist.ID;

                        if (!hisSereServPtttUpdate.Update(data.HisSereServPttt))
                        {
                            throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                        }
                    }
                    this.recentSereServPttt = data.HisSereServPttt;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Them SereServSuin
        /// </summary>
        /// <param name="list"></param>
        private void CreateSereServSuin(HisSereServExtSDO data, HIS_SERVICE_REQ serviceReq, ref List<HIS_SERE_SERV_SUIN> createSereServSuins)
        {
            if (data != null && IsNotNullOrEmpty(data.HisSereServSuins))
            {
                //Danh sach can them moi la danh sach ko co ID
                List<HIS_SERE_SERV_SUIN> toInserts = new List<HIS_SERE_SERV_SUIN>();
                toInserts = data.HisSereServSuins.Where(o => o.ID <= 0).ToList();
                List<HIS_SERE_SERV_SUIN> hisSereServSuins = new List<HIS_SERE_SERV_SUIN>();
                if (IsNotNullOrEmpty(toInserts))
                {
                    //Tao danh sach sere_serv tuong ung voi service_req
                    foreach (HIS_SERE_SERV_SUIN suin in toInserts)
                    {
                        //can set thua du lieu 
                        //co su dung cac truong thua du lieu
                        HisSereServSuinUtil.SetTdl(suin, serviceReq);
                        hisSereServSuins.Add(suin);
                    }
                    if (IsNotNullOrEmpty(hisSereServSuins))
                    {
                        //Insert thong tin sere_serv vao CSDL
                        if (!this.hisSereServSuinCreate.CreateList(hisSereServSuins))
                        {
                            throw new Exception("Tao List<HIS_SERE_SERV_SUIN> that bai. Du lieu se bi rollback. Ket thuc nghiep vu");
                        }
                        createSereServSuins = hisSereServSuins;
                    }
                }
            }
        }

        /// <summary>
        /// Update SereServSuin
        /// </summary>
        /// <param name="data"></param>
        /// <param name="serviceReq"></param>
        /// <param name="updateSereServSuins"></param>
        private void ProcessUpdateSereServSuin(HisSereServExtSDO data, HIS_SERVICE_REQ serviceReq, ref List<HIS_SERE_SERV_SUIN> updateSereServSuins)
        {
            if (data != null && IsNotNullOrEmpty(data.HisSereServSuins))
            {
                //Danh sach can cap nhat la danh sach co ID
                List<HIS_SERE_SERV_SUIN> toUpdates = new List<HIS_SERE_SERV_SUIN>();
                toUpdates = data.HisSereServSuins.Where(o => o.ID > 0).ToList();
                List<HIS_SERE_SERV_SUIN> hisSereServSuins = new List<HIS_SERE_SERV_SUIN>();
                if (IsNotNullOrEmpty(toUpdates))
                {
                    //Tao danh sach sere_serv tuong ung voi service_req
                    foreach (HIS_SERE_SERV_SUIN suin in toUpdates)
                    {
                        //can set thua du lieu 
                        //co su dung cac truong thua du lieu
                        HisSereServSuinUtil.SetTdl(suin, serviceReq);
                        hisSereServSuins.Add(suin);
                    }
                    if (IsNotNullOrEmpty(hisSereServSuins))
                    {
                        //Insert thong tin sere_serv vao CSDL
                        if (!this.hisSereServSuinCreate.CreateList(hisSereServSuins))
                        {
                            throw new Exception("Du lieu se bi rollback. Ket thuc nghiep vu");
                        }
                    }
                    updateSereServSuins = hisSereServSuins;
                }
            }
        }

        internal bool CreateList(List<HIS_SERE_SERV_EXT> listData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = IsNotNullOrEmpty(listData);
                HisSereServExtCheck checker = new HisSereServExtCheck(param);
                foreach (var data in listData)
                {
                    valid = valid && checker.VerifyRequireField(data);
                }
                if (valid)
                {
                    if (!DAOWorker.HisSereServExtDAO.CreateList(listData))
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisSereServExt_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisSereServExt that bai." + LogUtil.TraceData("listData", listData));
                    }
                    this.recentHisSereServExts.AddRange(listData);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }

            return result;
        }

        internal void RollbackData()
        {
            this.hisServiceReqUpdate.RollbackData();
            this.hisEkipUserUpdate.RollbackData();
            this.hisEkipUserCreate.RollbackData();
            this.hisEkipCreate.RollbackData();
            this.hisSereServPtttCreate.RollbackData();
            this.hisSereServPtttUpdate.RollbackData();
            this.hisSereServSuinUpdate.RollbackData();
            this.hisSereServSuinCreate.RollbackData();
            if (IsNotNullOrEmpty(this.recentHisSereServExts))
            {
                if (!DAOWorker.HisSereServExtDAO.TruncateList(this.recentHisSereServExts))
                {
                    LogSystem.Warn("Rollback du lieu HisSereServExt that bai, can kiem tra lai." + LogUtil.TraceData("recentHisSereServExts", this.recentHisSereServExts));
                }
            }
        }
    }
}
