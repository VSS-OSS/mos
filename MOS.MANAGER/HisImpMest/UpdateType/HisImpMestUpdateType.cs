using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.CongMuaSam;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisBlood;
using MOS.MANAGER.HisImpMestBlood;
using MOS.MANAGER.HisImpMestMaterial;
using MOS.MANAGER.HisImpMestMedicine;
using MOS.MANAGER.HisImpMestType;
using MOS.MANAGER.HisImpSource;
using MOS.MANAGER.HisMaterial;
using MOS.MANAGER.HisMedicine;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisImpMest.UpdateType
{
    /// <summary>
    /// Dieu chinh loai nhap (Dau ky <-> Khac) va nguon nhap cua phieu nhap da thuc nhap.
    /// - IMP_MEST_TYPE_ID nam trong DenyUpdateDecorator (EF bo qua cot nay) nen cap nhat bang SQL, co dieu kien loai cu.
    /// - Nguon nhap luu tren lo (HIS_MATERIAL, HIS_MEDICINE, HIS_BLOOD.IMP_SOURCE_ID): cap nhat cho moi lo do phieu tao ra.
    /// - Dau ky va Khac tao du lieu giong nhau (HisImpMest\Other\Init va HisImpMest\Other\Other) nen doi qua lai
    ///   khong lam thay doi so luong, gia, ton kho hay so lieu chot ky.
    /// </summary>
    class HisImpMestUpdateType : BusinessBase
    {
        private static readonly List<long> ALLOWED_TYPE_IDS = new List<long>()
        {
            IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_TYPE.ID__DK,
            IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_TYPE.ID__KHAC
        };

        private HisMaterialUpdate hisMaterialUpdate;
        private HisMedicineUpdate hisMedicineUpdate;
        private HisBloodUpdate hisBloodUpdate;

        private bool isMaterialUpdated = false;
        private bool isMedicineUpdated = false;
        private bool isBloodUpdated = false;
        private HIS_IMP_MEST typeChangedImpMest = null;
        private long oldImpMestTypeId = 0;

        internal HisImpMestUpdateType()
            : base()
        {
            this.Init();
        }

        internal HisImpMestUpdateType(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisMaterialUpdate = new HisMaterialUpdate(param);
            this.hisMedicineUpdate = new HisMedicineUpdate(param);
            this.hisBloodUpdate = new HisBloodUpdate(param);
        }

        internal bool Run(HisImpMestUpdateTypeSDO data, ref HisImpMestResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                HIS_IMP_MEST raw = null;
                HIS_IMP_SOURCE impSource = null;
                WorkPlaceSDO workPlace = null;
                HisImpMestCheck checker = new HisImpMestCheck(param);
                valid = valid && this.IsValidData(data);
                valid = valid && checker.VerifyId(data.ImpMestId, ref raw);
                valid = valid && checker.IsUnLock(raw);
                valid = valid && checker.IsImported(raw);
                valid = valid && this.HasWorkPlaceInfo(data.RequestRoomId, ref workPlace);
                valid = valid && checker.IsWorkingAtMediStock(raw, workPlace);
                valid = valid && this.IsAllowType(raw, data);
                valid = valid && this.IsValidImpSource(data, ref impSource);
                valid = valid && new CongMuaSamCheck(param).CheckEdit(raw);
                if (valid)
                {
                    List<string> logs = new List<string>();
                    this.ProcessImpSource(raw, impSource, logs);
                    this.ProcessImpMestType(raw, data.ImpMestTypeId, logs);

                    this.PassResult(raw.ID, ref resultData);
                    result = true;

                    new EventLogGenerator(EventLog.Enum.HisImpMest_SuaChiTietPhieuNhap, String.Join(". ", logs))
                        .ImpMestCode(raw.IMP_MEST_CODE)
                        .Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                this.Rollback();
                param.HasException = true;
                resultData = null;
                result = false;
            }
            return result;
        }

        private bool IsValidData(HisImpMestUpdateTypeSDO data)
        {
            bool valid = true;
            try
            {
                if (data == null) throw new ArgumentNullException("data");
                if (data.ImpMestId <= 0) throw new ArgumentNullException("data.ImpMestId");
                if (data.RequestRoomId <= 0) throw new ArgumentNullException("data.RequestRoomId");
                if (data.ImpMestTypeId <= 0) throw new ArgumentNullException("data.ImpMestTypeId");
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                valid = false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        private bool IsAllowType(HIS_IMP_MEST raw, HisImpMestUpdateTypeSDO data)
        {
            bool valid = true;
            try
            {
                if (!ALLOWED_TYPE_IDS.Contains(raw.IMP_MEST_TYPE_ID) || !ALLOWED_TYPE_IDS.Contains(data.ImpMestTypeId))
                {
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisImpMest_KhongChoPhepThayDoiLoaiCuaPhieuNhap);
                    throw new Exception("Chi cho phep doi giua loai nhap Dau ky va Khac. IMP_MEST_TYPE_ID hien tai: " + raw.IMP_MEST_TYPE_ID + ", yeu cau: " + data.ImpMestTypeId);
                }
                if (raw.IMP_MEST_TYPE_ID == data.ImpMestTypeId && !data.ImpSourceId.HasValue)
                {
                    BugUtil.SetBugCode(param, MOS.LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("Khong co thong tin can thay doi: loai nhap giu nguyen va khong truyen nguon nhap");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                valid = false;
            }
            return valid;
        }

        private bool IsValidImpSource(HisImpMestUpdateTypeSDO data, ref HIS_IMP_SOURCE impSource)
        {
            bool valid = true;
            try
            {
                if (data.ImpSourceId.HasValue)
                {
                    HisImpSourceCheck sourceChecker = new HisImpSourceCheck(param);
                    valid = valid && sourceChecker.VerifyId(data.ImpSourceId.Value, ref impSource);
                    valid = valid && sourceChecker.IsUnLock(impSource);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                valid = false;
                param.HasException = true;
            }
            return valid;
        }

        private void ProcessImpSource(HIS_IMP_MEST raw, HIS_IMP_SOURCE impSource, List<string> logs)
        {
            if (impSource == null)
            {
                return;
            }

            List<long?> oldSourceIds = new List<long?>();

            List<HIS_IMP_MEST_MATERIAL> impMaterials = new HisImpMestMaterialGet().GetByImpMestId(raw.ID);
            List<long> materialIds = impMaterials != null ? impMaterials.Where(o => o.IS_DELETE != Constant.IS_TRUE).Select(o => o.MATERIAL_ID).Distinct().ToList() : null;
            List<HIS_MATERIAL> materials = IsNotNullOrEmpty(materialIds) ? new HisMaterialGet().GetByIds(materialIds) : null;
            List<HIS_MATERIAL> changeMaterials = materials != null ? materials.Where(o => o.IMP_SOURCE_ID != impSource.ID).ToList() : null;
            if (IsNotNullOrEmpty(changeMaterials))
            {
                Mapper.CreateMap<HIS_MATERIAL, HIS_MATERIAL>();
                List<HIS_MATERIAL> befores = Mapper.Map<List<HIS_MATERIAL>>(changeMaterials);
                oldSourceIds.AddRange(befores.Select(o => o.IMP_SOURCE_ID));
                changeMaterials.ForEach(o => o.IMP_SOURCE_ID = impSource.ID);
                if (!this.hisMaterialUpdate.UpdateList(changeMaterials, befores))
                {
                    throw new Exception("Cap nhat nguon nhap HIS_MATERIAL that bai." + LogUtil.TraceData("impMestId", raw.ID));
                }
                this.isMaterialUpdated = true;
            }

            List<HIS_IMP_MEST_MEDICINE> impMedicines = new HisImpMestMedicineGet().GetByImpMestId(raw.ID);
            List<long> medicineIds = impMedicines != null ? impMedicines.Where(o => o.IS_DELETE != Constant.IS_TRUE).Select(o => o.MEDICINE_ID).Distinct().ToList() : null;
            List<HIS_MEDICINE> medicines = IsNotNullOrEmpty(medicineIds) ? new HisMedicineGet().GetByIds(medicineIds) : null;
            List<HIS_MEDICINE> changeMedicines = medicines != null ? medicines.Where(o => o.IMP_SOURCE_ID != impSource.ID).ToList() : null;
            if (IsNotNullOrEmpty(changeMedicines))
            {
                Mapper.CreateMap<HIS_MEDICINE, HIS_MEDICINE>();
                List<HIS_MEDICINE> befores = Mapper.Map<List<HIS_MEDICINE>>(changeMedicines);
                oldSourceIds.AddRange(befores.Select(o => o.IMP_SOURCE_ID));
                changeMedicines.ForEach(o => o.IMP_SOURCE_ID = impSource.ID);
                if (!this.hisMedicineUpdate.UpdateList(changeMedicines, befores))
                {
                    throw new Exception("Cap nhat nguon nhap HIS_MEDICINE that bai." + LogUtil.TraceData("impMestId", raw.ID));
                }
                this.isMedicineUpdated = true;
            }

            List<HIS_IMP_MEST_BLOOD> impBloods = new HisImpMestBloodGet().GetByImpMestId(raw.ID);
            List<long> bloodIds = impBloods != null ? impBloods.Where(o => o.IS_DELETE != Constant.IS_TRUE).Select(o => o.BLOOD_ID).Distinct().ToList() : null;
            List<HIS_BLOOD> bloods = IsNotNullOrEmpty(bloodIds) ? new HisBloodGet().GetByIds(bloodIds) : null;
            List<HIS_BLOOD> changeBloods = bloods != null ? bloods.Where(o => o.IMP_SOURCE_ID != impSource.ID).ToList() : null;
            if (IsNotNullOrEmpty(changeBloods))
            {
                oldSourceIds.AddRange(changeBloods.Select(o => o.IMP_SOURCE_ID));
                changeBloods.ForEach(o => o.IMP_SOURCE_ID = impSource.ID);
                if (!this.hisBloodUpdate.UpdateList(changeBloods))
                {
                    throw new Exception("Cap nhat nguon nhap HIS_BLOOD that bai." + LogUtil.TraceData("impMestId", raw.ID));
                }
                this.isBloodUpdated = true;
            }

            List<string> oldSourceNames = new List<string>();
            foreach (long? id in oldSourceIds.Distinct())
            {
                HIS_IMP_SOURCE oldSource = id.HasValue ? new HisImpSourceGet().GetById(id.Value) : null;
                oldSourceNames.Add(oldSource != null ? oldSource.IMP_SOURCE_NAME : "(trống)");
            }
            logs.Add(new StringBuilder()
                .Append("Nguồn nhập: ")
                .Append(oldSourceNames.Count > 0 ? String.Join(", ", oldSourceNames) : "(không đổi)")
                .Append(" ==> ")
                .Append(impSource.IMP_SOURCE_NAME)
                .Append(" (vật tư: ").Append(changeMaterials != null ? changeMaterials.Count : 0)
                .Append(" lô, thuốc: ").Append(changeMedicines != null ? changeMedicines.Count : 0)
                .Append(" lô, máu: ").Append(changeBloods != null ? changeBloods.Count : 0)
                .Append(" túi)")
                .ToString());
        }

        private void ProcessImpMestType(HIS_IMP_MEST raw, long newTypeId, List<string> logs)
        {
            if (raw.IMP_MEST_TYPE_ID == newTypeId)
            {
                return;
            }

            Dictionary<string, object> ps = new Dictionary<string, object>();
            string sql = "UPDATE HIS_IMP_MEST SET IMP_MEST_TYPE_ID = :" + SqlBind.AddP(ps, newTypeId)
                + ", MODIFIER = :" + SqlBind.AddP(ps, Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName())
                + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                + " WHERE ID = :" + SqlBind.AddP(ps, raw.ID)
                + " AND IMP_MEST_TYPE_ID = :" + SqlBind.AddP(ps, raw.IMP_MEST_TYPE_ID);
            if (!DAOWorker.SqlDAO.Execute(sql, ps))
            {
                throw new Exception("Cap nhat IMP_MEST_TYPE_ID that bai." + LogUtil.TraceData("impMestId", raw.ID));
            }
            this.typeChangedImpMest = raw;
            this.oldImpMestTypeId = raw.IMP_MEST_TYPE_ID;

            HIS_IMP_MEST after = new HisImpMestGet().GetById(raw.ID);
            if (after == null || after.IMP_MEST_TYPE_ID != newTypeId)
            {
                throw new Exception("Khong cap nhat duoc loai nhap (phieu co the vua bi thay doi boi tien trinh khac)." + LogUtil.TraceData("impMestId", raw.ID));
            }

            HIS_IMP_MEST_TYPE oldType = new HisImpMestTypeGet().GetById(raw.IMP_MEST_TYPE_ID);
            HIS_IMP_MEST_TYPE newType = new HisImpMestTypeGet().GetById(newTypeId);
            logs.Insert(0, new StringBuilder()
                .Append("Loại nhập: ")
                .Append(oldType != null ? oldType.IMP_MEST_TYPE_NAME : raw.IMP_MEST_TYPE_ID.ToString())
                .Append(" ==> ")
                .Append(newType != null ? newType.IMP_MEST_TYPE_NAME : newTypeId.ToString())
                .ToString());
        }

        private void PassResult(long impMestId, ref HisImpMestResultSDO resultData)
        {
            resultData = new HisImpMestResultSDO();
            resultData.ImpMest = new HisImpMestGet().GetViewById(impMestId);
            resultData.ImpMedicines = new HisImpMestMedicineGet().GetViewByImpMestId(impMestId);
            resultData.ImpMaterials = new HisImpMestMaterialGet().GetViewByImpMestId(impMestId);
            resultData.ImpBloods = new HisImpMestBloodGet().GetViewByImpMestId(impMestId);
        }

        private void Rollback()
        {
            try
            {
                if (this.typeChangedImpMest != null)
                {
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    string sql = "UPDATE HIS_IMP_MEST SET IMP_MEST_TYPE_ID = :" + SqlBind.AddP(ps, this.oldImpMestTypeId)
                        + " WHERE ID = :" + SqlBind.AddP(ps, this.typeChangedImpMest.ID);
                    if (!DAOWorker.SqlDAO.Execute(sql, ps))
                    {
                        LogSystem.Warn("Rollback IMP_MEST_TYPE_ID that bai, can kiem tra lai." + LogUtil.TraceData("impMestId", this.typeChangedImpMest.ID));
                    }
                }
                if (this.isBloodUpdated)
                {
                    this.hisBloodUpdate.RollbackData();
                }
                if (this.isMedicineUpdated)
                {
                    this.hisMedicineUpdate.RollbackData();
                }
                if (this.isMaterialUpdated)
                {
                    this.hisMaterialUpdate.RollbackData();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
