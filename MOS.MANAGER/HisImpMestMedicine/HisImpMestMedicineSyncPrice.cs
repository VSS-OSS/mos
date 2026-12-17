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

namespace MOS.MANAGER.HisImpMestMedicine
{
    /// <summary>
    /// Dong bo don gia, VAT cua dong nhap goc theo gia lo thuoc sau khi sua thong tin lo (HisMedicine/Update, UpdateSdo).
    /// Thiet ke: dong nhap cua phieu tao lo luon co PRICE = IMP_PRICE, VAT_RATIO = IMP_VAT_RATIO cua lo
    /// (cac luong tao/sua phieu nhap va UpdateDetail deu gan nhu vay). Sua gia lo ma khong dong bo thi bao cao (lay gia lo)
    /// dung nhung chi tiet phieu nhap (lay gia dong nhap) van hien gia cu.
    /// Khong dong bo dong cua phieu da de nghi thanh toan (IMP_MEST_PROPOSE_ID) hoac da lap hoan ung (REPAY_ID)
    /// vi so tien cua cac chung tu do da tinh tu gia dong nhap.
    /// </summary>
    class HisImpMestMedicineSyncPrice : BusinessBase
    {
        private HisImpMestMedicineUpdate hisImpMestMedicineUpdate;
        private bool isUpdated = false;

        internal HisImpMestMedicineSyncPrice()
            : base()
        {
            this.hisImpMestMedicineUpdate = new HisImpMestMedicineUpdate(param);
        }

        internal HisImpMestMedicineSyncPrice(CommonParam param)
            : base(param)
        {
            this.hisImpMestMedicineUpdate = new HisImpMestMedicineUpdate(param);
        }

        internal bool Run(HIS_MEDICINE medicine)
        {
            bool result = false;
            try
            {
                if (medicine != null)
                {
                    List<HIS_IMP_MEST_MEDICINE> impMedicines = new HisImpMestMedicineGet().GetByMedicineId(medicine.ID);
                    impMedicines = impMedicines != null ? impMedicines.Where(o => o.IS_DELETE != Constant.IS_TRUE).ToList() : null;
                    if (IsNotNullOrEmpty(impMedicines))
                    {
                        List<HIS_IMP_MEST> impMests = new HisImpMestGet().GetByIds(impMedicines.Select(o => o.IMP_MEST_ID).Distinct().ToList());
                        List<HIS_IMP_MEST> originImpMests = impMests != null ? impMests
                            .Where(o => o.IS_DELETE != Constant.IS_TRUE
                                && HisImpMestContanst.TYPE_MUST_CREATE_PACKAGE_IDS.Contains(o.IMP_MEST_TYPE_ID)
                                && !o.IMP_MEST_PROPOSE_ID.HasValue
                                && !o.REPAY_ID.HasValue)
                            .ToList() : null;
                        List<long> originIds = originImpMests != null ? originImpMests.Select(o => o.ID).ToList() : new List<long>();
                        List<HIS_IMP_MEST_MEDICINE> changes = impMedicines
                            .Where(o => originIds.Contains(o.IMP_MEST_ID)
                                && o.IS_ACTIVE == IMSys.DbConfig.HIS_RS.COMMON.IS_ACTIVE__TRUE
                                && (o.PRICE != medicine.IMP_PRICE || o.VAT_RATIO != medicine.IMP_VAT_RATIO))
                            .ToList();
                        if (IsNotNullOrEmpty(changes))
                        {
                            Mapper.CreateMap<HIS_IMP_MEST_MEDICINE, HIS_IMP_MEST_MEDICINE>();
                            List<HIS_IMP_MEST_MEDICINE> befores = Mapper.Map<List<HIS_IMP_MEST_MEDICINE>>(changes);
                            foreach (HIS_IMP_MEST_MEDICINE item in changes)
                            {
                                item.PRICE = medicine.IMP_PRICE;
                                item.VAT_RATIO = medicine.IMP_VAT_RATIO;
                                if (item.TDL_IMP_UNIT_ID.HasValue && item.TDL_IMP_UNIT_CONVERT_RATIO.HasValue && item.TDL_IMP_UNIT_CONVERT_RATIO.Value > 0)
                                {
                                    item.IMP_UNIT_PRICE = Math.Round(medicine.IMP_PRICE * item.TDL_IMP_UNIT_CONVERT_RATIO.Value, 4);
                                }
                            }
                            if (!this.hisImpMestMedicineUpdate.UpdateList(changes, befores))
                            {
                                throw new Exception("Dong bo gia dong nhap theo gia lo thuoc that bai." + LogUtil.TraceData("medicineId", medicine.ID));
                            }
                            this.isUpdated = true;
                            this.WriteEventLog(medicine, befores, originImpMests);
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

        private void WriteEventLog(HIS_MEDICINE medicine, List<HIS_IMP_MEST_MEDICINE> befores, List<HIS_IMP_MEST> impMests)
        {
            try
            {
                HIS_MEDICINE_TYPE medicineType = HisMedicineTypeCFG.DATA != null ? HisMedicineTypeCFG.DATA.FirstOrDefault(o => o.ID == medicine.MEDICINE_TYPE_ID) : null;
                foreach (var group in befores.GroupBy(o => o.IMP_MEST_ID))
                {
                    HIS_IMP_MEST impMest = impMests.FirstOrDefault(o => o.ID == group.Key);
                    if (impMest == null)
                    {
                        continue;
                    }
                    List<string> details = new List<string>();
                    foreach (HIS_IMP_MEST_MEDICINE before in group)
                    {
                        details.Add(new StringBuilder().Append("(")
                            .Append(LogCommonUtil.GetEventLogContent(EventLog.Enum.LoaiThuoc))
                            .Append(medicineType != null ? medicineType.MEDICINE_TYPE_NAME : medicine.MEDICINE_TYPE_ID.ToString())
                            .Append(".")
                            .Append(LogCommonUtil.GetEventLogContent(EventLog.Enum.SoLuong))
                            .Append(before.AMOUNT)
                            .Append(".")
                            .Append(LogCommonUtil.GetEventLogContent(EventLog.Enum.GiaNhap))
                            .Append(before.PRICE)
                            .Append(" ==> ")
                            .Append(medicine.IMP_PRICE)
                            .Append(".")
                            .Append(LogCommonUtil.GetEventLogContent(EventLog.Enum.VatNhap))
                            .Append((before.VAT_RATIO ?? 0) * 100)
                            .Append(" ==> ")
                            .Append(medicine.IMP_VAT_RATIO * 100)
                            .Append(")")
                            .ToString());
                    }
                    string logData = "Đồng bộ đơn giá theo thông tin lô thuốc " + String.Join(";", details);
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
                    this.hisImpMestMedicineUpdate.RollbackData();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
