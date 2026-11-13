using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisExpMedimateUsed
{
    partial class HisExpMedimateUsedUsed : BusinessBase
    {
        private HisExpMedimateUsedCreate hisExpMedimateUsedCreate;
        private HisExpMedimateUsedUpdate hisExpMedimateUsedUpdate;

        internal HisExpMedimateUsedUsed()
            : base()
        {
            this.Init();
        }

        internal HisExpMedimateUsedUsed(CommonParam paramUsed)
            : base(paramUsed)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisExpMedimateUsedCreate = new HisExpMedimateUsedCreate(param);
            this.hisExpMedimateUsedUpdate = new HisExpMedimateUsedUpdate(param);
        }

        internal bool Run(List<HisExpMediMateUsedSDO> data, ref HisExpMediMateUsedResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                valid = valid && IsNotNullOrEmpty(data);

                if (valid)
                {
                    List<long> expMestMedicineIds = data.Where(o => o.ExpMestMedicineId.HasValue).Select(o => o.ExpMestMedicineId.Value).Distinct().ToList();
                    List<long> expMestMaterialIds = data.Where(o => o.ExpMestMaterialId.HasValue).Select(o => o.ExpMestMaterialId.Value).Distinct().ToList();

                    List<HIS_EXP_MEST_MEDICINE> expMestMedicines = null;
                    List<HIS_EXP_MEST_MATERIAL> expMestMaterials = null;
                    List<HIS_EXP_MEST> expMests = new List<HIS_EXP_MEST>();

                    if (IsNotNullOrEmpty(expMestMedicineIds))
                    {
                        expMestMedicines = new HisExpMestMedicineGet().GetByIds(expMestMedicineIds);
                    }

                    if (IsNotNullOrEmpty(expMestMaterialIds))
                    {
                        expMestMaterials = new HisExpMestMaterialGet().GetByIds(expMestMaterialIds);
                    }

                    List<long> expMestIds = new List<long>();
                    if (IsNotNullOrEmpty(expMestMedicines))
                    {
                        expMestIds.AddRange(expMestMedicines.Where(o => o.EXP_MEST_ID.HasValue).Select(o => o.EXP_MEST_ID.Value).Distinct());
                    }
                    if (IsNotNullOrEmpty(expMestMaterials))
                    {
                        expMestIds.AddRange(expMestMaterials.Where(o => o.EXP_MEST_ID.HasValue).Select(o => o.EXP_MEST_ID.Value).Distinct());
                    }

                    if (IsNotNullOrEmpty(expMestIds))
                    {
                        expMests = new HisExpMestGet().GetByIds(expMestIds.Distinct().ToList());
                    }

                    List<HIS_EXP_MEDIMATE_USED> existingUseds = this.GetExistingUseds(expMestMedicineIds, expMestMaterialIds);

                    valid = valid && this.ValidateAmount(data, expMestMedicines, expMestMaterials, existingUseds);
                    valid = valid && this.ValidateUseTime(data, expMestMedicines, expMestMaterials, expMests);

                    if (valid)
                    {
                        List<HIS_EXP_MEDIMATE_USED> resultList = new List<HIS_EXP_MEDIMATE_USED>();

                        List<HisExpMediMateUsedSDO> createList = data.Where(o => o.ExpMediMateUsedId <= 0).ToList();
                        List<HisExpMediMateUsedSDO> updateList = data.Where(o => o.ExpMediMateUsedId > 0).ToList();

                        if (IsNotNullOrEmpty(updateList))
                        {
                            List<long> updateIds = updateList.Select(o => o.ExpMediMateUsedId).ToList();
                            List<HIS_EXP_MEDIMATE_USED> existingUpdateUseds = new HisExpMedimateUsedGet().Get(new HisExpMedimateUsedFilterQuery { IDs = updateIds });

                            foreach (var sdo in updateList)
                            {
                                HIS_EXP_MEDIMATE_USED existing = existingUpdateUseds != null ? existingUpdateUseds.FirstOrDefault(o => o.ID == sdo.ExpMediMateUsedId) : null;
                                if (existing != null)
                                {
                                    existing.EXP_MEST_MEDICINE_ID = sdo.ExpMestMedicineId;
                                    existing.EXP_MEST_MATERIAL_ID = sdo.ExpMestMaterialId;
                                    existing.TDL_TREATMENT_ID = sdo.TreatmentId;
                                    existing.USE_TIME = sdo.UseTime; 
                                    existing.AMOUNT = sdo.Amount;
                                    existing.MEDICATION_SESSION = sdo.MedicationSession;

                                    if (!this.hisExpMedimateUsedUpdate.Update(existing))
                                    {
                                        throw new Exception("Cap nhat HIS_EXP_MEDIMATE_USED that bai." + LogUtil.TraceData("sdo", sdo));
                                    }
                                    resultList.Add(existing);
                                }
                            }
                        }

                        if (IsNotNullOrEmpty(createList))
                        {
                            foreach (var sdo in createList)
                            {
                                HIS_EXP_MEDIMATE_USED newData = new HIS_EXP_MEDIMATE_USED();
                                newData.EXP_MEST_MEDICINE_ID = sdo.ExpMestMedicineId;
                                newData.EXP_MEST_MATERIAL_ID = sdo.ExpMestMaterialId;
                                newData.TDL_TREATMENT_ID = sdo.TreatmentId;
                                newData.USE_TIME = sdo.UseTime;
                                newData.AMOUNT = sdo.Amount;
                                newData.MEDICATION_SESSION = sdo.MedicationSession;

                                if (!this.hisExpMedimateUsedCreate.Create(newData))
                                {
                                    throw new Exception("Tao moi HIS_EXP_MEDIMATE_USED that bai." + LogUtil.TraceData("sdo", sdo));
                                }
                                resultList.Add(newData);
                            }
                        }

                        resultData = new HisExpMediMateUsedResultSDO();
                        resultData.HIS_EXP_MEDIMATE_USED = resultList;
                        result = true;
                    }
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

        private List<HIS_EXP_MEDIMATE_USED> GetExistingUseds(List<long> expMestMedicineIds, List<long> expMestMaterialIds)
        {
            List<HIS_EXP_MEDIMATE_USED> result = new List<HIS_EXP_MEDIMATE_USED>();
            try
            {
                if (IsNotNullOrEmpty(expMestMedicineIds))
                {
                    foreach (var id in expMestMedicineIds)
                    {
                        HisExpMedimateUsedFilterQuery filter = new HisExpMedimateUsedFilterQuery();
                        filter.EXP_MEST_MEDICINE_ID = id;
                        List<HIS_EXP_MEDIMATE_USED> useds = new HisExpMedimateUsedGet().Get(filter);
                        if (IsNotNullOrEmpty(useds))
                        {
                            result.AddRange(useds);
                        }
                    }
                }

                if (IsNotNullOrEmpty(expMestMaterialIds))
                {
                    foreach (var id in expMestMaterialIds)
                    {
                        HisExpMedimateUsedFilterQuery filter = new HisExpMedimateUsedFilterQuery();
                        filter.EXP_MEST_MATERIAL_ID = id;
                        List<HIS_EXP_MEDIMATE_USED> useds = new HisExpMedimateUsedGet().Get(filter);
                        if (IsNotNullOrEmpty(useds))
                        {
                            result.AddRange(useds);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        private bool ValidateAmount(List<HisExpMediMateUsedSDO> data, List<HIS_EXP_MEST_MEDICINE> expMestMedicines, List<HIS_EXP_MEST_MATERIAL> expMestMaterials, List<HIS_EXP_MEDIMATE_USED> existingUseds)
        {
            bool valid = true;
            try
            {
                if (IsNotNullOrEmpty(expMestMedicines))
                {
                    foreach (var medicine in expMestMedicines)
                    {
                        List<HisExpMediMateUsedSDO> sdosForMedicine = data.Where(o => o.ExpMestMedicineId == medicine.ID).ToList();
                        
                        List<HIS_EXP_MEDIMATE_USED> existingForMedicine = existingUseds != null ? existingUseds.Where(o => o.EXP_MEST_MEDICINE_ID == medicine.ID && o.IS_DELETE != 1).ToList() : new List<HIS_EXP_MEDIMATE_USED>();

                        List<long> updateIds = sdosForMedicine.Where(o => o.ExpMediMateUsedId > 0).Select(o => o.ExpMediMateUsedId).ToList();
                        existingForMedicine = existingForMedicine.Where(o => !updateIds.Contains(o.ID)).ToList();

                        decimal totalInputAmount = sdosForMedicine.Sum(o => o.Amount ?? 0);
                        decimal totalExistingAmount = existingForMedicine.Sum(o => o.AMOUNT ?? 0);
                        decimal totalAmount = totalInputAmount + totalExistingAmount;
                        decimal prescribedAmount = medicine.AMOUNT;

                        if (totalAmount > prescribedAmount)
                        {
                            MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMediMateUsed_SoLuongNguoiDungNhapChoCaSang, totalAmount.ToString(), prescribedAmount.ToString());
                            valid = false;
                            break;
                        }
                    }
                }

                if (valid && IsNotNullOrEmpty(expMestMaterials))
                {
                    foreach (var material in expMestMaterials)
                    {
                        List<HisExpMediMateUsedSDO> sdosForMaterial = data.Where(o => o.ExpMestMaterialId == material.ID).ToList();
                        
                        List<HIS_EXP_MEDIMATE_USED> existingForMaterial = existingUseds != null ? existingUseds.Where(o => o.EXP_MEST_MATERIAL_ID == material.ID && o.IS_DELETE != 1).ToList() : new List<HIS_EXP_MEDIMATE_USED>();

                        List<long> updateIds = sdosForMaterial.Where(o => o.ExpMediMateUsedId > 0).Select(o => o.ExpMediMateUsedId).ToList();
                        existingForMaterial = existingForMaterial.Where(o => !updateIds.Contains(o.ID)).ToList();

                        decimal totalInputAmount = sdosForMaterial.Sum(o => o.Amount ?? 0);
                        decimal totalExistingAmount = existingForMaterial.Sum(o => o.AMOUNT ?? 0);
                        decimal totalAmount = totalInputAmount + totalExistingAmount;
                        decimal prescribedAmount = material.AMOUNT;

                        if (totalAmount > prescribedAmount)
                        {
                            MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMediMateUsed_SoLuongNguoiDungNhapChoCaSang, totalAmount.ToString(), prescribedAmount.ToString());
                            valid = false;
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        private bool ValidateUseTime(List<HisExpMediMateUsedSDO> data, List<HIS_EXP_MEST_MEDICINE> expMestMedicines, List<HIS_EXP_MEST_MATERIAL> expMestMaterials, List<HIS_EXP_MEST> expMests)
        {
            bool valid = true;
            try
            {
                foreach (var sdo in data)
                {
                    if (!sdo.UseTime.HasValue)
                    {
                        continue;
                    }

                    //long? expTime = null;
                    long? instructionTime = null;
                    string expMestCode = "";

                    if (sdo.ExpMestMedicineId.HasValue && IsNotNullOrEmpty(expMestMedicines))
                    {
                        var medicine = expMestMedicines.FirstOrDefault(o => o.ID == sdo.ExpMestMedicineId.Value);
                        if (medicine != null)
                        {
                            //expTime = medicine.EXP_TIME;
                            if (medicine.EXP_MEST_ID.HasValue && IsNotNullOrEmpty(expMests))
                            {
                                var expMest = expMests.FirstOrDefault(o => o.ID == medicine.EXP_MEST_ID.Value);
                                if (expMest != null)
                                {
                                    instructionTime = expMest.TDL_INTRUCTION_TIME;
                                    expMestCode = expMest.EXP_MEST_CODE;
                                }
                            }
                        }
                    }
                    else if (sdo.ExpMestMaterialId.HasValue && IsNotNullOrEmpty(expMestMaterials))
                    {
                        var material = expMestMaterials.FirstOrDefault(o => o.ID == sdo.ExpMestMaterialId.Value);
                        if (material != null)
                        {
                            //expTime = material.EXP_TIME;
                            if (material.EXP_MEST_ID.HasValue && IsNotNullOrEmpty(expMests))
                            {
                                var expMest = expMests.FirstOrDefault(o => o.ID == material.EXP_MEST_ID.Value);
                                if (expMest != null)
                                {
                                    instructionTime = expMest.TDL_INTRUCTION_TIME;
                                    expMestCode = expMest.EXP_MEST_CODE;
                                }
                            }
                        }
                    }

                    if (instructionTime.HasValue && sdo.UseTime.Value < instructionTime.Value)
                    {
                        MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMediMateUsed_KhongDuocNhoHonThoiGianThucXuat, Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(sdo.UseTime.Value).ToString(), Inventec.Common.DateTime.Convert.TimeNumberToSystemDateTime(instructionTime.Value).ToString());
                        valid = false;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
            }
            return valid;
        }

        internal void RollbackData()
        {
            this.hisExpMedimateUsedCreate.RollbackData();
            this.hisExpMedimateUsedUpdate.RollbackData();
        }
    }
}
