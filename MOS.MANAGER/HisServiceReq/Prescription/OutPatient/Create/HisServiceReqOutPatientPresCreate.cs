using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisExpMest;
using MOS.MANAGER.HisExpMest.Common;
using MOS.MANAGER.HisExpMest.Common.Create;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisMedicineBean;
using MOS.MANAGER.HisMediStock;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServ.Update;
using MOS.MANAGER.HisSereServ.Update.Package;
using MOS.MANAGER.HisServiceReq.AssignService;
using MOS.MANAGER.HisServiceReq.Common;
using MOS.MANAGER.HisServiceReq.Prescription.PresReserve;
using MOS.MANAGER.HisServiceReq.Update.Finish;
using MOS.MANAGER.HisServiceReqMaty;
using MOS.MANAGER.HisServiceReqMety;
using MOS.MANAGER.HisTransReq.CreateByService;
using MOS.MANAGER.HisPatient;
using MOS.MANAGER.HisTreatment;
using MOS.MANAGER.HisTreatment.Update.Finish;
using MOS.MANAGER.Token;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.Prescription.OutPatient.Create
{
    /// <summary>
    /// Xu ly ke don thuoc ngoai tru (don thuoc phong kham hoac don thuoc ke tu tu truc)
    /// </summary>
    class HisServiceReqOutPatientPresCreate : BusinessBase
    {
        //private HIS_TREATMENT treatment;
        private List<HIS_SERE_SERV> beforeUpdateSereServs = new List<HIS_SERE_SERV>();
        private List<HIS_SERE_SERV> recentSereServs;
        private List<HIS_EXP_MEST_MATERIAL> recentExpMestMaterials;
        private List<HIS_EXP_MEST_MEDICINE> recentExpMestMedicines;
        private List<HIS_SERVICE_REQ_MATY> recentServiceReqMaties;
        private List<HIS_SERVICE_REQ_METY> recentServiceReqMeties;
        private List<HIS_SERVICE_REQ> recentServiceReqs;
        private List<HIS_EXP_MEST> recentExpMests;
        private List<HIS_SERVICE_REQ> serviceReqs = null;

        private HisSereServUpdate hisSereServUpdate;

        private HisServiceReqMatyCreate hisServiceReqMatyCreate;
        private HisServiceReqMetyCreate hisServiceReqMetyCreate;
        private HisSereServCreateSql hisSereServCreate;
        private HisTreatmentUpdate hisTreatmentUpdate;
        private HisExpMestProcessor hisExpMestProcessor;
        private MedicineProcessor medicineProcessor;
        private MaterialProcessor materialProcessor;
        private HisServiceReqProcessor hisServiceReqProcessor;
        private HisTreatmentFinish hisTreatmentFinish;
        private HisServiceReqUpdate hisServiceReqUpdate;
        private HisServiceReqUpdate hisServiceReqUpdateOldMain;
        private AutoProcessor autoProcessor;
        private SaleExpMestProcessor saleExpMestProcessor;
        private PresReserveProcessor presReserveProcessor;
        private HisPatientUpdate hisPatientUpdate;
        private HisSereServUpdateHein hisSereServUpdateHein;


        internal HisServiceReqOutPatientPresCreate()
            : base()
        {
            this.Init();
        }

        internal HisServiceReqOutPatientPresCreate(CommonParam paramCreate)
            : base(paramCreate)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisServiceReqMatyCreate = new HisServiceReqMatyCreate(param);
            this.hisServiceReqMetyCreate = new HisServiceReqMetyCreate(param);
            this.hisSereServCreate = new HisSereServCreateSql(param);
            this.hisSereServUpdate = new HisSereServUpdate(param);
            this.hisTreatmentUpdate = new HisTreatmentUpdate(param);
            this.medicineProcessor = new MedicineProcessor(param);
            this.materialProcessor = new MaterialProcessor(param);
            this.hisServiceReqProcessor = new HisServiceReqProcessor(param);
            this.hisTreatmentFinish = new HisTreatmentFinish(param);
            this.hisExpMestProcessor = new HisExpMestProcessor(param);
            this.hisServiceReqUpdate = new HisServiceReqUpdate(param);
            this.hisServiceReqUpdateOldMain = new HisServiceReqUpdate(param);
            this.autoProcessor = new AutoProcessor(param);
            this.saleExpMestProcessor = new SaleExpMestProcessor(param);
            this.presReserveProcessor = new PresReserveProcessor(param);
            this.hisPatientUpdate = new HisPatientUpdate(param);
        }

        internal bool Run(OutPatientPresSDO data, ref OutPatientPresResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);
                HisServiceReqOutPatientPresCheck outPatientPresChecker = new HisServiceReqOutPatientPresCheck(param);
                HisTreatmentFinishCheck treatmentFinishChecker = new HisTreatmentFinishCheck(param);
                HisExpMestCheck expChecker = new HisExpMestCheck(param);

                HisServiceReqPresCheck presChecker = new HisServiceReqPresCheck(param);
                List<long> mediStockIds = null;
                List<HIS_SERE_SERV> existedSereServs = null;
                List<HIS_PATIENT_TYPE_ALTER> ptas = null;
                HIS_DEPARTMENT_TRAN lastDt = null;
                HIS_PROGRAM program = null;
                V_HIS_DEATH_CERT_BOOK deathCertBook = null;
                HIS_SERVICE_REQ parentServiceReq = null;
                HIS_TREATMENT treatment = null;

                WorkPlaceSDO workPlace = null;
                string sessionCode = Guid.NewGuid().ToString();

                this.SetServerTime(data);

                valid = valid && this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace);
                valid = valid && presChecker.IsValidData(data);
                valid = valid && presChecker.IsValidPatientType(data, data.InstructionTime, ref ptas);
                valid = valid && presChecker.IsAllowMediStock(data, ref mediStockIds);
                valid = valid && presChecker.IsAllowPrescription(data);
                valid = valid && presChecker.CheckRankPrescription(data);
                valid = valid && outPatientPresChecker.IsValidStentAmount(data);
                valid = valid && outPatientPresChecker.IsValidData(data, ref parentServiceReq);
                valid = valid && treatmentChecker.IsUnLock(data.TreatmentId, ref treatment);
                valid = valid && treatmentChecker.IsUnTemporaryLock(treatment);
                valid = valid && treatmentChecker.IsUnpause(treatment);
                valid = valid && treatmentChecker.IsUnLockHein(treatment);
                valid = valid && presChecker.IsValidFinishTimeCls(treatment, parentServiceReq, data.InstructionTime, workPlace);

                if (valid) //valid thi moi get du lieu de tranh ton hieu nang
                {
                    if (treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU
                        || treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNGOAITRU
                        || treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTBANNGAY)
                    {
                        valid = valid && presChecker.CheckAmountPrepare(treatment.ID, data.Medicines, data.Materials, null);
                    }
                    existedSereServs = new HisSereServGet().GetByTreatmentId(data.TreatmentId);
                    if (data.TreatmentFinishSDO != null)
                    {
                        data.TreatmentFinishSDO.ServiceReqId = data.ParentServiceReqId;
                        valid = valid && treatmentFinishChecker.IsValidForFinish(data.TreatmentFinishSDO, treatment, existedSereServs, ptas, ref lastDt, ref workPlace, ref program, ref deathCertBook, ref this.serviceReqs);
                        if (valid && data.ParentServiceReqId.HasValue && existedSereServs != null)
                        {
                            List<HIS_SERE_SERV> recentSereServs = existedSereServs.Where(o => o.SERVICE_REQ_ID == data.ParentServiceReqId.Value).ToList();
                            var startTime = parentServiceReq != null ? parentServiceReq.START_TIME : null;
                            var finishTime = data.TreatmentFinishSDO.TreatmentFinishTime;
                            valid = valid && treatmentFinishChecker.IsValidMinProcessTime(startTime, finishTime, recentSereServs, this.serviceReqs);
                        }
                    }
                }

                //Canh bao cong no voi ho so thuoc dien thu sau. Tinh TRUOC khi ghi don thuoc moi.
                valid = valid && new PaylaterDebtWarning(param).Run(treatment.ID);

                if (valid)
                {
                    result = RunWithoutValidate(data, workPlace, sessionCode, treatment, parentServiceReq, existedSereServs, mediStockIds, ptas, lastDt, program, deathCertBook, null, null, ref resultData);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                resultData = null;
                result = false;
            }
            return result;
        }

        internal bool RunWithoutValidate(OutPatientPresSDO data, WorkPlaceSDO workPlace, string sessionCode, HIS_TREATMENT treatment, HIS_SERVICE_REQ parentServiceReq, List<HIS_SERE_SERV> existedSereServs, List<long> mediStockIds, List<HIS_PATIENT_TYPE_ALTER> ptas, HIS_DEPARTMENT_TRAN lastDt, HIS_PROGRAM program, V_HIS_DEATH_CERT_BOOK deathCertBook, Dictionary<long?, List<long>> lstAntibioticNewRegMedicineId, Dictionary<long?, List<V_HIS_ANTIBIOTIC_NEW_REG>> lstGroupedAntibioticNewRegs, ref OutPatientPresResultSDO resultData)
        {
            bool result = false;
            try
            {
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate BEGIN");
                Mapper.CreateMap<HIS_SERVICE_REQ, HIS_SERVICE_REQ>();
                HIS_SERVICE_REQ beforeUpdateParentServiceReq = parentServiceReq != null ? Mapper.Map<HIS_SERVICE_REQ>(parentServiceReq) : null;

                HIS_SERVICE_REQ outStockServiceReq = null;

                HIS_EXP_MEST saleExpMest = null;
                List<V_HIS_MEDICINE_2> choosenMedicines = null;
                bool hasChangedMainExam = false;

                HIS_MEDI_RECORD mediRecord = null;

                List<string> sqls = new List<string>();

                Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                if (!this.hisServiceReqProcessor.Run(data, treatment, ptas, mediStockIds, sessionCode, parentServiceReq, ref this.recentServiceReqs, ref outStockServiceReq))
                {
                    throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                }
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate hisServiceReqProcessor");

                List<HIS_SERVICE_REQ> inStockServiceReqs = this.recentServiceReqs.Where(o => outStockServiceReq == null || o != outStockServiceReq).ToList();

                if (!this.hisExpMestProcessor.Run(data, inStockServiceReqs, lstAntibioticNewRegMedicineId, lstGroupedAntibioticNewRegs, ref this.recentExpMests))
                {
                    throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                }
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate hisExpMestProcessor");

                HisSereServPackage37 processPackage37 = new HisSereServPackage37(param, data.TreatmentId, workPlace.RoomId, workPlace.DepartmentId, existedSereServs);
                HisSereServPackageBirth processPackageBirth = new HisSereServPackageBirth(param, workPlace.DepartmentId, existedSereServs);
                HisSereServPackagePttm processPackagePttm = new HisSereServPackagePttm(param, workPlace.DepartmentId, existedSereServs);

                if (!this.medicineProcessor.Run(data, processPackage37, processPackageBirth, processPackagePttm, this.recentExpMests, treatment, ref this.recentExpMestMedicines, ref choosenMedicines, ref sqls, ref sqlParams))
                {
                    throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                }

                if (!this.materialProcessor.Run(data, processPackage37, processPackageBirth, processPackagePttm, this.recentExpMests, ref this.recentExpMestMaterials, ref sqls, ref sqlParams))
                {
                    throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                }

                this.ProcessSereServ(data, treatment, ptas, inStockServiceReqs, existedSereServs, choosenMedicines);
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate ProcessSereServ");
                this.ProcessServiceReqMety(data.ServiceReqMeties, data.Medicines, inStockServiceReqs, outStockServiceReq);
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate ProcessServiceReqMety");
                this.ProcessServiceReqMaty(data.ServiceReqMaties, data.Materials, inStockServiceReqs, outStockServiceReq);
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate ProcessServiceReqMaty");

                if (!this.saleExpMestProcessor.Run(data, outStockServiceReq, ref saleExpMest, ref sqls, ref sqlParams))
                {
                    throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                }
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate saleExpMestProcessor");

                //Giu cho kha dung tai nha thuoc (MOS.HIS_SERVICE_REQ.IS_AUTO_CREATE_SALE_EXP_MEST = 3).
                //Khong chan luu don (giong gia tri 0): thieu/het han thi chi bo qua giu cho
                this.presReserveProcessor.Run(outStockServiceReq, data.DrugStoreId, data.ServiceReqMeties, data.ServiceReqMaties, ref sqls, ref sqlParams);
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate presReserveProcessor");

                //Set TDL_TOTAL_PRICE, HAS_NOT_PRES
                HisServiceReqPresUtil.SqlUpdateExpMest(this.recentExpMests, this.recentExpMestMaterials, this.recentExpMestMedicines, ref sqls, ref sqlParams);

                //Cap nhat thong tin "is_main_exam" cua parentServiceReq
                this.ProcessAutoChangeMainExam(data, parentServiceReq, ref hasChangedMainExam);
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate ProcessAutoChangeMainExam");

                this.ProcessServiceReq(data, parentServiceReq, beforeUpdateParentServiceReq);
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate ProcessServiceReq");

                // Neu co thay doi kham chinh thi tinh toan lai tien
                this.ProcessSereServ(treatment, hasChangedMainExam);
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate ProcessSereServ");

                this.ProcessPatientCccd(data, treatment);
                this.ProcessTreatment(parentServiceReq, data, treatment, existedSereServs, ptas, workPlace, program, lastDt, deathCertBook, ref mediRecord);
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate ProcessTreatment");
                this.AutoSetIcdProcessor(data);
                //Xu ly sql de duoi cung de tranh rollback du lieu
                if (IsNotNullOrEmpty(sqls) && !DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                {
                    throw new Exception("Rollback");
                }
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate ExecuteSqls");

                this.ProcessAuto(this.recentExpMests);
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate ProcessAuto");
                if (IsNotNullOrEmpty(this.recentSereServs))
                {
                    List<HIS_SERE_SERV> lstSereServ = new HisSereServGet().GetByIds(this.recentSereServs.Select(o => o.ID).ToList());
                    //Tao yeu cau thanh toan
                    if (MOS.MANAGER.HisTransReq.HisTransReqUtil.HasSereServForTransReq(lstSereServ))
                    {
                        if (!new HisTransReqCreateByService(param).Run(treatment, this.recentServiceReqs, workPlace.RoomId, workPlace.BranchId))
                        {
                            Inventec.Common.Logging.LogSystem.Error("Tao HisTransReq that bai");
                            Inventec.Common.Logging.LogSystem.Debug(Inventec.Common.Logging.LogUtil.TraceData("tranReqParam", param));
                        }
                        Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate HisTransReqCreateByService");
                    }
                }

                this.PassResult(mediRecord, ref resultData);

                HisServiceReqLog.Run(resultData.ServiceReqs, resultData.ExpMests, resultData.ServiceReqMaties, resultData.ServiceReqMeties, resultData.Materials, resultData.Medicines, LibraryEventLog.EventLog.Enum.HisServiceReq_KeDon);

                if (saleExpMest != null)
                {
                    new EventLogGenerator(EventLog.Enum.HisExpMest_TaoPhieuXuat).ExpMestCode(saleExpMest.EXP_MEST_CODE).Run();
                }

                if (hasChangedMainExam)
                    HisServiceReqLog.Run(parentServiceReq, LibraryEventLog.EventLog.Enum.HisServiceReq_CapNhatKhamChinh);

                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.RollbackData();
                param.HasException = true;
                resultData = null;
                result = false;
            }

            Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreate END");
            return result;
        }

        private void PassResult(HIS_MEDI_RECORD mediRecord, ref OutPatientPresResultSDO resultData)
        {
            resultData = new OutPatientPresResultSDO();
            resultData.ExpMests = this.recentExpMests;
            resultData.Materials = this.recentExpMestMaterials;
            resultData.Medicines = this.recentExpMestMedicines;
            resultData.ServiceReqMaties = this.recentServiceReqMaties;
            resultData.ServiceReqMeties = this.recentServiceReqMeties;
            if (this.recentServiceReqs != null)
            {
                //Truy van lai de lay thong tin NUM_ORDER (do DB sinh) de in ra STT tren don thuoc
                resultData.ServiceReqs = new HisServiceReqGet().GetByIds(this.recentServiceReqs.Select(o => o.ID).ToList());
            }
            resultData.MediRecord = mediRecord;
            resultData.SereServs = this.recentSereServs;
        }

        private void ProcessAutoChangeMainExam(OutPatientPresSDO data, HIS_SERVICE_REQ serviceReq, ref bool hasChangedMainExam)
        {
            if (serviceReq == null)
                return;

            //Nếu công khám hiện tại không phải là công khám chính :
            //Tự động cập nhật lại công khám hiện tại về công khám chính,
            //Đồng thời cập nhật bỏ "công khám chính" của công khám chính trước đó.
            if ((HisServiceReqCFG.AUTO_SET_MAIN_EXAM_WHICH_FINISH == HisServiceReqCFG.AutoSetMainExamWhichFinishOption.OPT1 && data.TreatmentFinishSDO != null)
                && serviceReq.IS_MAIN_EXAM != Constant.IS_TRUE)
            {
                hasChangedMainExam = true;
                serviceReq.IS_MAIN_EXAM = Constant.IS_TRUE;

                //Lay cac kham chinh hien tai
                //Lay "cac" (de phong co do loi du lieu, co nhieu hon 1 kham chinh) kham chinh hien tai
                HisServiceReqFilterQuery filter = new HisServiceReqFilterQuery();
                filter.TREATMENT_ID = serviceReq.TREATMENT_ID;
                filter.SERVICE_REQ_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH;
                filter.IS_MAIN_EXAM = true;
                List<HIS_SERVICE_REQ> oldMainExams = new HisServiceReqGet().Get(filter);

                Mapper.CreateMap<HIS_SERVICE_REQ, HIS_SERVICE_REQ>();

                //bo kham chinh doi voi cac y lenh kham chinh hien tai
                if (IsNotNullOrEmpty(oldMainExams))
                {
                    List<HIS_SERVICE_REQ> beforeUpdates = Mapper.Map<List<HIS_SERVICE_REQ>>(oldMainExams);
                    oldMainExams.ForEach(o => o.IS_MAIN_EXAM = null);

                    if (!this.hisServiceReqUpdateOldMain.UpdateList(oldMainExams, beforeUpdates))
                    {
                        throw new Exception("Cap nhat thong tin kham chinh cua y lenh that bai");
                    }
                }
            }
        }

        private void ProcessServiceReq(OutPatientPresSDO data, HIS_SERVICE_REQ serviceReq, HIS_SERVICE_REQ beforeUpdate)
        {
            if (data.TreatmentFinishSDO != null)
            {
                //Neu ket thuc khi xu ly kham thi thuc hien ket thuc luon dich vu kham
                if (data.ParentServiceReqId.HasValue)
                {
                    //Neu cap nhat ket thuc xu ly kham thi bo sung cac thong tin ket thuc
                    HisServiceReqUpdateFinish.SetFinishInfo(serviceReq, null, null, data.TreatmentFinishSDO.TreatmentFinishTime);
                    if (!string.IsNullOrWhiteSpace(data.TreatmentFinishSDO.TreatmentMethod))
                    {
                        serviceReq.TREATMENT_INSTRUCTION = data.TreatmentFinishSDO.TreatmentMethod;
                    }
                    //Da treatment o ham prepare data, o day chi can cap nhat chu ko can check treatment
                    if (!this.hisServiceReqUpdate.Update(serviceReq, beforeUpdate, false))
                    {
                        throw new Exception("Cap nhat du lieu service_req that bai. Rollback du lieu, ket thuc nghiep vu");
                    }
                }
            }
        }

        /// <summary>
        /// Neu co thay doi kham chinh thi tinh toan lai tien
        /// </summary>
        /// <param name="treatment"></param>
        /// <param name="hasChangedMainExam"></param>
        private void ProcessSereServ(HIS_TREATMENT treatment, bool hasChangedMainExam)
        {
            //Neu co thay doi kham chinh thi tinh toan lai tien
            if (hasChangedMainExam)
            {
                this.hisSereServUpdateHein = new HisSereServUpdateHein(param, treatment, false);

                //Cap nhat ti le BHYT cho sere_serv
                if (!this.hisSereServUpdateHein.UpdateDb())
                {
                    throw new Exception("Ket thuc nghiep vu. Rollback du lieu");
                }
            }
        }

        private void ProcessSereServ(OutPatientPresSDO pres, HIS_TREATMENT treatment, List<HIS_PATIENT_TYPE_ALTER> ptas, List<HIS_SERVICE_REQ> serviceReqs, List<HIS_SERE_SERV> existedSereServs, List<V_HIS_MEDICINE_2> choosenMedicines)
        {
            if (IsNotNullOrEmpty(this.recentExpMests))
            {
                List<HIS_SERE_SERV> newSereServs = null;

                //Neu co ke thuoc trong kho thi moi tao du lieu sere_serv
                if (!new HisSereServMaker(param, treatment, pres, this.recentServiceReqs, this.recentExpMests, this.recentExpMestMedicines, this.recentExpMestMaterials, choosenMedicines).Run(ref newSereServs))
                {
                    throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                }

                if (IsNotNullOrEmpty(newSereServs))
                {
                    //Tao ID "fake" de dinh danh cac sere_serv chua co trong DB
                    long maxId = IsNotNullOrEmpty(existedSereServs) ? existedSereServs.Max(o => o.ID) : 0;
                    long maxExistedSereServId = maxId;
                    newSereServs.ForEach(o => o.ID = -(++maxId));

                    //Xu ly de set thong tin ti le chi tra, doi tuong va lay thong tin thay doi
                    List<HIS_SERE_SERV> toUpdateData = new List<HIS_SERE_SERV>();
                    toUpdateData.AddRange(newSereServs);
                    if (IsNotNullOrEmpty(existedSereServs))
                    {
                        toUpdateData.AddRange(existedSereServs);
                    }

                    List<HIS_SERE_SERV> changeRecords = null;
                    List<HIS_SERE_SERV> oldOfChangeRecords = null;

                    if (!new HisSereServUpdateHein(param, treatment, ptas, false).Update(existedSereServs, toUpdateData, ref changeRecords, ref oldOfChangeRecords))
                    {
                        throw new Exception("Rollback du lieu");
                    }

                    List<HIS_SERE_SERV> toUpdates = IsNotNullOrEmpty(changeRecords) ? changeRecords.Where(o => o.ID <= maxExistedSereServId && o.ID > 0).ToList() : null;

                    if (!this.hisSereServCreate.Run(newSereServs, serviceReqs))
                    {
                        throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
                    }

                    this.recentSereServs = newSereServs;

                    if (IsNotNullOrEmpty(toUpdates))
                    {
                        List<HIS_SERE_SERV> olds = oldOfChangeRecords.Where(o => o.ID <= maxExistedSereServId && o.ID > 0).ToList();
                        this.beforeUpdateSereServs.AddRange(olds);//luu lai phuc vu rollback

                        //tao thread moi de update sere_serv cu~
                        Thread thread = new Thread(new ParameterizedThreadStart(this.ThreadProcessUpdateSereServ));
                        UpdateSereServThreadData threadData = new UpdateSereServThreadData();
                        threadData.SereServs = toUpdates;
                        thread.Start(threadData);
                    }
                }
            }
        }

        private void ProcessServiceReqMaty(List<PresOutStockMatySDO> serviceReqMaties, List<PresMaterialSDO> materials, List<HIS_SERVICE_REQ> inStockServiceReqs, HIS_SERVICE_REQ outStockServiceReq)
        {
            List<HIS_SERVICE_REQ_MATY> toInserts = new List<HIS_SERVICE_REQ_MATY>();

            if (IsNotNullOrEmpty(serviceReqMaties))
            {
                //Neu ko tach service_req cho don ngoai kho thi lay don trong kho dau tien
                HIS_SERVICE_REQ serviceReq = outStockServiceReq != null ? outStockServiceReq : inStockServiceReqs[0];
                List<HIS_SERVICE_REQ_MATY> outMaties = serviceReqMaties.Select(o => new HIS_SERVICE_REQ_MATY
                {
                    AMOUNT = o.Amount,
                    MATERIAL_TYPE_ID = o.MaterialTypeId,
                    MATERIAL_TYPE_NAME = o.MaterialTypeName,
                    NUM_ORDER = o.NumOrder,
                    TUTORIAL = o.Tutorial,
                    PRICE = o.Price,
                    SERVICE_REQ_ID = serviceReq.ID,
                    UNIT_NAME = o.UnitName,
                    TDL_TREATMENT_ID = serviceReq.TREATMENT_ID,
                    PRES_AMOUNT = o.PresAmount,
                    EXCEED_LIMIT_IN_PRES_REASON = o.ExceedLimitInPresReason,
                    EXCEED_LIMIT_IN_DAY_REASON = o.ExceedLimitInDayReason,
                    HTU_TEXT = o.HtuText,
                }).ToList();

                toInserts.AddRange(outMaties);
            }

            if (IsNotNullOrEmpty(inStockServiceReqs))
            {
                List<HIS_SERVICE_REQ_MATY> subPresMaties = new HisServiceReqOutPatientPresUtil().MakeMaty(materials, inStockServiceReqs);

                if (IsNotNullOrEmpty(subPresMaties))
                {
                    toInserts.AddRange(subPresMaties);
                }
            }

            if (IsNotNullOrEmpty(toInserts) && !this.hisServiceReqMatyCreate.CreateList(toInserts))
            {
                throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
            }
            this.recentServiceReqMaties = toInserts;

        }

        private void ProcessServiceReqMety(List<PresOutStockMetySDO> serviceReqMeties, List<PresMedicineSDO> medicines, List<HIS_SERVICE_REQ> inStockServiceReqs, HIS_SERVICE_REQ outStockServiceReq)
        {
            List<HIS_SERVICE_REQ_METY> toInserts = new List<HIS_SERVICE_REQ_METY>();

            if (IsNotNullOrEmpty(serviceReqMeties))
            {
                //Neu ko tach service_req cho don ngoai kho thi lay don trong kho dau tien
                HIS_SERVICE_REQ serviceReq = outStockServiceReq != null ? outStockServiceReq : inStockServiceReqs[0];

                List<HIS_SERVICE_REQ_METY> outMeties = new List<HIS_SERVICE_REQ_METY>();
                foreach (var sdo in serviceReqMeties)
                {
                    HIS_SERVICE_REQ_METY srMety = new HIS_SERVICE_REQ_METY();
                    srMety.AMOUNT = sdo.Amount;
                    srMety.MEDICINE_TYPE_ID = sdo.MedicineTypeId;
                    srMety.MEDICINE_TYPE_NAME = sdo.MedicineTypeName;
                    srMety.NUM_ORDER = sdo.NumOrder;
                    srMety.PRICE = sdo.Price;
                    srMety.SERVICE_REQ_ID = serviceReq.ID;
                    srMety.UNIT_NAME = sdo.UnitName;
                    srMety.MEDICINE_USE_FORM_ID = sdo.MedicineUseFormId;
                    srMety.SPEED = sdo.Speed;
                    srMety.USE_TIME_TO = sdo.UseTimeTo;
                    srMety.TUTORIAL = sdo.Tutorial;
                    srMety.NOON = sdo.Noon;
                    srMety.AFTERNOON = sdo.Afternoon;
                    srMety.EVENING = sdo.Evening;
                    srMety.MORNING = sdo.Morning;
                    srMety.HTU_ID = sdo.HtuId;
                    srMety.TDL_TREATMENT_ID = serviceReq.TREATMENT_ID;
                    srMety.PRES_AMOUNT = sdo.PresAmount;
                    srMety.PREVIOUS_USING_COUNT = sdo.PreviousUsingCount;
                    srMety.EXCEED_LIMIT_IN_PRES_REASON = sdo.ExceedLimitInPresReason;
                    srMety.EXCEED_LIMIT_IN_DAY_REASON = sdo.ExceedLimitInDayReason;
                    srMety.ODD_PRES_REASON = sdo.OddPresReason;
                    srMety.EXCEED_LIMIT_IN_TREAT_REASON = sdo.ExceedLimitInTreatmentReason;
                    srMety.HTU_TEXT = sdo.HtuText;
                    if (IsNotNullOrEmpty(sdo.MedicineInfoSdos))
                    {
                        foreach (var item in sdo.MedicineInfoSdos)
                        {
                            if (!item.IsNoPrescription && item.IntructionTime == serviceReq.INTRUCTION_TIME)
                            {
                                srMety.OVER_KIDNEY_REASON = item.OverKidneyReason;
                                srMety.OVER_RESULT_TEST_REASON = item.OverResultTestReason;
                            }
                        }
                    }
                    outMeties.Add(srMety);
                }
                toInserts.AddRange(outMeties);
            }

            if (IsNotNullOrEmpty(inStockServiceReqs))
            {
                List<HIS_SERVICE_REQ_METY> subPresMeties = new HisServiceReqOutPatientPresUtil().MakeMety(medicines, inStockServiceReqs);

                if (IsNotNullOrEmpty(subPresMeties))
                {
                    toInserts.AddRange(subPresMeties);
                }
            }

            if (IsNotNullOrEmpty(toInserts) && !this.hisServiceReqMetyCreate.CreateList(toInserts))
            {
                throw new Exception("Rollback du lieu. Ket thuc nghiep vu");
            }
            this.recentServiceReqMeties = toInserts;
        }

        private void ProcessTreatment(HIS_SERVICE_REQ parent, OutPatientPresSDO data, HIS_TREATMENT treatment, List<HIS_SERE_SERV> existedSereServs, List<HIS_PATIENT_TYPE_ALTER> ptas, WorkPlaceSDO workPlace, HIS_PROGRAM program, HIS_DEPARTMENT_TRAN lastDt, V_HIS_DEATH_CERT_BOOK deathCertBook, ref HIS_MEDI_RECORD mediRecord)
        {
            //Neu co thong tin ket thuc dieu tri thi thuc hien xu ly ket thuc dieu tri
            //(luu y: ket thuc dieu tri nhung co cap nhat ca thong tin ICD da xu ly truoc do)
            if (data.TreatmentFinishSDO != null)
            {
                Mapper.CreateMap<HIS_TREATMENT, HIS_TREATMENT>();
                HIS_TREATMENT oldTreatment = Mapper.Map<HIS_TREATMENT>(treatment);

                HisTreatmentFinishSDO treatmentFinishSDO = data.TreatmentFinishSDO;
                //Icd benh chinh lay theo icd cua ke don
                treatmentFinishSDO.IcdName = data.IcdName;
                treatmentFinishSDO.IcdCode = data.IcdCode;
                //Chan doan YHCT
                treatmentFinishSDO.TraditionalIcdCode = data.TraditionalIcdCode;
                treatmentFinishSDO.TraditionalIcdName = data.TraditionalIcdName;

                var reqNotDeletes = new HisServiceReqGet().GetByTreatmentId(treatment.ID);
                // Key xet kham phu
                if (HisTreatmentCFG.USING_EXAM_SUB_ICD_WHEN_FINISH_OPTON == HisTreatmentCFG.UsingExamSubIcdWhenFinishOption.BY_CLIENT)
                {
                    treatmentFinishSDO.IcdSubCode = data.IcdSubCode;
                    treatmentFinishSDO.IcdText = data.IcdText;
                    //Chan doan YHCT
                    treatmentFinishSDO.TraditionalIcdSubCode = data.TraditionalIcdSubCode;
                    treatmentFinishSDO.TraditionalIcdText = data.TraditionalIcdText;
                }
                else if (HisTreatmentCFG.USING_EXAM_SUB_ICD_WHEN_FINISH_OPTON == HisTreatmentCFG.UsingExamSubIcdWhenFinishOption.BY_EXAM_REQS && treatment.TDL_TREATMENT_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__KHAM)
                {
                    var examReqs = reqNotDeletes != null ? reqNotDeletes.Where(o => o.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__KH).ToList() : null;
                    if (IsNotNullOrEmpty(examReqs))
                    {
                        List<string> listSubCode = new List<string>();
                        List<string> listText = new List<string>();
                        //Chan doan YHCT
                        List<string> listTraditionalSubCode = new List<string>();
                        List<string> listTraditionalText = new List<string>();

                        // Xu ly lay benh chinh va benh phu trong cac y lenh Kham voi benh chinh trong ho so hien tai
                        foreach (var req in examReqs)
                        {
                            if (req.ICD_CODE != treatmentFinishSDO.IcdCode && req.ICD_NAME != treatmentFinishSDO.IcdName && !string.IsNullOrWhiteSpace(req.ICD_CODE) && !string.IsNullOrWhiteSpace(req.ICD_NAME))
                            {
                                listSubCode.Add(req.ICD_CODE);
                                listText.Add(req.ICD_NAME);
                            }
                            if (!string.IsNullOrWhiteSpace(req.ICD_SUB_CODE) && !string.IsNullOrWhiteSpace(req.ICD_TEXT))
                            {
                                var listKhamPhuCode = req.ICD_SUB_CODE.Split(';').Where(o => !string.IsNullOrWhiteSpace(o)).ToList();
                                var listKhamPhuText = req.ICD_TEXT.Split(';').Where(o => !string.IsNullOrWhiteSpace(o)).ToList();
                                var validCode = listKhamPhuCode.Where(o => o != treatmentFinishSDO.IcdCode).ToList();
                                var validText = listKhamPhuText.Where(o => !string.IsNullOrWhiteSpace(treatmentFinishSDO.IcdName) && o.ToLower() != treatmentFinishSDO.IcdName.ToLower()).ToList();
                                if (IsNotNullOrEmpty(validCode) && IsNotNullOrEmpty(validText))
                                {
                                    listSubCode.AddRange(validCode);
                                    listText.AddRange(validText);
                                }
                            }

                            //Chan doan YHCT
                            if (req.TRADITIONAL_ICD_CODE != treatmentFinishSDO.TraditionalIcdCode && req.TRADITIONAL_ICD_NAME != treatmentFinishSDO.TraditionalIcdName && !string.IsNullOrWhiteSpace(req.TRADITIONAL_ICD_CODE) && !string.IsNullOrWhiteSpace(req.TRADITIONAL_ICD_NAME))
                            {
                                listTraditionalSubCode.Add(req.TRADITIONAL_ICD_CODE);
                                listTraditionalText.Add(req.TRADITIONAL_ICD_NAME);
                            }
                            if (!string.IsNullOrWhiteSpace(req.TRADITIONAL_ICD_SUB_CODE) && !string.IsNullOrWhiteSpace(req.TRADITIONAL_ICD_TEXT))
                            {
                                var listKhamPhuCode = req.TRADITIONAL_ICD_SUB_CODE.Split(';').Where(o => !string.IsNullOrWhiteSpace(o)).ToList();
                                var listKhamPhuText = req.TRADITIONAL_ICD_TEXT.Split(';').Where(o => !string.IsNullOrWhiteSpace(o)).ToList();
                                var validCode = listKhamPhuCode.Where(o => o != treatmentFinishSDO.TraditionalIcdCode).ToList();
                                var validText = listKhamPhuText.Where(o => !string.IsNullOrWhiteSpace(treatmentFinishSDO.TraditionalIcdName) && o.ToLower() != treatmentFinishSDO.TraditionalIcdName.ToLower()).ToList();
                                if (IsNotNullOrEmpty(validCode) && IsNotNullOrEmpty(validText))
                                {
                                    listTraditionalSubCode.AddRange(validCode);
                                    listTraditionalText.AddRange(validText);
                                }
                            }
                        }

                        if (listSubCode.Count > 0)
                        {
                            listSubCode = listSubCode.Distinct().ToList();
                            treatmentFinishSDO.IcdSubCode = string.Join(";", listSubCode);
                        }

                        if (listText.Count > 0)
                        {
                            listText = listText.Distinct().ToList();
                            treatmentFinishSDO.IcdText = string.Join(";", listText);
                        }

                        //Chan doan YHCT
                        if (listTraditionalSubCode.Count > 0)
                        {
                            listTraditionalSubCode = listTraditionalSubCode.Distinct().ToList();
                            treatmentFinishSDO.TraditionalIcdSubCode = string.Join(";", listTraditionalSubCode);
                        }

                        if (listTraditionalText.Count > 0)
                        {
                            listTraditionalText = listTraditionalText.Distinct().ToList();
                            treatmentFinishSDO.TraditionalIcdText = string.Join(";", listTraditionalText);
                        }
                    }
                }

                else if (HisTreatmentCFG.USING_EXAM_SUB_ICD_WHEN_FINISH_OPTON == HisTreatmentCFG.UsingExamSubIcdWhenFinishOption.BY_SUB_CODE)
                {
                    treatmentFinishSDO.IcdSubCode = data.IcdSubCode;
                    treatmentFinishSDO.IcdText = data.IcdText;

                    //Chan doan YHCT
                    treatmentFinishSDO.TraditionalIcdSubCode = data.TraditionalIcdSubCode;
                    treatmentFinishSDO.TraditionalIcdText = data.TraditionalIcdText;
                }
                else
                {
                    if (IsNotNullOrEmpty(reqNotDeletes))
                    {
                        List<string> listSubCode = new List<string>();
                        List<string> listText = new List<string>();

                        //Chan doan YHCT
                        List<string> listTraditionalSubCode = new List<string>();
                        List<string> listTraditionalText = new List<string>();

                        // Xu ly lay benh chinh va benh phu trong cac y lenh Kham voi benh chinh trong ho so hien tai
                        foreach (var req in reqNotDeletes)
                        {
                            if (req.ICD_CODE != treatmentFinishSDO.IcdCode && req.ICD_NAME != treatmentFinishSDO.IcdName && !string.IsNullOrWhiteSpace(req.ICD_CODE) && !string.IsNullOrWhiteSpace(req.ICD_NAME))
                            {
                                listSubCode.Add(req.ICD_CODE);
                                listText.Add(req.ICD_NAME);
                            }
                            if (!string.IsNullOrWhiteSpace(req.ICD_SUB_CODE) && !string.IsNullOrWhiteSpace(req.ICD_TEXT))
                            {
                                var listKhamPhuCode = req.ICD_SUB_CODE.Split(';').Where(o => !string.IsNullOrWhiteSpace(o)).ToList();
                                var listKhamPhuText = req.ICD_TEXT.Split(';').Where(o => !string.IsNullOrWhiteSpace(o)).ToList();
                                var validCode = listKhamPhuCode.Where(o => o != treatmentFinishSDO.IcdCode).ToList();
                                var validText = listKhamPhuText.Where(o => !string.IsNullOrWhiteSpace(treatmentFinishSDO.IcdName) && o.ToLower() != treatmentFinishSDO.IcdName.ToLower()).ToList();
                                if (IsNotNullOrEmpty(validCode) && IsNotNullOrEmpty(validText))
                                {
                                    listSubCode.AddRange(validCode);
                                    listText.AddRange(validText);
                                }
                            }

                            //Chan doan YHCT
                            if (req.TRADITIONAL_ICD_CODE != treatmentFinishSDO.TraditionalIcdCode && req.TRADITIONAL_ICD_NAME != treatmentFinishSDO.TraditionalIcdName && !string.IsNullOrWhiteSpace(req.TRADITIONAL_ICD_CODE) && !string.IsNullOrWhiteSpace(req.TRADITIONAL_ICD_NAME))
                            {
                                listTraditionalSubCode.Add(req.TRADITIONAL_ICD_CODE);
                                listTraditionalText.Add(req.TRADITIONAL_ICD_NAME);
                            }
                            if (!string.IsNullOrWhiteSpace(req.TRADITIONAL_ICD_SUB_CODE) && !string.IsNullOrWhiteSpace(req.TRADITIONAL_ICD_TEXT))
                            {
                                var listKhamPhuCode = req.TRADITIONAL_ICD_SUB_CODE.Split(';').Where(o => !string.IsNullOrWhiteSpace(o)).ToList();
                                var listKhamPhuText = req.TRADITIONAL_ICD_TEXT.Split(';').Where(o => !string.IsNullOrWhiteSpace(o)).ToList();
                                var validCode = listKhamPhuCode.Where(o => o != treatmentFinishSDO.TraditionalIcdCode).ToList();
                                var validText = listKhamPhuText.Where(o => !string.IsNullOrWhiteSpace(treatmentFinishSDO.TraditionalIcdName) && o.ToLower() != treatmentFinishSDO.TraditionalIcdName.ToLower()).ToList();
                                if (IsNotNullOrEmpty(validCode) && IsNotNullOrEmpty(validText))
                                {
                                    listTraditionalSubCode.AddRange(validCode);
                                    listTraditionalText.AddRange(validText);
                                }
                            }
                        }

                        if (listSubCode.Count > 0)
                        {
                            listSubCode = listSubCode.Distinct().ToList();
                            treatmentFinishSDO.IcdSubCode = string.Join(";", listSubCode);
                        }

                        if (listText.Count > 0)
                        {
                            listText = listText.Distinct().ToList();
                            treatmentFinishSDO.IcdText = string.Join(";", listText);
                        }

                        //Chan doan YHCT
                        if (listTraditionalSubCode.Count > 0)
                        {
                            listTraditionalSubCode = listTraditionalSubCode.Distinct().ToList();
                            treatmentFinishSDO.TraditionalIcdSubCode = string.Join(";", listTraditionalSubCode);
                        }

                        if (listTraditionalText.Count > 0)
                        {
                            listTraditionalText = listTraditionalText.Distinct().ToList();
                            treatmentFinishSDO.TraditionalIcdText = string.Join(";", listTraditionalText);
                        }
                    }
                }
                if (string.IsNullOrWhiteSpace(treatmentFinishSDO.TreatmentMethod))
                {
                    treatmentFinishSDO.TreatmentMethod = parent != null ? parent.TREATMENT_INSTRUCTION : null;
                }

                if (!treatmentFinishSDO.TreatmentResultId.HasValue || treatmentFinishSDO.TreatmentResultId.Value <= 0)
                {
                    treatmentFinishSDO.TreatmentResultId = HisTreatmentResultCFG.TREATMENT_RESULT_ID__DEFAULT_OF_EXAM;
                }

                List<HIS_SERE_SERV> allSereServs = new List<HIS_SERE_SERV>();
                if (IsNotNullOrEmpty(existedSereServs))
                {
                    allSereServs.AddRange(existedSereServs);
                }
                if (IsNotNullOrEmpty(this.recentSereServs))
                {
                    allSereServs.AddRange(this.recentSereServs);
                }

                if (!this.hisTreatmentFinish.FinishWithoutValidate(treatmentFinishSDO, treatment, oldTreatment, allSereServs, ptas, workPlace, program, lastDt, deathCertBook, ref treatment, ref mediRecord, this.serviceReqs))
                {
                    //ket thuc that bai, can rollback
                    throw new Exception("Ket thuc nghiep vu. Rollback du lieu");
                }
            }
            else
            {
                //Neu ko co thong tin ket thuc dieu tri thi
                //tao tien trinh moi de update thong tin treatment
                this.UpdateTreatmentThreadInit(treatment, data);
            }
        }

        /// <summary>
        /// Xu ly de gan cac thong tin thoi gian theo gio server
        /// </summary>
        /// <param name="data"></param>
        private void SetServerTime(OutPatientPresSDO data)
        {
            //Neu cau hinh su dung gio server thi gan lai theo gio server cac du lieu thoi gian truyen len
            if (SystemCFG.IS_USING_SERVER_TIME && data != null)
            {
                long now = Inventec.Common.DateTime.Get.Now().Value;
                data.InstructionTime = now;

                if (data.TreatmentFinishSDO != null)
                {
                    data.TreatmentFinishSDO.TreatmentFinishTime = now;
                }
            }
        }

        private void ProcessAuto(List<HIS_EXP_MEST> hisExpMests)
        {
            try
            {
                if (IsNotNullOrEmpty(hisExpMests))
                {
                    this.autoProcessor.Run(hisExpMests);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void UpdateTreatmentThreadInit(HIS_TREATMENT treatment, OutPatientPresSDO data)
        {
            try
            {
                Thread thread = new Thread(new ParameterizedThreadStart(this.ThreadProcessUpdateTreatment));
                UpdateIcdTreatmentThreadData threadData = new UpdateIcdTreatmentThreadData();
                threadData.Treatment = treatment;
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

        private void ThreadProcessUpdateSereServ(object threadData)
        {
            try
            {
                UpdateSereServThreadData td = (UpdateSereServThreadData)threadData;
                List<HIS_SERE_SERV> sereServs = td.SereServs;

                if (!this.hisSereServUpdate.UpdateRaw(sereServs))
                {
                    LogSystem.Error("Cap nhat lai ti le BHYT cua sere_serv that bai");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        //Tien trinh xu ly de tao thong tin duyet ho so BHYT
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
                    if (!string.IsNullOrWhiteSpace(td.IcdCode) || !string.IsNullOrWhiteSpace(td.IcdName))
                    {
                        treatment.ICD_CODE = td.IcdCode;
                        treatment.ICD_NAME = td.IcdName;
                        hasUpdate = true;
                    }
                }
                //Chan doan YHCT
                if (string.IsNullOrWhiteSpace(treatment.TRADITIONAL_ICD_CODE) && string.IsNullOrWhiteSpace(treatment.TRADITIONAL_ICD_NAME))
                {
                    if (!string.IsNullOrWhiteSpace(td.TraditionalIcdCode) || !string.IsNullOrWhiteSpace(td.TraditionalIcdName))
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

        private void AutoSetIcdProcessor(OutPatientPresSDO data)
        {
            try
            {
                if (HisServiceReqCFG.AUTO_SET_ICD_WHEN_PRESCRIPTION_EXAM && data != null)
                {
                    HIS_SERVICE_REQ serviceReq = new HisServiceReqGet().GetById(data.ParentServiceReqId ?? 0);
                    if (serviceReq != null)
                    {
                        Mapper.CreateMap<HIS_SERVICE_REQ, HIS_SERVICE_REQ>();
                        HIS_SERVICE_REQ before = Mapper.Map<HIS_SERVICE_REQ>(serviceReq);

                        if ((data.IcdName ?? "") != (serviceReq.ICD_NAME ?? "")
                            || (data.IcdCode ?? "") != (serviceReq.ICD_CODE ?? "")
                            || (data.IcdCauseName ?? "") != (serviceReq.ICD_CAUSE_NAME ?? "")
                            || (data.IcdCauseCode ?? "") != (serviceReq.ICD_CAUSE_CODE ?? "")
                            || (data.IcdText ?? "") != (serviceReq.ICD_TEXT ?? "")
                            || (data.IcdSubCode ?? "") != (serviceReq.ICD_SUB_CODE ?? "")

                            || (data.TraditionalIcdCode ?? "") != (serviceReq.TRADITIONAL_ICD_CODE ?? "")
                            || (data.TraditionalIcdName ?? "") != (serviceReq.TRADITIONAL_ICD_NAME ?? "")
                            || (data.TraditionalIcdText ?? "") != (serviceReq.TRADITIONAL_ICD_TEXT ?? "")
                            || (data.TraditionalIcdSubCode ?? "") != (serviceReq.TRADITIONAL_ICD_SUB_CODE ?? "")
                            )
                        {
                            serviceReq.ICD_TEXT = data.IcdText;
                            serviceReq.ICD_SUB_CODE = data.IcdSubCode;
                            serviceReq.ICD_CODE = data.IcdCode;
                            serviceReq.ICD_NAME = data.IcdName;
                            serviceReq.ICD_CAUSE_CODE = data.IcdCauseCode;
                            serviceReq.ICD_CAUSE_NAME = data.IcdCauseName;

                            serviceReq.TRADITIONAL_ICD_CODE = data.TraditionalIcdCode;
                            serviceReq.TRADITIONAL_ICD_NAME = data.TraditionalIcdName;
                            serviceReq.TRADITIONAL_ICD_TEXT = data.TraditionalIcdText;
                            serviceReq.TRADITIONAL_ICD_SUB_CODE = data.TraditionalIcdSubCode;

                            // Cap nhat thong tin vao y lenh
                            if (before != null)
                            {
                                if (!this.hisServiceReqUpdate.Update(serviceReq, before, false))
                                {
                                    throw new Exception("Cap nhat thong tin vao y lenh that bai. Rollback");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private void ProcessPatientCccd(OutPatientPresSDO data, HIS_TREATMENT treatment)
        {
            if (data.CccdNumber == null && !data.CccdDate.HasValue
                && data.PassportNumber == null && !data.PassportDate.HasValue)
            {
                return;
            }

            HIS_PATIENT patient = new HisPatientGet().GetById(treatment.PATIENT_ID);
            if (patient != null)
            {
                Mapper.CreateMap<HIS_PATIENT, HIS_PATIENT>();
                HIS_PATIENT before = Mapper.Map<HIS_PATIENT>(patient);

                patient.CCCD_NUMBER = data.CccdNumber ?? patient.CCCD_NUMBER;
                patient.CCCD_DATE = data.CccdDate ?? patient.CCCD_DATE;
                patient.PASSPORT_NUMBER = data.PassportNumber ?? patient.PASSPORT_NUMBER;
                patient.PASSPORT_DATE = data.PassportDate ?? patient.PASSPORT_DATE;

                if (!this.hisPatientUpdate.Update(patient, before))
                {
                    throw new Exception("Cap nhat CCCD/Passport cho patient that bai");
                }
            }

            //Dong bo TDL_ vao treatment
            treatment.TDL_PATIENT_CCCD_NUMBER = data.CccdNumber ?? treatment.TDL_PATIENT_CCCD_NUMBER;
            treatment.TDL_PATIENT_CCCD_DATE = data.CccdDate ?? treatment.TDL_PATIENT_CCCD_DATE;
            treatment.TDL_PATIENT_PASSPORT_NUMBER = data.PassportNumber ?? treatment.TDL_PATIENT_PASSPORT_NUMBER;
            treatment.TDL_PATIENT_PASSPORT_DATE = data.PassportDate ?? treatment.TDL_PATIENT_PASSPORT_DATE;
        }

        internal void RollbackData()
        {
            this.hisPatientUpdate.RollbackData();
            this.hisTreatmentFinish.RollBackData();
            if (this.hisSereServUpdateHein != null)
            {
                this.hisSereServUpdateHein.RollbackData();
            }
            this.hisServiceReqUpdate.RollbackData();
            this.hisServiceReqUpdateOldMain.RollbackData();
            this.saleExpMestProcessor.Rollback();
            this.presReserveProcessor.Rollback();
            this.hisServiceReqMatyCreate.RollbackData();
            this.hisServiceReqMetyCreate.RollbackData();
            this.hisSereServUpdate.RollbackData();
            this.hisSereServCreate.Rollback();
            this.materialProcessor.Rollback();
            this.medicineProcessor.Rollback();
            this.hisExpMestProcessor.Rollback();
            this.hisServiceReqProcessor.Rollback();
        }
    }
}
