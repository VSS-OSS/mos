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

namespace MOS.MANAGER.HisServiceReq.Prescription.InPatient.Create
{
    /// <summary>
    /// Xu ly ke don thuoc dieu tri
    /// </summary>
    class HisServiceReqInPatientPresCreateList : BusinessBase
    {
        private List<HisServiceReqInPatientPresCreate> processors = new List<HisServiceReqInPatientPresCreate>();

        internal HisServiceReqInPatientPresCreateList()
            : base()
        {
        }

        internal HisServiceReqInPatientPresCreateList(CommonParam paramCreate)
            : base(paramCreate)
        {
        }

        internal bool Run(InPatientPresSDO data, ref InPatientPresResultSDO resultData)
        {
            bool result = false;
            try
            {
                Inventec.Common.Logging.LogTime.Info("HisServiceReqInPatientPresCreateList BEGIN");

                HisServiceReqPresCheck presChecker = new HisServiceReqPresCheck(param);
                bool valid = true;
                Dictionary<long?, List<long>> lstAntibioticNewRegMedicineId = null;
                valid = valid && presChecker.IsValidExpMestReason(data.Medicines, data.Materials, false);
                valid = valid && presChecker.IsValidIcdPatientTypeOtherPaySource(data.IcdCode, data.IcdSubCode, data.Medicines, data.Materials);

                if (!valid)
                    return result;
                Inventec.Common.Logging.LogTime.Info("HisServiceReqInPatientPresCreateList valid");
                Dictionary<long?, List<V_HIS_ANTIBIOTIC_NEW_REG>> lstGroupedAntibioticNewRegs = null;
                List<InPatientPresSDO> SplitAntibiotic = this.SplitPresBySpecialMedicineAntibiotic(data, ref lstAntibioticNewRegMedicineId, ref lstGroupedAntibioticNewRegs);
                List<InPatientPresSDO> SplitByKidney = this.SplitPresByKidneyHomePres(SplitAntibiotic);
                List<InPatientPresSDO> SplitData = this.SplitPresBySpecialMedicineOption(SplitByKidney);
                List<InPatientPresSDO> SplitDataByReason = this.SplitPresByExpMestReason(SplitData);
                List<InPatientPresSDO> newData = this.SplitPresByUseTimes(SplitDataByReason);
                if (IsNotNullOrEmpty(newData))
                {
                    Inventec.Common.Logging.LogTime.Info("HisServiceReqInPatientPresCreateList splitData");
                    resultData = new InPatientPresResultSDO();
                    resultData.ExpMests = new List<HIS_EXP_MEST>();
                    resultData.Materials = new List<HIS_EXP_MEST_MATERIAL>();
                    resultData.Medicines = new List<HIS_EXP_MEST_MEDICINE>();
                    resultData.ServiceReqMaties = new List<HIS_SERVICE_REQ_MATY>();
                    resultData.ServiceReqMeties = new List<HIS_SERVICE_REQ_METY>();
                    resultData.ServiceReqs = new List<HIS_SERVICE_REQ>();
                    resultData.SereServs = new List<HIS_SERE_SERV>();

                    for (int i = 0; i < newData.Count; i++)
                    {
                        InPatientPresSDO s = newData[i];

                        InPatientPresResultSDO rs = new InPatientPresResultSDO();
                        HisServiceReqInPatientPresCreate processor = new HisServiceReqInPatientPresCreate(param);
                        this.processors.Add(processor);

                        if (!processor.Create(s, lstAntibioticNewRegMedicineId, lstGroupedAntibioticNewRegs, ref rs))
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
            Inventec.Common.Logging.LogTime.Info("HisServiceReqInPatientPresCreateList END");
            return result;
        }

        /// <summary>
        /// 3.1.1 - Tach don noi tru theo cap (Chay than x Mang ve) thanh toi da 4 y lenh A/B/C/D.
        /// MV moi dong = header.IsHomePres (override) OR co MV muc dong (PresMedicineSDO.IsHomePresLine).
        /// Dung spec 3.1.1: tach khi don co dong thuoc IS_KIDNEY (don chay than) HOAC cau hinh bat.
        /// Config tat + don khong co dong chay than -> giu nguyen du lieu (hanh vi cu).
        /// Luu y: voi noi tru, "ngoai kho" duoc xac dinh boi MediStockId == 0 (xem HisServiceReqProcessor.MakeData).
        /// Nhom CT (A+B) chi that su "ngoai kho - khong sinh phieu" khi cac dong thuoc do co MediStockId == 0
        /// (client gui ngoai kho). DEV xac nhan co can ep MediStockId = 0 cho dong CT o day khong.
        /// </summary>
        private List<InPatientPresSDO> SplitPresByKidneyHomePres(List<InPatientPresSDO> datas)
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

            List<InPatientPresSDO> resultData = new List<InPatientPresSDO>();
            try
            {
                if (!IsNotNullOrEmpty(datas))
                {
                    return datas;
                }

                Mapper.CreateMap<InPatientPresSDO, InPatientPresSDO>();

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

                    if (!IsNotNullOrEmpty(data.Medicines))
                    {
                        resultData.Add(data);
                        continue;
                    }

                    bool headerMv = data.IsHomePres;
                    Func<PresMedicineSDO, bool> isKidneyLine = m => kidneyIds != null && kidneyIds.Contains(m.MedicineTypeId);
                    Func<PresMedicineSDO, bool> isMvLine = m => headerMv || (m.IsHomePresLine ?? false);

                    List<PresMedicineSDO> groupA = data.Medicines.Where(m => isKidneyLine(m) && !isMvLine(m)).ToList(); // CT-khongMV
                    List<PresMedicineSDO> groupB = data.Medicines.Where(m => isKidneyLine(m) && isMvLine(m)).ToList();  // CT-coMV
                    List<PresMedicineSDO> groupC = data.Medicines.Where(m => !isKidneyLine(m) && !isMvLine(m)).ToList();// Thuong-khongMV
                    List<PresMedicineSDO> groupD = data.Medicines.Where(m => !isKidneyLine(m) && isMvLine(m)).ToList(); // Thuong-coMV

                    bool nonMedicineAttached = false;

                    Action<List<PresMedicineSDO>, bool, bool> addGroup = (lines, isKidney, isMv) =>
                    {
                        if (!IsNotNullOrEmpty(lines)) return;

                        InPatientPresSDO sdo = Mapper.Map<InPatientPresSDO>(data);
                        sdo.IsKidney = isKidney;
                        sdo.IsHomePres = isMv;
                        sdo.Medicines = lines;
                        // 3.1.1 - Nhom A (chay than KHONG mang ve): xu ly nhu "don phu" (IS_SUB_PRES)
                        // -> KHONG tru kha dung, KHONG sinh phieu xuat, nhung VAN giu thuoc tren don
                        // (service_req_mety). Nhom B (chay than + mang ve): uu tien mang ve -> tru kha dung binh thuong.
                        sdo.IsSubPres = isKidney && !isMv;

                        if (!isKidney && !nonMedicineAttached)
                        {
                            nonMedicineAttached = true;
                        }
                        else
                        {
                            sdo.Materials = null;
                            sdo.SerialNumbers = null;
                            sdo.ServiceReqMaties = null;
                            sdo.ServiceReqMeties = null;
                        }

                        resultData.Add(sdo);
                    };

                    addGroup(groupC, false, false);
                    addGroup(groupD, false, true);
                    addGroup(groupA, true, false);
                    addGroup(groupB, true, true);

                    if (!nonMedicineAttached
                        && (IsNotNullOrEmpty(data.Materials) || IsNotNullOrEmpty(data.SerialNumbers)
                            || IsNotNullOrEmpty(data.ServiceReqMaties) || IsNotNullOrEmpty(data.ServiceReqMeties)))
                    {
                        InPatientPresSDO sdo = Mapper.Map<InPatientPresSDO>(data);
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

        private List<InPatientPresSDO> SplitPresBySpecialMedicineAntibiotic(InPatientPresSDO data, ref Dictionary<long?, List<long>> lstAntibioticNewRegMedicineId, ref Dictionary<long?, List<V_HIS_ANTIBIOTIC_NEW_REG>> lstGroupedAntibioticNewRegsAll)
        {
            List<InPatientPresSDO> resultData = new List<InPatientPresSDO>();
            try
            {
                List<InPatientPresSDO> newData = new List<InPatientPresSDO>();

                //Neu co cau hinh danh so xuat thuoc dac biet thi can xu ly de kiem tra de tach don thuoc nhap dam bao 1 don chi chua thuoc gay nghien/huong than hoac thuoc doc hoac thuoc/vat tu khac
                //Khong can kiem tra voi thuoc/vat tu ke ngoai kho
                if (HisAntibioticRequestCFG.POLICY_OPTION == HisAntibioticRequestCFG.PolicyOption.OPTION2)
                {
                    //Khong co danh sach thuoc
                    if (data.Medicines == null || data.Medicines.Count == 0)
                    {
                        InPatientPresSDO InPatientSdo = Mapper.Map<InPatientPresSDO>(data);
                        newData.Add(InPatientSdo);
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
                        InPatientPresSDO InPatientSdo = Mapper.Map<InPatientPresSDO>(data);
                        newData.Add(InPatientSdo);
                        return newData;
                    }
                    else
                    {
                        if (IsNotNullOrEmpty(lstUseTimeNew))
                        {
                            InPatientPresSDO InPatientSdo = Mapper.Map<InPatientPresSDO>(data);
                            InPatientSdo.UseTimes = lstUseTimeNew;
                            newData.Add(InPatientSdo);
                        }
                        if (IsNotNullOrEmpty(lstIntructionTimeNew))
                        {
                            InPatientPresSDO InPatientSdo = Mapper.Map<InPatientPresSDO>(data);
                            InPatientSdo.InstructionTimes = lstIntructionTimeNew;
                            newData.Add(InPatientSdo);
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
                    List<long> lstInstructionTime = IsNotNullOrEmpty(data.InstructionTimes) ? data.InstructionTimes.Where(o => !IsNotNullOrEmpty(lstIntructionTimeNew) || !lstIntructionTimeNew.Contains(o)).ToList() : null;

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
                                    InPatientPresSDO InPatientSdo = Mapper.Map<InPatientPresSDO>(data);
                                    InPatientSdo.UseTimes = new List<long> { item };
                                    newData.Add(InPatientSdo);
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
                                InPatientPresSDO sdo = Mapper.Map<InPatientPresSDO>(data);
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
                                    sdo.InstructionTimes = new List<long> { item };
                                newData.Add(sdo);
                                if (lstPresMedicine != null && lstPresMedicine.Count > 0 && antibioticNewReg.Key.HasValue)
                                {
                                    lstAntibioticNewRegMedicineId[antibioticNewReg.Key] = new List<long>();
                                    lstAntibioticNewRegMedicineId[antibioticNewReg.Key].AddRange(lstPresMedicine.Select(t => t.MedicineTypeId).ToList());
                                }
                            }
                        }
                    }
                    //lstPresMedicineOther = IsNotNullOrEmpty(newData) && IsNotNullOrEmpty(data.Medicines) ? data.Medicines.Where(t => !lstMedicineTypeAcinTypeId.Contains(t.MedicineTypeId)).ToList() : data.Medicines;

                    if (IsNotNullOrEmpty(data.ServiceReqMaties) || IsNotNullOrEmpty(data.ServiceReqMeties) || IsNotNullOrEmpty(data.SerialNumbers) || IsNotNullOrEmpty(data.Materials) || IsNotNullOrEmpty(lstPresMedicineOther))
                    {
                        InPatientPresSDO InPatientSdo = Mapper.Map<InPatientPresSDO>(data);
                        InPatientSdo.ServiceReqMaties = data.ServiceReqMaties;
                        InPatientSdo.ServiceReqMeties = data.ServiceReqMeties;
                        InPatientSdo.SerialNumbers = data.SerialNumbers;
                        InPatientSdo.Materials = data.Materials;
                        InPatientSdo.Medicines = lstPresMedicineOther;
                        if (IsNotNullOrEmpty(lstIntructionTimeNew))
                        {
                            InPatientSdo.InstructionTimes = data.InstructionTimes.Where(o => !lstIntructionTimeNew.Any(t => t == o)).ToList();
                        }
                        if (IsNotNullOrEmpty(lstUseTimeNew) && IsNotNullOrEmpty(data.UseTimes))
                        {
                            InPatientSdo.UseTimes = data.UseTimes.Where(o => !lstUseTimeNew.Any(t => t == o)).ToList();
                        }
                        if (!IsNotNullOrEmpty(InPatientSdo.InstructionTimes) && !IsNotNullOrEmpty(InPatientSdo.UseTimes))
                        {
                            return newData;
                        }
                        newData.Add(InPatientSdo);
                    }
                    return newData;
                }
                else
                {
                    InPatientPresSDO InPatientSdo = Mapper.Map<InPatientPresSDO>(data);
                    newData.Add(InPatientSdo);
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

        private List<V_HIS_ANTIBIOTIC_NEW_REG> GetAntibioticNewReg(InPatientPresSDO data, ref List<long> lstUseTimeNew, ref List<long> lstIntructionTimeNew)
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
                        foreach (var item in data.InstructionTimes)
                        {
                            long? intructionDate = item - item % 1000000;
                            filter.START_DATE_TO = intructionDate;
                            filter.END_DATE_FROM = intructionDate;
                            List<V_HIS_ANTIBIOTIC_NEW_REG> lstAntibiotics = new HisAntibioticNewRegGet().GetView(filter);
                            if (lstAntibiotics != null && lstAntibiotics.Count > 0)
                            {
                                lstAntibioticNewRegs.AddRange(lstAntibiotics);
                            }
                            else
                            {
                                lstIntructionTimeNew.Add(item);
                            }
                        }

                    }
                }
                //Nếu key MOS.HIS_ANTIBIOTIC_REQ.GET_BY_DATE khác 1 START_DATE ≤ ngày y lệnh (thời gian y lệnh chỉ lấy đến ngày, bỏ qua giờ phút giây) ≤ END_DATE
                else
                {
                    foreach (var item in data.InstructionTimes)
                    {
                        long? intructionDate = item - item % 1000000;
                        filter.START_DATE_TO = intructionDate;
                        filter.END_DATE_FROM = intructionDate;
                        List<V_HIS_ANTIBIOTIC_NEW_REG> lstAntibiotics = new HisAntibioticNewRegGet().GetView(filter);
                        if (lstAntibiotics != null && lstAntibiotics.Count > 0)
                        {
                            lstAntibioticNewRegs.AddRange(lstAntibiotics);
                        }
                        else
                        {
                            lstIntructionTimeNew.Add(item);
                        }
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

        private List<InPatientPresSDO> SplitPresBySpecialMedicineOption(List<InPatientPresSDO> SplitData1)
        {
            List<InPatientPresSDO> result = new List<InPatientPresSDO>();
            foreach (var item in SplitData1)
            {
                result.AddRange(SplitPresBySpecialMedicineOption(item));
            }
            return result;
        }

        private List<InPatientPresSDO> SplitPresByExpMestReason(List<InPatientPresSDO> data)
        {
            List<InPatientPresSDO> resultData = new List<InPatientPresSDO>();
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
                                Mapper.CreateMap<InPatientPresSDO, InPatientPresSDO>();
                                InPatientPresSDO newSDO = Mapper.Map<InPatientPresSDO>(sdo);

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

        private List<InPatientPresSDO> SplitPresByUseTimes(List<InPatientPresSDO> data)
        {
            List<InPatientPresSDO> resultData = new List<InPatientPresSDO>();
            try
            {
                if (IsNotNullOrEmpty(data))
                {
                    foreach (var sdo in data)
                    {
                        if (IsNotNullOrEmpty(sdo.UseTimes))
                        {
                            foreach (var usetime in sdo.UseTimes)
                            {
                                Mapper.CreateMap<InPatientPresSDO, InPatientPresSDO>();
                                InPatientPresSDO newSDO = Mapper.Map<InPatientPresSDO>(sdo);
                                newSDO.UseTimes = null;
                                newSDO.UseTime = usetime;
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
                    foreach (HisServiceReqInPatientPresCreate p in this.processors)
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

        private List<InPatientPresSDO> SplitPresBySpecialMedicineOption(InPatientPresSDO data)
        {
            //Neu co cau hinh danh so xuat thuoc dac biet thi can xu ly de kiem tra de tach don thuoc nhap dam bao 1 don chi chua thuoc gay nghien/huong than hoac thuoc doc hoac thuoc/vat tu khac
            //Khong can kiem tra voi thuoc/vat tu ke ngoai kho
            if (HisExpMestCFG.SPECIAL_MEDICINE_NUM_ORDER_OPTION == HisExpMestCFG.SpecialMedicineNumOrderOption.BY_YEAR__TYPE__REQ_DEPARTMENT__MEDI_STOCK && data != null)
            {
                Mapper.CreateMap<InPatientPresSDO, InPatientPresSDO>();

                List<InPatientPresSDO> newData = new List<InPatientPresSDO>();

                List<PresMedicineSDO> gayNghienHuongThan = IsNotNullOrEmpty(data.Medicines) ? data.Medicines.Where(t => (HisMedicineTypeCFG.HUONG_THAN_IDs != null && HisMedicineTypeCFG.HUONG_THAN_IDs.Contains(t.MedicineTypeId)) || (HisMedicineTypeCFG.GAY_NGHIEN_IDs != null && HisMedicineTypeCFG.GAY_NGHIEN_IDs.Contains(t.MedicineTypeId))).ToList() : null;

                List<PresMedicineSDO> thuocDoc = IsNotNullOrEmpty(data.Medicines) ? data.Medicines.Where(t => (HisMedicineTypeCFG.THUOC_DOC_IDs != null && HisMedicineTypeCFG.THUOC_DOC_IDs.Contains(t.MedicineTypeId))).ToList() : null;

                List<PresMedicineSDO> thuocKhac = IsNotNullOrEmpty(data.Medicines) ? data.Medicines.Where(t => (HisMedicineTypeCFG.THUOC_DOC_IDs == null || !HisMedicineTypeCFG.THUOC_DOC_IDs.Contains(t.MedicineTypeId))
                    && (HisMedicineTypeCFG.HUONG_THAN_IDs == null || !HisMedicineTypeCFG.HUONG_THAN_IDs.Contains(t.MedicineTypeId))
                    && (HisMedicineTypeCFG.GAY_NGHIEN_IDs == null || !HisMedicineTypeCFG.GAY_NGHIEN_IDs.Contains(t.MedicineTypeId))
                    ).ToList() : null;

                bool gnht = IsNotNullOrEmpty(gayNghienHuongThan);
                bool doc = IsNotNullOrEmpty(thuocDoc);
                bool khac = IsNotNullOrEmpty(thuocKhac) || IsNotNullOrEmpty(data.Materials) || IsNotNullOrEmpty(data.SerialNumbers);

                if (gnht || doc || khac)
                {
                    //Neu ton tai hon 1 loai thi xu ly de tao ra cac y/c ke don
                    if (khac)
                    {
                        InPatientPresSDO sdo = Mapper.Map<InPatientPresSDO>(data);
                        sdo.ServiceReqMaties = null;
                        sdo.ServiceReqMeties = null;
                        sdo.SerialNumbers = data.SerialNumbers;
                        sdo.Materials = data.Materials;
                        sdo.Medicines = thuocKhac;
                        newData.Add(sdo);
                    }
                    if (gnht)
                    {
                        InPatientPresSDO sdo = Mapper.Map<InPatientPresSDO>(data);
                        sdo.Materials = null;
                        sdo.SerialNumbers = null;
                        sdo.ServiceReqMaties = null;
                        sdo.ServiceReqMeties = null;
                        sdo.Medicines = gayNghienHuongThan;
                        sdo.SpecialMedicineType = (long?)HisExpMestCFG.SpecialMedicineType.GN_HT;
                        newData.Add(sdo);
                    }
                    if (doc)
                    {
                        InPatientPresSDO sdo = Mapper.Map<InPatientPresSDO>(data);
                        sdo.Materials = null;
                        sdo.SerialNumbers = null;
                        sdo.ServiceReqMaties = null;
                        sdo.ServiceReqMeties = null;
                        sdo.Medicines = thuocDoc;
                        sdo.SpecialMedicineType = (long?)HisExpMestCFG.SpecialMedicineType.DOC;
                        newData.Add(sdo);
                    }

                    //Gan cac thong tin thuoc/vat tu ke ngoai kho vao ban ghi dau tien
                    newData[0].ServiceReqMaties = data.ServiceReqMaties;
                    newData[0].ServiceReqMeties = data.ServiceReqMeties;

                    return newData;
                }
            }
            return new List<InPatientPresSDO>() { data };
        }
    }
}
