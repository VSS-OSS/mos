using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisIcd;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisPatientTypeAlter;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq.Common;
using MOS.MANAGER.HisServiceReq.Test;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.Token;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using MOS.UTILITY;
using MOS.MANAGER.HisServiceReq.Exam;
using MOS.MANAGER.HisSereServExt;
using MOS.MANAGER.HisDepartmentTran;
using MOS.MANAGER.HisSereServ.Update;
using MOS.OldSystem.HMS;
using MOS.MANAGER.OldSystemIntegrate;
using MOS.MANAGER.HisSereServ.Update.Package;
using MOS.MANAGER.HisServiceReq.Test.GenerateBarcode;
using MOS.MANAGER.HisTreatment.Util;
using MOS.MANAGER.HisServiceReq.AssignService.TruncateReq;
using MOS.MANAGER.HisCard;
using MOS.MANAGER.HisServiceReq.AssignService.Deposit;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.HisEmployee;
using MOS.MANAGER.HisNumOrderIssue;
using MOS.MANAGER.HisBedLog;
using MOS.MANAGER.CodeGenerator.HisServiceReq;
using MOS.MANAGER.HisEkip;
using MOS.MANAGER.HisTransReq.CreateByService;
using MOS.MANAGER.HisBranch;
using System.IO;
using Inventec.Fss.Client;
using Inventec.Fss.Utility;
using MOS.MANAGER.HisServiceReq.Prescription;
using MOS.MANAGER.HisSereNmse;


namespace MOS.MANAGER.HisServiceReq.AssignService
{
    partial class HisServiceReqAssignNoneMediService : BusinessBase
    {
        private HisSereNmseCreate hisSereNmseCreate;
        private HisSereNmseUpdate hisSereNmseUpdate;
        private HisServiceReqTestCreate hisServiceReqTestCreate;
        private HisServiceReqCreate hisServiceReqCreate;
        private HisTreatmentUpdate hisTreatmentUpdate;

        private List<HIS_SERE_NMSE> beforeUpdateSereNmses = new List<HIS_SERE_NMSE>();

        //Anh xa giua service_req va d/s HIS_SERE_NMSE tuong ung
        private Dictionary<HIS_SERVICE_REQ, List<HIS_SERE_NMSE>> SR_SS_MAPPING = new Dictionary<HIS_SERVICE_REQ, List<HIS_SERE_NMSE>>();

        internal HisServiceReqAssignNoneMediService()
            : base()
        {
            this.Init();
        }

        internal HisServiceReqAssignNoneMediService(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.Init();
        }

        private void Init()
        {
            //Nghiep vu xu ly o day luon thuc hien sau nghiep vu tao service_req
            this.hisSereNmseCreate = new HisSereNmseCreate(param);
            this.hisSereNmseUpdate = new HisSereNmseUpdate(param);

            this.hisServiceReqCreate = new HisServiceReqCreate(param);
            this.hisTreatmentUpdate = new HisTreatmentUpdate(param);
            this.hisServiceReqTestCreate = new HisServiceReqTestCreate(param);
        }

        internal bool Create(HisNoneMediServiceReqSDO data, bool setWorkPlaceInfo, ref HisNoneMediServiceReqResultSDO resultData)
        {
            return this.Create(data, setWorkPlaceInfo, false, ref resultData);
        }

        internal bool Create(HisNoneMediServiceReqSDO data, bool setWorkPlaceInfo, bool isSetIcdFromTreatment, ref HisNoneMediServiceReqResultSDO resultData)
        {
            bool result = false;
            try
            {
                this.SetServerTime(data);
                List<HIS_PATIENT_TYPE_ALTER> ptas = new HisPatientTypeAlterGet().GetByTreatmentId(data.TreatmentId);
                HisServiceReqCheck serviceReqChecker = new HisServiceReqCheck(param);
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);
                HIS_TREATMENT treatment = null;
                List<V_HIS_NONE_MEDI_SERVICE> noneMediServices = null;
                HisServiceReqAssignServiceCreateCheck assignChecker = new HisServiceReqAssignServiceCreateCheck(param);
                List<V_HIS_SERVICE_REQ> lstHisServiceReq = null;
                List<HIS_SERE_NMSE> lstHisSereNmse = null;
                string sessionCode = Guid.NewGuid().ToString();
                bool valid = treatmentChecker.IsUnLock(data.TreatmentId, ref treatment);
                valid = valid && treatmentChecker.IsUnTemporaryLock(treatment);
                valid = valid && treatmentChecker.IsUnpause(treatment);
                valid = valid && treatmentChecker.IsUnLockHein(treatment);
                valid = valid && serviceReqChecker.IsValidData(data.SereNmseSDOs, data.InstructionTimes, ref noneMediServices);
                if (valid)
                {
                    if (isSetIcdFromTreatment)
                    {
                        if (string.IsNullOrWhiteSpace(data.IcdCode))
                        {
                            data.IcdCode = treatment.ICD_CODE;
                            data.IcdName = treatment.ICD_NAME;
                        }
                        if (string.IsNullOrWhiteSpace(data.TraditionalIcdCode))
                        {
                            data.TraditionalIcdCode = treatment.TRADITIONAL_ICD_CODE;
                            data.TraditionalIcdName = treatment.TRADITIONAL_ICD_NAME;
                        }
                    }

                    if (this.Create(data, treatment, noneMediServices, ptas, setWorkPlaceInfo, ref lstHisSereNmse, ref lstHisServiceReq))
                    {
                        HisServiceReqLog.Run(lstHisServiceReq, lstHisSereNmse, LibraryEventLog.EventLog.Enum.HisServiceReq_ChiDinhDichVuNgoaiKCB);
                        //tao tien trinh moi de update thong tin treatment
                        this.UpdateTreatmentThreadInit(treatment, data);
                        result = true;
                    }
                    resultData = new HisNoneMediServiceReqResultSDO(lstHisServiceReq, lstHisSereNmse);
                }
            }
            catch (Exception ex)
            {
                this.RollbackData();
                LogSystem.Error(ex);
                param.HasException = true;
                resultData = null;
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Rollback du lieu yeu cau dich vu:
        /// </summary>
        /// <param name="hisServiceReq"></param>
        /// <returns></returns>
        internal void RollbackData()
        {
            //Rollback du lieu sere_Serv
            //Luu y: can rollback tham so BHYT truoc khi thuc hien xoa sere_serv
            //if (IsNotNullOrEmpty(this.beforeUpdateSereServs) && !this.hisSereNmseUpdate.Update(this.beforeUpdateSereServs))
            //{
            //    LogSystem.Error("Rollback sere_serv that bai");
            //}
            this.hisServiceReqCreate.RollbackData();
        }

        /// <summary>
        /// Xu ly de tao yeu cau dich vu dua vao danh sach ServiceReqDetailSDO
        /// </summary>
        /// <param name="serviceReqSdo">Thong tin chi dinh dich vu</param>
        /// <param name="serviceReqTypeId">Loai phieu yeu cau</param>
        /// <param name="returnHisServiceReqs">Danh sach ket qua phieu y/c tra ve</param>
        /// <returns></returns>
        private bool Create(HisNoneMediServiceReqSDO data, HIS_TREATMENT treatment, List<V_HIS_NONE_MEDI_SERVICE> noneMediServices, List<HIS_PATIENT_TYPE_ALTER> ptas, bool setWorkPlaceInfo, ref List<HIS_SERE_NMSE> lstHisSereNmse, ref List<V_HIS_SERVICE_REQ> lstVServiceReq)
        {
            bool result = false;
            try
            {
                HIS_PATIENT_TYPE_ALTER usingPta = null;
                HisServiceReqCheck checker = new HisServiceReqCheck(param);
                bool valid = checker.VerifyRequireField(data);
                //trong truong hop chi dinh nhieu ngay thi chi check voi ngay dau tien
                valid = valid && checker.IsValidPatientTypeAlter(data.InstructionTimes[0], ptas, ref usingPta);
                if (valid)
                {
                    long reqRoomId = 0;
                    long reqDepartmentId = 0;
                    long reqBranchId = 0;

                    V_HIS_ROOM room = HisRoomCFG.DATA.Where(o => o.ID == data.RequestRoomId).FirstOrDefault();
                    if (room == null)
                    {
                        MOS.MANAGER.Base.BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        LogSystem.Warn("request_room_id ko hop le.");
                        return false;
                    }
                    reqRoomId = room.ID;
                    reqDepartmentId = room.DEPARTMENT_ID;
                    reqBranchId = room.BRANCH_ID;

                    //Tao du lieu service_req theo du lieu phan bo dich vu theo phong
                    var lstServiceReq = this.MakeServiceReq(data, usingPta, treatment, reqRoomId, reqDepartmentId, noneMediServices);

                    if (IsNotNullOrEmpty(lstServiceReq) && !this.hisServiceReqCreate.CreateList(lstServiceReq, treatment, setWorkPlaceInfo))
                    {
                        throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                    }

                    //Xu ly thong tin sere_serv: insert du lieu moi, update du lieu cu (cac du lieu da co trong DB)
                    this.ProcessSereServ(treatment, ref lstHisSereNmse, ref lstVServiceReq, lstServiceReq, noneMediServices);

                    result = true;
                }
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

        private void ProcessSereServ(HIS_TREATMENT treatment, ref List<HIS_SERE_NMSE> newSereNmses, ref List<V_HIS_SERVICE_REQ> lstVServiceReq, List<HIS_SERVICE_REQ> serviceReqs, List<V_HIS_NONE_MEDI_SERVICE> lstNoneMediService)
        {
            if (IsNotNullOrEmpty(serviceReqs))
            {
                HisServiceReqViewFilterQuery filter = new HisServiceReqViewFilterQuery();
                filter.IDs = serviceReqs.Select(o => o.ID).ToList();
                lstVServiceReq = new HisServiceReqGet().GetView(filter);

                newSereNmses = new List<HIS_SERE_NMSE>();
                foreach (HIS_SERVICE_REQ sr in serviceReqs)
                {
                    HIS_DEPARTMENT executeDepartment = HisDepartmentCFG.DATA
                        .Where(o => o.ID == sr.EXECUTE_DEPARTMENT_ID).FirstOrDefault();

                    List<HIS_SERE_NMSE> list = SR_SS_MAPPING[sr];
                    foreach (HIS_SERE_NMSE ss in list)
                    {
                        ss.SERVICE_REQ_ID = sr.ID;
                        V_HIS_NONE_MEDI_SERVICE noneMediService = lstNoneMediService.Where(o => o.ID == ss.NONE_MEDI_SERVICE_ID).FirstOrDefault();
                        ss.TDL_NONE_MEDI_SERVICE_CODE = noneMediService != null ? noneMediService.NONE_MEDI_SERVICE_CODE : null;
                        ss.TDL_NONE_MEDI_SERVICE_NAME = noneMediService != null ? noneMediService.NONE_MEDI_SERVICE_NAME : null;
                        ss.TDL_SERVICE_UNIT_NAME = noneMediService != null ? noneMediService.SERVICE_UNIT_NAME : null;
                        ss.TDL_TREATMENT_CODE = treatment.TREATMENT_CODE;
                        ss.TDL_TREATMENT_ID = treatment.ID;
                        var vSr = lstVServiceReq.Where(o => o.ID == sr.ID).FirstOrDefault();
                        ss.TDL_INTRUCTION_TIME = sr.INTRUCTION_TIME;
                        if (vSr != null)
                        {
                            ss.TDL_INTRUCTION_DATE = vSr.INTRUCTION_DATE;
                        }
                        ss.TDL_SERVICE_REQ_CODE = sr.SERVICE_REQ_CODE;
                    }
                    newSereNmses.AddRange(list);
                }
            }

            if (!this.hisSereNmseCreate.CreateList(newSereNmses))
            {
                throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
            }
        }

        /// <summary>
        /// Tao du lieu service_req
        private List<HIS_SERVICE_REQ> MakeServiceReq(HisNoneMediServiceReqSDO data, HIS_PATIENT_TYPE_ALTER usingPta, HIS_TREATMENT treatment, long reqRoomId, long reqDepartmentId, List<V_HIS_NONE_MEDI_SERVICE> lstNoneMediService)
        {
            List<HIS_SERVICE_REQ> result = new List<HIS_SERVICE_REQ>();
            foreach (long instructionTime in data.InstructionTimes)
            {
                HIS_SERVICE_REQ serviceReq = null;
                serviceReq = new HIS_SERVICE_REQ();
                serviceReq.EXECUTE_DEPARTMENT_ID = reqDepartmentId;
                serviceReq.EXECUTE_ROOM_ID = reqRoomId;
                serviceReq.SERVICE_REQ_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__OT;
                serviceReq.SERVICE_REQ_STT_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_STT.ID__CXL;
                serviceReq.PARENT_ID = data.ParentServiceReqId;
                serviceReq.INTRUCTION_TIME = instructionTime;
                serviceReq.TREATMENT_ID = data.TreatmentId;
                serviceReq.ICD_TEXT = HisIcdUtil.RemoveDuplicateIcd(data.IcdText);
                serviceReq.ICD_NAME = data.IcdName;
                serviceReq.ICD_CODE = CommonUtil.ToUpper(data.IcdCode);
                serviceReq.ICD_CAUSE_NAME = data.IcdCauseName;
                serviceReq.ICD_CAUSE_CODE = CommonUtil.ToUpper(data.IcdCauseCode);
                serviceReq.ICD_SUB_CODE = HisIcdUtil.RemoveDuplicateIcd(CommonUtil.ToUpper(data.IcdSubCode));
                //Chan doan YHCT
                serviceReq.TRADITIONAL_ICD_TEXT = HisIcdUtil.RemoveDuplicateIcd(data.TraditionalIcdText);
                serviceReq.TRADITIONAL_ICD_NAME = data.TraditionalIcdName;
                serviceReq.TRADITIONAL_ICD_CODE = CommonUtil.ToUpper(data.TraditionalIcdCode);
                serviceReq.TRADITIONAL_ICD_SUB_CODE = HisIcdUtil.RemoveDuplicateIcd(CommonUtil.ToUpper(data.TraditionalIcdSubCode));

                serviceReq.DESCRIPTION = data.Description;
                serviceReq.REQUEST_ROOM_ID = reqRoomId;
                serviceReq.REQUEST_DEPARTMENT_ID = reqDepartmentId;
                serviceReq.REQUEST_LOGINNAME = data.RequestLoginName;
                serviceReq.REQUEST_USERNAME = data.RequestUserName;
                serviceReq.REQUEST_USER_TITLE = HisEmployeeUtil.GetTitle(data.RequestLoginName);
                serviceReq.TREATMENT_TYPE_ID = usingPta.TREATMENT_TYPE_ID;
                serviceReq.KIDNEY_SHIFT = data.KidneyShift;
                serviceReq.MACHINE_ID = data.MachineId;
                serviceReq.EXP_MEST_TEMPLATE_ID = data.ExpMestTemplateId;
                serviceReq.IS_KIDNEY = data.IsKidney ? (short?)Constant.IS_TRUE : null;
                serviceReq.PROVISIONAL_DIAGNOSIS = data.ProvisionalDiagnosis;
                serviceReq.CONSULTANT_LOGINNAME = data.ConsultantLoginName;
                serviceReq.CONSULTANT_USERNAME = data.ConsultantUserName;
                serviceReq.BARCODE_LENGTH = HisServiceReqCFG.LIS_SID_LENGTH;//su dung truong barcode cho SID ben LIS (labconn, roche, ...)

                bool isNotRequiredComplete = false;
                serviceReq.IS_NOT_REQUIRED_COMPLETE = isNotRequiredComplete ? (short?)Constant.IS_TRUE : null;
                SR_SS_MAPPING.Add(serviceReq, data.SereNmseSDOs);
                result.Add(serviceReq);
            }

            return result;
        }

        private void UpdateTreatmentThreadInit(HIS_TREATMENT treatment, HisServiceReqSDO data)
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
                //Chan doan YHCT 
                threadData.TraditionalIcdCode = data.TraditionalIcdCode;
                threadData.TraditionalIcdName = data.TraditionalIcdName;
                threadData.TraditionalIcdSubCode = data.TraditionalIcdSubCode;
                threadData.TraditionalIcdText = data.TraditionalIcdText;
                thread.Start(threadData);
            }
            catch (Exception ex)
            {
                LogSystem.Error("Khoi tao tien trinh cap nhat treatment", ex);
            }
        }

        //Tien trinh xu ly de cap nhat thong tin ho so dieu tri (ICD)
        private void ThreadProcessUpdateTreatment(object threadData)
        {
            try
            {
                UpdateIcdTreatmentThreadData td = (UpdateIcdTreatmentThreadData)threadData;
                HIS_TREATMENT treatment = td.Treatment;

                bool hasUpdate = false;
                Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                HIS_TREATMENT beforeUpdate = Mapper.Map<HIS_TREATMENT>(treatment);//clone phuc vu rollback

                //Neu treatment chua co thong tin benh chinh thi cap nhat thong tin benh chinh cho treatment
                if (string.IsNullOrWhiteSpace(treatment.ICD_CODE) && string.IsNullOrWhiteSpace(treatment.ICD_NAME))
                {
                    if (!string.IsNullOrWhiteSpace(td.IcdCode) && !string.IsNullOrWhiteSpace(td.IcdName))
                    {
                        treatment.ICD_CODE = td.IcdCode;
                        treatment.ICD_NAME = td.IcdName;
                        hasUpdate = true;
                    }
                }
                //Chan doan YHCT
                if (string.IsNullOrWhiteSpace(treatment.TRADITIONAL_ICD_CODE) && string.IsNullOrWhiteSpace(treatment.TRADITIONAL_ICD_NAME))
                {
                    if (!string.IsNullOrWhiteSpace(td.TraditionalIcdCode) && !string.IsNullOrWhiteSpace(td.TraditionalIcdName))
                    {
                        treatment.TRADITIONAL_ICD_CODE = td.TraditionalIcdCode;
                        treatment.TRADITIONAL_ICD_NAME = td.TraditionalIcdName;
                        hasUpdate = true;
                    }
                }

                if (HisTreatmentUpdate.AddIcd(treatment, td.IcdSubCode, td.IcdText))
                {
                    hasUpdate = true;
                }
                //Chan doan YHCT
                if (HisTreatmentUpdate.AddTraditionalIcd(treatment, td.TraditionalIcdSubCode, td.TraditionalIcdText))
                {
                    hasUpdate = true;
                }

                //Neu co su thay doi thong tin ICD thi moi thuc hien update treatment
                if (hasUpdate && !this.hisTreatmentUpdate.Update(treatment, beforeUpdate))
                {
                    LogSystem.Warn("Cap nhat thong tin ICD cho treatment dua vao thong tin ICD cua dich vu kham that bai.");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Xu ly de gan cac thong tin thoi gian theo gio server
        /// </summary>
        /// <param name="data"></param>
        private void SetServerTime(HisNoneMediServiceReqSDO data)
        {
            //Neu cau hinh su dung gio server thi gan lai theo gio server cac du lieu thoi gian truyen len
            //Chi ap dung trong truong hop chi dinh 1 ngay
            if (SystemCFG.IS_USING_SERVER_TIME && data != null && data.InstructionTimes != null && data.InstructionTimes.Count == 1)
            {
                long now = Inventec.Common.DateTime.Get.Now().Value;
                data.InstructionTimes[0] = now;
            }
        }
    }
}
