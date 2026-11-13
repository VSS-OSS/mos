using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.CodeGenerator.HisServiceReq;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisNumOrderIssue;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServ.Delete;
using MOS.MANAGER.HisServicePaty;
using MOS.MANAGER.HisServiceReq;
using MOS.MANAGER.HisServiceReq.AssignService;
using MOS.MANAGER.HisServiceReq.Common;
using MOS.MANAGER.HisServiceReq.Test.GenerateBarcode;
using MOS.MANAGER.HisServiceReq.Test.LisSenderV1;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisKskContract.ServiceEdit
{
    /// <summary>
    /// 58013 - Xu ly sua dich vu cho 1 ho so KSK trong 1 giao dich.
    /// Buoc 1: lap ke hoach + kiem tra (khong ghi DB). Co loi -> ca ho so khong xu ly.
    /// Buoc 2: xoa -> cap nhat y lenh (bo dich vu / doi phong ca y lenh) -> tao y lenh moi (them / tach) -> tinh lai gia.
    /// </summary>
    class HisKskContractServiceEditDetail : BusinessBase
    {
        private HisSereServDeleteSql hisSereServDelete;
        private HisServiceReqUpdate hisServiceReqUpdate;
        private HisServiceReqCreate hisServiceReqCreate;
        private HisSereServCreate hisSereServCreate;
        private HisSereServUpdateHein hisSereServUpdateHein;

        /// <summary>Phong cu cua cac y lenh doi phong ca y lenh (key: SERVICE_REQ_ID)</summary>
        private Dictionary<long, long> oldRoomOfMovedReqs = new Dictionary<long, long>();
        /// <summary>Dong cap so cua phong cu, nha sau khi xu ly thanh cong</summary>
        private List<long> oldNumOrderIssueIds = new List<long>();
        private List<HIS_SERVICE_REQ> createdServiceReqs = new List<HIS_SERVICE_REQ>();

        internal HisKskContractServiceEditDetail()
            : base()
        {
            this.Init();
        }

        internal HisKskContractServiceEditDetail(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisSereServDelete = new HisSereServDeleteSql(param);
            this.hisServiceReqUpdate = new HisServiceReqUpdate(param);
            this.hisServiceReqCreate = new HisServiceReqCreate(param);
            this.hisSereServCreate = new HisSereServCreate(param);
        }

        /// <summary>
        /// Tra ve false khi ho so co loi (ben goi rollback). Ket qua tung thao tac duoc them vao results.
        /// </summary>
        internal bool Run(KskServiceEditContext context, KskServiceEditTreatmentData data, List<KskServiceEditResultSDO> results)
        {
            bool result = false;
            List<KskServiceEditPlanItem> plans = new List<KskServiceEditPlanItem>();
            try
            {
                bool valid = this.MakePlan(context, data, plans, results);
                if (!valid)
                {
                    this.MarkNotProcessed(context, plans);
                    return false;
                }

                if (plans.Any())
                {
                    this.Execute(context, data, plans);
                    plans.ForEach(o => o.Result.ResultType = KskServiceEditResultType.SUCCESS);
                    this.AfterSuccess(context, data, plans);
                }
                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                string desc = !String.IsNullOrWhiteSpace(param.GetMessage()) ? param.GetMessage()
                    : (!String.IsNullOrWhiteSpace(param.GetBugCode()) ? param.GetBugCode()
                    : MessageUtil.GetMessage(LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe, context.LanguageCode));
                foreach (KskServiceEditPlanItem p in plans)
                {
                    this.SetError(p.Result, desc);
                }
                param.HasException = true;
                result = false;
            }
            return result;
        }

        #region Plan
        private bool MakePlan(KskServiceEditContext context, KskServiceEditTreatmentData data, List<KskServiceEditPlanItem> plans, List<KskServiceEditResultSDO> results)
        {
            bool valid = true;
            string treatmentError = this.CheckTreatment(data.Treatment);
            HashSet<long> removedIds = new HashSet<long>();

            valid = this.PlanDelete(context, data, treatmentError, plans, results, removedIds) && valid;
            valid = this.PlanChangeRoom(context, data, treatmentError, plans, results, removedIds) && valid;
            valid = this.PlanAdd(context, data, treatmentError, plans, results, removedIds) && valid;
            valid = this.CheckServiceReqNotEmpty(context, data, plans, removedIds) && valid;
            return valid;
        }

        private bool PlanDelete(KskServiceEditContext context, KskServiceEditTreatmentData data, string treatmentError, List<KskServiceEditPlanItem> plans, List<KskServiceEditResultSDO> results, HashSet<long> removedIds)
        {
            bool valid = true;
            foreach (long serviceId in context.DeleteServiceIds)
            {
                List<HIS_SERE_SERV> sereServs = data.SereServs.Where(o => o.SERVICE_ID == serviceId).ToList();
                if (!sereServs.Any())
                {
                    KskServiceEditResultSDO skip = this.NewResult(data.Treatment, KskServiceEditAction.DELETE, serviceId, results);
                    this.SetSkipped(skip, this.Msg(context, LibraryMessage.Message.Enum.HisKskContract_HoSoKhongCoDichVu, skip.ServiceName));
                    continue;
                }
                foreach (HIS_SERE_SERV ss in sereServs)
                {
                    KskServiceEditResultSDO r = this.NewResult(data.Treatment, KskServiceEditAction.DELETE, ss, results);
                    List<string> errors = this.CheckModifiable(context, data, ss, treatmentError);
                    if (errors.Any())
                    {
                        this.SetError(r, errors.ToArray());
                        valid = false;
                        continue;
                    }
                    plans.Add(new KskServiceEditPlanItem { Action = KskServiceEditAction.DELETE, SereServ = ss, Result = r });
                    removedIds.Add(ss.ID);
                }
            }
            return valid;
        }

        private bool PlanChangeRoom(KskServiceEditContext context, KskServiceEditTreatmentData data, string treatmentError, List<KskServiceEditPlanItem> plans, List<KskServiceEditResultSDO> results, HashSet<long> removedIds)
        {
            bool valid = true;
            foreach (KskServiceChangeRoomSDO cr in context.ChangeRooms)
            {
                List<HIS_SERE_SERV> sereServs = data.SereServs.Where(o => o.SERVICE_ID == cr.ServiceId && !removedIds.Contains(o.ID)).ToList();
                if (!sereServs.Any())
                {
                    KskServiceEditResultSDO skip = this.NewResult(data.Treatment, KskServiceEditAction.CHANGE_ROOM, cr.ServiceId, results);
                    this.SetSkipped(skip, this.Msg(context, LibraryMessage.Message.Enum.HisKskContract_HoSoKhongCoDichVu, skip.ServiceName));
                    continue;
                }

                V_HIS_ROOM newRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == cr.NewRoomId);
                string newRoomName = newRoom != null ? newRoom.ROOM_NAME : cr.NewRoomId.ToString();
                foreach (HIS_SERE_SERV ss in sereServs)
                {
                    KskServiceEditResultSDO r = this.NewResult(data.Treatment, KskServiceEditAction.CHANGE_ROOM, ss, results);
                    HIS_SERVICE_REQ req = null;
                    data.ServiceReqDic.TryGetValue(ss.SERVICE_REQ_ID.Value, out req);
                    if (req != null && req.EXECUTE_ROOM_ID == cr.NewRoomId)
                    {
                        this.SetSkipped(r, this.Msg(context, LibraryMessage.Message.Enum.HisKskContract_DichVuDaOPhongThucHienMoi, ss.TDL_SERVICE_NAME, newRoomName));
                        continue;
                    }

                    List<string> errors = this.CheckModifiable(context, data, ss, treatmentError);
                    if (newRoom == null || !this.IsServiceRoomValid(ss.SERVICE_ID, cr.NewRoomId))
                    {
                        errors.Add(this.Msg(context, LibraryMessage.Message.Enum.HisServiceReq_DichVuKhongTheThucHienTaiPhong, ss.TDL_SERVICE_NAME, newRoomName));
                    }
                    if (errors.Any())
                    {
                        this.SetError(r, errors.ToArray());
                        valid = false;
                        continue;
                    }
                    plans.Add(new KskServiceEditPlanItem { Action = KskServiceEditAction.CHANGE_ROOM, SereServ = ss, RoomId = cr.NewRoomId, Result = r });
                }
            }
            return valid;
        }

        private bool PlanAdd(KskServiceEditContext context, KskServiceEditTreatmentData data, string treatmentError, List<KskServiceEditPlanItem> plans, List<KskServiceEditResultSDO> results, HashSet<long> removedIds)
        {
            bool valid = true;
            if (!context.AddServices.Any()) return valid;

            long instructionTime = this.GetInstructionTime(context, data.Treatment);
            HIS_PATIENT_TYPE_ALTER pta = this.GetAppliedPatientTypeAlter(data.PatientTypeAlters, instructionTime);
            HashSet<long> existServiceIds = new HashSet<long>(data.SereServs.Where(o => !removedIds.Contains(o.ID)).Select(o => o.SERVICE_ID));

            foreach (KskServiceAddSDO add in context.AddServices)
            {
                KskServiceEditResultSDO r = this.NewResult(data.Treatment, KskServiceEditAction.ADD, add.ServiceId, results);
                if (existServiceIds.Contains(add.ServiceId))
                {
                    this.SetSkipped(r, this.Msg(context, LibraryMessage.Message.Enum.HisKskContract_HoSoDaCoDichVu, r.ServiceName));
                    continue;
                }

                HIS_KSK_SERVICE kskService = context.KskServiceDic[KskServiceEditContext.KskServiceKey(add.KskId, add.ServiceId)];
                long roomId = add.RoomId.HasValue && add.RoomId.Value > 0 ? add.RoomId.Value : kskService.ROOM_ID;
                V_HIS_ROOM room = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == roomId);

                List<string> errors = new List<string>();
                if (!String.IsNullOrWhiteSpace(treatmentError)) errors.Add(treatmentError);
                if (pta == null) errors.Add(this.Msg(context, LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe));
                errors.AddRange(this.CheckIntructionTime(context, instructionTime));
                if (room == null || !this.IsServiceRoomValid(add.ServiceId, roomId))
                {
                    errors.Add(this.Msg(context, LibraryMessage.Message.Enum.HisServiceReq_DichVuKhongTheThucHienTaiPhong, r.ServiceName, room != null ? room.ROOM_NAME : roomId.ToString()));
                }
                else if (pta != null && !this.IsServicePatyValid(context, room, add.ServiceId, pta.PATIENT_TYPE_ID, instructionTime))
                {
                    V_HIS_SERVICE service = HisServiceCFG.DATA_VIEW.FirstOrDefault(o => o.ID == add.ServiceId);
                    HIS_PATIENT_TYPE patientType = HisPatientTypeCFG.DATA.FirstOrDefault(o => o.ID == pta.PATIENT_TYPE_ID);
                    errors.Add(this.Msg(context, LibraryMessage.Message.Enum.HisServicePaty_KhongTonTaiDuLieuPhuHop,
                        r.ServiceName, service != null ? service.SERVICE_TYPE_CODE : "", patientType != null ? patientType.PATIENT_TYPE_NAME : ""));
                }

                if (errors.Any())
                {
                    this.SetError(r, errors.ToArray());
                    valid = false;
                    continue;
                }
                plans.Add(new KskServiceEditPlanItem { Action = KskServiceEditAction.ADD, KskService = kskService, RoomId = roomId, Result = r });
                existServiceIds.Add(add.ServiceId);
            }
            return valid;
        }

        /// <summary>
        /// Q9: xoa het dich vu cua 1 y lenh -> bao loi.
        /// Doi phong het cac dich vu con lai cua y lenh -> nhom lon nhat doi phong ca y lenh, cac nhom khac tach y lenh.
        /// </summary>
        private bool CheckServiceReqNotEmpty(KskServiceEditContext context, KskServiceEditTreatmentData data, List<KskServiceEditPlanItem> plans, HashSet<long> removedIds)
        {
            bool valid = true;
            List<long> reqIds = plans.Where(o => o.SereServ != null).Select(o => o.SereServ.SERVICE_REQ_ID.Value).Distinct().ToList();
            foreach (long reqId in reqIds)
            {
                List<HIS_SERE_SERV> remains = data.SereServs.Where(o => o.SERVICE_REQ_ID == reqId && !removedIds.Contains(o.ID)).ToList();
                List<KskServiceEditPlanItem> deletes = plans.Where(o => o.Action == KskServiceEditAction.DELETE && o.SereServ.SERVICE_REQ_ID == reqId).ToList();
                if (!remains.Any() && deletes.Any())
                {
                    HIS_SERVICE_REQ req = null;
                    data.ServiceReqDic.TryGetValue(reqId, out req);
                    string msg = this.Msg(context, LibraryMessage.Message.Enum.HisKskContract_KhongChoPhepXoaHetDichVuCuaYLenh, req != null ? req.SERVICE_REQ_CODE : reqId.ToString());
                    foreach (KskServiceEditPlanItem p in deletes)
                    {
                        this.SetError(p.Result, msg);
                        plans.Remove(p);
                    }
                    valid = false;
                    continue;
                }

                List<KskServiceEditPlanItem> moves = plans.Where(o => o.Action == KskServiceEditAction.CHANGE_ROOM && o.SereServ.SERVICE_REQ_ID == reqId).ToList();
                if (moves.Any() && moves.Count == remains.Count)
                {
                    IGrouping<long, KskServiceEditPlanItem> biggest = moves.GroupBy(o => o.RoomId).OrderByDescending(g => g.Count()).First();
                    foreach (KskServiceEditPlanItem p in biggest)
                    {
                        p.IsWholeServiceReqMove = true;
                    }
                }
            }
            return valid;
        }

        private void MarkNotProcessed(KskServiceEditContext context, List<KskServiceEditPlanItem> plans)
        {
            string msg = this.Msg(context, LibraryMessage.Message.Enum.HisKskContract_HoSoCoLoiKhongXuLy);
            foreach (KskServiceEditPlanItem p in plans)
            {
                this.SetError(p.Result, msg);
            }
        }
        #endregion

        #region Execute
        private void Execute(KskServiceEditContext context, KskServiceEditTreatmentData data, List<KskServiceEditPlanItem> plans)
        {
            List<HIS_SERE_SERV> toDeletes = plans
                .Where(o => o.Action == KskServiceEditAction.DELETE || (o.Action == KskServiceEditAction.CHANGE_ROOM && !o.IsWholeServiceReqMove))
                .Select(o => o.SereServ).ToList();
            if (toDeletes.Any() && !this.hisSereServDelete.Run(toDeletes))
            {
                throw new Exception("HisSereServDeleteSql that bai. Ket thuc nghiep vu, rollback du lieu");
            }

            this.UpdateServiceReqs(data, plans, toDeletes);
            this.CreateServiceReqs(context, data, plans);

            //Tinh lai gia (doi phong co the lam thay doi chinh sach gia)
            this.hisSereServUpdateHein = new HisSereServUpdateHein(param, data.Treatment, false);
            if (!this.hisSereServUpdateHein.UpdateDb())
            {
                throw new Exception("Cap nhat lai thong tin gia sere_serv that bai. Rollback du lieu");
            }
        }

        /// <summary>
        /// Cap nhat y lenh bi bot dich vu (TDL_SERVICE_IDS, LIS) va y lenh doi phong ca y lenh.
        /// </summary>
        private void UpdateServiceReqs(KskServiceEditTreatmentData data, List<KskServiceEditPlanItem> plans, List<HIS_SERE_SERV> toDeletes)
        {
            HashSet<long> deletedIds = new HashSet<long>(toDeletes.Select(o => o.ID));
            HashSet<long> losingReqIds = new HashSet<long>(toDeletes.Select(o => o.SERVICE_REQ_ID.Value));
            Dictionary<long, long> wholeMoves = plans.Where(o => o.IsWholeServiceReqMove)
                .GroupBy(o => o.SereServ.SERVICE_REQ_ID.Value).ToDictionary(g => g.Key, g => g.First().RoomId);

            List<long> reqIds = losingReqIds.Union(wholeMoves.Keys).ToList();
            if (!reqIds.Any()) return;

            Mapper.CreateMap<HIS_SERVICE_REQ, HIS_SERVICE_REQ>();
            List<HIS_SERVICE_REQ> updates = new List<HIS_SERVICE_REQ>();
            List<HIS_SERVICE_REQ> befores = new List<HIS_SERVICE_REQ>();
            foreach (long reqId in reqIds)
            {
                HIS_SERVICE_REQ raw = data.ServiceReqDic[reqId];
                befores.Add(Mapper.Map<HIS_SERVICE_REQ>(raw));

                if (losingReqIds.Contains(reqId))
                {
                    List<long> remainServiceIds = data.SereServs.Where(o => o.SERVICE_REQ_ID == reqId && !deletedIds.Contains(o.ID)).Select(o => o.SERVICE_ID).ToList();
                    List<string> attachCodes = HisServiceCFG.DATA_VIEW.Where(o => o.ATTACH_ASSIGN_PRINT_TYPE_CODE != null && remainServiceIds.Contains(o.ID))
                        .Select(o => o.ATTACH_ASSIGN_PRINT_TYPE_CODE).Distinct().ToList();
                    raw.TDL_SERVICE_IDS = String.Join(";", remainServiceIds);
                    raw.ATTACH_ASSIGN_PRINT_TYPE_CODE = attachCodes.Any() ? String.Join(",", attachCodes) : null;
                    raw.LIS_STT_ID = LisUtil.LIS_STT_ID__UPDATE;
                    raw.IS_UPDATED_EXT = Constant.IS_TRUE;
                }

                long newRoomId;
                if (wholeMoves.TryGetValue(reqId, out newRoomId))
                {
                    this.ChangeRoomOfServiceReq(raw, newRoomId);
                }
                updates.Add(raw);
            }

            if (!this.hisServiceReqUpdate.UpdateList(updates, befores))
            {
                throw new Exception("Cap nhat HIS_SERVICE_REQ that bai. Rollback du lieu");
            }
        }

        /// <summary>
        /// Doi phong ca y lenh (giong HisServiceReqUpdateChangeRoom)
        /// </summary>
        private void ChangeRoomOfServiceReq(HIS_SERVICE_REQ raw, long newRoomId)
        {
            V_HIS_ROOM newRoom = HisRoomCFG.DATA.First(o => o.ID == newRoomId);
            this.oldRoomOfMovedReqs[raw.ID] = raw.EXECUTE_ROOM_ID;
            raw.EXECUTE_ROOM_ID = newRoom.ID;
            raw.EXECUTE_DEPARTMENT_ID = newRoom.DEPARTMENT_ID;
            if (!String.IsNullOrWhiteSpace(raw.ASSIGNED_EXECUTE_LOGINNAME))
            {
                raw.ASSIGNED_EXECUTE_LOGINNAME = newRoom.RESPONSIBLE_LOGINNAME;
                raw.ASSIGNED_EXECUTE_USERNAME = newRoom.RESPONSIBLE_USERNAME;
            }

            long? oldNumOrderIssueId = raw.NUM_ORDER_ISSUE_ID;
            new HisNumOrderIssueUtil(param).SetNumOrder(raw, null, null, null);
            if (oldNumOrderIssueId.HasValue && raw.NUM_ORDER_ISSUE_ID != oldNumOrderIssueId)
            {
                this.oldNumOrderIssueIds.Add(oldNumOrderIssueId.Value);
            }
            HisServiceReqNumOrderBase.SetNumOrderBase(raw);
        }

        /// <summary>
        /// Tao y lenh moi cho dich vu them + dich vu tach sang phong moi, theo dung luong cua Import KSK.
        /// </summary>
        private void CreateServiceReqs(KskServiceEditContext context, KskServiceEditTreatmentData data, List<KskServiceEditPlanItem> plans)
        {
            List<KskServiceEditPlanItem> creates = plans.Where(o => o.Action == KskServiceEditAction.ADD
                || (o.Action == KskServiceEditAction.CHANGE_ROOM && !o.IsWholeServiceReqMove)).ToList();
            if (!creates.Any()) return;

            HIS_TREATMENT treatment = data.Treatment;
            long instructionTime = this.GetInstructionTime(context, treatment);
            HIS_PATIENT_TYPE_ALTER pta = this.GetAppliedPatientTypeAlter(data.PatientTypeAlters, instructionTime);
            if (pta == null)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe);
                throw new Exception("Khong tim thay dien doi tuong cua ho so. TREATMENT_CODE=" + treatment.TREATMENT_CODE);
            }

            List<ServiceReqDetailSDO> details = new List<ServiceReqDetailSDO>();
            Dictionary<long, decimal?> heinRatioDic = new Dictionary<long, decimal?>();
            foreach (KskServiceEditPlanItem p in creates)
            {
                ServiceReqDetailSDO sdo = new ServiceReqDetailSDO();
                sdo.RoomId = p.RoomId;
                if (p.Action == KskServiceEditAction.ADD)
                {
                    sdo.ServiceId = p.KskService.SERVICE_ID;
                    sdo.Amount = p.KskService.AMOUNT;
                    sdo.PatientTypeId = pta.PATIENT_TYPE_ID;
                    if (p.KskService.PRICE.HasValue)
                    {
                        decimal vat = p.KskService.VAT_RATIO.HasValue ? p.KskService.VAT_RATIO.Value : 0;
                        sdo.UserPrice = p.KskService.PRICE * (1 + vat);
                    }
                    heinRatioDic[sdo.ServiceId] = context.KskContract.PAYMENT_RATIO;
                }
                else
                {
                    //Tach dich vu: giu nguyen doi tuong, so luong, gia, ti le chi tra cua dich vu cu
                    sdo.ServiceId = p.SereServ.SERVICE_ID;
                    sdo.Amount = p.SereServ.AMOUNT;
                    sdo.PatientTypeId = p.SereServ.PATIENT_TYPE_ID;
                    sdo.PrimaryPatientTypeId = p.SereServ.PRIMARY_PATIENT_TYPE_ID;
                    sdo.UserPrice = p.SereServ.USER_PRICE;
                    heinRatioDic[sdo.ServiceId] = p.SereServ.HEIN_RATIO;
                }
                details.Add(sdo);
            }

            HashSet<long> serviceIds = new HashSet<long>(details.Select(o => o.ServiceId));
            List<V_HIS_SERVICE> services = HisServiceCFG.DATA_VIEW.Where(o => serviceIds.Contains(o.ID)).ToList();
            HisServiceReqRoomAssign roomAssigner = new HisServiceReqRoomAssign(param, services, details, context.WorkPlace.RoomId, context.WorkPlace.DepartmentId, context.WorkPlace.BranchId, new List<long>() { instructionTime }, data.SereServs);
            List<RoomAssignData> assignedRooms = roomAssigner.RoomAssign();
            if (!IsNotNullOrEmpty(assignedRooms))
            {
                throw new Exception("HisServiceReqRoomAssign khong phan bo duoc phong. Rollback du lieu");
            }

            Dictionary<HIS_SERVICE_REQ, List<HIS_SERE_SERV>> mapping = new Dictionary<HIS_SERVICE_REQ, List<HIS_SERE_SERV>>();
            List<HIS_SERVICE_REQ> serviceReqs = this.MakeServiceReqs(context, data, pta, assignedRooms, instructionTime, heinRatioDic, mapping);

            this.GenerateBarcodeTest(serviceReqs, treatment);
            if (!this.hisServiceReqCreate.CreateList(serviceReqs, treatment, false))
            {
                throw new Exception("hisServiceReqCreate that bai. Rollback du lieu");
            }
            this.FinishUpdateDB(serviceReqs);
            this.CreateSereServs(context, treatment, serviceReqs, mapping);
            this.createdServiceReqs.AddRange(serviceReqs);
        }

        private List<HIS_SERVICE_REQ> MakeServiceReqs(KskServiceEditContext context, KskServiceEditTreatmentData data, HIS_PATIENT_TYPE_ALTER pta, List<RoomAssignData> assignedRooms, long instructionTime, Dictionary<long, decimal?> heinRatioDic, Dictionary<HIS_SERVICE_REQ, List<HIS_SERE_SERV>> mapping)
        {
            List<HIS_SERVICE_REQ> result = new List<HIS_SERVICE_REQ>();
            HIS_TREATMENT treatment = data.Treatment;
            HIS_KSK_CONTRACT kskContract = context.KskContract;
            string sessionCode = Guid.NewGuid().ToString();
            bool isExistsMainExam = data.ServiceReqDic.Values.Any(o => o.IS_MAIN_EXAM == Constant.IS_TRUE);
            long maxId = 0;

            foreach (RoomAssignData roomAssignData in assignedRooms)
            {
                if (!IsNotNullOrEmpty(roomAssignData.ServiceReqDetails)) continue;

                HIS_SERVICE_REQ serviceReq = new HIS_SERVICE_REQ();
                serviceReq.EXECUTE_DEPARTMENT_ID = roomAssignData.DepartmentId;
                serviceReq.EXECUTE_ROOM_ID = roomAssignData.RoomId;
                serviceReq.SERVICE_REQ_TYPE_ID = roomAssignData.ServiceReqTypeId;
                serviceReq.SERVICE_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL;
                serviceReq.INTRUCTION_TIME = instructionTime;
                serviceReq.TREATMENT_ID = treatment.ID;
                serviceReq.REQUEST_ROOM_ID = context.WorkPlace.RoomId;
                serviceReq.REQUEST_DEPARTMENT_ID = context.WorkPlace.DepartmentId;
                serviceReq.REQUEST_LOGINNAME = context.Loginname;
                serviceReq.REQUEST_USERNAME = context.Username;
                serviceReq.REQUEST_USER_TITLE = HisEmployeeUtil.GetTitle(context.Loginname);
                serviceReq.TREATMENT_TYPE_ID = pta.TREATMENT_TYPE_ID;
                serviceReq.EXE_SERVICE_MODULE_ID = roomAssignData.ExeServiceModuleId;
                serviceReq.TDL_KSK_IS_REQUIRED_APPROVAL = kskContract.IS_REQUIRED_APPROVAL;
                serviceReq.SESSION_CODE = sessionCode;
                serviceReq.BARCODE_LENGTH = HisServiceReqCFG.LIS_SID_LENGTH;
                serviceReq.TDL_KSK_CONTRACT_ID = kskContract.ID;
                serviceReq.TDL_KSK_CONTRACT_IS_RESTRICTED = kskContract.IS_RESTRICTED;
                serviceReq.ALLOW_SEND_PACS = roomAssignData.ServiceReqDetails.Exists(o => o.AllowSendPacs) ? (short?)Constant.IS_TRUE : null;
                serviceReq.ICD_CODE = treatment.ICD_CODE;
                serviceReq.ICD_NAME = treatment.ICD_NAME;
                serviceReq.ICD_SUB_CODE = treatment.ICD_SUB_CODE;
                serviceReq.ICD_TEXT = treatment.ICD_TEXT;

                //Ho so chua co chi dinh kham chinh thi chi dinh kham dau tien la "kham chinh"
                if (!isExistsMainExam && roomAssignData.ServiceReqTypeId == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH)
                {
                    serviceReq.IS_MAIN_EXAM = Constant.IS_TRUE;
                    isExistsMainExam = true;
                }
                if (serviceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PT)
                {
                    serviceReq.PTTT_APPROVAL_STT_ID = IMSys.DbConfig.HIS_RS.HIS_PTTT_APPROVAL_STT.ID__NEW;
                }

                List<HIS_SERE_SERV> sereServs = new List<HIS_SERE_SERV>();
                foreach (ServiceReqDetail req in roomAssignData.ServiceReqDetails)
                {
                    HIS_SERE_SERV sereServ = new HIS_SERE_SERV();
                    sereServ.SERVICE_ID = req.ServiceId;
                    sereServ.AMOUNT = req.Amount;
                    sereServ.PATIENT_TYPE_ID = req.PatientTypeId;
                    sereServ.PRIMARY_PATIENT_TYPE_ID = req.PrimaryPatientTypeId;
                    decimal? heinRatio = null;
                    sereServ.HEIN_RATIO = heinRatioDic.TryGetValue(req.ServiceId, out heinRatio) ? heinRatio : kskContract.PAYMENT_RATIO;
                    sereServ.USER_PRICE = req.UserPrice;
                    sereServ.TDL_IS_MAIN_EXAM = serviceReq.IS_MAIN_EXAM;
                    sereServ.ID = -(++maxId); //fake id de dinh danh sere_serv khi chua insert
                    sereServs.Add(sereServ);
                }
                mapping.Add(serviceReq, sereServs);
                result.Add(serviceReq);
            }
            return result;
        }

        private void CreateSereServs(KskServiceEditContext context, HIS_TREATMENT treatment, List<HIS_SERVICE_REQ> serviceReqs, Dictionary<HIS_SERVICE_REQ, List<HIS_SERE_SERV>> mapping)
        {
            HisSereServSetPrice priceAdder = new HisSereServSetPrice(param, treatment, null, null);
            List<HIS_SERE_SERV> newSereServs = new List<HIS_SERE_SERV>();
            foreach (HIS_SERVICE_REQ sr in serviceReqs)
            {
                HIS_DEPARTMENT executeDepartment = HisDepartmentCFG.DATA.FirstOrDefault(o => o.ID == sr.EXECUTE_DEPARTMENT_ID);
                foreach (HIS_SERE_SERV ss in mapping[sr])
                {
                    ss.SERVICE_REQ_ID = sr.ID;
                    HisSereServUtil.SetTdl(ss, sr);
                    if (!priceAdder.AddPrice(ss, sr.INTRUCTION_TIME, executeDepartment.BRANCH_ID, context.WorkPlace.RoomId, sr.REQUEST_DEPARTMENT_ID, sr.EXECUTE_ROOM_ID))
                    {
                        throw new Exception("AddPrice that bai. Rollback du lieu");
                    }
                }
                newSereServs.AddRange(mapping[sr]);
            }

            if (!this.hisSereServCreate.CreateList(newSereServs, serviceReqs, false))
            {
                throw new Exception("hisSereServCreate that bai. Rollback du lieu");
            }
        }

        private void GenerateBarcodeTest(List<HIS_SERVICE_REQ> serviceReqs, HIS_TREATMENT treatment)
        {
            List<HIS_SERVICE_REQ> needs = serviceReqs.Where(o => String.IsNullOrWhiteSpace(o.BARCODE_TEMP)).ToList();
            if (IsNotNullOrEmpty(needs))
            {
                GenerateBarcodeProcessor generator = new GenerateBarcodeProcessor(param);
                if (!generator.Run(needs, treatment))
                {
                    throw new Exception("GenerateBarcodeProcessor that bai. Rollback du lieu");
                }
            }
        }

        private void FinishUpdateDB(List<HIS_SERVICE_REQ> serviceReqs)
        {
            if (!Lis2CFG.IS_CALL_GENERATE_BARCODE && HisServiceReqCFG.GENERATE_BARCODE_OPTION == HisServiceReqCFG.GenrateBarcodeOption.DAY_WITH_NUMBER)
            {
                if (!BarcodeGenerator.FinishUpdateDB(serviceReqs.Select(s => s.BARCODE).ToList()))
                {
                    LogSystem.Warn("BarcodeGenerator.FinishUpdateDB that bai");
                }
            }
        }
        #endregion

        #region After success
        private void AfterSuccess(KskServiceEditContext context, KskServiceEditTreatmentData data, List<KskServiceEditPlanItem> plans)
        {
            try
            {
                HisNumOrderIssueUtil numOrderIssueUtil = new HisNumOrderIssueUtil(param);
                foreach (long issueId in this.oldNumOrderIssueIds)
                {
                    numOrderIssueUtil.ReleaseIssue(issueId, false);
                }

                foreach (KeyValuePair<long, long> moved in this.oldRoomOfMovedReqs)
                {
                    HIS_SERVICE_REQ req = data.ServiceReqDic[moved.Key];
                    if (!req.FINISH_TIME.HasValue)
                    {
                        HisRoomCounterCFG.SubtractCountByRoomId(moved.Value);
                        HisRoomCounterCFG.AddCountByRoomId(req.EXECUTE_ROOM_ID);
                    }
                }

                this.WriteEventLog(context, data, plans);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void WriteEventLog(KskServiceEditContext context, KskServiceEditTreatmentData data, List<KskServiceEditPlanItem> plans)
        {
            string treatmentCode = data.Treatment.TREATMENT_CODE;
            string contractCode = context.KskContract.KSK_CONTRACT_CODE;

            foreach (IGrouping<long, KskServiceEditPlanItem> g in plans.Where(o => o.Action == KskServiceEditAction.DELETE).GroupBy(o => o.SereServ.SERVICE_REQ_ID.Value))
            {
                HIS_SERVICE_REQ req = data.ServiceReqDic[g.Key];
                new EventLogGenerator(EventLog.Enum.HisKskContract_SuaDichVu_XoaDichVu, contractCode, String.Join(", ", g.Select(o => o.SereServ.TDL_SERVICE_NAME)))
                    .TreatmentCode(treatmentCode).ServiceReqCode(req.SERVICE_REQ_CODE).Run();
            }

            foreach (KskServiceEditPlanItem p in plans.Where(o => o.Action == KskServiceEditAction.CHANGE_ROOM))
            {
                HIS_SERVICE_REQ oldReq = data.ServiceReqDic[p.SereServ.SERVICE_REQ_ID.Value];
                long oldRoomId = this.oldRoomOfMovedReqs.ContainsKey(oldReq.ID) ? this.oldRoomOfMovedReqs[oldReq.ID] : oldReq.EXECUTE_ROOM_ID;
                V_HIS_ROOM oldRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == oldRoomId);
                V_HIS_ROOM newRoom = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == p.RoomId);
                HIS_SERVICE_REQ newReq = p.IsWholeServiceReqMove ? oldReq
                    : this.createdServiceReqs.FirstOrDefault(o => o.EXECUTE_ROOM_ID == p.RoomId);
                new EventLogGenerator(EventLog.Enum.HisServiceReq_DoiPhongThucHien,
                        oldRoom != null ? oldRoom.ROOM_NAME : "", oldRoom != null ? oldRoom.ROOM_CODE : "",
                        newRoom != null ? newRoom.ROOM_NAME : "", newRoom != null ? newRoom.ROOM_CODE : "")
                    .TreatmentCode(treatmentCode).ServiceReqCode(newReq != null ? newReq.SERVICE_REQ_CODE : oldReq.SERVICE_REQ_CODE).Run();
            }

            List<KskServiceEditPlanItem> adds = plans.Where(o => o.Action == KskServiceEditAction.ADD).ToList();
            if (adds.Any())
            {
                new EventLogGenerator(EventLog.Enum.HisKskContract_SuaDichVu_ThemDichVu, contractCode, String.Join(", ", adds.Select(o => o.Result.ServiceName)))
                    .TreatmentCode(treatmentCode).Run();
            }
        }
        #endregion

        #region Check
        private string CheckTreatment(HIS_TREATMENT treatment)
        {
            CommonParam checkParam = new CommonParam();
            HisTreatmentCheck checker = new HisTreatmentCheck(checkParam);
            bool valid = checker.IsUnpause(treatment);
            valid = valid && checker.IsUnLock(treatment);
            valid = valid && checker.IsUnTemporaryLock(treatment);
            valid = valid && checker.IsUnLockHein(treatment);
            return valid ? null : checkParam.GetMessage();
        }

        /// <summary>
        /// Dieu kien xoa / doi phong 1 dich vu: y lenh chua hoan thanh (chua bat dau neu cau hinh khong cho),
        /// dich vu chua thuc hien, chua co ket qua, chua thanh toan / tam ung.
        /// </summary>
        private List<string> CheckModifiable(KskServiceEditContext context, KskServiceEditTreatmentData data, HIS_SERE_SERV ss, string treatmentError)
        {
            List<string> errors = new List<string>();
            if (!String.IsNullOrWhiteSpace(treatmentError)) errors.Add(treatmentError);

            HIS_SERVICE_REQ req = null;
            if (!ss.SERVICE_REQ_ID.HasValue || !data.ServiceReqDic.TryGetValue(ss.SERVICE_REQ_ID.Value, out req))
            {
                errors.Add(this.Msg(context, LibraryMessage.Message.Enum.DuLieuDauVaoKhongHopLe));
                return errors;
            }

            if (req.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__HT)
            {
                errors.Add(this.Msg(context, LibraryMessage.Message.Enum.HisServiceReq_ChiChoPhepCapNhatKhiChuaHoanThanh));
            }
            else if (req.SERVICE_REQ_STT_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__DXL
                && HisServiceReqCFG.ALLOW_MODIFYING_OF_STARTED != HisServiceReqCFG.AllowModifyingStartedOption.ALL
                && (HisServiceReqCFG.ALLOW_MODIFYING_OF_STARTED != HisServiceReqCFG.AllowModifyingStartedOption.JUST_EXAM
                    || req.SERVICE_REQ_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH))
            {
                errors.Add(this.Msg(context, LibraryMessage.Message.Enum.HisServiceReq_KhongChoPhepSuaPhieuChiDinhKhiDaBatDau));
            }

            if (ss.EXECUTE_TIME.HasValue)
            {
                errors.Add(this.Msg(context, LibraryMessage.Message.Enum.HisSereServ_DichVuDaXuLyKhongChoPhepHuy, ss.TDL_SERVICE_NAME));
            }
            if (context.HasResultSereServIds.Contains(ss.ID))
            {
                errors.Add(this.Msg(context, LibraryMessage.Message.Enum.HisSereServ_YeuCauXetNghiemDaCoKetQuaKhongChoPhepHuy, ss.TDL_SERVICE_NAME));
            }
            if (context.PaidSereServIds.Contains(ss.ID))
            {
                errors.Add(this.Msg(context, LibraryMessage.Message.Enum.HisSereServ_DichVuDaThanhToanKhongChoPhepHuy, ss.TDL_SERVICE_NAME));
            }
            return errors;
        }

        private List<string> CheckIntructionTime(KskServiceEditContext context, long instructionTime)
        {
            List<string> errors = new List<string>();
            HIS_KSK_CONTRACT kskContract = context.KskContract;
            if (kskContract.EFFECT_DATE.HasValue && kskContract.EFFECT_DATE.Value > instructionTime)
            {
                errors.Add(this.Msg(context, LibraryMessage.Message.Enum.HisKskContract_ThoiGianYLenhBeHoiThoiGianHieuLuc));
            }
            if (kskContract.EXPIRY_DATE.HasValue && kskContract.EXPIRY_DATE.Value < instructionTime)
            {
                errors.Add(this.Msg(context, LibraryMessage.Message.Enum.HisKskContract_ThoiGianYLenhLonHoiThoiGianHetHan));
            }
            return errors;
        }

        private bool IsServiceRoomValid(long serviceId, long roomId)
        {
            return HisServiceRoomCFG.DATA_VIEW != null
                && HisServiceRoomCFG.DATA_VIEW.Exists(o => o.SERVICE_ID == serviceId && o.ROOM_ID == roomId && o.IS_ACTIVE == Constant.IS_TRUE);
        }

        private bool IsServicePatyValid(KskServiceEditContext context, V_HIS_ROOM executeRoom, long serviceId, long patientTypeId, long instructionTime)
        {
            V_HIS_SERVICE_PATY applied = new HisServicePatyGet().GetApplied(executeRoom.BRANCH_ID, executeRoom.ID, context.WorkPlace.RoomId, context.WorkPlace.DepartmentId,
                HisServicePatyCFG.DATA, instructionTime, instructionTime, serviceId, patientTypeId);
            return applied != null;
        }
        #endregion

        #region Util
        /// <summary>Thoi gian y lenh cho y lenh tao moi: theo input, khong nho hon thoi gian vao vien</summary>
        private long GetInstructionTime(KskServiceEditContext context, HIS_TREATMENT treatment)
        {
            long time = context.IntructionTime.HasValue && context.IntructionTime.Value > 0 ? context.IntructionTime.Value : treatment.IN_TIME;
            return time < treatment.IN_TIME ? treatment.IN_TIME : time;
        }

        private HIS_PATIENT_TYPE_ALTER GetAppliedPatientTypeAlter(List<HIS_PATIENT_TYPE_ALTER> ptas, long time)
        {
            if (!IsNotNullOrEmpty(ptas)) return null;
            HIS_PATIENT_TYPE_ALTER applied = ptas.Where(o => o.LOG_TIME <= time).OrderByDescending(o => o.LOG_TIME).ThenByDescending(o => o.ID).FirstOrDefault();
            return applied ?? ptas.OrderBy(o => o.LOG_TIME).ThenBy(o => o.ID).First();
        }

        private string Msg(KskServiceEditContext context, LibraryMessage.Message.Enum en, params string[] args)
        {
            string template = MessageUtil.GetMessage(en, context.LanguageCode);
            try
            {
                return args != null && args.Length > 0 ? String.Format(template, args) : template;
            }
            catch (FormatException ex)
            {
                LogSystem.Warn(ex);
                return template;
            }
        }

        private KskServiceEditResultSDO NewResult(HIS_TREATMENT treatment, string action, HIS_SERE_SERV ss, List<KskServiceEditResultSDO> results)
        {
            KskServiceEditResultSDO r = this.NewResult(treatment, action, ss.SERVICE_ID, results);
            r.ServiceCode = ss.TDL_SERVICE_CODE;
            r.ServiceName = ss.TDL_SERVICE_NAME;
            return r;
        }

        private KskServiceEditResultSDO NewResult(HIS_TREATMENT treatment, string action, long serviceId, List<KskServiceEditResultSDO> results)
        {
            V_HIS_SERVICE service = HisServiceCFG.DATA_VIEW.FirstOrDefault(o => o.ID == serviceId);
            KskServiceEditResultSDO r = new KskServiceEditResultSDO();
            r.TreatmentId = treatment.ID;
            r.TreatmentCode = treatment.TREATMENT_CODE;
            r.PatientName = treatment.TDL_PATIENT_NAME;
            r.Action = action;
            r.ServiceId = serviceId;
            r.ServiceCode = service != null ? service.SERVICE_CODE : null;
            r.ServiceName = service != null ? service.SERVICE_NAME : serviceId.ToString();
            r.Descriptions = new List<string>();
            results.Add(r);
            return r;
        }

        private void SetSkipped(KskServiceEditResultSDO r, string desc)
        {
            r.ResultType = KskServiceEditResultType.SKIPPED;
            if (!String.IsNullOrWhiteSpace(desc)) r.Descriptions.Add(desc);
        }

        private void SetError(KskServiceEditResultSDO r, params string[] descs)
        {
            r.ResultType = KskServiceEditResultType.ERROR;
            if (descs != null)
            {
                r.Descriptions.AddRange(descs.Where(o => !String.IsNullOrWhiteSpace(o)));
            }
        }
        #endregion

        internal void Rollback()
        {
            try
            {
                if (this.hisSereServUpdateHein != null) this.hisSereServUpdateHein.RollbackData();
                this.hisSereServCreate.RollbackData();
                this.hisServiceReqCreate.RollbackData();
                this.hisServiceReqUpdate.RollbackData();
                this.hisSereServDelete.Rollback();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
