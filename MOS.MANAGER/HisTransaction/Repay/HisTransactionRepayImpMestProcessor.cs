using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMest.Common.Get;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisImpMest;
using MOS.MANAGER.HisImpMestMaterial;
using MOS.MANAGER.HisImpMestMedicine;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTransaction.Repay
{
    /// <summary>
    /// Xu ly phieu nhap kho cho luong nhap lai xuat ban (TSD):
    /// - Validate phieu nhap ton tai va phai la nhap lai tu xuat ban
    /// - Tinh tong tien hoan tra qua FK TH_EXP_MEST_MATERIAL_ID / TH_EXP_MEST_MEDICINE_ID
    ///   (ap dung cho ca vat tu va thuoc, khong phu thuoc SERIAL_NUMBER)
    /// </summary>
    class HisTransactionRepayImpMestProcessor : BusinessBase
    {
        private static readonly List<long> SALE_EXP_MEST_TYPE_IDs = new List<long>
        {
            IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BAN,
            IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DDT,
            IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DM,
            IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DPK,
            IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__DTT
        };

        private static readonly List<long> ALLOWED_IMP_MEST_TYPE_IDs = new List<long>
        {
            IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_TYPE.ID__KHAC,
            IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_TYPE.ID__BTL
        };

        internal HisTransactionRepayImpMestProcessor(CommonParam param)
            : base(param)
        {
        }

        internal bool Resolve(long impMestId, ref decimal computedAmount, ref HIS_IMP_MEST recentImpMest)
        {
            try
            {
                HIS_IMP_MEST impMest = new HisImpMestGet().GetById(impMestId);
                if (impMest == null)
                {
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_PhieuNhapKhongTonTai);
                    LogSystem.Warn("Phieu nhap khong ton tai. impMestId=" + impMestId);
                    return false;
                }

                if (!ALLOWED_IMP_MEST_TYPE_IDs.Contains(impMest.IMP_MEST_TYPE_ID))
                {
                    MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTransaction_PhieuNhapKhongHopLeDeHoanUng);
                    LogSystem.Warn("Phieu nhap khong phai nhap lai tu xuat ban. impMestId=" + impMestId
                        + ", IMP_MEST_TYPE_ID=" + impMest.IMP_MEST_TYPE_ID);
                    return false;
                }

                List<HIS_IMP_MEST_MATERIAL> impMaterials = new HisImpMestMaterialGet().GetByImpMestId(impMestId);
                List<HIS_IMP_MEST_MEDICINE> impMedicines = new HisImpMestMedicineGet().GetByImpMestId(impMestId);

                List<long> thMaterialIds = impMaterials != null
                    ? impMaterials.Where(o => o.TH_EXP_MEST_MATERIAL_ID.HasValue)
                                  .Select(o => o.TH_EXP_MEST_MATERIAL_ID.Value).Distinct().ToList()
                    : new List<long>();
                List<long> thMedicineIds = impMedicines != null
                    ? impMedicines.Where(o => o.TH_EXP_MEST_MEDICINE_ID.HasValue)
                                  .Select(o => o.TH_EXP_MEST_MEDICINE_ID.Value).Distinct().ToList()
                    : new List<long>();

                //if (!IsNotNullOrEmpty(thMaterialIds) && !IsNotNullOrEmpty(thMedicineIds))
                //{
                //    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                //    LogSystem.Warn("Phieu nhap khong phai nhap lai tu xuat ban (khong co dong nao tham chieu phieu xuat goc). impMestId=" + impMestId);
                //    return false;
                //}

                List<HIS_EXP_MEST_MATERIAL> expMaterials = IsNotNullOrEmpty(thMaterialIds)
                    ? new HisExpMestMaterialGet().GetByIds(thMaterialIds)
                    : new List<HIS_EXP_MEST_MATERIAL>();
                List<HIS_EXP_MEST_MEDICINE> expMedicines = IsNotNullOrEmpty(thMedicineIds)
                    ? new HisExpMestMedicineGet().GetByIds(thMedicineIds)
                    : new List<HIS_EXP_MEST_MEDICINE>();

                List<long> expMestIds = (expMaterials != null ? expMaterials.Where(o => o.EXP_MEST_ID.HasValue).Select(o => o.EXP_MEST_ID.Value) : Enumerable.Empty<long>())
                    .Concat(expMedicines != null ? expMedicines.Where(o => o.EXP_MEST_ID.HasValue).Select(o => o.EXP_MEST_ID.Value) : Enumerable.Empty<long>())
                    .Distinct().ToList();

                List<HIS_EXP_MEST> expMests = IsNotNullOrEmpty(expMestIds)
                    ? new HisExpMestGet().GetByIds(expMestIds)
                    : new List<HIS_EXP_MEST>();
                List<long> saleExpMestIds = expMests != null
                    ? expMests.Where(o => SALE_EXP_MEST_TYPE_IDs.Contains(o.EXP_MEST_TYPE_ID)).Select(o => o.ID).ToList()
                    : new List<long>();

                // Chi phieu "ban tra lai" (BTL) moi bat buoc truy ve phieu xuat ban goc.
                // Phieu KHAC nhap tay khong gan voi phieu xuat nen TH_EXP_MEST_*_ID luon NULL.
                bool isReturnFromSale = impMest.IMP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_IMP_MEST_TYPE.ID__BTL;

                if (isReturnFromSale && !IsNotNullOrEmpty(saleExpMestIds))
                {
                    BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                    LogSystem.Warn("Phieu nhap khong phai nhap lai tu xuat ban (khong tim thay phieu xuat ban goc). impMestId=" + impMestId);
                    return false;
                }

                // Tinh tong tien hoan tu chinh phieu nhap: PRICE/VAT_RATIO lay ngay tren dong nhap,
                // KHONG dung gia phieu xuat ban goc (theo thiet ke 3.2.1).
                // BTL: chi cong cac dong co lien ket xuat ban; KHAC: cong tat ca cac dong.
                decimal total = 0;
                if (impMaterials != null)
                {
                    foreach (HIS_IMP_MEST_MATERIAL imp in impMaterials.Where(o => !isReturnFromSale || o.TH_EXP_MEST_MATERIAL_ID.HasValue))
                    {
                        decimal price = imp.PRICE ?? 0;
                        decimal vatRatio = imp.VAT_RATIO ?? 0;
                        total += imp.AMOUNT * price * (1 + vatRatio);
                    }
                }
                if (impMedicines != null)
                {
                    foreach (HIS_IMP_MEST_MEDICINE imp in impMedicines.Where(o => !isReturnFromSale || o.TH_EXP_MEST_MEDICINE_ID.HasValue))
                    {
                        decimal price = imp.PRICE ?? 0;
                        decimal vatRatio = imp.VAT_RATIO ?? 0;
                        total += imp.AMOUNT * price * (1 + vatRatio);
                    }
                }

                computedAmount = total;
                recentImpMest = impMest;
                return true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }
    }
}
