using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisAntibioticNewReg;
using MOS.MANAGER.HisExpMest;
using MOS.MANAGER.HisExpMest.Common.Create;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisMedicineBean;
using MOS.MANAGER.HisMedicineTypeAcin;
using MOS.MANAGER.HisMediStock;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServ.Update;
using MOS.MANAGER.HisSereServ.Update.Package;
using MOS.MANAGER.HisServiceReq.AssignService;
using MOS.MANAGER.HisServiceReq.Common;
using MOS.MANAGER.HisServiceReq.Update.Finish;
using MOS.MANAGER.HisServiceReqMaty;
using MOS.MANAGER.HisServiceReqMety;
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
    class HisServiceReqOutPatientPresCreateList : BusinessBase
    {
        private List<HisServiceReqOutPatientPresCreate> processors = new List<HisServiceReqOutPatientPresCreate>();
        private List<HIS_SERVICE_REQ> serviceReqs = null;
        internal HisServiceReqOutPatientPresCreateList()
            : base()
        {
        }

        internal HisServiceReqOutPatientPresCreateList(CommonParam paramCreate)
            : base(paramCreate)
        {
        }

        internal bool Run(List<OutPatientPresSDO> listData, ref OutPatientPresResultSDO resultData)
        {
            bool result = false;
            try
            {
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreateList BEGIN");
                bool valid = true;

                Dictionary<long, WorkPlaceSDO> dicWorkPlace = new Dictionary<long, WorkPlaceSDO>();
                Dictionary<long, HIS_TREATMENT> dicTreatment = new Dictionary<long, HIS_TREATMENT>();
                Dictionary<long, List<HIS_SERE_SERV>> dicSereServ = new Dictionary<long, List<HIS_SERE_SERV>>();
                Dictionary<long, List<HIS_PATIENT_TYPE_ALTER>> dicPats = new Dictionary<long, List<HIS_PATIENT_TYPE_ALTER>>();
                Dictionary<long, HIS_DEPARTMENT_TRAN> dicLastDt = new Dictionary<long, HIS_DEPARTMENT_TRAN>();
                Dictionary<long, HIS_PROGRAM> dicProgram = new Dictionary<long, HIS_PROGRAM>();
                Dictionary<long, V_HIS_DEATH_CERT_BOOK> dicDeathCertBook = new Dictionary<long, V_HIS_DEATH_CERT_BOOK>();
                Dictionary<long, HIS_SERVICE_REQ> dicParentServiceReq = new Dictionary<long, HIS_SERVICE_REQ>();

                foreach (var data in listData)
                {
                    WorkPlaceSDO workPlace = null;
                    HIS_TREATMENT treatment = null;
                    List<long> mediStockIds = null;
                    List<HIS_SERE_SERV> existedSereServs = null;
                    List<HIS_PATIENT_TYPE_ALTER> ptas = null;
                    HIS_DEPARTMENT_TRAN lastDt = null;
                    HIS_PROGRAM program = null;
                    V_HIS_DEATH_CERT_BOOK deathCertBook = null;
                    HIS_SERVICE_REQ parentServiceReq = null;

                    HisServiceReqPresCheck presChecker = new HisServiceReqPresCheck(param);
                    HisTreatmentCheck treatmentChecker = new HisTreatmentCheck(param);
                    HisServiceReqOutPatientPresCheck outPatientPresChecker = new HisServiceReqOutPatientPresCheck(param);
                    HisTreatmentFinishCheck treatmentFinishChecker = new HisTreatmentFinishCheck(param);

                    this.SetServerTime(data);

                    valid = valid && presChecker.IsValidData(data);

                    valid = valid && this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace);
                    valid = valid && treatmentChecker.IsUnLock(data.TreatmentId, ref treatment);
                    valid = valid && treatmentChecker.IsUnTemporaryLock(treatment);
                    valid = valid && treatmentChecker.IsUnpause(treatment);
                    valid = valid && treatmentChecker.IsUnLockHein(treatment);

                    valid = valid && presChecker.IsValidExpMestReason(data.Medicines, data.Materials, false);
                    valid = valid && presChecker.IsValidIcdPatientTypeOtherPaySource(data.IcdCode, data.IcdSubCode, data.Medicines, data.Materials);
                    valid = valid && presChecker.IsValidPatientType(data, data.InstructionTime, ref ptas);
                    valid = valid && presChecker.IsAllowMediStock(data, ref mediStockIds);
                    valid = valid && presChecker.IsAllowPrescription(data);
                    valid = valid && presChecker.CheckRankPrescription(data);
                    valid = valid && outPatientPresChecker.IsValidStentAmount(data);
                    valid = valid && outPatientPresChecker.IsValidData(data, ref parentServiceReq);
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
                        valid = valid && presChecker.CheckServiceFinishTime(data.InstructionTime, treatment, workPlace, existedSereServs, data.IsCabinet);
                        if (data.TreatmentFinishSDO != null)
                        {
                            data.TreatmentFinishSDO.ServiceReqId = data.ParentServiceReqId;
                            valid = valid && treatmentFinishChecker.IsValidFinishTime(data, parentServiceReq);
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

                    dicWorkPlace[data.RequestRoomId] = workPlace;
                    dicTreatment[data.TreatmentId] = treatment;
                    dicSereServ[data.TreatmentId] = existedSereServs;
                    dicPats[data.TreatmentId] = ptas;
                    dicLastDt[data.TreatmentId] = lastDt;
                    dicProgram[data.TreatmentId] = program;
                    dicDeathCertBook[data.TreatmentId] = deathCertBook;
                    dicParentServiceReq[data.ParentServiceReqId ?? 0] = parentServiceReq;
                }

                if (!valid)
                    return result;
                Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreateList valid");

                List<OutPatientPresSDO> splitByGroupData = this.SplitPresByGroup(listData);
                List<OutPatientPresSDO> splitByKidneyData = this.SplitPresByKidneyHomePres(splitByGroupData);
                List<OutPatientPresSDO> splitBySpecialData = this.SplitPresBySpecial(splitByKidneyData);
                List<OutPatientPresSDO> newData = this.SplitPresByExpMestReason(splitBySpecialData);
                if (IsNotNullOrEmpty(newData))
                {
                    Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreateList splitData");
                    resultData = new OutPatientPresResultSDO();
                    resultData.ExpMests = new List<HIS_EXP_MEST>();
                    resultData.Materials = new List<HIS_EXP_MEST_MATERIAL>();
                    resultData.Medicines = new List<HIS_EXP_MEST_MEDICINE>();
                    resultData.ServiceReqMaties = new List<HIS_SERVICE_REQ_MATY>();
                    resultData.ServiceReqMeties = new List<HIS_SERVICE_REQ_METY>();
                    resultData.ServiceReqs = new List<HIS_SERVICE_REQ>();
                    resultData.SereServs = new List<HIS_SERE_SERV>();

                    for (int i = 0; i < newData.Count; i++)
                    {
                        OutPatientPresSDO s = newData[i];
                        Dictionary<long?, List<long>> lstAntibioticNewRegMedicineId = null;
                        Dictionary<long?, List<V_HIS_ANTIBIOTIC_NEW_REG>> lstGroupedAntibioticNewRegs = null;
                        List<OutPatientPresSDO> SplitAntibiotic = this.SplitPresBySpecialMedicineAntibiotic(s, ref lstAntibioticNewRegMedicineId, ref lstGroupedAntibioticNewRegs);
                        foreach (var item in SplitAntibiotic)
                        {
                            //Trong truong hop co nhieu don thi chi truyen thong tin ket thuc o don cuoi cung de
                            //tranh viec tao don truoc ket hop ket thuc ho so thi cac don sau se khong tao duoc
                            if (i < newData.Count - 1)
                            {
                                item.TreatmentFinishSDO = null;
                            }

                            List<long> mediStockIds = GetMediStock(s);

                            OutPatientPresResultSDO rs = new OutPatientPresResultSDO();
                            HisServiceReqOutPatientPresCreate processor = new HisServiceReqOutPatientPresCreate(param);
                            this.processors.Add(processor);

                            if (!processor.RunWithoutValidate(item, dicWorkPlace[item.RequestRoomId], Guid.NewGuid().ToString(), dicTreatment[item.TreatmentId], dicParentServiceReq[item.ParentServiceReqId ?? 0], dicSereServ[item.TreatmentId], mediStockIds, dicPats[item.TreatmentId], dicLastDt[item.TreatmentId], dicProgram[item.TreatmentId], dicDeathCertBook[item.TreatmentId], lstAntibioticNewRegMedicineId, lstGroupedAntibioticNewRegs, ref rs))
                            {
                                throw new Exception("Rollback");
                            }
                            if (IsNotNullOrEmpty(rs.ExpMests))
                            {
                                resultData.ExpMests.AddRange(rs.ExpMests);
                            }
                            if (IsNotNullOrEmpty(rs.Materials))
                            {
                                resultData.Materials.AddRange(rs.Materials);
                            }
                            if (IsNotNullOrEmpty(rs.Medicines))
                            {
                                resultData.Medicines.AddRange(rs.Medicines);
                            }
                            if (IsNotNullOrEmpty(rs.ServiceReqMaties))
                            {
                                resultData.ServiceReqMaties.AddRange(rs.ServiceReqMaties);
                            }
                            if (IsNotNullOrEmpty(rs.ServiceReqMeties))
                            {
                                resultData.ServiceReqMeties.AddRange(rs.ServiceReqMeties);
                            }
                            if (IsNotNullOrEmpty(rs.ServiceReqs))
                            {
                                resultData.ServiceReqs.AddRange(rs.ServiceReqs);
                            }
                            if (IsNotNullOrEmpty(rs.SereServs))
                            {
                                resultData.SereServs.AddRange(rs.SereServs);
                            }

                            //cap nhat lai tat ca dich vu cua ho so
                            dicSereServ[s.TreatmentId] = new HisSereServGet().GetByTreatmentId(s.TreatmentId);
                        }
                    }

                    // Sinh & luu ma don thuoc dien tu (ELECTRONIC_EXP_MEST_CODE) - best-effort, khong lam fail tao don
                    new HisServiceReqElectronicExpMestCodeUtil(param).SetElectronicCode(resultData.ServiceReqs);

                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.RollbackData();
                param.HasException = true;
                resultData = null;
                result = false;
            }
            Inventec.Common.Logging.LogTime.Info("HisServiceReqOutPatientPresCreateList END");
            return result;
        }

        private List<long> GetMediStock(PrescriptionSDO data)
        {
            List<long> tmp = new List<long>();

            if (IsNotNullOrEmpty(data.Medicines))
            {
                List<long> ids = data.Medicines.Select(o => o.MediStockId).Distinct().ToList();
                tmp.AddRange(ids);
            }
            if (IsNotNullOrEmpty(data.Materials))
            {
                List<long> ids = data.Materials.Select(o => o.MediStockId).Distinct().ToList();
                tmp.AddRange(ids);
            }
            if (IsNotNullOrEmpty(data.SerialNumbers))
            {
                List<long> ids = data.SerialNumbers.Select(o => o.MediStockId).Distinct().ToList();
                tmp.AddRange(ids);
            }

            tmp = tmp.Distinct().ToList();

            return tmp;
        }

        private List<OutPatientPresSDO> SplitPresBySpecialMedicineAntibiotic(OutPatientPresSDO data, ref Dictionary<long?, List<long>> lstAntibioticNewRegMedicineId, ref Dictionary<long?, List<V_HIS_ANTIBIOTIC_NEW_REG>> lstGroupedAntibioticNewRegsAll)
        {
            List<OutPatientPresSDO> resultData = new List<OutPatientPresSDO>();
            try
            {
                List<OutPatientPresSDO> newData = new List<OutPatientPresSDO>();
                //Neu co cau hinh danh so xuat thuoc dac biet thi can xu ly de kiem tra de tach don thuoc nhap dam bao 1 don chi chua thuoc gay nghien/huong than hoac thuoc doc hoac thuoc/vat tu khac
                //Khong can kiem tra voi thuoc/vat tu ke ngoai kho
                if (HisAntibioticRequestCFG.POLICY_OPTION == HisAntibioticRequestCFG.PolicyOption.OPTION2)
                {
                    //Khong co danh sach thuoc
                    if (data.Medicines == null || data.Medicines.Count == 0)
                    {
                        OutPatientPresSDO outPatientPresSDO = Mapper.Map<OutPatientPresSDO>(data);
                        newData.Add(outPatientPresSDO);
                        return newData;
                    }

                    //CO DANH SACH THUOC
                    List<long> lstMedicineTypeIds = data.Medicines.Select(o => o.MedicineTypeId).ToList();
                    // danh sách các ID hoạt chất có khai báo “Cần phê duyệt” có trong đơn thuốc
                    List<V_HIS_MEDICINE_TYPE_ACIN> lstMedicineTypeAcin = this.GetMedicineTypeAcin(lstMedicineTypeIds);
                    List<long> lstMedicineTypeAcinTypeId = lstMedicineTypeAcin.Select(t => t.MEDICINE_TYPE_ID).ToList();

                    //Lấy ra tất cả danh sách yêu cầu cũ của thuốc kháng sinh trong khoảng IntructionTimes - for
                    List<long> lstUseTimeNew = null;
                    List<long> lstIntructionTimeNew = null;

                    List<V_HIS_ANTIBIOTIC_NEW_REG> lstAntibioticNewRegs = GetAntibioticNewReg(data, ref lstUseTimeNew, ref lstIntructionTimeNew);

                    // khong co danh sach yeu cau cu
                    if (lstAntibioticNewRegs == null || lstAntibioticNewRegs.Count == 0)
                    {
                        OutPatientPresSDO outPatientPresSDO = Mapper.Map<OutPatientPresSDO>(data);
                        newData.Add(outPatientPresSDO);
                        return newData;
                    }
                    else
                    {
                        if (IsNotNullOrEmpty(lstUseTimeNew))
                        {
                            OutPatientPresSDO outPatientPresSDO = Mapper.Map<OutPatientPresSDO>(data);
                            outPatientPresSDO.UseTimes = lstUseTimeNew;
                            newData.Add(outPatientPresSDO);
                        }
                        if (IsNotNullOrEmpty(lstIntructionTimeNew))
                        {
                            OutPatientPresSDO outPatientPresSDO = Mapper.Map<OutPatientPresSDO>(data);
                            outPatientPresSDO.InstructionTime = lstIntructionTimeNew.FirstOrDefault();
                            newData.Add(outPatientPresSDO);
                            return newData;
                        }
                    }

                    // Danh sach thuoc khac
                    List<PresMedicineSDO> lstPresMedicineOther = new List<PresMedicineSDO>();
                    List<PresMedicineSDO> lstPresMedicineAcin = new List<PresMedicineSDO>();
                    //Duyet danh sach thuoc truyen vao va kiem tra cac hoat chat nao chua duoc tao yeu cau -> chuyen sang danh sach thuoc khac
                    foreach (var medicine in data.Medicines)
                    {
                        // Thuoc khong phai thuoc khang sinh - add danh sach thuoc khac
                        if (!lstMedicineTypeAcinTypeId.Any(t => t == medicine.MedicineTypeId))
                        {
                            lstPresMedicineOther.Add(medicine);
                            continue;
                        }
                        // Thuoc khang sinh can phe duyet
                        // Danh sach hoat chat co trong thuoc khang sinh can tao yeu cau
                        List<long> lstActiveIngredientId = lstMedicineTypeAcin.Where(t => t.MEDICINE_TYPE_ID == medicine.MedicineTypeId).Select(t => t.ACTIVE_INGREDIENT_ID).ToList();
                        // neu khong co hoat chat nao - add danh sach thuoc khac
                        if (lstActiveIngredientId == null || lstActiveIngredientId.Count == 0)
                        {
                            lstPresMedicineOther.Add(medicine);
                            continue;
                        }
                        // hoat chat co trong danh sach yeu cau cu
                        var lstCheckActive = lstAntibioticNewRegs.Where(t => lstActiveIngredientId.Contains(t.ACTIVE_INGREDIENT_ID)).ToList();
                        // neu ton tai hoat chat khong thuoc danh sach yeu cau cu
                        if (lstCheckActive == null || lstCheckActive.Count == 0 || lstCheckActive.Any(o => !lstActiveIngredientId.Any(t => t == o.ACTIVE_INGREDIENT_ID)))
                        {
                            lstPresMedicineOther.Add(medicine);
                            continue;
                        }
                        lstPresMedicineAcin.Add(medicine);
                    }

                    Mapper.CreateMap<InPatientPresSDO, InPatientPresSDO>();
                    lstAntibioticNewRegMedicineId = new Dictionary<long?, List<long>>();
                    List<long> lstTime = new List<long>();
                    List<long> lstUsedTime = IsNotNullOrEmpty(data.UseTimes) ? data.UseTimes.Where(o => !IsNotNullOrEmpty(lstUseTimeNew) || !lstUseTimeNew.Contains(o)).ToList() : null;
                    List<long> lstInstructionTime = new List<long>(){data.InstructionTime};

                    if (HisAntibioticRequestCFG.GET_BY_DATE_OPTION == HisAntibioticRequestCFG.GetByDateOption.OPTION1)
                    {
                        lstTime = IsNotNullOrEmpty(data.UseTimes) ? lstUsedTime : lstInstructionTime;
                    }
                    else
                    {
                        lstTime = lstInstructionTime;
                    }
                    // Sử dụng Dictionary để nhóm List<V_HIS_ANTIBIOTIC_NEW_REG> theo ANTIBIOTIC_REQUEST_ID
                    lstGroupedAntibioticNewRegsAll = new Dictionary<long?, List<V_HIS_ANTIBIOTIC_NEW_REG>>();

                    foreach (var item in lstTime)
                    {
                        List<V_HIS_ANTIBIOTIC_NEW_REG> lstAntibioticNewRegInTime = new List<V_HIS_ANTIBIOTIC_NEW_REG>();
                        Dictionary<long?, List<V_HIS_ANTIBIOTIC_NEW_REG>> lstGroupedAntibioticNewRegs = new Dictionary<long?, List<V_HIS_ANTIBIOTIC_NEW_REG>>();
                        long? intructionDate = item - item % 1000000;
                        if (IsNotNullOrEmpty(lstPresMedicineAcin))
                        {
                            foreach (var medicine in lstPresMedicineAcin)
                            {
                                // Danh sach hoat chat co trong thuoc khang sinh can tao yeu cau
                                List<long> lstActiveIngredientId = lstMedicineTypeAcin.Where(t => t.MEDICINE_TYPE_ID == medicine.MedicineTypeId).Select(t => t.ACTIVE_INGREDIENT_ID).ToList();
                                V_HIS_ANTIBIOTIC_NEW_REG antibioticNewRegInTime = lstAntibioticNewRegs.Where(t => t.START_DATE <= intructionDate && t.END_DATE >= intructionDate && lstActiveIngredientId.Any(o => o == t.ACTIVE_INGREDIENT_ID)).OrderByDescending(t => t.END_DATE).ThenByDescending(t => t.ID).FirstOrDefault();
                                if (antibioticNewRegInTime != null)
                                {
                                    lstAntibioticNewRegInTime.Add(antibioticNewRegInTime);
                                }
                                else
                                {
                                    OutPatientPresSDO outPatientPresSDO = Mapper.Map<OutPatientPresSDO>(data);
                                    outPatientPresSDO.UseTimes = new List<long> { item };
                                    newData.Add(outPatientPresSDO);
                                }
                            }
                        }

                        foreach (var antibioticNewReg in lstAntibioticNewRegInTime)
                        {
                            //Nếu đã có nhóm cho ANTIBIOTIC_REQUEST_ID, thêm V_HIS_ANTIBIOTIC_NEW_REG vào nhóm đó
                            if (lstGroupedAntibioticNewRegs.ContainsKey(antibioticNewReg.ANTIBIOTIC_REQUEST_ID))
                            {
                                lstGroupedAntibioticNewRegs[antibioticNewReg.ANTIBIOTIC_REQUEST_ID].Add(antibioticNewReg);
                                lstGroupedAntibioticNewRegsAll[antibioticNewReg.ANTIBIOTIC_REQUEST_ID].Add(antibioticNewReg);
                            }
                            else
                            {
                                // Nếu chưa có nhóm cho ANTIBIOTIC_REQUEST_ID, tạo mới nhóm và thêm V_HIS_ANTIBIOTIC_NEW_REG vào đó
                                lstGroupedAntibioticNewRegs[antibioticNewReg.ANTIBIOTIC_REQUEST_ID] = new List<V_HIS_ANTIBIOTIC_NEW_REG> { antibioticNewReg };
                                lstGroupedAntibioticNewRegsAll[antibioticNewReg.ANTIBIOTIC_REQUEST_ID] = new List<V_HIS_ANTIBIOTIC_NEW_REG> { antibioticNewReg };
                            }
                        }

                        foreach (var antibioticNewReg in lstGroupedAntibioticNewRegs)
                        {
                            List<long> lstMedicineId = lstMedicineTypeAcin.Where(a => antibioticNewReg.Value.Any(r => r.ACTIVE_INGREDIENT_ID == a.ACTIVE_INGREDIENT_ID)).Select(t => t.MEDICINE_TYPE_ID).Distinct().ToList();
                            List<PresMedicineSDO> lstPresMedicine = IsNotNullOrEmpty(lstPresMedicineAcin) ? lstPresMedicineAcin.Where(t => lstMedicineId.Contains(t.MedicineTypeId)).ToList() : null;
                            if (IsNotNullOrEmpty(lstPresMedicine))
                            {
                                OutPatientPresSDO sdo = Mapper.Map<OutPatientPresSDO>(data);
                                sdo.ServiceReqMaties = null;
                                sdo.ServiceReqMeties = null;
                                sdo.SerialNumbers = null;
                                sdo.Materials = null;
                                sdo.Medicines = lstPresMedicine;
                                if (HisAntibioticRequestCFG.GET_BY_DATE_OPTION == HisAntibioticRequestCFG.GetByDateOption.OPTION1 && IsNotNullOrEmpty(lstUsedTime))
                                {
                                    sdo.UseTimes = new List<long> { item };
                                }
                                else
                                    sdo.InstructionTime = item ;
                                newData.Add(sdo);
                                if (lstPresMedicine != null && lstPresMedicine.Count > 0 && antibioticNewReg.Key.HasValue)
                                {
                                    lstAntibioticNewRegMedicineId[antibioticNewReg.Key] = new List<long>();
                                    lstAntibioticNewRegMedicineId[antibioticNewReg.Key].AddRange(lstPresMedicine.Select(t => t.MedicineTypeId).ToList());
                                }
                            }
                        }
                    }

                    if (IsNotNullOrEmpty(data.ServiceReqMaties) || IsNotNullOrEmpty(data.ServiceReqMeties) || IsNotNullOrEmpty(data.SerialNumbers) || IsNotNullOrEmpty(data.Materials) || IsNotNullOrEmpty(lstPresMedicineOther))
                    {
                        OutPatientPresSDO outPatientPresSDO = Mapper.Map<OutPatientPresSDO>(data);
                        outPatientPresSDO.ServiceReqMaties = data.ServiceReqMaties;
                        outPatientPresSDO.ServiceReqMeties = data.ServiceReqMeties;
                        outPatientPresSDO.SerialNumbers = data.SerialNumbers;
                        outPatientPresSDO.Materials = data.Materials;
                        outPatientPresSDO.Medicines = lstPresMedicineOther;
                        
                        if (IsNotNullOrEmpty(lstUseTimeNew) && IsNotNullOrEmpty(data.UseTimes))
                        {
                            outPatientPresSDO.UseTimes = data.UseTimes.Where(o => !lstUseTimeNew.Any(t => t == o)).ToList();
                        }
                        if (IsNotNullOrEmpty(lstUseTimeNew) && !IsNotNullOrEmpty(outPatientPresSDO.UseTimes))
                        {
                            return newData;
                        }
                        newData.Add(outPatientPresSDO);
                    }
                    return newData;
                }
                else
                {
                    OutPatientPresSDO outPatientPresSDO = Mapper.Map<OutPatientPresSDO>(data);
                    newData.Add(outPatientPresSDO);
                    return newData;
                }
            }
            catch (Exception ex)
            {
                resultData = null;
                LogSystem.Error(ex);
            }
            return resultData;
        }

        private List<V_HIS_MEDICINE_TYPE_ACIN> GetMedicineTypeAcin(List<long> lstMedicineTypeIds)
        {
            try
            {
                List<V_HIS_MEDICINE_TYPE_ACIN> lstMedicineTypeAcin = null;
                HisMedicineTypeAcinViewFilterQuery medicineTypeAcinFilter = new HisMedicineTypeAcinViewFilterQuery();
                medicineTypeAcinFilter.IS_APPROVAL_REQUIRED = true;
                medicineTypeAcinFilter.MEDICINE_TYPE_IDs = lstMedicineTypeIds;
                lstMedicineTypeAcin = new HisMedicineTypeAcinGet().GetView(medicineTypeAcinFilter);
                return lstMedicineTypeAcin;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        private List<V_HIS_ANTIBIOTIC_NEW_REG> GetAntibioticNewReg(OutPatientPresSDO data, ref List<long> lstUseTimeNew, ref List<long> lstIntructionTimeNew)
        {
            List<V_HIS_ANTIBIOTIC_NEW_REG> lstAntibioticNewRegs = new List<V_HIS_ANTIBIOTIC_NEW_REG>();
            lstUseTimeNew = new List<long>();
            lstIntructionTimeNew = new List<long>();
            try
            {
                HisAntibioticNewRegViewFilterQuery filter = new HisAntibioticNewRegViewFilterQuery();
                filter.TREATMENT_ID = data.TreatmentId;
                filter.IS_APPROVAL_REQUIRED = Constant.IS_TRUE;
                filter.IS_ANTIBIOTIC_REQUEST_STT_REQ_APP = true; //ANTIBIOTIC_REQUEST_STT = 1 hoặc 2 trang thai yc hoac phe duyet
                //Nếu key MOS.HIS_ANTIBIOTIC_REQ.GET_BY_DATE = 1
                if (HisAntibioticRequestCFG.GET_BY_DATE_OPTION == HisAntibioticRequestCFG.GetByDateOption.OPTION1)
                {
                    //Nếu có ngày dự trù UseTimes (PrescriptionSDO) có dữ liệu thì xử lý kiểm tra theo ngày dự trù -> START_DATE ≤ ngày dự trù (thời gian dự trù chỉ lấy đến ngày, bỏ qua giờ phút giây) ≤ END_DATE
                    List<long> lstUseTimes = data.UseTimes;
                    if (IsNotNullOrEmpty(lstUseTimes))
                    {
                        foreach (var item in lstUseTimes)
                        {
                            long? useDate = item - item % 1000000;
                            filter.START_DATE_TO = useDate;
                            filter.END_DATE_FROM = useDate;
                            List<V_HIS_ANTIBIOTIC_NEW_REG> lstAntibiotics = new HisAntibioticNewRegGet().GetView(filter);
                            if (lstAntibiotics != null && lstAntibiotics.Count > 0)
                            {
                                lstAntibioticNewRegs.AddRange(lstAntibiotics);
                            }
                            else
                            {
                                lstUseTimeNew.Add(item);
                            }
                        }
                    }
                    //Ngược lại nếu không có ngày dự trù  UseTimes (PrescriptionSDO) null thì xử lý kiểm tra theo ngày y lệnh IntructionTime (OutPatientPresSDO)
                    else
                    {
                        long? intructionDate = data.InstructionTime - data.InstructionTime % 1000000;
                        filter.START_DATE_TO = intructionDate;
                        filter.END_DATE_FROM = intructionDate;
                        List<V_HIS_ANTIBIOTIC_NEW_REG> lstAntibiotics = new HisAntibioticNewRegGet().GetView(filter);
                        if (lstAntibiotics != null && lstAntibiotics.Count > 0)
                        {
                            lstAntibioticNewRegs.AddRange(lstAntibiotics);
                        }
                        else
                        {
                            lstIntructionTimeNew.Add(data.InstructionTime);
                        }
                    }
                }
                //Nếu key MOS.HIS_ANTIBIOTIC_REQ.GET_BY_DATE khác 1 START_DATE ≤ ngày y lệnh (thời gian y lệnh chỉ lấy đến ngày, bỏ qua giờ phút giây) ≤ END_DATE
                else
                {
                    long? intructionDate = data.InstructionTime - data.InstructionTime % 1000000;
                    filter.START_DATE_TO = intructionDate;
                    filter.END_DATE_FROM = intructionDate;
                    List<V_HIS_ANTIBIOTIC_NEW_REG> lstAntibiotics = new HisAntibioticNewRegGet().GetView(filter);
                    if (lstAntibiotics != null && lstAntibiotics.Count > 0)
                    {
                        lstAntibioticNewRegs.AddRange(lstAntibiotics);
                    }
                    else
                    {
                        lstIntructionTimeNew.Add(data.InstructionTime);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
            return lstAntibioticNewRegs;
        }

        private List<OutPatientPresSDO> SplitPresBySpecial(List<OutPatientPresSDO> data)
        {
            List<OutPatientPresSDO> resultData = new List<OutPatientPresSDO>();
            try
            {
                if (IsNotNullOrEmpty(data))
                {
                    if (HisExpMestCFG.SPECIAL_MEDICINE_NUM_ORDER_OPTION == HisExpMestCFG.SpecialMedicineNumOrderOption.BY_YEAR__TYPE__REQ_DEPARTMENT__MEDI_STOCK)
                    {
                        foreach (OutPatientPresSDO s in data)
                        {
                            List<OutPatientPresSDO> n = this.SplitPresBySpecialMedicineOption(s);
                            if (IsNotNullOrEmpty(n))
                            {
                                resultData.AddRange(n);
                            }
                        }
                    }
                    else
                    {
                        resultData = data;
                    }
                }
            }
            catch (Exception ex)
            {
                resultData = null;
                LogSystem.Error(ex);
            }
            return resultData;
        }

        private List<OutPatientPresSDO> SplitPresByExpMestReason(List<OutPatientPresSDO> data)
        {
            List<OutPatientPresSDO> resultData = new List<OutPatientPresSDO>();
            try
            {
                if (IsNotNullOrEmpty(data))
                {
                    foreach (var sdo in data)
                    {
                        List<long?> reasons = new List<long?>();
                        if (IsNotNullOrEmpty(sdo.Medicines))
                            reasons.AddRange(sdo.Medicines.Select(o => o.ExpMestReasonId).ToList());
                        if (IsNotNullOrEmpty(sdo.Materials))
                            reasons.AddRange(sdo.Materials.Select(o => o.ExpMestReasonId).ToList());

                        if (IsNotNullOrEmpty(sdo.ServiceReqMeties))
                            reasons.AddRange(sdo.ServiceReqMeties.Select(o => o.ExpMestReasonId).ToList());
                        if (IsNotNullOrEmpty(sdo.ServiceReqMaties))
                            reasons.AddRange(sdo.ServiceReqMaties.Select(o => o.ExpMestReasonId).ToList());

                        if (IsNotNullOrEmpty(reasons))
                        {
                            reasons = reasons.Distinct().ToList();
                            foreach (var reason in reasons)
                            {
                                Mapper.CreateMap<OutPatientPresSDO, OutPatientPresSDO>();
                                OutPatientPresSDO newSDO = Mapper.Map<OutPatientPresSDO>(sdo);

                                newSDO.Medicines = IsNotNullOrEmpty(sdo.Medicines) ? sdo.Medicines.Where(o => o.ExpMestReasonId == reason).ToList() : null;
                                newSDO.Materials = IsNotNullOrEmpty(sdo.Materials) ? sdo.Materials.Where(o => o.ExpMestReasonId == reason).ToList() : null;
                                newSDO.ServiceReqMeties = IsNotNullOrEmpty(sdo.ServiceReqMeties) ? sdo.ServiceReqMeties.Where(o => o.ExpMestReasonId == reason).ToList() : null;
                                newSDO.ServiceReqMaties = IsNotNullOrEmpty(sdo.ServiceReqMaties) ? sdo.ServiceReqMaties.Where(o => o.ExpMestReasonId == reason).ToList() : null;
                                resultData.Add(newSDO);
                            }
                            resultData = resultData.OrderBy(o => o.UseTime).ToList();
                        }
                        else
                        {
                            resultData.Add(sdo);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultData = null;
                LogSystem.Error(ex);
            }
            return resultData;
        }

        private void RollbackData()
        {
            try
            {
                if (IsNotNullOrEmpty(this.processors))
                {
                    foreach (HisServiceReqOutPatientPresCreate p in this.processors)
                    {
                        p.RollbackData();
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
            }
        }

        private List<OutPatientPresSDO> SplitPresByGroup(List<OutPatientPresSDO> datas)
        {
            List<OutPatientPresSDO> resultData = new List<OutPatientPresSDO>();
            try
            {
                if (IsNotNullOrEmpty(datas))
                {
                    foreach (var data in datas)
                    {
                        List<PresMedicineSDO> huongThan = null;
                        List<PresMedicineSDO> gayNghien = null;
                        List<PresMedicineSDO> thuocThuong = null;
                        List<PresMedicineSDO> thucPham = null;
                        List<PresOutStockMetySDO> huongThan2 = null;
                        List<PresOutStockMetySDO> gayNghien2 = null;
                        List<PresOutStockMetySDO> thucPham2 = null;
                        List<PresOutStockMetySDO> thuocThuong2 = null;

                        if (HisServiceReqCFG.SPLIT_PRES_BY_GROUP_OPTION == HisServiceReqCFG.SpitPresByByGroupOption.OPT1
                            || HisServiceReqCFG.SPLIT_PRES_BY_GROUP_OPTION == HisServiceReqCFG.SpitPresByByGroupOption.OPT2)
                        {
                            new HisServiceReqOutPatientPresUtil().SplitByGroup(data, ref huongThan, ref gayNghien, ref thuocThuong, ref thucPham, ref huongThan2, ref gayNghien2, ref thucPham2, ref thuocThuong2);

                            List<OutPatientPresSDO> newData = new List<OutPatientPresSDO>();
                            Mapper.CreateMap<OutPatientPresSDO, OutPatientPresSDO>();
                            if (IsNotNullOrEmpty(huongThan) || IsNotNullOrEmpty(huongThan2))
                            {
                                OutPatientPresSDO sdo = Mapper.Map<OutPatientPresSDO>(data);
                                sdo.Medicines = huongThan;
                                sdo.ServiceReqMeties = huongThan2;
                                sdo.SerialNumbers = null;
                                sdo.ServiceReqMaties = null;
                                sdo.Materials = null;
                                sdo.PresGroup = (long)HisServiceReqCFG.PresGroup.HUONG_THAN;
                                resultData.Add(sdo);
                            }

                            if (IsNotNullOrEmpty(gayNghien) || IsNotNullOrEmpty(gayNghien2))
                            {
                                OutPatientPresSDO sdo = Mapper.Map<OutPatientPresSDO>(data);
                                sdo.Medicines = gayNghien;
                                sdo.ServiceReqMeties = gayNghien2;
                                sdo.SerialNumbers = null;
                                sdo.ServiceReqMaties = null;
                                sdo.Materials = null;
                                sdo.PresGroup = (long)HisServiceReqCFG.PresGroup.GAY_NGHIEN;
                                resultData.Add(sdo);
                            }

                            if (IsNotNullOrEmpty(data.SerialNumbers))
                            {
                                OutPatientPresSDO sdo = Mapper.Map<OutPatientPresSDO>(data);
                                sdo.Medicines = null;
                                sdo.ServiceReqMeties = null;
                                sdo.SerialNumbers = data.SerialNumbers;
                                sdo.ServiceReqMaties = null;
                                sdo.Materials = null;
                                resultData.Add(sdo);
                            }

                            if (HisServiceReqCFG.SPLIT_PRES_BY_GROUP_OPTION == HisServiceReqCFG.SpitPresByByGroupOption.OPT1)
                            {
                                if (IsNotNullOrEmpty(thuocThuong) || IsNotNullOrEmpty(thuocThuong2))
                                {
                                    OutPatientPresSDO sdo = Mapper.Map<OutPatientPresSDO>(data);
                                    sdo.Medicines = thuocThuong;
                                    sdo.ServiceReqMeties = thuocThuong2;
                                    sdo.SerialNumbers = null;
                                    sdo.ServiceReqMaties = null;
                                    sdo.Materials = null;
                                    sdo.PresGroup = (long)HisServiceReqCFG.PresGroup.THUONG;
                                    resultData.Add(sdo);
                                }

                                if (IsNotNullOrEmpty(data.Materials) || IsNotNullOrEmpty(data.ServiceReqMaties)
                                    || IsNotNullOrEmpty(thucPham) || IsNotNullOrEmpty(thucPham2))
                                {
                                    OutPatientPresSDO sdo = Mapper.Map<OutPatientPresSDO>(data);
                                    sdo.Medicines = thucPham;
                                    sdo.ServiceReqMeties = thucPham2;
                                    sdo.SerialNumbers = null;
                                    sdo.ServiceReqMaties = data.ServiceReqMaties;
                                    sdo.Materials = data.Materials;
                                    sdo.PresGroup = (long)HisServiceReqCFG.PresGroup.HO_TRO;
                                    resultData.Add(sdo);
                                }
                            }
                            else if (HisServiceReqCFG.SPLIT_PRES_BY_GROUP_OPTION == HisServiceReqCFG.SpitPresByByGroupOption.OPT2)
                            {
                                if (IsNotNullOrEmpty(thuocThuong) || IsNotNullOrEmpty(thuocThuong2) || IsNotNullOrEmpty(data.Materials) || IsNotNullOrEmpty(data.ServiceReqMaties))
                                {
                                    OutPatientPresSDO sdo = Mapper.Map<OutPatientPresSDO>(data);
                                    sdo.Medicines = thuocThuong;
                                    sdo.ServiceReqMeties = thuocThuong2;
                                    sdo.SerialNumbers = null;
                                    sdo.ServiceReqMaties = data.ServiceReqMaties;
                                    sdo.Materials = data.Materials;
                                    sdo.PresGroup = (long)HisServiceReqCFG.PresGroup.THUONG;
                                    resultData.Add(sdo);
                                }

                                if (IsNotNullOrEmpty(thucPham) || IsNotNullOrEmpty(thucPham2))
                                {
                                    OutPatientPresSDO sdo = Mapper.Map<OutPatientPresSDO>(data);
                                    sdo.Medicines = thucPham;
                                    sdo.ServiceReqMeties = thucPham2;
                                    sdo.SerialNumbers = null;

                                    sdo.Materials = null;
                                    sdo.ServiceReqMaties = null;

                                    sdo.PresGroup = (long)HisServiceReqCFG.PresGroup.HO_TRO;
                                    resultData.Add(sdo);
                                }
                            }
                        }
                        else
                        {
                            resultData.Add(data);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resultData = null;
                LogSystem.Error(ex);
            }
            return resultData;
        }

        /// <summary>
        /// 3.1.1 - Tach don theo cap (Chay than x Mang ve) thanh toi da 4 y lenh:
        ///   A. CT-khongMV (IsKidney=true,  IsHomePres=false) -> bo bean: KHONG tru kha dung, khong sinh phieu xuat (pha 2)
        ///   B. CT-coMV    (IsKidney=true,  IsHomePres=true)  -> uu tien mang ve: giu bean -> TRU kha dung + sinh phieu xuat mang ve (pha 1)
        ///   C. Thuong-khongMV (IsKidney=false, IsHomePres=false) -> trong kho, sinh phieu xuat thuong
        ///   D. Thuong-coMV    (IsKidney=false, IsHomePres=true)  -> trong kho, sinh phieu xuat mang ve
        /// MV moi dong = header.IsHomePres (override) OR co MV muc dong (PresMedicineSDO.IsHomePresLine).
        /// Dung spec 3.1.1: tach khi don co dong thuoc IS_KIDNEY (don chay than) HOAC cau hinh bat.
        /// Config tat + don khong co dong chay than -> giu nguyen du lieu (hanh vi tach cu).
        /// Chi tach phan THUOC (Medicines); vat tu/serial/ngoai kho gan 1 lan vao nhom thuong.
        /// </summary>
        private List<OutPatientPresSDO> SplitPresByKidneyHomePres(List<OutPatientPresSDO> datas)
        {
            List<long> kidneyIds = HisMedicineTypeCFG.KIDNEY_IDs;
            // Don thuc su la don chay than khi co it nhat 1 dong thuoc thuoc loai IS_KIDNEY
            bool hasKidneyLine = IsNotNullOrEmpty(datas)
                && datas.Any(d => IsNotNullOrEmpty(d.Medicines)
                    && d.Medicines.Any(m => kidneyIds != null && kidneyIds.Contains(m.MedicineTypeId)));
            // Chay khi: cau hinh bat HOAC la don chay than (dung spec). Nguoc lai -> giu hanh vi tach cu.
            if (HisServiceReqCFG.SPLIT_PRES_BY_KIDNEY_HOME_PRES_OPTION != HisServiceReqCFG.SplitPresByKidneyHomePresOption.OPT1
                && !hasKidneyLine)
            {
                return datas;
            }

            List<OutPatientPresSDO> resultData = new List<OutPatientPresSDO>();
            try
            {
                if (!IsNotNullOrEmpty(datas))
                {
                    return datas;
                }

                Mapper.CreateMap<OutPatientPresSDO, OutPatientPresSDO>();

                foreach (var data in datas)
                {
                    // Gate theo tung don: config tat + don nay khong phai don chay than -> giu nguyen, khong tach
                    // (tranh anh huong don thuong khi di chung lo voi 1 don chay than).
                    bool dataHasKidney = IsNotNullOrEmpty(data.Medicines)
                        && data.Medicines.Any(m => kidneyIds != null && kidneyIds.Contains(m.MedicineTypeId));
                    if (HisServiceReqCFG.SPLIT_PRES_BY_KIDNEY_HOME_PRES_OPTION != HisServiceReqCFG.SplitPresByKidneyHomePresOption.OPT1
                        && !dataHasKidney)
                    {
                        resultData.Add(data);
                        continue;
                    }

                    // Khong co dong thuoc -> giu nguyen (vd SDO chi co vat tu/serial/ngoai kho)
                    if (!IsNotNullOrEmpty(data.Medicines))
                    {
                        resultData.Add(data);
                        continue;
                    }

                    // MV moi dong: header override, neu khong thi lay co muc dong
                    bool headerMv = data.IsHomePres;
                    Func<PresMedicineSDO, bool> isKidneyLine = m => kidneyIds != null && kidneyIds.Contains(m.MedicineTypeId);
                    Func<PresMedicineSDO, bool> isMvLine = m => headerMv || (m.IsHomePresLine ?? false);

                    List<PresMedicineSDO> groupA = data.Medicines.Where(m => isKidneyLine(m) && !isMvLine(m)).ToList(); // CT-khongMV
                    List<PresMedicineSDO> groupB = data.Medicines.Where(m => isKidneyLine(m) && isMvLine(m)).ToList();  // CT-coMV
                    List<PresMedicineSDO> groupC = data.Medicines.Where(m => !isKidneyLine(m) && !isMvLine(m)).ToList();// Thuong-khongMV
                    List<PresMedicineSDO> groupD = data.Medicines.Where(m => !isKidneyLine(m) && isMvLine(m)).ToList(); // Thuong-coMV

                    // Vat tu/serial/ngoai kho chi duoc gan 1 lan (vao nhom thuong dau tien) de tranh nhan ban
                    bool nonMedicineAttached = false;

                    Action<List<PresMedicineSDO>, bool, bool> addGroup = (lines, isKidney, isMv) =>
                    {
                        if (!IsNotNullOrEmpty(lines)) return;

                        OutPatientPresSDO sdo = Mapper.Map<OutPatientPresSDO>(data);
                        sdo.IsKidney = isKidney;
                        sdo.IsHomePres = isMv;
                        sdo.Medicines = lines;

                        if (!isKidney && !nonMedicineAttached)
                        {
                            // Giu vat tu/serial/ngoai kho o nhom thuong dau tien
                            nonMedicineAttached = true;
                        }
                        else
                        {
                            sdo.Materials = null;
                            sdo.SerialNumbers = null;
                            sdo.ServiceReqMaties = null;
                            sdo.ServiceReqMeties = null;
                        }

                        // Chay than KHONG mang ve (nhom A): ngoai kho pha 1 -> bo bean -> KHONG tru kha dung, khong sinh phieu xuat (de pha 2 xu ly).
                        // Chay than CO mang ve (nhom B): uu tien mang ve -> giu bean -> TRU kha dung + sinh phieu xuat (mang ve) ngay pha 1.
                        if (isKidney && !isMv)
                        {
                            foreach (var m in lines) m.MedicineBeanIds = null;
                        }

                        resultData.Add(sdo);
                    };

                    // Uu tien nhom thuong (C/D) truoc de gan vat tu/serial vao do
                    addGroup(groupC, false, false);
                    addGroup(groupD, false, true);
                    addGroup(groupA, true, false);
                    addGroup(groupB, true, true);

                    // Neu khong co nhom thuong nao nhan vat tu nhung van con vat tu/serial/ngoai kho -> tao SDO rieng
                    if (!nonMedicineAttached
                        && (IsNotNullOrEmpty(data.Materials) || IsNotNullOrEmpty(data.SerialNumbers)
                            || IsNotNullOrEmpty(data.ServiceReqMaties) || IsNotNullOrEmpty(data.ServiceReqMeties)))
                    {
                        OutPatientPresSDO sdo = Mapper.Map<OutPatientPresSDO>(data);
                        sdo.IsKidney = false;
                        sdo.Medicines = null;
                        resultData.Add(sdo);
                    }
                }
            }
            catch (Exception ex)
            {
                resultData = null;
                LogSystem.Error(ex);
            }
            return resultData;
        }

        private List<OutPatientPresSDO> SplitPresBySpecialMedicineOption(OutPatientPresSDO data)
        {
            //Neu co cau hinh danh so xuat thuoc dac biet thi can xu ly de kiem tra de tach don thuoc nhap dam bao 1 don chi chua thuoc gay nghien/huong than hoac thuoc doc hoac thuoc/vat tu khac
            //Khong can kiem tra voi thuoc/vat tu ke ngoai kho
            if (HisExpMestCFG.SPECIAL_MEDICINE_NUM_ORDER_OPTION == HisExpMestCFG.SpecialMedicineNumOrderOption.BY_YEAR__TYPE__REQ_DEPARTMENT__MEDI_STOCK && data != null)
            {
                Mapper.CreateMap<OutPatientPresSDO, OutPatientPresSDO>();

                List<OutPatientPresSDO> newData = new List<OutPatientPresSDO>();

                List<PresMedicineSDO> gayNghienHuongThan = IsNotNullOrEmpty(data.Medicines) ? data.Medicines.Where(t => (HisMedicineTypeCFG.HUONG_THAN_IDs != null && HisMedicineTypeCFG.HUONG_THAN_IDs.Contains(t.MedicineTypeId)) || (HisMedicineTypeCFG.GAY_NGHIEN_IDs != null && HisMedicineTypeCFG.GAY_NGHIEN_IDs.Contains(t.MedicineTypeId))).ToList() : null;

                List<PresMedicineSDO> thuocDoc = IsNotNullOrEmpty(data.Medicines) ? data.Medicines.Where(t => (HisMedicineTypeCFG.THUOC_DOC_IDs != null && HisMedicineTypeCFG.THUOC_DOC_IDs.Contains(t.MedicineTypeId))).ToList() : null;

                List<PresMedicineSDO> thuocKhac = IsNotNullOrEmpty(data.Medicines) ? data.Medicines.Where(t =>
                    (HisMedicineTypeCFG.THUOC_DOC_IDs == null || !HisMedicineTypeCFG.THUOC_DOC_IDs.Contains(t.MedicineTypeId))
                    && (HisMedicineTypeCFG.HUONG_THAN_IDs == null || !HisMedicineTypeCFG.HUONG_THAN_IDs.Contains(t.MedicineTypeId))
                    && (HisMedicineTypeCFG.GAY_NGHIEN_IDs == null || !HisMedicineTypeCFG.GAY_NGHIEN_IDs.Contains(t.MedicineTypeId))
                    ).ToList() : null;

                List<PresOutStockMetySDO> gayNghienHuongThanNgoaiKho = IsNotNullOrEmpty(data.ServiceReqMeties) ? data.ServiceReqMeties.Where(t => (HisMedicineTypeCFG.HUONG_THAN_IDs != null && t.MedicineTypeId.HasValue && HisMedicineTypeCFG.HUONG_THAN_IDs.Contains(t.MedicineTypeId.Value)) || (HisMedicineTypeCFG.GAY_NGHIEN_IDs != null && t.MedicineTypeId.HasValue && HisMedicineTypeCFG.GAY_NGHIEN_IDs.Contains(t.MedicineTypeId.Value))).ToList() : null;

                List<PresOutStockMetySDO> thuocDocNgoaiKho = IsNotNullOrEmpty(data.ServiceReqMeties) ? data.ServiceReqMeties.Where(t => t.MedicineTypeId.HasValue && (HisMedicineTypeCFG.THUOC_DOC_IDs != null && HisMedicineTypeCFG.THUOC_DOC_IDs.Contains(t.MedicineTypeId.Value))).ToList() : null;

                List<PresOutStockMetySDO> thuocKhacNgoaiKho = IsNotNullOrEmpty(data.ServiceReqMeties) ? data.ServiceReqMeties.Where(t => !t.MedicineTypeId.HasValue
                    || ((HisMedicineTypeCFG.THUOC_DOC_IDs == null || !HisMedicineTypeCFG.THUOC_DOC_IDs.Contains(t.MedicineTypeId.Value))
                    && (HisMedicineTypeCFG.HUONG_THAN_IDs == null || !HisMedicineTypeCFG.HUONG_THAN_IDs.Contains(t.MedicineTypeId.Value))
                    && (HisMedicineTypeCFG.GAY_NGHIEN_IDs == null || !HisMedicineTypeCFG.GAY_NGHIEN_IDs.Contains(t.MedicineTypeId.Value)))
                    ).ToList() : null;

                bool gnht = IsNotNullOrEmpty(gayNghienHuongThan) || IsNotNullOrEmpty(gayNghienHuongThanNgoaiKho);
                bool doc = IsNotNullOrEmpty(thuocDoc) || IsNotNullOrEmpty(thuocDocNgoaiKho);
                bool khac = IsNotNullOrEmpty(thuocKhac) || IsNotNullOrEmpty(thuocKhacNgoaiKho) || IsNotNullOrEmpty(data.ServiceReqMaties) || IsNotNullOrEmpty(data.Materials) || IsNotNullOrEmpty(data.SerialNumbers);

                if (khac || gnht || doc)
                {
                    if (khac)
                    {
                        OutPatientPresSDO sdo = Mapper.Map<OutPatientPresSDO>(data);
                        sdo.ServiceReqMaties = data.ServiceReqMaties;
                        sdo.ServiceReqMeties = thuocKhacNgoaiKho;
                        sdo.SerialNumbers = data.SerialNumbers;
                        sdo.Materials = data.Materials;
                        sdo.Medicines = thuocKhac;
                        newData.Add(sdo);
                    }
                    if (gnht)
                    {
                        OutPatientPresSDO sdo = Mapper.Map<OutPatientPresSDO>(data);
                        sdo.Materials = null;
                        sdo.SerialNumbers = null;
                        sdo.ServiceReqMaties = null;
                        sdo.ServiceReqMeties = gayNghienHuongThanNgoaiKho;
                        sdo.Medicines = gayNghienHuongThan;
                        sdo.SpecialMedicineType = (long?)HisExpMestCFG.SpecialMedicineType.GN_HT;
                        newData.Add(sdo);
                    }
                    if (doc)
                    {
                        OutPatientPresSDO sdo = Mapper.Map<OutPatientPresSDO>(data);
                        sdo.Materials = null;
                        sdo.SerialNumbers = null;
                        sdo.ServiceReqMaties = null;
                        sdo.ServiceReqMeties = thuocDocNgoaiKho;
                        sdo.Medicines = thuocDoc;
                        sdo.SpecialMedicineType = (long?)HisExpMestCFG.SpecialMedicineType.DOC;
                        newData.Add(sdo);
                    }

                    return newData;
                }
            }
            return new List<OutPatientPresSDO>() { data };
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
    }
}
