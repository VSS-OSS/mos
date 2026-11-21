using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using Inventec.Token.ResourceSystem;
using MOS.EFMODEL.DataModels;
using MOS.LibraryBug;
using MOS.LibraryEventLog;
using MOS.LibraryMessage;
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

namespace MOS.MANAGER.HisImpMest.UpdateType
{
    internal class HisImpMestUpdateType : BusinessBase
    {
        private static readonly List<long> ALLOWED_TYPE_IDS = new List<long> { 6L, 7L };

        private HisMaterialUpdate hisMaterialUpdate;

        private HisMedicineUpdate hisMedicineUpdate;

        private HisBloodUpdate hisBloodUpdate;

        private bool isMaterialUpdated = false;

        private bool isMedicineUpdated = false;

        private bool isBloodUpdated = false;

        private HIS_IMP_MEST typeChangedImpMest = null;

        private long oldImpMestTypeId = 0L;

        internal HisImpMestUpdateType()
        {
            Init();
        }

        internal HisImpMestUpdateType(CommonParam param)
            : base(param)
        {
            Init();
        }

        private void Init()
        {
            hisMaterialUpdate = new HisMaterialUpdate(base.param);
            hisMedicineUpdate = new HisMedicineUpdate(base.param);
            hisBloodUpdate = new HisBloodUpdate(base.param);
        }

        internal bool Run(HisImpMestUpdateTypeSDO data, ref HisImpMestResultSDO resultData)
        {
            bool result = false;
            try
            {
                bool flag = true;
                HIS_IMP_MEST data2 = null;
                HIS_IMP_SOURCE impSource = null;
                WorkPlaceSDO workPlace = null;
                HisImpMestCheck hisImpMestCheck = new HisImpMestCheck(base.param);
                if (flag && IsValidData(data) && hisImpMestCheck.VerifyId(data.ImpMestId, ref data2) && hisImpMestCheck.IsUnLock(data2) && hisImpMestCheck.IsImported(data2) && HasWorkPlaceInfo(data.RequestRoomId, ref workPlace) && hisImpMestCheck.IsWorkingAtMediStock(data2, workPlace) && IsAllowType(data2, data) && IsValidImpSource(data, ref impSource) && new CongMuaSamCheck(base.param).CheckEdit(data2))
                {
                    List<string> list = new List<string>();
                    ProcessImpSource(data2, impSource, list);
                    ProcessImpMestType(data2, data.ImpMestTypeId, list);
                    PassResult(data2.ID, ref resultData);
                    result = true;
                    new EventLogGenerator(EventLog.Enum.HisImpMest_SuaChiTietPhieuNhap, string.Join(". ", list)).ImpMestCode(data2.IMP_MEST_CODE).Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                Rollback();
                base.param.HasException = true;
                resultData = null;
                result = false;
            }
            return result;
        }

        private bool IsValidData(HisImpMestUpdateTypeSDO data)
        {
            bool result = true;
            try
            {
                if (data == null)
                {
                    throw new ArgumentNullException("data");
                }
                if (data.ImpMestId <= 0)
                {
                    throw new ArgumentNullException("data.ImpMestId");
                }
                if (data.RequestRoomId <= 0)
                {
                    throw new ArgumentNullException("data.RequestRoomId");
                }
                if (data.ImpMestTypeId <= 0)
                {
                    throw new ArgumentNullException("data.ImpMestTypeId");
                }
            }
            catch (ArgumentNullException ex)
            {
                BugUtil.SetBugCode(base.param, Bug.Enum.ThieuThongTinBatBuoc);
                LogSystem.Warn(ex);
                result = false;
            }
            catch (Exception ex2)
            {
                LogSystem.Error(ex2);
                result = false;
                base.param.HasException = true;
            }
            return result;
        }

        private bool IsAllowType(HIS_IMP_MEST raw, HisImpMestUpdateTypeSDO data)
        {
            bool result = true;
            try
            {
                if (!ALLOWED_TYPE_IDS.Contains(raw.IMP_MEST_TYPE_ID) || !ALLOWED_TYPE_IDS.Contains(data.ImpMestTypeId))
                {
                    MessageUtil.SetMessage(base.param, Message.Enum.HisImpMest_KhongChoPhepThayDoiLoaiCuaPhieuNhap);
                    throw new Exception("Chi cho phep doi giua loai nhap Dau ky va Khac. IMP_MEST_TYPE_ID hien tai: " + raw.IMP_MEST_TYPE_ID + ", yeu cau: " + data.ImpMestTypeId);
                }
                if (raw.IMP_MEST_TYPE_ID == data.ImpMestTypeId && !data.ImpSourceId.HasValue)
                {
                    BugUtil.SetBugCode(base.param, Bug.Enum.DuLieuDauVaoKhongHopLe);
                    throw new Exception("Khong co thong tin can thay doi: loai nhap giu nguyen va khong truyen nguon nhap");
                }
            }
            catch (Exception ex)
            {
                LogSystem.Warn(ex);
                result = false;
            }
            return result;
        }

        private bool IsValidImpSource(HisImpMestUpdateTypeSDO data, ref HIS_IMP_SOURCE impSource)
        {
            bool flag = true;
            try
            {
                if (data.ImpSourceId.HasValue)
                {
                    HisImpSourceCheck hisImpSourceCheck = new HisImpSourceCheck(base.param);
                    flag = flag && hisImpSourceCheck.VerifyId(data.ImpSourceId.Value, ref impSource) && hisImpSourceCheck.IsUnLock(impSource);
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                flag = false;
                base.param.HasException = true;
            }
            return flag;
        }

        private void ProcessImpSource(HIS_IMP_MEST raw, HIS_IMP_SOURCE impSource, List<string> logs)
        {
            if (impSource == null)
            {
                return;
            }
            List<long?> list = new List<long?>();
            List<long> list2 = new HisImpMestMaterialGet().GetByImpMestId(raw.ID)?.Where((HIS_IMP_MEST_MATERIAL o) => o.IS_DELETE != 1).Select((HIS_IMP_MEST_MATERIAL o) => o.MATERIAL_ID).Distinct()
                .ToList();
            List<HIS_MATERIAL> list3 = (IsNotNullOrEmpty(list2) ? new HisMaterialGet().GetByIds(list2) : null)?.Where((HIS_MATERIAL o) => o.IMP_SOURCE_ID != impSource.ID).ToList();
            if (IsNotNullOrEmpty(list3))
            {
                Mapper.CreateMap<HIS_MATERIAL, HIS_MATERIAL>();
                List<HIS_MATERIAL> list4 = Mapper.Map<List<HIS_MATERIAL>>(list3);
                list.AddRange(list4.Select((HIS_MATERIAL o) => o.IMP_SOURCE_ID));
                list3.ForEach(delegate(HIS_MATERIAL o)
                {
                    o.IMP_SOURCE_ID = impSource.ID;
                });
                if (!hisMaterialUpdate.UpdateList(list3, list4))
                {
                    throw new Exception("Cap nhat nguon nhap HIS_MATERIAL that bai." + LogUtil.TraceData("impMestId", raw.ID));
                }
                isMaterialUpdated = true;
            }
            List<long> list5 = new HisImpMestMedicineGet().GetByImpMestId(raw.ID)?.Where((HIS_IMP_MEST_MEDICINE o) => o.IS_DELETE != 1).Select((HIS_IMP_MEST_MEDICINE o) => o.MEDICINE_ID).Distinct()
                .ToList();
            List<HIS_MEDICINE> list6 = (IsNotNullOrEmpty(list5) ? new HisMedicineGet().GetByIds(list5) : null)?.Where((HIS_MEDICINE o) => o.IMP_SOURCE_ID != impSource.ID).ToList();
            if (IsNotNullOrEmpty(list6))
            {
                Mapper.CreateMap<HIS_MEDICINE, HIS_MEDICINE>();
                List<HIS_MEDICINE> list7 = Mapper.Map<List<HIS_MEDICINE>>(list6);
                list.AddRange(list7.Select((HIS_MEDICINE o) => o.IMP_SOURCE_ID));
                list6.ForEach(delegate(HIS_MEDICINE o)
                {
                    o.IMP_SOURCE_ID = impSource.ID;
                });
                if (!hisMedicineUpdate.UpdateList(list6, list7))
                {
                    throw new Exception("Cap nhat nguon nhap HIS_MEDICINE that bai." + LogUtil.TraceData("impMestId", raw.ID));
                }
                isMedicineUpdated = true;
            }
            List<long> list8 = new HisImpMestBloodGet().GetByImpMestId(raw.ID)?.Where((HIS_IMP_MEST_BLOOD o) => o.IS_DELETE != 1).Select((HIS_IMP_MEST_BLOOD o) => o.BLOOD_ID).Distinct()
                .ToList();
            List<HIS_BLOOD> list9 = (IsNotNullOrEmpty(list8) ? new HisBloodGet().GetByIds(list8) : null)?.Where((HIS_BLOOD o) => o.IMP_SOURCE_ID != impSource.ID).ToList();
            if (IsNotNullOrEmpty(list9))
            {
                list.AddRange(list9.Select((HIS_BLOOD o) => o.IMP_SOURCE_ID));
                list9.ForEach(delegate(HIS_BLOOD o)
                {
                    o.IMP_SOURCE_ID = impSource.ID;
                });
                if (!hisBloodUpdate.UpdateList(list9))
                {
                    throw new Exception("Cap nhat nguon nhap HIS_BLOOD that bai." + LogUtil.TraceData("impMestId", raw.ID));
                }
                isBloodUpdated = true;
            }
            List<string> list10 = new List<string>();
            foreach (long? item in list.Distinct())
            {
                HIS_IMP_SOURCE hIS_IMP_SOURCE = (item.HasValue ? new HisImpSourceGet().GetById(item.Value) : null);
                list10.Add((hIS_IMP_SOURCE != null) ? hIS_IMP_SOURCE.IMP_SOURCE_NAME : "(trống)");
            }
            logs.Add(new StringBuilder().Append("Nguồn nhập: ").Append((list10.Count > 0) ? string.Join(", ", list10) : "(không đổi)").Append(" ==> ")
                .Append(impSource.IMP_SOURCE_NAME)
                .Append(" (vật tư: ")
                .Append(list3?.Count ?? 0)
                .Append(" lô, thuốc: ")
                .Append(list6?.Count ?? 0)
                .Append(" lô, máu: ")
                .Append(list9?.Count ?? 0)
                .Append(" túi)")
                .ToString());
        }

        private void ProcessImpMestType(HIS_IMP_MEST raw, long newTypeId, List<string> logs)
        {
            if (raw.IMP_MEST_TYPE_ID != newTypeId)
            {
                Dictionary<string, object> dictionary = new Dictionary<string, object>();
                string sql = "UPDATE HIS_IMP_MEST SET IMP_MEST_TYPE_ID = :" + SqlBind.AddP(dictionary, newTypeId) + ", MODIFIER = :" + SqlBind.AddP(dictionary, ResourceTokenManager.GetLoginName()) + ", APP_MODIFIER = :" + SqlBind.AddP(dictionary, "MOS") + " WHERE ID = :" + SqlBind.AddP(dictionary, raw.ID) + " AND IMP_MEST_TYPE_ID = :" + SqlBind.AddP(dictionary, raw.IMP_MEST_TYPE_ID);
                if (!DAOWorker.SqlDAO.Execute(sql, dictionary))
                {
                    throw new Exception("Cap nhat IMP_MEST_TYPE_ID that bai." + LogUtil.TraceData("impMestId", raw.ID));
                }
                typeChangedImpMest = raw;
                oldImpMestTypeId = raw.IMP_MEST_TYPE_ID;
                HIS_IMP_MEST byId = new HisImpMestGet().GetById(raw.ID);
                if (byId == null || byId.IMP_MEST_TYPE_ID != newTypeId)
                {
                    throw new Exception("Khong cap nhat duoc loai nhap (phieu co the vua bi thay doi boi tien trinh khac)." + LogUtil.TraceData("impMestId", raw.ID));
                }
                HIS_IMP_MEST_TYPE byId2 = new HisImpMestTypeGet().GetById(raw.IMP_MEST_TYPE_ID);
                HIS_IMP_MEST_TYPE byId3 = new HisImpMestTypeGet().GetById(newTypeId);
                logs.Insert(0, new StringBuilder().Append("Loại nhập: ").Append((byId2 != null) ? byId2.IMP_MEST_TYPE_NAME : raw.IMP_MEST_TYPE_ID.ToString()).Append(" ==> ")
                    .Append((byId3 != null) ? byId3.IMP_MEST_TYPE_NAME : newTypeId.ToString())
                    .ToString());
            }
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
                if (typeChangedImpMest != null)
                {
                    Dictionary<string, object> dictionary = new Dictionary<string, object>();
                    string sql = "UPDATE HIS_IMP_MEST SET IMP_MEST_TYPE_ID = :" + SqlBind.AddP(dictionary, oldImpMestTypeId) + " WHERE ID = :" + SqlBind.AddP(dictionary, typeChangedImpMest.ID);
                    if (!DAOWorker.SqlDAO.Execute(sql, dictionary))
                    {
                        LogSystem.Warn("Rollback IMP_MEST_TYPE_ID that bai, can kiem tra lai." + LogUtil.TraceData("impMestId", typeChangedImpMest.ID));
                    }
                }
                if (isBloodUpdated)
                {
                    hisBloodUpdate.RollbackData();
                }
                if (isMedicineUpdated)
                {
                    hisMedicineUpdate.RollbackData();
                }
                if (isMaterialUpdated)
                {
                    hisMaterialUpdate.RollbackData();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
