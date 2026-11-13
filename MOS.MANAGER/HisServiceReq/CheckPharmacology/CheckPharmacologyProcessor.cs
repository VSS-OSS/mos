using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisActiveIngredient;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisMedicineTypeAcin;
using MOS.MANAGER.HisPharmacology;
using MOS.MANAGER.HisServiceReqMety;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisServiceReq.CheckPharmacology
{
    /// <summary>
    /// Kiem tra trong cung mot don thuoc (bao gom ca thuoc da ke don trong ho so dieu tri)
    /// co ton tai tu 2 loai thuoc khac nhau thuoc cung mot nhom tieu duoc ly hay khong
    /// Ket qua: true = hop le (khong trung nhom tieu duoc ly), false = ton tai thuoc trung nhom tieu duoc ly
    /// </summary>
    class CheckPharmacologyProcessor : BusinessBase
    {
        internal CheckPharmacologyProcessor()
            : base()
        {
            this.Init();
        }

        internal CheckPharmacologyProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
        }

        public bool Run(HisServiceReqCheckPharmacologySDO data)
        {
            bool result = false;

            try
            {
                bool valid = true;
                CheckPharmacologyCheck checker = new CheckPharmacologyCheck(param);
                valid = valid && checker.VerifyRequireField(data);

                if (valid)
                {
                    //Danh sach loai thuoc trong don dang ke
                    List<long> lstMedicineTypeIdInPres = data.MedicineTypeIdS.Distinct().ToList();

                    //Lay danh sach loai thuoc thuoc ho so da ke don
                    List<long> lstMedicineTypeIdPrescribed = this.GetMedicineTypeIdPrescribed(data.TreatmentId.Value);

                    //Tap hop loai thuoc can kiem tra = thuoc trong don dang ke + thuoc da ke don trong ho so
                    List<long> lstMedicineTypeIdCheck = new List<long>();
                    lstMedicineTypeIdCheck.AddRange(lstMedicineTypeIdInPres);
                    if (IsNotNullOrEmpty(lstMedicineTypeIdPrescribed))
                    {
                        lstMedicineTypeIdCheck.AddRange(lstMedicineTypeIdPrescribed);
                    }
                    lstMedicineTypeIdCheck = lstMedicineTypeIdCheck.Distinct().ToList();

                    //Danh sach hoat chat cua cac loai thuoc can kiem tra
                    List<V_HIS_MEDICINE_TYPE_ACIN> lstMedicineTypeAcin = this.GetMedicineTypeAcin(lstMedicineTypeIdCheck);
                    if (!IsNotNullOrEmpty(lstMedicineTypeAcin))
                    {
                        //Khong co hoat chat -> khong co nhom tieu duoc ly de kiem tra
                        return true;
                    }

                    //Nhom tieu duoc ly khai bao tren hoat chat
                    Dictionary<long, long> acinPharmacologyIds = this.GetPharmacologyIdByActiveIngredient(lstMedicineTypeAcin.Select(o => o.ACTIVE_INGREDIENT_ID).Distinct().ToList());
                    if (acinPharmacologyIds == null || acinPharmacologyIds.Count == 0)
                    {
                        //Khong co hoat chat nao khai bao nhom tieu duoc ly
                        return true;
                    }

                    //Nhom cac loai thuoc theo nhom tieu duoc ly
                    Dictionary<long, List<long>> pharmacologyMedicineTypeIds = new Dictionary<long, List<long>>();
                    foreach (var medicineTypeAcin in lstMedicineTypeAcin)
                    {
                        if (!acinPharmacologyIds.ContainsKey(medicineTypeAcin.ACTIVE_INGREDIENT_ID))
                        {
                            continue;
                        }
                        long pharmacologyId = acinPharmacologyIds[medicineTypeAcin.ACTIVE_INGREDIENT_ID];
                        if (!pharmacologyMedicineTypeIds.ContainsKey(pharmacologyId))
                        {
                            pharmacologyMedicineTypeIds[pharmacologyId] = new List<long>();
                        }
                        if (!pharmacologyMedicineTypeIds[pharmacologyId].Contains(medicineTypeAcin.MEDICINE_TYPE_ID))
                        {
                            pharmacologyMedicineTypeIds[pharmacologyId].Add(medicineTypeAcin.MEDICINE_TYPE_ID);
                        }
                    }

                    //Trung khi mot nhom tieu duoc ly co tu 2 loai thuoc khac nhau tro len
                    //va co it nhat 1 loai thuoc nam trong don dang ke
                    Dictionary<long, List<long>> lstConflict = pharmacologyMedicineTypeIds
                        .Where(o => o.Value.Count > 1 && o.Value.Any(m => lstMedicineTypeIdInPres.Contains(m)))
                        .ToDictionary(o => o.Key, o => o.Value);

                    if (lstConflict.Count == 0)
                    {
                        return true;
                    }

                    this.LogConflict(lstConflict, lstMedicineTypeAcin);
                    result = false;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }

            return result;
        }

        /// <summary>
        /// Lay danh sach loai thuoc thuoc ho so da ke don
        /// Bao gom thuoc da xuat (HIS_EXP_MEST_MEDICINE) va thuoc ke ngoai kho (HIS_SERVICE_REQ_METY)
        /// </summary>
        private List<long> GetMedicineTypeIdPrescribed(long treatmentId)
        {
            try
            {
                List<long> result = new List<long>();

                List<long> lstMedicineTypeIdExpMest = this.GetMedicineTypeIdByExpMestMedicine(treatmentId);
                if (IsNotNullOrEmpty(lstMedicineTypeIdExpMest))
                {
                    result.AddRange(lstMedicineTypeIdExpMest);
                }

                List<long> lstMedicineTypeIdServiceReqMety = this.GetMedicineTypeIdByServiceReqMety(treatmentId);
                if (IsNotNullOrEmpty(lstMedicineTypeIdServiceReqMety))
                {
                    result.AddRange(lstMedicineTypeIdServiceReqMety);
                }

                return result.Distinct().ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        /// <summary>
        /// Lay danh sach loai thuoc da ke don theo phieu xuat cua ho so dieu tri
        /// </summary>
        private List<long> GetMedicineTypeIdByExpMestMedicine(long treatmentId)
        {
            try
            {
                HisExpMestMedicineViewFilterQuery filter = new HisExpMestMedicineViewFilterQuery();
                filter.TDL_TREATMENT_ID = treatmentId;
                filter.EXP_MEST_STT_IDs = new List<long>()
                {
                    IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DRAFT,
                    IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST,
                    IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE,
                    IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE
                };
                List<V_HIS_EXP_MEST_MEDICINE> lstExpMestMedicine = new HisExpMestMedicineGet(param).GetView(filter);
                if (!IsNotNullOrEmpty(lstExpMestMedicine))
                {
                    return null;
                }
                return lstExpMestMedicine.Select(o => o.MEDICINE_TYPE_ID).Distinct().ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        /// <summary>
        /// Lay danh sach loai thuoc ke ngoai kho cua ho so dieu tri
        /// </summary>
        private List<long> GetMedicineTypeIdByServiceReqMety(long treatmentId)
        {
            try
            {
                HisServiceReqMetyViewFilterQuery filter = new HisServiceReqMetyViewFilterQuery();
                filter.TREATMENT_ID = treatmentId;
                List<V_HIS_SERVICE_REQ_METY> lstServiceReqMety = new HisServiceReqMetyGet(param).GetView(filter);
                if (!IsNotNullOrEmpty(lstServiceReqMety))
                {
                    return null;
                }
                return lstServiceReqMety
                    .Where(o => o.MEDICINE_TYPE_ID.HasValue)
                    .Select(o => o.MEDICINE_TYPE_ID.Value)
                    .Distinct()
                    .ToList();
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        /// <summary>
        /// Lay danh sach hoat chat cua cac loai thuoc
        /// </summary>
        private List<V_HIS_MEDICINE_TYPE_ACIN> GetMedicineTypeAcin(List<long> lstMedicineTypeIds)
        {
            try
            {
                HisMedicineTypeAcinViewFilterQuery filter = new HisMedicineTypeAcinViewFilterQuery();
                filter.MEDICINE_TYPE_IDs = lstMedicineTypeIds;
                return new HisMedicineTypeAcinGet(param).GetView(filter);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        /// <summary>
        /// Lay nhom tieu duoc ly cua tung hoat chat, chi lay hoat chat co khai bao nhom tieu duoc ly
        /// </summary>
        private Dictionary<long, long> GetPharmacologyIdByActiveIngredient(List<long> lstActiveIngredientIds)
        {
            try
            {
                Dictionary<long, long> result = new Dictionary<long, long>();
                List<HIS_ACTIVE_INGREDIENT> lstActiveIngredient = new HisActiveIngredientGet(param).GetByIds(lstActiveIngredientIds);
                if (!IsNotNullOrEmpty(lstActiveIngredient))
                {
                    return result;
                }
                foreach (var activeIngredient in lstActiveIngredient)
                {
                    if (!activeIngredient.PHARMACOLOGY_ID.HasValue || result.ContainsKey(activeIngredient.ID))
                    {
                        continue;
                    }
                    result[activeIngredient.ID] = activeIngredient.PHARMACOLOGY_ID.Value;
                }
                return result;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                throw;
            }
        }

        /// <summary>
        /// Ghi log chi tiet cac nhom tieu duoc ly bi trung
        /// </summary>
        private void LogConflict(Dictionary<long, List<long>> lstConflict, List<V_HIS_MEDICINE_TYPE_ACIN> lstMedicineTypeAcin)
        {
            try
            {
                List<HIS_PHARMACOLOGY> lstPharmacology = null;
                HisPharmacologyFilterQuery filter = new HisPharmacologyFilterQuery();
                filter.IDs = lstConflict.Keys.ToList();
                lstPharmacology = new HisPharmacologyGet(param).Get(filter);
                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPharmacology_TonTaiThuocNhomTieuDuocLy);
                foreach (var conflict in lstConflict)
                {
                    StringBuilder sbLog = new StringBuilder("");
                    HIS_PHARMACOLOGY pharmacology = IsNotNullOrEmpty(lstPharmacology) ? lstPharmacology.FirstOrDefault(o => o.ID == conflict.Key) : null;
                    List<string> medicineTypeNames = lstMedicineTypeAcin
                        .Where(o => conflict.Value.Contains(o.MEDICINE_TYPE_ID))
                        .Select(o => o.MEDICINE_TYPE_NAME)
                        .Distinct()
                        .ToList();
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisPharmacology_NhomTieuDuocLyTrung, pharmacology != null ? pharmacology.PHARMACOLOGY_NAME : "", string.Join(", ", medicineTypeNames));
                }

                if (IsNotNullOrEmpty(param.Messages))
                {
                    string message = string.Join("\n", param.Messages);
                    param.Messages = new List<string>() { message };
                }
            }
            catch (Exception ex)
            {
                //Chi ghi log, khong lam anh huong ket qua kiem tra
                LogSystem.Error(ex);
            }
        }
    }
}
