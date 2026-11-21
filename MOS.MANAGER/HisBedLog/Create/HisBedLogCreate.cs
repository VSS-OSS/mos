using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisBed;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq.Bed.CreateTempByBedLog;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatmentBedRoom;
using MOS.SDO;
using System;
using System.Collections.Generic;
using MOS.LibraryBug;
using MOS.MANAGER.HisBedLog.HeldBed;
using MOS.MANAGER.HisSereServ.BedTemp;

namespace MOS.MANAGER.HisBedLog
{
	partial class HisBedLogCreate : BusinessBase
	{
		private List<HIS_BED_LOG> recentHisBedLogs = new List<HIS_BED_LOG>();
		private HisServiceReqCreateTempByBedLogProcessor hisServiceReqCreateTempByBedLogProcessor;

		internal HisBedLogCreate()
			: base()
		{
			this.hisServiceReqCreateTempByBedLogProcessor = new HisServiceReqCreateTempByBedLogProcessor(param);
		}

		internal HisBedLogCreate(CommonParam paramCreate)
			: base(paramCreate)
		{
			this.hisServiceReqCreateTempByBedLogProcessor = new HisServiceReqCreateTempByBedLogProcessor(param);
		}

		internal bool Create(HisBedLogSDO sdo, ref HIS_BED_LOG resultData)
		{
		    bool result = false;
		    try
		    {
		        bool flag = true;
		        HisTreatmentBedRoomCheck hisTreatmentBedRoomCheck = new HisTreatmentBedRoomCheck(base.param);
		        HisTreatmentCheck hisTreatmentCheck = new HisTreatmentCheck(base.param);
		        HIS_TREATMENT_BED_ROOM data = null;
		        HIS_TREATMENT data2 = null;
		        if (flag && hisTreatmentBedRoomCheck.VerifyId(sdo.TreatmentBedRoomId, ref data) && hisTreatmentCheck.VerifyId(data.TREATMENT_ID, ref data2))
		        {
		            HIS_BED_LOG hIS_BED_LOG = new HIS_BED_LOG();
		            hIS_BED_LOG.TREATMENT_BED_ROOM_ID = sdo.TreatmentBedRoomId;
		            hIS_BED_LOG.PATIENT_TYPE_ID = sdo.PatientTypeId;
		            hIS_BED_LOG.PRIMARY_PATIENT_TYPE_ID = sdo.PrimaryPatientTypeId;
		            hIS_BED_LOG.SHARE_COUNT = sdo.ShareCount;
		            hIS_BED_LOG.START_TIME = sdo.StartTime;
		            hIS_BED_LOG.FINISH_TIME = sdo.FinishTime;
		            hIS_BED_LOG.BED_SERVICE_TYPE_ID = sdo.BedServiceTypeId;
		            hIS_BED_LOG.BED_ID = sdo.BedId;
		            hIS_BED_LOG.SERVICE_CONDITION_ID = sdo.ServiceConditionId;
		            ConfirmChangeBedLog confirmChangeBedLog = new ConfirmChangeBedLog();
		            confirmChangeBedLog.Prepare(sdo.IsConfirmedChangeBed, data2.ID, sdo.BedId);
		            if (Create(hIS_BED_LOG, data2, sdo.WorkingRoomId))
		            {
		                resultData = hIS_BED_LOG;
		                new BedTempRecalcHook(base.param).Run(data2);
		                confirmChangeBedLog.Run(data2.TREATMENT_CODE);
		                result = true;
		            }
		            return result;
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

		internal bool Create(HIS_BED_LOG data, HIS_TREATMENT treatment)
		{
		    bool result = false;
		    try
		    {
		        bool flag = true;
		        HisBedLogCheck hisBedLogCheck = new HisBedLogCheck(base.param);
		        HisTreatmentBedRoomCheck hisTreatmentBedRoomCheck = new HisTreatmentBedRoomCheck(base.param);
		        HIS_TREATMENT_BED_ROOM data2 = null;
		        if (flag && hisBedLogCheck.VerifyRequireField(data) && hisTreatmentBedRoomCheck.VerifyId(data.TREATMENT_BED_ROOM_ID, ref data2) && hisBedLogCheck.IsValidTime(data, data2, treatment) && (IsSkipHeldBedCheck || new HisBedCapacityCheck(base.param).IsValidHeldBedCapacity(data, data2.TREATMENT_ID)))
		        {
		            if (!DAOWorker.HisBedLogDAO.Create(data))
		            {
		                BugUtil.SetBugCode(base.param, Bug.Enum.HisBedLog_ThemMoiThatBai);
		                throw new Exception("Them moi thong tin HisBedLog that bai." + LogUtil.TraceData("data", data));
		            }
		            recentHisBedLogs.Add(data);
		            ProcessTreatmentBedRoom(data, data2);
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

        internal bool CreateWithoutChecking(List<HIS_BED_LOG> data)
        {
            bool result = false;
            try
            {
                if (!DAOWorker.HisBedLogDAO.CreateList(data))
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.HisBedLog_ThemMoiThatBai);
                    throw new Exception("Them moi thong tin HisBedLog that bai." + LogUtil.TraceData("data", data));
                }
                this.recentHisBedLogs.AddRange(data);

                result = true;
            }
            catch (Exception ex)
            {
                this.RollbackData();
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

		internal bool Create(HIS_BED_LOG data, HIS_TREATMENT treatment, long workingRoomId)
		{
		    bool result = false;
		    try
		    {
		        bool flag = true;
		        HisBedLogCheck hisBedLogCheck = new HisBedLogCheck(base.param);
		        HisTreatmentBedRoomCheck hisTreatmentBedRoomCheck = new HisTreatmentBedRoomCheck(base.param);
		        HIS_TREATMENT_BED_ROOM data2 = null;
		        if (flag && hisBedLogCheck.VerifyRequireField(data) && hisTreatmentBedRoomCheck.VerifyId(data.TREATMENT_BED_ROOM_ID, ref data2) && hisBedLogCheck.IsValidTime(data, data2, treatment) && (IsSkipHeldBedCheck || new HisBedCapacityCheck(base.param).IsValidHeldBedCapacity(data, data2.TREATMENT_ID)))
		        {
		            if (!DAOWorker.HisBedLogDAO.Create(data))
		            {
		                BugUtil.SetBugCode(base.param, Bug.Enum.HisBedLog_ThemMoiThatBai);
		                throw new Exception("Them moi thong tin HisBedLog that bai." + LogUtil.TraceData("data", data));
		            }
		            recentHisBedLogs.Add(data);
		            ProcessTreatmentBedRoom(data, data2);
		            ProcessServiceReq(data, treatment, workingRoomId);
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

		private void ProcessTreatmentBedRoom(HIS_BED_LOG data, HIS_TREATMENT_BED_ROOM treatmentBedRoom)
		{
			if (treatmentBedRoom != null)
			{
				if (treatmentBedRoom.BED_ID != data.BED_ID)
				{
					treatmentBedRoom.BED_ID = data.BED_ID;
					if (!new HisTreatmentBedRoomUpdate().Update(treatmentBedRoom))
					{
						throw new Exception("Rollback du lieu");
					}
				}
			}
		}

		private void ProcessServiceReq(HIS_BED_LOG bedLog, HIS_TREATMENT treatment, long requestRoomId)
		{
			if (HisSereServCFG.IS_USING_BED_TEMP && !bedLog.FINISH_TIME.HasValue && bedLog.PATIENT_TYPE_ID.HasValue && bedLog.BED_SERVICE_TYPE_ID.HasValue)
			{
				List<HIS_PATIENT_TYPE_ALTER> ptas = new HisPatientTypeAlterGet().GetByTreatmentId(treatment.ID);
				List<HIS_SERE_SERV> existSereServs = new HisSereServGet().GetByTreatmentId(treatment.ID);

				this.hisServiceReqCreateTempByBedLogProcessor.Run(bedLog, treatment, requestRoomId, ptas, existSereServs);
			}
		}
		
		internal void RollbackData()
		{
			try
			{
				this.hisServiceReqCreateTempByBedLogProcessor.Rollback();
				if (IsNotNullOrEmpty(this.recentHisBedLogs) && !DAOWorker.HisBedLogDAO.TruncateList(this.recentHisBedLogs))
				{
					LogSystem.Warn("Rollback du lieu HisBedLog that bai, can kiem tra lai." + LogUtil.TraceData("recentHisBedLogs", this.recentHisBedLogs));
				}
			}
			catch (Exception ex)
			{
				LogSystem.Error(ex);
			}
		}
		internal bool IsSkipHeldBedCheck { get; set; }

	}
}
