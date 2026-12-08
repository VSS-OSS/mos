using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisImpMest;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace MOS.MANAGER.HisImpMestMaterial
{
    /// <summary>
    /// Dong bo don gia, VAT cua dong nhap goc theo gia lo vat tu sau khi sua thong tin lo (HisMaterial/Update).
    /// Thiet ke: dong nhap cua phieu tao lo luon co PRICE = IMP_PRICE, VAT_RATIO = IMP_VAT_RATIO cua lo
    /// (cac luong tao/sua phieu nhap va UpdateDetail deu gan nhu vay). Sua gia lo ma khong dong bo thi bao cao (lay gia lo)
    /// dung nhung chi tiet phieu nhap (lay gia dong nhap) van hien gia cu.
    /// Khong dong bo dong cua phieu da de nghi thanh toan (IMP_MEST_PROPOSE_ID) hoac da lap hoan ung (REPAY_ID)
    /// vi so tien cua cac chung tu do da tinh tu gia dong nhap.
    /// </summary>
    class HisImpMestMaterialSyncPrice : BusinessBase
    {
        private HisImpMestMaterialUpdate hisImpMestMaterialUpdate;
        private bool isUpdated = false;

        internal HisImpMestMaterialSyncPrice()
            : base()
        {
            this.hisImpMestMaterialUpdate = new HisImpMestMaterialUpdate(param);
        }

        internal HisImpMestMaterialSyncPrice(CommonParam param)
            : base(param)
        {
            this.hisImpMestMaterialUpdate = new HisImpMestMaterialUpdate(param);
        }

        internal bool Run(HIS_MATERIAL material)
        {
            bool result = false;
            try
            {
                if (material != null)
                {
                    List<HIS_IMP_MEST_MATERIAL> impMaterials = new HisImpMestMaterialGet().GetByMaterialId(material.ID);
                    impMaterials = impMaterials != null ? impMaterials.Where(o => o.IS_DELETE != Constant.IS_TRUE).ToList() : null;
                    if (IsNotNullOrEmpty(impMaterials))
                    {
                        List<HIS_IMP_MEST> impMests = new HisImpMestGet().GetByIds(impMaterials.Select(o => o.IMP_MEST_ID).Distinct().ToList());
                        List<HIS_IMP_MEST> originImpMests = impMests != null ? impMests
                            .Where(o => o.IS_DELETE != Constant.IS_TRUE
                                && HisImpMestContanst.TYPE_MUST_CREATE_PACKAGE_IDS.Contains(o.IMP_MEST_TYPE_ID)
                                && !o.IMP_MEST_PROPOSE_ID.HasValue
                                && !o.REPAY_ID.HasValue)
                            .ToList() : null;
                        List<long> originIds = originImpMests != null ? originImpMests.Select(o => o.ID).ToList() : new List<long>();
                        List<HIS_IMP_MEST_MATERIAL> changes = impMaterials
                            .Where(o => originIds.Contains(o.IMP_MEST_ID)
                                && o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE
                                && (o.PRICE != material.IMP_PRICE || o.VAT_RATIO != material.IMP_VAT_RATIO))
                            .ToList();
                        if (IsNotNullOrEmpty(changes))
                        {
                            Mapper.CreateMap<HIS_IMP_MEST_MATERIAL, HIS_IMP_MEST_MATERIAL>();
                            List<HIS_IMP_MEST_MATERIAL> befores = Mapper.Map<List<HIS_IMP_MEST_MATERIAL>>(changes);
                            foreach (HIS_IMP_MEST_MATERIAL item in changes)
                            {
                                item.PRICE = material.IMP_PRICE;
                                item.VAT_RATIO = material.IMP_VAT_RATIO;
                                if (item.TDL_IMP_UNIT_ID.HasValue && item.TDL_IMP_UNIT_CONVERT_RATIO.HasValue && item.TDL_IMP_UNIT_CONVERT_RATIO.Value > 0)
                                {
                                    item.IMP_UNIT_PRICE = Math.Round(material.IMP_PRICE * item.TDL_IMP_UNIT_CONVERT_RATIO.Value, 4);
                                }
                            }
                            if (!this.hisImpMestMaterialUpdate.UpdateList(changes, befores))
                            {
                                throw new Exception("Dong bo gia dong nhap theo gia lo vat tu that bai." + LogUtil.TraceData("materialId", material.ID));
                            }
                            this.isUpdated = true;
                            this.WriteEventLog(material, befores, originImpMests);
                        }
                    }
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

        private void WriteEventLog(HIS_MATERIAL material, List<HIS_IMP_MEST_MATERIAL> befores, List<HIS_IMP_MEST> impMests)
        {
            try
            {
                HIS_MATERIAL_TYPE materialType = HisMaterialTypeCFG.DATA != null ? HisMaterialTypeCFG.DATA.FirstOrDefault(o => o.ID == material.MATERIAL_TYPE_ID) : null;
                foreach (var group in befores.GroupBy(o => o.IMP_MEST_ID))
                {
                    HIS_IMP_MEST impMest = impMests.FirstOrDefault(o => o.ID == group.Key);
                    if (impMest == null)
                    {
                        continue;
                    }
                    List<string> details = new List<string>();
                    foreach (HIS_IMP_MEST_MATERIAL before in group)
                    {
                        details.Add(new StringBuilder().Append("(")
                            .Append(LogCommonUtil.GetEventLogContent(EventLog.Enum.LoaiVatTu))
                            .Append(materialType != null ? materialType.MATERIAL_TYPE_NAME : material.MATERIAL_TYPE_ID.ToString())
                            .Append(".")
                            .Append(LogCommonUtil.GetEventLogContent(EventLog.Enum.SoLuong))
                            .Append(before.AMOUNT)
                            .Append(".")
                            .Append(LogCommonUtil.GetEventLogContent(EventLog.Enum.GiaNhap))
                            .Append(before.PRICE)
                            .Append(" ==> ")
                            .Append(material.IMP_PRICE)
                            .Append(".")
                            .Append(LogCommonUtil.GetEventLogContent(EventLog.Enum.VatNhap))
                            .Append((before.VAT_RATIO ?? 0) * 100)
                            .Append(" ==> ")
                            .Append(material.IMP_VAT_RATIO * 100)
                            .Append(")")
                            .ToString());
                    }
                    string logData = "Đồng bộ đơn giá theo thông tin lô vật tư " + String.Join(";", details);
                    new EventLogGenerator(EventLog.Enum.HisImpMest_SuaChiTietPhieuNhap, logData)
                        .ImpMestCode(impMest.IMP_MEST_CODE)
                        .Run();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }

        internal void RollbackData()
        {
            try
            {
                if (this.isUpdated)
                {
                    this.hisImpMestMaterialUpdate.RollbackData();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
