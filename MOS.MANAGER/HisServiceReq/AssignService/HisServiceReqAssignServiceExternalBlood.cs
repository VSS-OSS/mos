using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisServiceReq.Common;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServ.Delete;
using MOS.Filter;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace MOS.MANAGER.HisServiceReq.AssignService
{
    class HisServiceReqAssignServiceExternalBlood : BusinessBase
    {
        private HisServiceReqCreate hisServiceReqCreate;
        private HisServiceReqUpdate hisServiceReqUpdate;
        private HisSereServCreate hisSereServCreate;
        private HisSereServDeleteSql hisSereServDeleteSql;
        private HisTreatmentUpdate hisTreatmentUpdate;
        private ExternalBloodApiProcessor externalBloodApiProcessor;

        private HIS_SERVICE_REQ recentServiceReq;
        private List<HIS_SERE_SERV> recentSereServs;
        private HIS_SERVICE_REQ beforeUpdateServiceReq;

        internal HisServiceReqAssignServiceExternalBlood()
            : base()
        {
            this.Init();
        }

        internal HisServiceReqAssignServiceExternalBlood(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisServiceReqCreate = new HisServiceReqCreate(param);
            this.hisServiceReqUpdate = new HisServiceReqUpdate(param);
            this.hisSereServCreate = new HisSereServCreate(param);
            this.hisSereServDeleteSql = new HisSereServDeleteSql(param);
            this.hisTreatmentUpdate = new HisTreatmentUpdate(param);
            this.externalBloodApiProcessor = new ExternalBloodApiProcessor(param);
        }

        internal bool Run(HisServiceExternalBloodSDO data, ref HIS_SERVICE_REQ resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_TREATMENT treatment = null;
                V_HIS_MEDI_STOCK mediStock = null;
                List<HIS_PATIENT_TYPE_ALTER> ptas = null;
                HIS_SERVICE_REQ currentServiceReq = null;
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);
                HisServiceReqCheck serviceReqChecker = new HisServiceReqCheck(param);
                HisServiceReqAssignServiceExternalBloodCheck checker = new HisServiceReqAssignServiceExternalBloodCheck(param);

                bool isUpdate = data.Id.HasValue && data.Id.Value > 0;

                valid = valid && checker.VerifyData(data);
                valid = valid && checker.ValidMediStockId(data.MediStockId, ref mediStock);
                valid = valid && treatmentChecker.IsUnLock(data.TreatmentId, ref treatment);
                valid = valid && treatmentChecker.IsUnTemporaryLock(treatment);
                valid = valid && treatmentChecker.IsUnpause(treatment);
                valid = valid && treatmentChecker.IsUnLockHein(treatment);
                valid = valid && checker.ValidPatientTypeAlter(data.InstructionTime, data.TreatmentId, ref ptas);
                valid = valid && checker.ValidBloodReqs(data.BloodReqs);

                if (isUpdate)
                {
                    valid = valid && serviceReqChecker.VerifyId(data.Id.Value, ref currentServiceReq);
                    valid = valid && serviceReqChecker.IsUnLock(currentServiceReq);
                }

                if (valid)
                {
                    if (isUpdate)
                    {
                        if (!this.UpdateServiceReq(data, currentServiceReq, treatment, mediStock, ptas))
                        {
                            throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                        }

                        if (!this.UpdateSereServ(data, treatment, ptas))
                        {
                            throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                        }
                    }
                    else
                    {
                        if (!this.CreateServiceReq(data, treatment, mediStock, ptas))
                        {
                            throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                        }

                        if (!this.CreateSereServ(data, treatment, ptas))
                        {
                            throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                        }
                    }

                    if (!this.CallExternalBloodApi(data, treatment))
                    {
                        throw new Exception("Goi API Kho mau that bai. Rollback du lieu");
                    }

                    resultData = this.recentServiceReq;
                    this.UpdateTreatmentThreadInit(treatment, data);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.RollbackData();
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool CreateServiceReq(HisServiceExternalBloodSDO data, HIS_TREATMENT treatment, V_HIS_MEDI_STOCK mediStock, List<HIS_PATIENT_TYPE_ALTER> ptas)
        {
            try
            {
                HIS_PATIENT_TYPE_ALTER usingPta = ptas.FirstOrDefault();
                
                V_HIS_ROOM room = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == data.RequestRoomId);
                if (room == null)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("request_room_id khong hop le.");
                    return false;
                }

                this.recentServiceReq = new HIS_SERVICE_REQ();
                this.recentServiceReq.SERVICE_REQ_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__DONM;
                this.recentServiceReq.SERVICE_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL;
                this.recentServiceReq.SESSION_CODE = Guid.NewGuid().ToString();
                this.recentServiceReq.TREATMENT_ID = data.TreatmentId;
                this.recentServiceReq.INTRUCTION_TIME = data.InstructionTime;
                this.recentServiceReq.REQUEST_ROOM_ID = room.ID;
                this.recentServiceReq.REQUEST_DEPARTMENT_ID = room.DEPARTMENT_ID;
                this.recentServiceReq.EXECUTE_ROOM_ID = room.ID;
                this.recentServiceReq.EXECUTE_DEPARTMENT_ID = room.DEPARTMENT_ID;
                this.recentServiceReq.REQUEST_LOGINNAME = data.RequestLoginName;
                this.recentServiceReq.REQUEST_USERNAME = data.RequestUserName;
                this.recentServiceReq.TREATMENT_TYPE_ID = usingPta.TREATMENT_TYPE_ID;
                this.recentServiceReq.ICD_CODE = data.IcdCode;
                this.recentServiceReq.ICD_NAME = data.IcdName;
                this.recentServiceReq.ICD_SUB_CODE = data.IcdSubCode;
                this.recentServiceReq.ICD_TEXT = data.IcdText;
                this.recentServiceReq.ICD_CAUSE_CODE = data.IcdCauseCode;
                this.recentServiceReq.ICD_CAUSE_NAME = data.IcdCauseName;
                this.recentServiceReq.ASSIGNED_MEDI_STOCK_ID = data.MediStockId;

                if (!this.hisServiceReqCreate.Create(this.recentServiceReq, treatment))
                {
                    return false;
                }

                // Reload từ DB để lấy ASSIGN_TURN_CODE (sinh bởi trigger HIS_SERVICE_REQ_17, không có StoreGeneratedPattern trong EDMX)
                HIS_SERVICE_REQ reloaded = new HisServiceReqGet().GetById(this.recentServiceReq.ID);
                if (reloaded != null)
                {
                    this.recentServiceReq.ASSIGN_TURN_CODE = reloaded.ASSIGN_TURN_CODE;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool CreateSereServ(HisServiceExternalBloodSDO data, HIS_TREATMENT treatment, List<HIS_PATIENT_TYPE_ALTER> ptas)
        {
            try
            {
                if (!IsNotNullOrEmpty(data.BloodReqs))
                {
                    return true;
                }

                this.recentSereServs = new List<HIS_SERE_SERV>();
                HIS_PATIENT_TYPE_ALTER usingPta = ptas.FirstOrDefault();

                HIS_DEPARTMENT executeDepartment = HisDepartmentCFG.DATA
                    .FirstOrDefault(o => o.ID == this.recentServiceReq.EXECUTE_DEPARTMENT_ID);

                HisSereServSetPrice priceAdder = new HisSereServSetPrice(param, treatment, null, null);

                foreach (var bloodReq in data.BloodReqs)
                {
                    HIS_BLOOD_TYPE bloodType = HisBloodTypeCFG.DATA.FirstOrDefault(o => o.ID == bloodReq.BLOOD_TYPE_ID);
                    if (bloodType == null)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        LogSystem.Warn("BLOOD_TYPE_ID khong ton tai: " + bloodReq.BLOOD_TYPE_ID);
                        return false;
                    }

                    HIS_SERE_SERV sereServ = new HIS_SERE_SERV();
                    sereServ.SERVICE_ID = bloodType.SERVICE_ID;
                    sereServ.SERVICE_REQ_ID = this.recentServiceReq.ID;
                    sereServ.TDL_TREATMENT_ID = treatment.ID;
                    sereServ.TDL_TREATMENT_CODE = treatment.TREATMENT_CODE;
                    sereServ.TDL_PATIENT_ID = treatment.PATIENT_ID;
                    sereServ.TDL_INTRUCTION_TIME = data.InstructionTime;
                    sereServ.TDL_SERVICE_REQ_CODE = this.recentServiceReq.SERVICE_REQ_CODE;
                    sereServ.TDL_SERVICE_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__MAU;
                    sereServ.TDL_SERVICE_CODE = bloodType.BLOOD_TYPE_CODE;
                    sereServ.TDL_SERVICE_NAME = bloodType.BLOOD_TYPE_NAME;
                    sereServ.PATIENT_TYPE_ID = bloodReq.PATIENT_TYPE_ID;
                    sereServ.AMOUNT = bloodReq.AMOUNT;
                    sereServ.IS_EXPEND = MOS.UTILITY.Constant.IS_FALSE;
                    
                    HisSereServUtil.SetTdl(sereServ, this.recentServiceReq);
                    
                    if (!priceAdder.AddPrice(sereServ, data.InstructionTime, executeDepartment.BRANCH_ID, 
                        this.recentServiceReq.REQUEST_ROOM_ID, this.recentServiceReq.REQUEST_DEPARTMENT_ID, 
                        this.recentServiceReq.EXECUTE_ROOM_ID))
                    {
                        throw new Exception("Ket thuc nghiep vu. Rollback du lieu");
                    }
                    
                    this.recentSereServs.Add(sereServ);
                }

                List<HIS_SERVICE_REQ> serviceReqs = new List<HIS_SERVICE_REQ> { this.recentServiceReq };
                if (!this.hisSereServCreate.CreateList(this.recentSereServs, serviceReqs, false))
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool UpdateServiceReq(HisServiceExternalBloodSDO data, HIS_SERVICE_REQ currentServiceReq, HIS_TREATMENT treatment, V_HIS_MEDI_STOCK mediStock, List<HIS_PATIENT_TYPE_ALTER> ptas)
        {
            try
            {
                HIS_PATIENT_TYPE_ALTER usingPta = ptas.FirstOrDefault();

                V_HIS_ROOM room = HisRoomCFG.DATA.FirstOrDefault(o => o.ID == data.RequestRoomId);
                if (room == null)
                {
                    MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("request_room_id khong hop le.");
                    return false;
                }

                Mapper.CreateMap<HIS_SERVICE_REQ, HIS_SERVICE_REQ>();
                this.beforeUpdateServiceReq = Mapper.Map<HIS_SERVICE_REQ>(currentServiceReq);

                currentServiceReq.INTRUCTION_TIME = data.InstructionTime;
                currentServiceReq.REQUEST_ROOM_ID = room.ID;
                currentServiceReq.REQUEST_DEPARTMENT_ID = room.DEPARTMENT_ID;
                currentServiceReq.EXECUTE_ROOM_ID = room.ID;
                currentServiceReq.EXECUTE_DEPARTMENT_ID = room.DEPARTMENT_ID;
                currentServiceReq.REQUEST_LOGINNAME = data.RequestLoginName;
                currentServiceReq.REQUEST_USERNAME = data.RequestUserName;
                currentServiceReq.TREATMENT_TYPE_ID = usingPta.TREATMENT_TYPE_ID;
                currentServiceReq.ICD_CODE = data.IcdCode;
                currentServiceReq.ICD_NAME = data.IcdName;
                currentServiceReq.ICD_SUB_CODE = data.IcdSubCode;
                currentServiceReq.ICD_TEXT = data.IcdText;
                currentServiceReq.ICD_CAUSE_CODE = data.IcdCauseCode;
                currentServiceReq.ICD_CAUSE_NAME = data.IcdCauseName;
                currentServiceReq.ASSIGNED_MEDI_STOCK_ID = data.MediStockId;

                if (!this.hisServiceReqUpdate.Update(currentServiceReq, this.beforeUpdateServiceReq, true))
                {
                    return false;
                }

                this.recentServiceReq = currentServiceReq;
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool UpdateSereServ(HisServiceExternalBloodSDO data, HIS_TREATMENT treatment, List<HIS_PATIENT_TYPE_ALTER> ptas)
        {
            try
            {
                List<HIS_SERE_SERV> existSereServs = new HisSereServGet().GetByServiceReqId(this.recentServiceReq.ID);
                
                if (IsNotNullOrEmpty(existSereServs))
                {
                    if (!this.hisSereServDeleteSql.Run(existSereServs))
                    {
                        return false;
                    }
                }

                if (!IsNotNullOrEmpty(data.BloodReqs))
                {
                    return true;
                }

                this.recentSereServs = new List<HIS_SERE_SERV>();
                HIS_PATIENT_TYPE_ALTER usingPta = ptas.FirstOrDefault();

                HIS_DEPARTMENT executeDepartment = HisDepartmentCFG.DATA
                    .FirstOrDefault(o => o.ID == this.recentServiceReq.EXECUTE_DEPARTMENT_ID);

                HisSereServSetPrice priceAdder = new HisSereServSetPrice(param, treatment, null, null);

                foreach (var bloodReq in data.BloodReqs)
                {
                    HIS_BLOOD_TYPE bloodType = HisBloodTypeCFG.DATA.FirstOrDefault(o => o.ID == bloodReq.BLOOD_TYPE_ID);
                    if (bloodType == null)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        LogSystem.Warn("BLOOD_TYPE_ID khong ton tai: " + bloodReq.BLOOD_TYPE_ID);
                        return false;
                    }

                    HIS_SERE_SERV sereServ = new HIS_SERE_SERV();
                    sereServ.SERVICE_ID = bloodType.SERVICE_ID;
                    sereServ.SERVICE_REQ_ID = this.recentServiceReq.ID;
                    sereServ.TDL_TREATMENT_ID = treatment.ID;
                    sereServ.TDL_TREATMENT_CODE = treatment.TREATMENT_CODE;
                    sereServ.TDL_PATIENT_ID = treatment.PATIENT_ID;
                    sereServ.TDL_INTRUCTION_TIME = data.InstructionTime;
                    sereServ.TDL_SERVICE_REQ_CODE = this.recentServiceReq.SERVICE_REQ_CODE;
                    sereServ.TDL_SERVICE_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_TYPE.ID__MAU;
                    sereServ.TDL_SERVICE_CODE = bloodType.BLOOD_TYPE_CODE;
                    sereServ.TDL_SERVICE_NAME = bloodType.BLOOD_TYPE_NAME;
                    sereServ.PATIENT_TYPE_ID = bloodReq.PATIENT_TYPE_ID;
                    sereServ.AMOUNT = bloodReq.AMOUNT;
                    sereServ.IS_EXPEND = MOS.UTILITY.Constant.IS_FALSE;

                    HisSereServUtil.SetTdl(sereServ, this.recentServiceReq);

                    if (!priceAdder.AddPrice(sereServ, data.InstructionTime, executeDepartment.BRANCH_ID,
                        this.recentServiceReq.REQUEST_ROOM_ID, this.recentServiceReq.REQUEST_DEPARTMENT_ID,
                        this.recentServiceReq.EXECUTE_ROOM_ID))
                    {
                        throw new Exception("Ket thuc nghiep vu. Rollback du lieu");
                    }

                    this.recentSereServs.Add(sereServ);
                }

                List<HIS_SERVICE_REQ> serviceReqs = new List<HIS_SERVICE_REQ> { this.recentServiceReq };
                if (!this.hisSereServCreate.CreateList(this.recentSereServs, serviceReqs, false))
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool CallExternalBloodApi(HisServiceExternalBloodSDO data, HIS_TREATMENT treatment)
        {
            try
            {
                return this.externalBloodApiProcessor.SavePatient(data, treatment, this.recentServiceReq);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private void UpdateTreatmentThreadInit(HIS_TREATMENT treatment, HisServiceExternalBloodSDO data)
        {
            try
            {
                Thread thread = new Thread(new ParameterizedThreadStart(this.ThreadProcessUpdateTreatment));
                UpdateIcdTreatmentThreadData threadData = new UpdateIcdTreatmentThreadData();
                threadData.Treatment = treatment;
                threadData.IcdCode = data.IcdCode;
                threadData.IcdName = data.IcdName;
                threadData.IcdSubCode = data.IcdSubCode;
                threadData.IcdText = data.IcdText;
                thread.Start(threadData);
            }
            catch (Exception ex)
            {
                LogSystem.Error("Khoi tao tien trinh cap nhat treatment", ex);
            }
        }

        private void ThreadProcessUpdateTreatment(object threadData)
        {
            try
            {
                UpdateIcdTreatmentThreadData td = (UpdateIcdTreatmentThreadData)threadData;
                HIS_TREATMENT treatment = td.Treatment;

                bool hasUpdate = false;
                Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                HIS_TREATMENT beforeUpdate = Mapper.Map<HIS_TREATMENT>(treatment);

                if (string.IsNullOrWhiteSpace(treatment.ICD_CODE) && string.IsNullOrWhiteSpace(treatment.ICD_NAME))
                {
                    if (!string.IsNullOrWhiteSpace(td.IcdCode) || !string.IsNullOrWhiteSpace(td.IcdName))
                    {
                        treatment.ICD_CODE = td.IcdCode;
                        treatment.ICD_NAME = td.IcdName;
                        hasUpdate = true;
                    }
                }

                if (HisTreatmentUpdate.AddIcd(treatment, td.IcdSubCode, td.IcdText))
                {
                    hasUpdate = true;
                }

                if (hasUpdate && !this.hisTreatmentUpdate.Update(treatment, beforeUpdate))
                {
                    LogSystem.Warn("Cap nhat thong tin ICD cho treatment that bai.");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        internal void RollbackData()
        {
            this.hisSereServDeleteSql.Rollback();
            this.hisSereServCreate.RollbackData();
            this.hisServiceReqUpdate.RollbackData();
            this.hisServiceReqCreate.RollbackData();
        }
    }
}
