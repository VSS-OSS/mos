using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisBedRoom;
using MOS.MANAGER.HisCoTreatment;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisTreatment;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using MOS.LibraryBug;
using MOS.MANAGER.HisBedLog.HeldBed;

namespace MOS.MANAGER.HisTreatmentBedRoom
{
    partial class HisTreatmentBedRoomCreate : BusinessBase
    {
        private HisPatientTypeAlterCreate hisPatientTypeAlterCreate;
        private HisTreatmentBedRoomRemove hisTreatmentBedRoomRemove;
        private HisTreatmentUpdate hisTreatmentUpdate;

        internal bool CreateSdo(HisTreatmentBedRoomSDO data, ref HisTreatmentBedRoomSDO resultData)
        {
            bool result = false;
            try
            {
                hisPatientTypeAlterCreate = new HisPatientTypeAlterCreate(base.param);
                hisTreatmentBedRoomRemove = new HisTreatmentBedRoomRemove(base.param);
                hisTreatmentUpdate = new HisTreatmentUpdate(base.param);
                HIS_CO_TREATMENT coTreatment = null;
                V_HIS_BED_ROOM v_HIS_BED_ROOM = HisBedRoomCFG.DATA.FirstOrDefault((V_HIS_BED_ROOM o) => o.ID == data.BED_ROOM_ID);
                if (v_HIS_BED_ROOM == null)
                {
                    BugUtil.SetBugCode(base.param, Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("data.BED_ROOM_ID invalid");
                }
                if (string.IsNullOrWhiteSpace(data.HospitalizeReasonName))
                {
                    BugUtil.SetBugCode(base.param, Bug.Enum.ThieuThongTinBatBuoc);
                    throw new Exception("data.HospitalizeReasonName null");
                }
                HIS_TREATMENT data2 = null;
                HisTreatmentCheck hisTreatmentCheck = new HisTreatmentCheck(base.param);
                bool flag = true && hisTreatmentCheck.VerifyId(data.TREATMENT_ID, ref data2) && hisTreatmentCheck.IsUnpause(data2);
                if (flag && data.BED_ID.HasValue)
                {
                    HIS_BED_LOG hIS_BED_LOG = new HIS_BED_LOG();
                    hIS_BED_LOG.BED_ID = data.BED_ID.Value;
                    hIS_BED_LOG.START_TIME = data.ADD_TIME;
                    hIS_BED_LOG.FINISH_TIME = null;
                    flag = new HisBedCapacityCheck(base.param).IsValidHeldBedCapacity(hIS_BED_LOG, data.TREATMENT_ID);
                }
                if (flag)
                {
                    CheckCoTreatment(data, v_HIS_BED_ROOM, ref coTreatment);
                    ProcessRemoveCurrentBedRoom(data, v_HIS_BED_ROOM);
                    ProcessPatientTypeAlter(data);
                    ProcessHisTreatment(data, data2);
                    Mapper.CreateMap<HisTreatmentBedRoomSDO, HIS_TREATMENT_BED_ROOM>();
                    HIS_TREATMENT_BED_ROOM hIS_TREATMENT_BED_ROOM = Mapper.Map<HIS_TREATMENT_BED_ROOM>(data);
                    if (coTreatment != null)
                    {
                        hIS_TREATMENT_BED_ROOM.CO_TREATMENT_ID = coTreatment.ID;
                    }
                    if (!Create(hIS_TREATMENT_BED_ROOM, data.BedServiceTypeId, data.ShareCount, data.PatientTypeId, data.PrimaryPatientTypeId))
                    {
                        throw new Exception("Ket thuc nghiep vu. Rollback du lieu");
                    }
                    Mapper.CreateMap<HIS_TREATMENT_BED_ROOM, HisTreatmentBedRoomSDO>();
                    resultData = Mapper.Map<HisTreatmentBedRoomSDO>(hIS_TREATMENT_BED_ROOM);
                    resultData.TreatmentTypeId = data.TreatmentTypeId;
                    string text = "";
                    if (!string.IsNullOrWhiteSpace(data.HospitalizeReasonCode) && !string.IsNullOrWhiteSpace(data.HospitalizeReasonName))
                    {
                        text = $"{v_HIS_BED_ROOM.BED_ROOM_NAME}; Lý do vào nội trú: {data.HospitalizeReasonName} - {data.HospitalizeReasonCode}";
                    }
                    new EventLogGenerator(EventLog.Enum.HisTreatment_VaoBuong, (!string.IsNullOrWhiteSpace(text)) ? text : v_HIS_BED_ROOM.BED_ROOM_NAME).TreatmentCode(data2.TREATMENT_CODE).Run();
                    if (data.TreatmentTypeId.HasValue)
                    {
                        data2.TDL_TREATMENT_TYPE_ID = data.TreatmentTypeId.Value;
                    }
                    SyncCsdl4750CheckInThreadInit(data2);
                }
            }
            catch (Exception ex)
            {
                RollbackData();
                hisPatientTypeAlterCreate.RollbackData();
                hisTreatmentBedRoomRemove.RollbackData();
                hisTreatmentUpdate.RollbackData();
                LogSystem.Error(ex);
                base.param.HasException = true;
                result = false;
            }
            return result;
        }

        private void ProcessRemoveCurrentBedRoom(HisTreatmentBedRoomSDO data, V_HIS_BED_ROOM bedRoom)
        {
            if (data.IsAutoRemove.HasValue && data.IsAutoRemove.Value)
            {
                List<long> listIds = HisBedRoomCFG.DATA.Where(o => o.DEPARTMENT_ID == bedRoom.DEPARTMENT_ID).Select(s => s.ID).ToList();
                List<V_HIS_TREATMENT_BED_ROOM> treatmentBedRooms = new HisTreatmentBedRoomGet().GetViewCurrentInByTreatmentId(data.TREATMENT_ID);
                treatmentBedRooms = treatmentBedRooms != null ? treatmentBedRooms.Where(o => listIds != null && listIds.Contains(o.BED_ROOM_ID)).ToList() : null;
                if (IsNotNullOrEmpty(treatmentBedRooms))
                {
                    if (treatmentBedRooms.Exists(e => e.BED_ROOM_ID == data.BED_ROOM_ID))
                    {
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatmentBedRoom_BenhNhanDangTrongBuongBenhKhongChoPhepTao);
                        throw new Exception("Benh nhan dang trong buong benh, khong cho phep tao" + LogUtil.TraceData("treatmentBedRooms", treatmentBedRooms));
                    }
                    Mapper.CreateMap<V_HIS_TREATMENT_BED_ROOM, HIS_TREATMENT_BED_ROOM>();
                    List<HIS_TREATMENT_BED_ROOM> listUpdate = Mapper.Map<List<HIS_TREATMENT_BED_ROOM>>(treatmentBedRooms);
                    List<HIS_TREATMENT_BED_ROOM> resultUpdates = null;
                    if (!this.hisTreatmentBedRoomRemove.Remove(listUpdate, data.ADD_TIME, false, ref resultUpdates))
                    {
                        throw new Exception("hisTreatmentBedRoomRemove. Ket thuc nghiep vu");
                    }
                }
            }
        }

        private void ProcessPatientTypeAlter(HisTreatmentBedRoomSDO data)
        {
            if (data.TreatmentTypeId.HasValue)
            {
                HIS_PATIENT_TYPE_ALTER resultData = new HIS_PATIENT_TYPE_ALTER();
                if (!this.hisPatientTypeAlterCreate.CreateByChangeTreatmentType(data.TREATMENT_ID, data.TreatmentTypeId.Value, data.ADD_TIME, data.RequestRoomId, ref resultData))
                {
                    throw new Exception("Ket thuc nghiep vu. Rollback du lieu");
                }
            }
        }

        private void CheckCoTreatment(HisTreatmentBedRoomSDO data, V_HIS_BED_ROOM bedRoom, ref HIS_CO_TREATMENT coTreatment)
        {
            HisCoTreatmentFilterQuery filterQuery = new HisCoTreatmentFilterQuery();
            filterQuery.TDL_TREATMENT_ID = data.TREATMENT_ID;
            filterQuery.DEPARTMENT_ID = bedRoom.DEPARTMENT_ID;
            filterQuery.HAS_START_TIME = true;
            filterQuery.HAS_FINISH_TIME = false;
            List<HIS_CO_TREATMENT> coTreatments = new HisCoTreatmentGet().Get(filterQuery);
            if (IsNotNullOrEmpty(coTreatments))
            {
                coTreatment = coTreatments.FirstOrDefault();
            }
        }

        private void ProcessHisTreatment(HisTreatmentBedRoomSDO data, HIS_TREATMENT treatment)
        {
            if (data != null && treatment != null)
            {
                treatment.HOSPITALIZE_REASON_CODE = data.HospitalizeReasonCode;
                treatment.HOSPITALIZE_REASON_NAME = data.HospitalizeReasonName;
                if (!this.hisTreatmentUpdate.Update(treatment))
                {
                    throw new Exception("Cap nhat HIS_TREATMENT That bai Ket thuc nghiep vu. Rollback du lieu");
                }
            }
        }

        /// <summary>
        /// Khoi tao tien trinh nen dong bo check-in CSDL 4750 sau khi nhap khoa/vao buong noi tru
        /// </summary>
        private void SyncCsdl4750CheckInThreadInit(HIS_TREATMENT treatment)
        {
            try
            {
                System.Threading.Thread thread = new System.Threading.Thread(new System.Threading.ParameterizedThreadStart(this.ProcessSyncCsdl4750CheckIn));
                thread.Priority = System.Threading.ThreadPriority.Lowest;
                thread.Start(treatment);
            }
            catch (Exception ex)
            {
                LogSystem.Error("Khoi tao tien trinh dong bo check-in CSDL 4750 that bai", ex);
            }
        }

        private void ProcessSyncCsdl4750CheckIn(object threadData)
        {
            try
            {
                HIS_TREATMENT treatment = (HIS_TREATMENT)threadData;
                new MOS.MANAGER.HisTreatment.Csdl4750.Csdl4750SyncProcessor().SyncCheckIn(treatment);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

    }
}
