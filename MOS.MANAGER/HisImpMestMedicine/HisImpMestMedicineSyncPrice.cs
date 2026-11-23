using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using AutoMapper;
using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.MANAGER.HisImpMest;

namespace MOS.MANAGER.HisImpMestMedicine
{
    internal class HisImpMestMedicineSyncPrice : BusinessBase
    {
        private HisImpMestMedicineUpdate hisImpMestMedicineUpdate;

        private bool isUpdated = false;

        internal HisImpMestMedicineSyncPrice()
        {
            hisImpMestMedicineUpdate = new HisImpMestMedicineUpdate(base.param);
        }

        internal HisImpMestMedicineSyncPrice(CommonParam param)
            : base(param)
        {
            hisImpMestMedicineUpdate = new HisImpMestMedicineUpdate(param);
        }

        internal bool Run(HIS_MEDICINE medicine)
        {
            bool flag = false;
            try
            {
                if (medicine != null)
                {
                    List<HIS_IMP_MEST_MEDICINE> list = new HisImpMestMedicineGet().GetByMedicineId(medicine.ID)?.Where((HIS_IMP_MEST_MEDICINE o) => o.IS_DELETE != 1).ToList();
                    if (IsNotNullOrEmpty(list))
                    {
                        List<HIS_IMP_MEST> list2 = new HisImpMestGet().GetByIds(list.Select((HIS_IMP_MEST_MEDICINE o) => o.IMP_MEST_ID).Distinct().ToList())?.Where((HIS_IMP_MEST o) => o.IS_DELETE != 1 && HisImpMestContanst.TYPE_MUST_CREATE_PACKAGE_IDS.Contains(o.IMP_MEST_TYPE_ID) && !o.IMP_MEST_PROPOSE_ID.HasValue && !o.REPAY_ID.HasValue).ToList();
                        List<long> originIds = ((list2 != null) ? list2.Select((HIS_IMP_MEST o) => o.ID).ToList() : new List<long>());
                        List<HIS_IMP_MEST_MEDICINE> list3 = list.Where(delegate(HIS_IMP_MEST_MEDICINE o)
                        {
                            int result;
                            if (originIds.Contains(o.IMP_MEST_ID) && o.IS_ACTIVE == 1)
                            {
                                decimal? pRICE = o.PRICE;
                                decimal iMP_PRICE = medicine.IMP_PRICE;
                                if ((pRICE.GetValueOrDefault() == iMP_PRICE) & pRICE.HasValue)
                                {
                                    pRICE = o.VAT_RATIO;
                                    iMP_PRICE = medicine.IMP_VAT_RATIO;
                                    result = ((!((pRICE.GetValueOrDefault() == iMP_PRICE) & pRICE.HasValue)) ? 1 : 0);
                                }
                                else
                                {
                                    result = 1;
                                }
                            }
                            else
                            {
                                result = 0;
                            }
                            return (byte)result != 0;
                        }).ToList();
                        if (IsNotNullOrEmpty(list3))
                        {
                            Mapper.CreateMap<HIS_IMP_MEST_MEDICINE, HIS_IMP_MEST_MEDICINE>();
                            List<HIS_IMP_MEST_MEDICINE> list4 = Mapper.Map<List<HIS_IMP_MEST_MEDICINE>>(list3);
                            foreach (HIS_IMP_MEST_MEDICINE item in list3)
                            {
                                item.PRICE = medicine.IMP_PRICE;
                                item.VAT_RATIO = medicine.IMP_VAT_RATIO;
                                if (item.TDL_IMP_UNIT_ID.HasValue && item.TDL_IMP_UNIT_CONVERT_RATIO.HasValue && item.TDL_IMP_UNIT_CONVERT_RATIO.Value > 0m)
                                {
                                    item.IMP_UNIT_PRICE = Math.Round(medicine.IMP_PRICE * item.TDL_IMP_UNIT_CONVERT_RATIO.Value, 4);
                                }
                            }
                            if (!hisImpMestMedicineUpdate.UpdateList(list3, list4))
                            {
                                throw new Exception("Dong bo gia dong nhap theo gia lo thuoc that bai." + LogUtil.TraceData("medicineId", medicine.ID));
                            }
                            isUpdated = true;
                            WriteEventLog(medicine, list4, list2);
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                base.param.HasException = true;
                return false;
            }
        }

        private void WriteEventLog(HIS_MEDICINE medicine, List<HIS_IMP_MEST_MEDICINE> befores, List<HIS_IMP_MEST> impMests)
        {
            try
            {
                HIS_MEDICINE_TYPE hIS_MEDICINE_TYPE = ((HisMedicineTypeCFG.DATA != null) ? HisMedicineTypeCFG.DATA.FirstOrDefault((HIS_MEDICINE_TYPE o) => o.ID == medicine.MEDICINE_TYPE_ID) : null);
                foreach (IGrouping<long, HIS_IMP_MEST_MEDICINE> group in from o in befores
                    group o by o.IMP_MEST_ID)
                {
                    HIS_IMP_MEST hIS_IMP_MEST = impMests.FirstOrDefault((HIS_IMP_MEST o) => o.ID == group.Key);
                    if (hIS_IMP_MEST == null)
                    {
                        continue;
                    }
                    List<string> list = new List<string>();
                    foreach (HIS_IMP_MEST_MEDICINE item in group)
                    {
                        list.Add(new StringBuilder().Append("(").Append(LogCommonUtil.GetEventLogContent(EventLog.Enum.LoaiThuoc)).Append((hIS_MEDICINE_TYPE != null) ? hIS_MEDICINE_TYPE.MEDICINE_TYPE_NAME : medicine.MEDICINE_TYPE_ID.ToString())
                            .Append(".")
                            .Append(LogCommonUtil.GetEventLogContent(EventLog.Enum.SoLuong))
                            .Append(item.AMOUNT)
                            .Append(".")
                            .Append(LogCommonUtil.GetEventLogContent(EventLog.Enum.GiaNhap))
                            .Append(item.PRICE)
                            .Append(" ==> ")
                            .Append(medicine.IMP_PRICE)
                            .Append(".")
                            .Append(LogCommonUtil.GetEventLogContent(EventLog.Enum.VatNhap))
                            .Append(item.VAT_RATIO.GetValueOrDefault() * 100m)
                            .Append(" ==> ")
                            .Append(medicine.IMP_VAT_RATIO * 100m)
                            .Append(")")
                            .ToString());
                    }
                    string text = "Đồng bộ đơn giá theo thông tin lô thuốc " + string.Join(";", list);
                    new EventLogGenerator(EventLog.Enum.HisImpMest_SuaChiTietPhieuNhap, text).ImpMestCode(hIS_IMP_MEST.IMP_MEST_CODE).Run();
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
                if (isUpdated)
                {
                    hisImpMestMedicineUpdate.RollbackData();
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
