using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisAnticipate;
using MOS.MANAGER.HisMaterialType;
using MOS.MANAGER.HisMedicineType;
using MOS.MANAGER.HisSupplyOrder;
using MOS.MANAGER.HisSupplyOrderDetail;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisImpMest.Manu
{
    /// <summary>
    /// Kiem tra don dat hang doi chieu cua phieu nhap NCC (quy trinh cung ung).
    /// Khong co don doi chieu: xu ly nhu cu. Giao vuot luong dat khong chan o ban nay (Q10), may tram canh bao.
    /// </summary>
    class HisImpMestManuSupplyCheck : BusinessBase
    {
        private const int MAX_LENGTH__REPLACE_IMP_MEST_CODE = 50;

        internal HisImpMestManuSupplyCheck()
            : base()
        {
        }

        internal HisImpMestManuSupplyCheck(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Don ton tai va Da xac nhan dat, cung kho nhap, cung NCC, moi mat hang nhap deu co trong don.
        /// Chuan hoa ma phieu bi thay: bo khoang trang; khong chon don thi bo ma phieu bi thay.
        /// </summary>
        internal bool CheckSupplyOrder(HisImpMestManuSDO data, long mediStockId)
        {
            bool valid = true;
            try
            {
                HIS_IMP_MEST imp = data.ImpMest;
                if (!imp.SUPPLY_ORDER_ID.HasValue)
                {
                    imp.SUPPLY_REPLACE_IMP_MEST_CODE = null;
                    return true;
                }
                imp.SUPPLY_REPLACE_IMP_MEST_CODE = String.IsNullOrWhiteSpace(imp.SUPPLY_REPLACE_IMP_MEST_CODE) ? null : imp.SUPPLY_REPLACE_IMP_MEST_CODE.Trim();
                if (imp.SUPPLY_REPLACE_IMP_MEST_CODE != null && imp.SUPPLY_REPLACE_IMP_MEST_CODE.Length > MAX_LENGTH__REPLACE_IMP_MEST_CODE)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisImpMest_MaPhieuThayTheQuaDai, MAX_LENGTH__REPLACE_IMP_MEST_CODE.ToString());
                    return false;
                }

                HIS_SUPPLY_ORDER order = new HisSupplyOrderGet().GetById(imp.SUPPLY_ORDER_ID.Value);
                if (order == null || order.SUPPLY_ORDER_STT != HisSupplyOrderUtil.STT__DA_DAT)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisImpMest_DonDatHangKhongHopLeHoacDaHuy);
                    return false;
                }
                if (imp.IMP_MEST_TYPE_ID > 0 && imp.IMP_MEST_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_TYPE.ID__NCC)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisImpMest_ChiPhieuNhapNccDuocChonDonDatHang);
                    return false;
                }
                if (!HisAnticipateSupplyUtil.CheckMediStockInScope(param, order.MEDI_STOCK_ID))
                {
                    return false;
                }
                if (mediStockId != order.MEDI_STOCK_ID)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisImpMest_KhoNhapKhongKhopKhoDonDatHang);
                    return false;
                }
                if (imp.SUPPLIER_ID != order.SUPPLIER_ID)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisImpMest_NhaCungCapKhongKhopDonDatHang);
                    return false;
                }

                HisSupplyOrderDetailFilterQuery filter = new HisSupplyOrderDetailFilterQuery();
                filter.SUPPLY_ORDER_ID = order.ID;
                List<HIS_SUPPLY_ORDER_DETAIL> details = new HisSupplyOrderDetailGet().Get(filter) ?? new List<HIS_SUPPLY_ORDER_DETAIL>();
                HashSet<long> metyIds = new HashSet<long>(details.Where(o => o.MEDICINE_TYPE_ID.HasValue).Select(o => o.MEDICINE_TYPE_ID.Value));
                HashSet<long> matyIds = new HashSet<long>(details.Where(o => o.MATERIAL_TYPE_ID.HasValue).Select(o => o.MATERIAL_TYPE_ID.Value));

                HisMedicineWithPatySDO badMedicine = data.ManuMedicines != null
                    ? data.ManuMedicines.FirstOrDefault(o => o != null && o.Medicine != null && !metyIds.Contains(o.Medicine.MEDICINE_TYPE_ID)) : null;
                if (badMedicine != null)
                {
                    HIS_MEDICINE_TYPE t = new HisMedicineTypeGet().GetById(badMedicine.Medicine.MEDICINE_TYPE_ID);
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisImpMest_MatHangKhongCoTrongDonDatHang,
                        t != null ? t.MEDICINE_TYPE_NAME : badMedicine.Medicine.MEDICINE_TYPE_ID.ToString(), order.SUPPLY_ORDER_CODE);
                    return false;
                }
                HisMaterialWithPatySDO badMaterial = data.ManuMaterials != null
                    ? data.ManuMaterials.FirstOrDefault(o => o != null && o.Material != null && !matyIds.Contains(o.Material.MATERIAL_TYPE_ID)) : null;
                if (badMaterial != null)
                {
                    HIS_MATERIAL_TYPE t = new HisMaterialTypeGet().GetById(badMaterial.Material.MATERIAL_TYPE_ID);
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisImpMest_MatHangKhongCoTrongDonDatHang,
                        t != null ? t.MATERIAL_TYPE_NAME : badMaterial.Material.MATERIAL_TYPE_ID.ToString(), order.SUPPLY_ORDER_CODE);
                    return false;
                }
                if (data.ManuBloods != null && data.ManuBloods.Count > 0)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisImpMest_MatHangKhongCoTrongDonDatHang, "Máu", order.SUPPLY_ORDER_CODE);
                    return false;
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

        /// <summary>
        /// Sua phieu nhap NCC (ManuUpdate): kho va loai nhap lay theo phieu hien tai (2 cot nay khong cho sua)
        /// </summary>
        internal bool CheckSupplyOrderForUpdate(HisImpMestManuSDO data, ref HIS_IMP_MEST raw)
        {
            raw = new HisImpMestGet().GetById(data.ImpMest.ID);
            if (raw == null)
            {
                BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                return false;
            }
            data.ImpMest.IMP_MEST_TYPE_ID = raw.IMP_MEST_TYPE_ID;
            return this.CheckSupplyOrder(data, raw.MEDI_STOCK_ID);
        }

        /// <summary>
        /// Sua thong tin phieu nhap NCC (ManuUpdateInfo) khong doi don doi chieu; doi NCC thi NCC moi phai trung NCC cua don
        /// </summary>
        internal bool CheckSupplierOfOrder(HIS_IMP_MEST raw, long? newSupplierId)
        {
            bool valid = true;
            try
            {
                if (!raw.SUPPLY_ORDER_ID.HasValue || raw.SUPPLIER_ID == newSupplierId)
                {
                    return true;
                }
                HIS_SUPPLY_ORDER order = new HisSupplyOrderGet().GetById(raw.SUPPLY_ORDER_ID.Value);
                if (order != null && order.SUPPLIER_ID != newSupplierId)
                {
                    MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisImpMest_NhaCungCapKhongKhopDonDatHang);
                    return false;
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
    }
}
