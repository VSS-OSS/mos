using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisExpMest.Common.Update;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisMaterialBean;
using MOS.MANAGER.HisMedicineBean;
using MOS.MANAGER.HisMediStock;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisServiceReq;
using MOS.LibraryEventLog;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.Common.UpdatePresInApprove
{
    class HisExpMestUpdatePresInApprove : BusinessBase
    {
        internal HisExpMestUpdatePresInApprove()
            : base()
        {
        }

        internal HisExpMestUpdatePresInApprove(CommonParam paramUpdate)
            : base(paramUpdate)
        {
        }

        internal bool Run(UpdatePresInApproveSDO data, ref UpdatePresInApproveResultSDO resultData)
        {
            bool result = false;
            try
            {
                WorkPlaceSDO workPlace = null;
                HisExpMestCheck checker = new HisExpMestCheck(param);

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && IsNotNullOrEmpty(data.ExpMestIds);
                valid = valid && this.HasWorkPlaceInfo(data.WorkingRoomId, ref workPlace);

                if (!valid) return false;

                List<HIS_EXP_MEST> expMests = new List<HIS_EXP_MEST>();
                HIS_MEDI_STOCK mediStock = null;

                foreach (long expMestId in data.ExpMestIds)
                {
                    HIS_EXP_MEST raw = null;
                    valid = valid && checker.VerifyId(expMestId, ref raw);
                    if (!valid) return false;

                    if (mediStock == null)
                    {
                        valid = valid && this.IsValidMediStock(raw, ref mediStock);
                        valid = valid && this.IsAllowChangeAmount(mediStock);
                        if (!valid) return false;
                    }

                    valid = valid && this.IsValidStatus(raw);
                    if (!valid) return false;

                    expMests.Add(raw);
                }

                List<HIS_EXP_MEST_MEDICINE> allExpMedicines = new List<HIS_EXP_MEST_MEDICINE>();
                List<HIS_EXP_MEST_MATERIAL> allExpMaterials = new List<HIS_EXP_MEST_MATERIAL>();
                Dictionary<long, List<string>> serviceReqChanges = new Dictionary<long, List<string>>();
                List<string> sqls = new List<string>();
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();

                foreach (var expMest in expMests)
                {
                    var medicines = new HisExpMestMedicineGet().GetByExpMestId(expMest.ID);
                    var materials = new HisExpMestMaterialGet().GetByExpMestId(expMest.ID);
                    if (IsNotNullOrEmpty(medicines)) allExpMedicines.AddRange(medicines);
                    if (IsNotNullOrEmpty(materials)) allExpMaterials.AddRange(materials);
                }

                if (IsNotNullOrEmpty(data.MedicineUpdates))
                {
                    if (!this.ProcessMedicineUpdates(data.MedicineUpdates, allExpMedicines, mediStock, ref serviceReqChanges, ref sqls, ref sqlParams))
                    {
                        return false;
                    }
                }
                if (IsNotNullOrEmpty(data.MaterialUpdates))
                {
                    if (!this.ProcessMaterialUpdates(data.MaterialUpdates, allExpMaterials, mediStock, ref serviceReqChanges, ref sqls, ref sqlParams))
                    {
                        return false;
                    }
                }

                if (IsNotNullOrEmpty(data.DeleteMedicineIds))
                {
                    if (!this.ProcessDeleteMedicines(data.DeleteMedicineIds, allExpMedicines, ref sqls, ref sqlParams))
                    {
                        return false;
                    }
                }
                if (IsNotNullOrEmpty(data.DeleteMaterialIds))
                {
                    if (!this.ProcessDeleteMaterials(data.DeleteMaterialIds, allExpMaterials, ref sqls, ref sqlParams))
                    {
                        return false;
                    }
                }

                if (IsNotNullOrEmpty(data.DeleteServiceReqIds))
                {
                    if (!this.ProcessDeleteServiceReqs(data.DeleteServiceReqIds, ref sqls, ref sqlParams))
                    {
                        return false;
                    }
                }

                if (IsNotNullOrEmpty(sqls))
                {
                    LogSystem.Info("UpdatePresInApprove SQL count: " + sqls.Count);
                    for (int i = 0; i < sqls.Count; i++)
                    {
                        LogSystem.Info(string.Format("SQL[{0}]: {1}", i, sqls[i]));
                    }
                    if (!DAOWorker.SqlDAO.Execute(sqls, sqlParams))
                    {
                        throw new Exception("Thuc thi sql that bai");
                    }
                }

                if (serviceReqChanges.Count > 0)
                {
                    foreach (var expMest in expMests)
                    {
                        this.WriteEventLog(expMest, serviceReqChanges);
                    }
                }

                resultData = new UpdatePresInApproveResultSDO();
                resultData.ExpMests = expMests;
                resultData.ExpMedicines = new List<HIS_EXP_MEST_MEDICINE>();
                resultData.ExpMaterials = new List<HIS_EXP_MEST_MATERIAL>();
                resultData.SereServs = new List<HIS_SERE_SERV>();

                foreach (var expMest in expMests)
                {
                    var medicines = new HisExpMestMedicineGet().GetByExpMestId(expMest.ID);
                    var materials = new HisExpMestMaterialGet().GetByExpMestId(expMest.ID);
                    if (IsNotNullOrEmpty(medicines)) resultData.ExpMedicines.AddRange(medicines);
                    if (IsNotNullOrEmpty(materials)) resultData.ExpMaterials.AddRange(materials);
                }

                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }

            return result;
        }

        private void WriteEventLog(HIS_EXP_MEST expMest, Dictionary<long, List<string>> serviceReqChanges)
        {
            try
            {
                List<long> serviceReqIds = serviceReqChanges.Keys.ToList();
                Dictionary<long, string> serviceReqCodes = new Dictionary<long, string>();

                foreach (long serviceReqId in serviceReqIds)
                {
                    HIS_SERVICE_REQ serviceReq = new HisServiceReqGet().GetById(serviceReqId);
                    if (serviceReq != null)
                    {
                        serviceReqCodes[serviceReqId] = serviceReq.SERVICE_REQ_CODE;
                    }
                }

                List<string> logParts = new List<string>();
                foreach (var kvp in serviceReqChanges)
                {
                    long serviceReqId = kvp.Key;
                    List<string> changes = kvp.Value;

                    if (!IsNotNullOrEmpty(changes)) continue;

                    string serviceReqCode = serviceReqCodes.ContainsKey(serviceReqId) ? serviceReqCodes[serviceReqId] : "";
                    string changeDetails = string.Join(". ", changes);

                    logParts.Add(string.Format("Ma y lenh: {0}. {1}", serviceReqCode, changeDetails));
                }

                if (IsNotNullOrEmpty(logParts))
                {
                    string logContent = string.Format("Sua chi tiet phieu tong hop {0}. {1}",
                        expMest.EXP_MEST_CODE,
                        string.Join(". ", logParts));
                    new EventLogGenerator(EventLog.Enum.HisExpMest_SuaChiTietPhieuTongHop, expMest.EXP_MEST_CODE, logContent).Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        private bool IsValidMediStock(HIS_EXP_MEST raw, ref HIS_MEDI_STOCK mediStock)
        {
            try
            {
                mediStock = new HisMediStockGet().GetById(raw.MEDI_STOCK_ID);
                if (mediStock == null)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.DuLieuKhongTonTaiTrongCauHinh);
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

        private bool IsAllowChangeAmount(HIS_MEDI_STOCK mediStock)
        {
            try
            {
                if (mediStock.IS_CHANGE_AMOUNT_APPROVE == MOS.UTILITY.Constant.IS_TRUE)
                {
                    return true;
                }
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_KhoXuatKhongDuocPhepSuaSoLuong);
                return false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool IsValidStatus(HIS_EXP_MEST raw)
        {
            try
            {
                if (raw.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_PhieuDaDuyetKhongDuocPhepSuaSoLuong);
                    return false;
                }

                if (raw.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_PhieuDaThucXuatKhongDuocPhepSuaSoLuong);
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

        private string GetMedicineTypeName(long? medicineTypeId)
        {
            if (!medicineTypeId.HasValue) return "";
            var medicineType = HisMedicineTypeCFG.DATA.FirstOrDefault(o => o.ID == medicineTypeId.Value);
            return medicineType != null ? medicineType.MEDICINE_TYPE_NAME : "";
        }

        private string GetMaterialTypeName(long? materialTypeId)
        {
            if (!materialTypeId.HasValue) return "";
            var materialType = HisMaterialTypeCFG.DATA.FirstOrDefault(o => o.ID == materialTypeId.Value);
            return materialType != null ? materialType.MATERIAL_TYPE_NAME : "";
        }

        private string GetServiceReqCode(long? serviceReqId)
        {
            if (!serviceReqId.HasValue || serviceReqId.Value <= 0) return "";
            HIS_SERVICE_REQ serviceReq = new HisServiceReqGet().GetById(serviceReqId.Value);
            return serviceReq != null ? serviceReq.SERVICE_REQ_CODE : "";
        }

        private bool ProcessMedicineUpdates(List<ExpMestMedicineUpdateSDO> medicineUpdates, List<HIS_EXP_MEST_MEDICINE> expMedicines, HIS_MEDI_STOCK mediStock, ref Dictionary<long, List<string>> serviceReqChanges, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                string modifier = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                long modifyTime = Inventec.Common.DateTime.Get.Now().Value;

                // Tong hop SUM(AmountAdd > 0) theo loai thuoc de check ton kho (chi tinh phan tang)
                Dictionary<long, decimal> totalAddByType = new Dictionary<long, decimal>();
                Dictionary<long, string> typeNames = new Dictionary<long, string>();
                foreach (var update in medicineUpdates)
                {
                    if (update.AmountAdd <= 0) continue;
                    var expMedicine = expMedicines.FirstOrDefault(o => o.ID == update.ExpMestMedicineId);
                    if (expMedicine == null) continue;
                    long typeId = expMedicine.TDL_MEDICINE_TYPE_ID ?? 0;
                    if (typeId <= 0) continue;
                    if (!totalAddByType.ContainsKey(typeId))
                    {
                        totalAddByType[typeId] = 0;
                        typeNames[typeId] = this.GetMedicineTypeName(expMedicine.TDL_MEDICINE_TYPE_ID);
                    }
                    totalAddByType[typeId] += update.AmountAdd;
                }

                // Check ton kho theo tong hop
                foreach (var kvp in totalAddByType)
                {
                    if (kvp.Value > 0)
                    {
                        if (!this.CheckAvailableAmount(kvp.Key, kvp.Value, mediStock.ID, true))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_ThuocVatTuVuotQuaSoLuongKhaDung, typeNames[kvp.Key]);
                            return false;
                        }
                    }
                }

                // Track cac ban ghi da xu ly de tranh xu ly trung khi giam tran sang sibling
                HashSet<long> processedMedicineIds = new HashSet<long>();

                foreach (var update in medicineUpdates)
                {
                    if (update.AmountAdd == 0) continue;
                    if (processedMedicineIds.Contains(update.ExpMestMedicineId)) continue;

                    var expMedicine = expMedicines.FirstOrDefault(o => o.ID == update.ExpMestMedicineId);
                    if (expMedicine == null)
                    {
                        LogSystem.Warn("Khong tim thay exp_mest_medicine voi id: " + update.ExpMestMedicineId);
                        continue;
                    }

                    string medicineTypeName = this.GetMedicineTypeName(expMedicine.TDL_MEDICINE_TYPE_ID);

                    // Check hoa don thanh toan
                    if (this.HasPaidBill(update.ExpMestMedicineId, true))
                    {
                        string serviceReqCode = this.GetServiceReqCode(expMedicine.TDL_SERVICE_REQ_ID);
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_ThuocVatTuDaTonTaiHoaDonThanhToanKhongDuocPhepSuaSoLuong, medicineTypeName, serviceReqCode);
                        return false;
                    }

                    if (update.AmountAdd > 0)
                    {
                        // TANG: chi xu ly ban ghi duoc target
                        decimal oldAmount = expMedicine.AMOUNT;
                        decimal newAmount = expMedicine.AMOUNT + update.AmountAdd;

                        sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_EXP_MEST_MEDICINE SET AMOUNT = {0}, MODIFIER = '{1}', MODIFY_TIME = {2} WHERE ID = {3}",
                            newAmount, modifier, modifyTime, update.ExpMestMedicineId));
                        sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_SERE_SERV SET AMOUNT = {0}, MODIFIER = '{1}', MODIFY_TIME = {2} WHERE EXP_MEST_MEDICINE_ID = {3} AND NVL(IS_DELETE, 0) <> 1",
                            newAmount, modifier, modifyTime, update.ExpMestMedicineId));

                        if (!this.AllocateMoreMedicineBeans(expMedicine.TDL_MEDICINE_TYPE_ID ?? 0, update.AmountAdd, mediStock.ID, update.ExpMestMedicineId, modifier, modifyTime, ref sqls, ref sqlParams))
                        {
                            return false;
                        }

                        processedMedicineIds.Add(update.ExpMestMedicineId);

                        long serviceReqId = expMedicine.TDL_SERVICE_REQ_ID ?? 0;
                        if (serviceReqId > 0)
                        {
                            sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_SERVICE_REQ SET MODIFIER = '{0}', MODIFY_TIME = {1} WHERE ID = {2}", modifier, modifyTime, serviceReqId));
                            if (!serviceReqChanges.ContainsKey(serviceReqId))
                                serviceReqChanges[serviceReqId] = new List<string>();
                            serviceReqChanges[serviceReqId].Add(string.Format("Ten thuoc: {0}, so luong: {1} => {2}", medicineTypeName, oldAmount, newAmount));
                        }
                    }
                    else
                    {
                        // GIAM: phan bo giam qua cac ban ghi cung loai thuoc (khac lo) trong cung phieu xuat
                        decimal totalToReduce = Math.Abs(update.AmountAdd);

                        var siblings = expMedicines.Where(o =>
                            o.TDL_MEDICINE_TYPE_ID == expMedicine.TDL_MEDICINE_TYPE_ID
                            && o.EXP_MEST_ID == expMedicine.EXP_MEST_ID
                            && (o.IS_DELETE == null || o.IS_DELETE != 1)
                            && !processedMedicineIds.Contains(o.ID))
                            .OrderBy(o => o.AMOUNT).ToList();

                        decimal totalOldAmount = siblings.Sum(o => o.AMOUNT);
                        decimal totalNewAmount = totalOldAmount - totalToReduce;
                        decimal remaining = totalToReduce;

                        foreach (var sib in siblings)
                        {
                            if (remaining <= 0) break;

                            decimal sibReduction = Math.Min(sib.AMOUNT, remaining);
                            decimal sibNewAmount = sib.AMOUNT - sibReduction;

                            // Update AMOUNT (khong set IS_DELETE de tranh trigger bao loi)
                            sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_EXP_MEST_MEDICINE SET AMOUNT = {0}, MODIFIER = '{1}', MODIFY_TIME = {2} WHERE ID = {3}",
                                sibNewAmount, modifier, modifyTime, sib.ID));
                            sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_SERE_SERV SET AMOUNT = {0}, MODIFIER = '{1}', MODIFY_TIME = {2} WHERE EXP_MEST_MEDICINE_ID = {3} AND NVL(IS_DELETE, 0) <> 1",
                                sibNewAmount, modifier, modifyTime, sib.ID));

                            if (!this.ReleaseExcessMedicineBeans(sib.ID, sibReduction, modifier, modifyTime, ref sqls, ref sqlParams))
                                return false;

                            processedMedicineIds.Add(sib.ID);
                            remaining -= sibReduction;
                        }

                        // Log thay doi
                        long serviceReqId = expMedicine.TDL_SERVICE_REQ_ID ?? 0;
                        if (serviceReqId > 0)
                        {
                            sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_SERVICE_REQ SET MODIFIER = '{0}', MODIFY_TIME = {1} WHERE ID = {2}", modifier, modifyTime, serviceReqId));
                            if (!serviceReqChanges.ContainsKey(serviceReqId))
                                serviceReqChanges[serviceReqId] = new List<string>();
                            serviceReqChanges[serviceReqId].Add(string.Format("Ten thuoc: {0}, so luong: {1} => {2}", medicineTypeName, totalOldAmount, totalNewAmount));
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool ProcessMaterialUpdates(List<ExpMestMaterialUpdateSDO> materialUpdates, List<HIS_EXP_MEST_MATERIAL> expMaterials, HIS_MEDI_STOCK mediStock, ref Dictionary<long, List<string>> serviceReqChanges, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                string modifier = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                long modifyTime = Inventec.Common.DateTime.Get.Now().Value;

                // Tong hop SUM(AmountAdd > 0) theo loai vat tu de check ton kho (chi tinh phan tang)
                Dictionary<long, decimal> totalAddByType = new Dictionary<long, decimal>();
                Dictionary<long, string> typeNames = new Dictionary<long, string>();
                foreach (var update in materialUpdates)
                {
                    if (update.AmountAdd <= 0) continue;
                    var expMaterial = expMaterials.FirstOrDefault(o => o.ID == update.ExpMestMaterialId);
                    if (expMaterial == null) continue;
                    long typeId = expMaterial.TDL_MATERIAL_TYPE_ID ?? 0;
                    if (typeId <= 0) continue;
                    if (!totalAddByType.ContainsKey(typeId))
                    {
                        totalAddByType[typeId] = 0;
                        typeNames[typeId] = this.GetMaterialTypeName(expMaterial.TDL_MATERIAL_TYPE_ID);
                    }
                    totalAddByType[typeId] += update.AmountAdd;
                }

                // Check ton kho theo tong hop
                foreach (var kvp in totalAddByType)
                {
                    if (kvp.Value > 0)
                    {
                        if (!this.CheckAvailableAmount(kvp.Key, kvp.Value, mediStock.ID, false))
                        {
                            MOS.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_ThuocVatTuVuotQuaSoLuongKhaDung, typeNames[kvp.Key]);
                            return false;
                        }
                    }
                }

                // Track cac ban ghi da xu ly de tranh xu ly trung khi giam tran sang sibling
                HashSet<long> processedMaterialIds = new HashSet<long>();

                foreach (var update in materialUpdates)
                {
                    if (update.AmountAdd == 0) continue;
                    if (processedMaterialIds.Contains(update.ExpMestMaterialId)) continue;

                    var expMaterial = expMaterials.FirstOrDefault(o => o.ID == update.ExpMestMaterialId);
                    if (expMaterial == null)
                    {
                        LogSystem.Warn("Khong tim thay exp_mest_material voi id: " + update.ExpMestMaterialId);
                        continue;
                    }

                    string materialTypeName = this.GetMaterialTypeName(expMaterial.TDL_MATERIAL_TYPE_ID);

                    // Check hoa don thanh toan
                    if (this.HasPaidBill(update.ExpMestMaterialId, false))
                    {
                        string serviceReqCode = this.GetServiceReqCode(expMaterial.TDL_SERVICE_REQ_ID);
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisExpMest_ThuocVatTuDaTonTaiHoaDonThanhToanKhongDuocPhepSuaSoLuong, materialTypeName, serviceReqCode);
                        return false;
                    }

                    if (update.AmountAdd > 0)
                    {
                        // TANG: chi xu ly ban ghi duoc target
                        decimal oldAmount = expMaterial.AMOUNT;
                        decimal newAmount = expMaterial.AMOUNT + update.AmountAdd;

                        sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_EXP_MEST_MATERIAL SET AMOUNT = {0}, MODIFIER = '{1}', MODIFY_TIME = {2} WHERE ID = {3}",
                            newAmount, modifier, modifyTime, update.ExpMestMaterialId));
                        sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_SERE_SERV SET AMOUNT = {0}, MODIFIER = '{1}', MODIFY_TIME = {2} WHERE EXP_MEST_MATERIAL_ID = {3} AND NVL(IS_DELETE, 0) <> 1",
                            newAmount, modifier, modifyTime, update.ExpMestMaterialId));

                        if (!this.AllocateMoreMaterialBeans(expMaterial.TDL_MATERIAL_TYPE_ID ?? 0, update.AmountAdd, mediStock.ID, update.ExpMestMaterialId, modifier, modifyTime, ref sqls, ref sqlParams))
                        {
                            return false;
                        }

                        processedMaterialIds.Add(update.ExpMestMaterialId);

                        long serviceReqId = expMaterial.TDL_SERVICE_REQ_ID ?? 0;
                        if (serviceReqId > 0)
                        {
                            sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_SERVICE_REQ SET MODIFIER = '{0}', MODIFY_TIME = {1} WHERE ID = {2}", modifier, modifyTime, serviceReqId));
                            if (!serviceReqChanges.ContainsKey(serviceReqId))
                                serviceReqChanges[serviceReqId] = new List<string>();
                            serviceReqChanges[serviceReqId].Add(string.Format("Ten vat tu: {0}, so luong: {1} => {2}", materialTypeName, oldAmount, newAmount));
                        }
                    }
                    else
                    {
                        // GIAM: phan bo giam qua cac ban ghi cung loai vat tu (khac lo) trong cung phieu xuat
                        decimal totalToReduce = Math.Abs(update.AmountAdd);

                        var siblings = expMaterials.Where(o =>
                            o.TDL_MATERIAL_TYPE_ID == expMaterial.TDL_MATERIAL_TYPE_ID
                            && o.EXP_MEST_ID == expMaterial.EXP_MEST_ID
                            && (o.IS_DELETE == null || o.IS_DELETE != 1)
                            && !processedMaterialIds.Contains(o.ID))
                            .OrderBy(o => o.AMOUNT).ToList();

                        decimal totalOldAmount = siblings.Sum(o => o.AMOUNT);
                        decimal totalNewAmount = totalOldAmount - totalToReduce;
                        decimal remaining = totalToReduce;

                        foreach (var sib in siblings)
                        {
                            if (remaining <= 0) break;

                            decimal sibReduction = Math.Min(sib.AMOUNT, remaining);
                            decimal sibNewAmount = sib.AMOUNT - sibReduction;

                            // Update AMOUNT (khong set IS_DELETE de tranh trigger bao loi)
                            sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_EXP_MEST_MATERIAL SET AMOUNT = {0}, MODIFIER = '{1}', MODIFY_TIME = {2} WHERE ID = {3}",
                                sibNewAmount, modifier, modifyTime, sib.ID));
                            sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_SERE_SERV SET AMOUNT = {0}, MODIFIER = '{1}', MODIFY_TIME = {2} WHERE EXP_MEST_MATERIAL_ID = {3} AND NVL(IS_DELETE, 0) <> 1",
                                sibNewAmount, modifier, modifyTime, sib.ID));

                            if (!this.ReleaseExcessMaterialBeans(sib.ID, sibReduction, modifier, modifyTime, ref sqls, ref sqlParams))
                                return false;

                            processedMaterialIds.Add(sib.ID);
                            remaining -= sibReduction;
                        }

                        // Log thay doi
                        long serviceReqId = expMaterial.TDL_SERVICE_REQ_ID ?? 0;
                        if (serviceReqId > 0)
                        {
                            sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_SERVICE_REQ SET MODIFIER = '{0}', MODIFY_TIME = {1} WHERE ID = {2}", modifier, modifyTime, serviceReqId));
                            if (!serviceReqChanges.ContainsKey(serviceReqId))
                                serviceReqChanges[serviceReqId] = new List<string>();
                            serviceReqChanges[serviceReqId].Add(string.Format("Ten vat tu: {0}, so luong: {1} => {2}", materialTypeName, totalOldAmount, totalNewAmount));
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool ProcessDeleteMedicines(List<long> deleteMedicineIds, List<HIS_EXP_MEST_MEDICINE> expMedicines, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                long modifyTime = Inventec.Common.DateTime.Get.Now().Value;
                string modifier = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();

                // Thu thap tat ca ID can xoa, bao gom ca cac ban ghi cung loai thuoc nhung khac lo (khac MEDICINE_ID)
                List<long> allDeleteIds = new List<long>();
                foreach (var id in deleteMedicineIds)
                {
                    var expMedicine = expMedicines.FirstOrDefault(o => o.ID == id);
                    if (expMedicine == null) continue;

                    // Tim tat ca EXP_MEST_MEDICINE cung loai thuoc (TDL_MEDICINE_TYPE_ID), cung phieu xuat (EXP_MEST_ID)
                    var siblings = expMedicines.Where(o =>
                        o.TDL_MEDICINE_TYPE_ID == expMedicine.TDL_MEDICINE_TYPE_ID
                        && o.EXP_MEST_ID == expMedicine.EXP_MEST_ID
                        && (o.IS_DELETE == null || o.IS_DELETE != 1)
                        && !allDeleteIds.Contains(o.ID)).ToList();

                    if (IsNotNullOrEmpty(siblings))
                    {
                        allDeleteIds.AddRange(siblings.Select(o => o.ID));
                    }
                }

                foreach (var id in allDeleteIds)
                {
                    sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_SERE_SERV SET IS_DELETE = 1, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE EXP_MEST_MEDICINE_ID = {2} AND IS_DELETE <> 1",
                        modifier, modifyTime, id));
                    sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_MEDICINE_BEAN SET EXP_MEST_MEDICINE_ID = NULL, IS_ACTIVE = 1, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE EXP_MEST_MEDICINE_ID = {2}",
                        modifier, modifyTime, id));
                    sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_EXP_MEST_MEDICINE SET IS_DELETE = 1, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE ID = {2}",
                        modifier, modifyTime, id));
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool ProcessDeleteMaterials(List<long> deleteMaterialIds, List<HIS_EXP_MEST_MATERIAL> expMaterials, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                long modifyTime = Inventec.Common.DateTime.Get.Now().Value;
                string modifier = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();

                // Thu thap tat ca ID can xoa, bao gom ca cac ban ghi cung loai vat tu nhung khac lo (khac MATERIAL_ID)
                List<long> allDeleteIds = new List<long>();
                foreach (var id in deleteMaterialIds)
                {
                    var expMaterial = expMaterials.FirstOrDefault(o => o.ID == id);
                    if (expMaterial == null) continue;

                    var siblings = expMaterials.Where(o =>
                        o.TDL_MATERIAL_TYPE_ID == expMaterial.TDL_MATERIAL_TYPE_ID
                        && o.EXP_MEST_ID == expMaterial.EXP_MEST_ID
                        && (o.IS_DELETE == null || o.IS_DELETE != 1)
                        && !allDeleteIds.Contains(o.ID)).ToList();

                    if (IsNotNullOrEmpty(siblings))
                    {
                        allDeleteIds.AddRange(siblings.Select(o => o.ID));
                    }
                }

                foreach (var id in allDeleteIds)
                {
                    sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_SERE_SERV SET IS_DELETE = 1, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE EXP_MEST_MATERIAL_ID = {2} AND IS_DELETE <> 1",
                        modifier, modifyTime, id));
                    sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_MATERIAL_BEAN SET EXP_MEST_MATERIAL_ID = NULL, IS_ACTIVE = 1, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE EXP_MEST_MATERIAL_ID = {2}",
                        modifier, modifyTime, id));
                    sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_EXP_MEST_MATERIAL SET IS_DELETE = 1, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE ID = {2}",
                        modifier, modifyTime, id));
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool ProcessDeleteServiceReqs(List<long> deleteServiceReqIds, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                long modifyTime = Inventec.Common.DateTime.Get.Now().Value;
                string modifier = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();

                foreach (var serviceReqId in deleteServiceReqIds)
                {
                    sqls.Add(this.BuildBoundSql(sqlParams, "DELETE FROM HIS_SERVICE_REQ_METY WHERE SERVICE_REQ_ID = {0}", serviceReqId));
                    sqls.Add(this.BuildBoundSql(sqlParams, "DELETE FROM HIS_SERVICE_REQ_MATY WHERE SERVICE_REQ_ID = {0}", serviceReqId));

                    // Tra lai bean thuoc ve kho truoc khi xoa exp_mest_medicine (tranh loi FK va dam bao so luong kha dung dung)
                    sqls.Add(this.BuildBoundSql(sqlParams, @"UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 1, EXP_MEST_MEDICINE_ID = NULL, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE EXP_MEST_MEDICINE_ID IN (SELECT emm.ID FROM HIS_EXP_MEST_MEDICINE emm JOIN HIS_EXP_MEST em ON em.ID = emm.EXP_MEST_ID WHERE em.PRESCRIPTION_ID = {2} AND NVL(emm.IS_DELETE, 0) <> 1)",
                        modifier, modifyTime, serviceReqId));

                    // Xoa sere_serv lien quan den thuoc
                    sqls.Add(this.BuildBoundSql(sqlParams, @"UPDATE HIS_SERE_SERV SET IS_DELETE = 1, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE EXP_MEST_MEDICINE_ID IN (SELECT emm.ID FROM HIS_EXP_MEST_MEDICINE emm JOIN HIS_EXP_MEST em ON em.ID = emm.EXP_MEST_ID WHERE em.PRESCRIPTION_ID = {2} AND NVL(emm.IS_DELETE, 0) <> 1) AND NVL(IS_DELETE, 0) <> 1",
                        modifier, modifyTime, serviceReqId));

                    // Xoa exp_mest_medicine
                    sqls.Add(this.BuildBoundSql(sqlParams, @"UPDATE HIS_EXP_MEST_MEDICINE SET IS_DELETE = 1, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE EXP_MEST_ID IN (SELECT ID FROM HIS_EXP_MEST WHERE PRESCRIPTION_ID = {2}) AND NVL(IS_DELETE, 0) <> 1",
                        modifier, modifyTime, serviceReqId));

                    // Tra lai bean vat tu ve kho truoc khi xoa exp_mest_material (tranh loi FK va dam bao so luong kha dung dung)
                    sqls.Add(this.BuildBoundSql(sqlParams, @"UPDATE HIS_MATERIAL_BEAN SET IS_ACTIVE = 1, EXP_MEST_MATERIAL_ID = NULL, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE EXP_MEST_MATERIAL_ID IN (SELECT emm.ID FROM HIS_EXP_MEST_MATERIAL emm JOIN HIS_EXP_MEST em ON em.ID = emm.EXP_MEST_ID WHERE em.PRESCRIPTION_ID = {2} AND NVL(emm.IS_DELETE, 0) <> 1)",
                        modifier, modifyTime, serviceReqId));

                    // Xoa sere_serv lien quan den vat tu
                    sqls.Add(this.BuildBoundSql(sqlParams, @"UPDATE HIS_SERE_SERV SET IS_DELETE = 1, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE EXP_MEST_MATERIAL_ID IN (SELECT emm.ID FROM HIS_EXP_MEST_MATERIAL emm JOIN HIS_EXP_MEST em ON em.ID = emm.EXP_MEST_ID WHERE em.PRESCRIPTION_ID = {2} AND NVL(emm.IS_DELETE, 0) <> 1) AND NVL(IS_DELETE, 0) <> 1",
                        modifier, modifyTime, serviceReqId));

                    // Xoa exp_mest_material
                    sqls.Add(this.BuildBoundSql(sqlParams, @"UPDATE HIS_EXP_MEST_MATERIAL SET IS_DELETE = 1, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE EXP_MEST_ID IN (SELECT ID FROM HIS_EXP_MEST WHERE PRESCRIPTION_ID = {2}) AND NVL(IS_DELETE, 0) <> 1",
                        modifier, modifyTime, serviceReqId));

                    sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_EXP_MEST SET IS_DELETE = 1, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE PRESCRIPTION_ID = {2}",
                        modifier, modifyTime, serviceReqId));
                    sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_SERVICE_REQ SET IS_DELETE = 1, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE ID = {2}",
                        modifier, modifyTime, serviceReqId));
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        /// <summary>
        /// Doi khuon {n} / '{n}' thanh :khoa bind. Moi vi tri xuat hien deu them mot khoa moi theo thu tu xuat hien
        /// trong text (DAO bind theo thu tu them vao Dictionary).
        /// </summary>
        private string BuildBoundSql(Dictionary<string, object> sqlParams, string template, params object[] args)
        {
            return System.Text.RegularExpressions.Regex.Replace(template, @"'\{(\d+)\}'|\{(\d+)\}", m =>
            {
                int idx = int.Parse(m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value);
                return ":" + SqlBind.AddP(sqlParams, args[idx]);
            });
        }

        private bool HasPaidBill(long expMestItemId, bool isMedicine)
        {
            try
            {
                string column = isMedicine ? "EXP_MEST_MEDICINE_ID" : "EXP_MEST_MATERIAL_ID";
                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                //column la hang cua ma nguon (khong phai du lieu request) nen noi suy ten cot; gia tri bind
                string sql = string.Format(@"SELECT COUNT(1) FROM HIS_SERE_SERV_BILL ssb
                    JOIN HIS_SERE_SERV ss ON ss.ID = ssb.SERE_SERV_ID
                    WHERE ss.{0} = :" + SqlBind.AddP(sqlParams, expMestItemId) + " AND NVL(ss.IS_DELETE, 0) <> 1 AND NVL(ssb.IS_DELETE, 0) <> 1", column);

                int count = DAOWorker.SqlDAO.GetSqlSingle<int>(sql, sqlParams);
                return count > 0;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool AllocateMoreMedicineBeans(long medicineTypeId, decimal amountToAllocate, long mediStockId, long expMestMedicineId, string modifier, long modifyTime, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                HisMedicineBeanFilterQuery filter = new HisMedicineBeanFilterQuery();
                filter.MEDI_STOCK_ID = mediStockId;
                filter.IS_ACTIVE = MOS.UTILITY.Constant.IS_TRUE;
                filter.HAS_EXP_MEST_MEDICINE_ID = false;
                filter.MEDICINE_TYPE_IDs = new List<long> { medicineTypeId };
                List<HIS_MEDICINE_BEAN> availableBeans = new HisMedicineBeanGet().Get(filter);

                if (!IsNotNullOrEmpty(availableBeans))
                {
                    LogSystem.Warn("Khong co medicine bean kha dung de cap phat them");
                    return false;
                }

                if (HisMediStockCFG.EXPORT_OPTION == (int)HisMediStockCFG.ExportOption.IMP_TIME)
                {
                    availableBeans = availableBeans
                        .OrderBy(o => o.TDL_MEDICINE_IMP_TIME)
                        .ThenBy(o => o.TDL_MEDICINE_EXPIRED_DATE.HasValue)
                        .ThenBy(o => o.TDL_MEDICINE_EXPIRED_DATE)
                        .ThenBy(o => o.AMOUNT).ToList();
                }
                else
                {
                    availableBeans = availableBeans
                        .OrderBy(o => o.TDL_MEDICINE_EXPIRED_DATE.HasValue)
                        .ThenBy(o => o.TDL_MEDICINE_EXPIRED_DATE)
                        .ThenBy(o => o.TDL_MEDICINE_IMP_TIME)
                        .ThenBy(o => o.AMOUNT).ToList();
                }

                decimal remaining = amountToAllocate;
                List<long> lockBeanIds = new List<long>();

                for (int i = 0; i < availableBeans.Count && remaining > 0; i++)
                {
                    var bean = availableBeans[i];

                    if (bean.AMOUNT <= remaining)
                    {
                        lockBeanIds.Add(bean.ID);
                        remaining -= bean.AMOUNT;
                    }
                    else
                    {
                        bean.DETACH_KEY = Guid.NewGuid().ToString();
                        bean.DETACH_AMOUNT = remaining;

                        var beanUpdate = new MOS.MANAGER.HisMedicineBean.Update.HisMedicineBeanUpdate(param);
                        if (!beanUpdate.UpdateListNoCheckLock(new List<HIS_MEDICINE_BEAN> { bean }))
                        {
                            LogSystem.Error("Split medicine bean that bai khi cap phat them");
                            return false;
                        }

                        HisMedicineBeanFilterQuery detachFilter = new HisMedicineBeanFilterQuery();
                        detachFilter.DETACH_KEYs = new List<string> { bean.DETACH_KEY };
                        var newBeans = new HisMedicineBeanGet().Get(detachFilter);

                        if (!IsNotNullOrEmpty(newBeans))
                        {
                            LogSystem.Error("Khong tim thay medicine bean sau khi split");
                            return false;
                        }

                        lockBeanIds.Add(newBeans[0].ID);
                        remaining = 0;
                    }
                }

                if (remaining > 0)
                {
                    LogSystem.Warn("Khong du medicine bean kha dung");
                    return false;
                }

                if (IsNotNullOrEmpty(lockBeanIds))
                {
                    sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 0, EXP_MEST_MEDICINE_ID = {0}, MODIFIER = '{1}', MODIFY_TIME = {2} WHERE ",
                        expMestMedicineId, modifier, modifyTime) + SqlBind.AddIn(sqlParams, "ID", lockBeanIds));
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool ReleaseExcessMedicineBeans(long expMestMedicineId, decimal amountToRelease, string modifier, long modifyTime, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                List<HIS_MEDICINE_BEAN> linkedBeans = new HisMedicineBeanGet().GetByExpMestMedicineIds(new List<long> { expMestMedicineId });

                if (!IsNotNullOrEmpty(linkedBeans))
                {
                    LogSystem.Warn("Khong co medicine bean lien ket voi exp_mest_medicine_id: " + expMestMedicineId);
                    return false;
                }

                linkedBeans = linkedBeans.OrderBy(o => o.AMOUNT).ToList();

                decimal remaining = amountToRelease;
                List<long> unlockBeanIds = new List<long>();

                for (int i = 0; i < linkedBeans.Count && remaining > 0; i++)
                {
                    var bean = linkedBeans[i];

                    if (bean.AMOUNT <= remaining)
                    {
                        unlockBeanIds.Add(bean.ID);
                        remaining -= bean.AMOUNT;
                    }
                    else
                    {
                        bean.DETACH_KEY = Guid.NewGuid().ToString();
                        bean.DETACH_AMOUNT = remaining;

                        var beanUpdate = new MOS.MANAGER.HisMedicineBean.Update.HisMedicineBeanUpdate(param);
                        if (!beanUpdate.UpdateListNoCheckLock(new List<HIS_MEDICINE_BEAN> { bean }))
                        {
                            LogSystem.Error("Split medicine bean that bai khi tra ve kho");
                            return false;
                        }

                        HisMedicineBeanFilterQuery detachFilter = new HisMedicineBeanFilterQuery();
                        detachFilter.DETACH_KEYs = new List<string> { bean.DETACH_KEY };
                        var newBeans = new HisMedicineBeanGet().Get(detachFilter);

                        if (!IsNotNullOrEmpty(newBeans))
                        {
                            LogSystem.Error("Khong tim thay medicine bean sau khi split");
                            return false;
                        }

                        unlockBeanIds.Add(newBeans[0].ID);
                        remaining = 0;
                    }
                }

                if (remaining > 0)
                {
                    LogSystem.Warn("Khong du medicine bean de tra ve");
                    return false;
                }

                if (IsNotNullOrEmpty(unlockBeanIds))
                {
                    sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_MEDICINE_BEAN SET IS_ACTIVE = 1, EXP_MEST_MEDICINE_ID = NULL, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE ",
                        modifier, modifyTime) + SqlBind.AddIn(sqlParams, "ID", unlockBeanIds));
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool AllocateMoreMaterialBeans(long materialTypeId, decimal amountToAllocate, long mediStockId, long expMestMaterialId, string modifier, long modifyTime, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                HisMaterialBeanFilterQuery filter = new HisMaterialBeanFilterQuery();
                filter.MEDI_STOCK_ID = mediStockId;
                filter.IS_ACTIVE = MOS.UTILITY.Constant.IS_TRUE;
                filter.HAS_EXP_MEST_MATERIAL_ID = false;
                filter.MATERIAL_TYPE_IDs = new List<long> { materialTypeId };
                List<HIS_MATERIAL_BEAN> availableBeans = new HisMaterialBeanGet().Get(filter);

                if (!IsNotNullOrEmpty(availableBeans))
                {
                    LogSystem.Warn("Khong co material bean kha dung de cap phat them");
                    return false;
                }

                availableBeans = availableBeans
                    .OrderBy(o => o.TDL_MATERIAL_EXPIRED_DATE.HasValue)
                    .ThenBy(o => o.TDL_MATERIAL_EXPIRED_DATE)
                    .ThenBy(o => o.TDL_MATERIAL_IMP_TIME)
                    .ThenBy(o => o.AMOUNT).ToList();

                decimal remaining = amountToAllocate;
                List<long> lockBeanIds = new List<long>();

                for (int i = 0; i < availableBeans.Count && remaining > 0; i++)
                {
                    var bean = availableBeans[i];

                    if (bean.AMOUNT <= remaining)
                    {
                        lockBeanIds.Add(bean.ID);
                        remaining -= bean.AMOUNT;
                    }
                    else
                    {
                        bean.DETACH_KEY = Guid.NewGuid().ToString();
                        bean.DETACH_AMOUNT = remaining;

                        var beanUpdate = new MOS.MANAGER.HisMaterialBean.Update.HisMaterialBeanUpdate(param);
                        if (!beanUpdate.UpdateListNoCheckLock(new List<HIS_MATERIAL_BEAN> { bean }))
                        {
                            LogSystem.Error("Split material bean that bai khi cap phat them");
                            return false;
                        }

                        HisMaterialBeanFilterQuery detachFilter = new HisMaterialBeanFilterQuery();
                        detachFilter.DETACH_KEYs = new List<string> { bean.DETACH_KEY };
                        var newBeans = new HisMaterialBeanGet().Get(detachFilter);

                        if (!IsNotNullOrEmpty(newBeans))
                        {
                            LogSystem.Error("Khong tim thay material bean sau khi split");
                            return false;
                        }

                        lockBeanIds.Add(newBeans[0].ID);
                        remaining = 0;
                    }
                }

                if (remaining > 0)
                {
                    LogSystem.Warn("Khong du material bean kha dung");
                    return false;
                }

                if (IsNotNullOrEmpty(lockBeanIds))
                {
                    sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_MATERIAL_BEAN SET IS_ACTIVE = 0, EXP_MEST_MATERIAL_ID = {0}, MODIFIER = '{1}', MODIFY_TIME = {2} WHERE ",
                        expMestMaterialId, modifier, modifyTime) + SqlBind.AddIn(sqlParams, "ID", lockBeanIds));
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool ReleaseExcessMaterialBeans(long expMestMaterialId, decimal amountToRelease, string modifier, long modifyTime, ref List<string> sqls, ref Dictionary<string, object> sqlParams)
        {
            try
            {
                List<HIS_MATERIAL_BEAN> linkedBeans = new HisMaterialBeanGet().GetByExpMestMaterialIds(new List<long> { expMestMaterialId });

                if (!IsNotNullOrEmpty(linkedBeans))
                {
                    LogSystem.Warn("Khong co material bean lien ket voi exp_mest_material_id: " + expMestMaterialId);
                    return false;
                }

                linkedBeans = linkedBeans.OrderBy(o => o.AMOUNT).ToList();

                decimal remaining = amountToRelease;
                List<long> unlockBeanIds = new List<long>();

                for (int i = 0; i < linkedBeans.Count && remaining > 0; i++)
                {
                    var bean = linkedBeans[i];

                    if (bean.AMOUNT <= remaining)
                    {
                        unlockBeanIds.Add(bean.ID);
                        remaining -= bean.AMOUNT;
                    }
                    else
                    {
                        bean.DETACH_KEY = Guid.NewGuid().ToString();
                        bean.DETACH_AMOUNT = remaining;

                        var beanUpdate = new MOS.MANAGER.HisMaterialBean.Update.HisMaterialBeanUpdate(param);
                        if (!beanUpdate.UpdateListNoCheckLock(new List<HIS_MATERIAL_BEAN> { bean }))
                        {
                            LogSystem.Error("Split material bean that bai khi tra ve kho");
                            return false;
                        }

                        HisMaterialBeanFilterQuery detachFilter = new HisMaterialBeanFilterQuery();
                        detachFilter.DETACH_KEYs = new List<string> { bean.DETACH_KEY };
                        var newBeans = new HisMaterialBeanGet().Get(detachFilter);

                        if (!IsNotNullOrEmpty(newBeans))
                        {
                            LogSystem.Error("Khong tim thay material bean sau khi split");
                            return false;
                        }

                        unlockBeanIds.Add(newBeans[0].ID);
                        remaining = 0;
                    }
                }

                if (remaining > 0)
                {
                    LogSystem.Warn("Khong du material bean de tra ve");
                    return false;
                }

                if (IsNotNullOrEmpty(unlockBeanIds))
                {
                    sqls.Add(this.BuildBoundSql(sqlParams, "UPDATE HIS_MATERIAL_BEAN SET IS_ACTIVE = 1, EXP_MEST_MATERIAL_ID = NULL, MODIFIER = '{0}', MODIFY_TIME = {1} WHERE ",
                        modifier, modifyTime) + SqlBind.AddIn(sqlParams, "ID", unlockBeanIds));
                }

                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }

        private bool CheckAvailableAmount(long typeId, decimal amountAdd, long mediStockId, bool isMedicine)
        {
            try
            {
                decimal availableAmount = 0;
                string tableName = isMedicine ? "HIS_MEDICINE_BEAN" : "HIS_MATERIAL_BEAN";
                string typeColumn = isMedicine ? "TDL_MEDICINE_TYPE_ID" : "TDL_MATERIAL_TYPE_ID";
                string expColumn = isMedicine ? "EXP_MEST_MEDICINE_ID" : "EXP_MEST_MATERIAL_ID";

                Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                //ten bang/cot la hang cua ma nguon nen noi suy; gia tri bind
                string sql = string.Format(@"SELECT NVL(SUM(AMOUNT), 0) FROM {0}
                    WHERE {1} = :" + SqlBind.AddP(sqlParams, typeId) + @"
                    AND MEDI_STOCK_ID = :" + SqlBind.AddP(sqlParams, mediStockId) + @"
                    AND IS_ACTIVE = 1
                    AND {2} IS NULL", tableName, typeColumn, expColumn);

                availableAmount = DAOWorker.SqlDAO.GetSqlSingle<decimal>(sql, sqlParams);

                return availableAmount >= amountAdd;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return false;
            }
        }
    }
}
