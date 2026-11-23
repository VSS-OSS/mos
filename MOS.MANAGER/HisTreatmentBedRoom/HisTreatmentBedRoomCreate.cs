using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisBed;
using MOS.MANAGER.HisBedLog;
using MOS.MANAGER.HisTreatment;
using System;
using System.Collections.Generic;
using AutoMapper;
using Inventec.Token.ResourceSystem;
using MOS.LibraryBug;
using MOS.LibraryMessage;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBedLog.HeldBed;
using MOS.MANAGER.HisCoTreatment;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisTreatment.Csdl4750;
using MOS.SDO;
using System.Linq;
using System.Threading;

namespace MOS.MANAGER.HisTreatmentBedRoom
{
    partial class HisTreatmentBedRoomCreate : BusinessBase
    {
        private HIS_TREATMENT_BED_ROOM recentHisTreatmentBedRoom;
        private HisBedLogCreate hisBedLogCreate;

        internal HisTreatmentBedRoomCreate()
            : base()
        {
            this.hisBedLogCreate = new HisBedLogCreate(param);
        }

        internal HisTreatmentBedRoomCreate(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.hisBedLogCreate = new HisBedLogCreate(param);
        }

        internal bool Create(HIS_TREATMENT_BED_ROOM data)
        {
            return this.Create(data, null, null, null, null);
        }

        internal bool Create(HIS_TREATMENT_BED_ROOM data, long? bedServiceTypeId, long? shareCount, long? patientTypeId, long? primaryPatientTypeId)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HIS_TREATMENT data2 = null;
                data.ADD_LOGINNAME = ResourceTokenManager.GetLoginName();
                data.ADD_USERNAME = ResourceTokenManager.GetUserName();
                HisTreatmentBedRoomCheck hisTreatmentBedRoomCheck = new HisTreatmentBedRoomCheck(base.param);
                HisTreatmentCheck hisTreatmentCheck = new HisTreatmentCheck(base.param);
                if (flag && hisTreatmentBedRoomCheck.VerifyRequireField(data) && hisTreatmentBedRoomCheck.ValidTreatmentTypeCode(data) && hisTreatmentCheck.VerifyId(data.TREATMENT_ID, ref data2) && hisTreatmentBedRoomCheck.IsNotInRoom(data) && hisTreatmentBedRoomCheck.IsExistsDepartmentTran(data) && hisTreatmentBedRoomCheck.IsValidTime(data, data2))
                {
                    if (!DAOWorker.HisTreatmentBedRoomDAO.Create(data))
                    {
                        BugUtil.SetBugCode(base.param, Bug.Enum.HisTreatmentBedRoom_ThemMoiThatBai);
                        throw new Exception("Them moi thong tin HisTreatmentBedRoom that bai." + LogUtil.TraceData("data", data));
                    }
                    recentHisTreatmentBedRoom = data;
                    ProcessBedLog(data, data2, bedServiceTypeId, shareCount, patientTypeId, primaryPatientTypeId);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                RollbackData();
                LogSystem.Error(ex);
                base.param.HasException = true;
                result = false;
            }
            return result;
        }

        private void ProcessBedLog(HIS_TREATMENT_BED_ROOM data, HIS_TREATMENT treatment, long? bedServiceTypeId, long? shareCount, long? patientTypeId, long? primaryPatientTypeId)
        {
            if (data.BED_ID.HasValue)
            {
                HIS_BED_LOG bedLog = new HIS_BED_LOG();
                bedLog.BED_ID = data.BED_ID.Value;
                bedLog.TREATMENT_BED_ROOM_ID = data.ID;
                bedLog.START_TIME = data.ADD_TIME;
                bedLog.BED_SERVICE_TYPE_ID = bedServiceTypeId;
                bedLog.SHARE_COUNT = shareCount;
                bedLog.PATIENT_TYPE_ID = patientTypeId;
                bedLog.PRIMARY_PATIENT_TYPE_ID = primaryPatientTypeId;

                if (!this.hisBedLogCreate.Create(bedLog, treatment))
                {
                    throw new Exception("Rollback du lieu");
                }
            }
        }

        internal void RollbackData()
        {
            if (recentHisTreatmentBedRoom != null)
            {
                if (DAOWorker.HisTreatmentBedRoomDAO.Truncate(recentHisTreatmentBedRoom))
                {
                    recentHisTreatmentBedRoom = null;
                }
                else
                {
                    LogSystem.Warn("Rollback du lieu HisTreatmentBedRoom that bai, can kiem tra lai." + LogUtil.TraceData("HisTreatmentBedRoom", recentHisTreatmentBedRoom));
                }
            }
            hisBedLogCreate.RollbackData();
        }
        internal bool IsSkipHeldBedCheck
        {
            get
            {
                return hisBedLogCreate.IsSkipHeldBedCheck;
            }
            set
            {
                hisBedLogCreate.IsSkipHeldBedCheck = value;
            }
        }

    }
}
