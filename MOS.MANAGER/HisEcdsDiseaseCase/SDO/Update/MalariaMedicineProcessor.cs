using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisEcdsMalariaMedicine;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisEcdsDiseaseCase.SDO.Update
{
    /// <summary>
    /// Xu ly danh sach thuoc sot ret (con) khi CAP NHAT: diff Insert/Update/Delete theo ID
    /// (mau AllergenicProcessor cua HisAllergyCard).
    /// </summary>
    class MalariaMedicineProcessor : BusinessBase
    {
        private HisEcdsMalariaMedicineCreate create;
        private HisEcdsMalariaMedicineUpdate update;
        private HisEcdsMalariaMedicineTruncate truncate;

        // Giu danh sach da xoa de rollback (tao lai - best effort, ID se thay doi)
        private List<HIS_ECDS_MALARIA_MEDICINE> deletedItems = new List<HIS_ECDS_MALARIA_MEDICINE>();

        internal MalariaMedicineProcessor()
            : base()
        {
            this.Init();
        }

        internal MalariaMedicineProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.create = new HisEcdsMalariaMedicineCreate(param);
            this.update = new HisEcdsMalariaMedicineUpdate(param);
            this.truncate = new HisEcdsMalariaMedicineTruncate(param);
        }

        internal bool Run(long ecdsDiseaseCaseId, List<HIS_ECDS_MALARIA_MEDICINE> items)
        {
            bool result = false;
            try
            {
                items = items ?? new List<HIS_ECDS_MALARIA_MEDICINE>();
                items.ForEach(o => o.ECDS_DISEASE_CASE_ID = ecdsDiseaseCaseId);

                // Con dang co trong DB theo cha
                List<HIS_ECDS_MALARIA_MEDICINE> olds = new HisEcdsMalariaMedicineGet(param).Get(
                    new HisEcdsMalariaMedicineFilterQuery() { ECDS_DISEASE_CASE_ID = ecdsDiseaseCaseId })
                    ?? new List<HIS_ECDS_MALARIA_MEDICINE>();

                List<HIS_ECDS_MALARIA_MEDICINE> inserts = items.Where(o => o.ID <= 0).ToList();
                List<HIS_ECDS_MALARIA_MEDICINE> updates = items.Where(o => o.ID > 0).ToList();

                // ID sua phai thuoc cha nay
                foreach (var u in updates)
                {
                    if (!olds.Exists(o => o.ID == u.ID))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("HIS_ECDS_MALARIA_MEDICINE ID khong thuoc ca benh: " + u.ID);
                    }
                }

                // XOA = co trong DB nhung khong con trong danh sach sua
                List<HIS_ECDS_MALARIA_MEDICINE> deletes = olds.Where(o => !updates.Exists(u => u.ID == o.ID)).ToList();

                if (IsNotNullOrEmpty(inserts) && !this.create.CreateList(inserts))
                {
                    throw new Exception("Them HIS_ECDS_MALARIA_MEDICINE that bai. Ket thuc nghiep vu");
                }
                if (IsNotNullOrEmpty(updates) && !this.update.UpdateList(updates))
                {
                    throw new Exception("Cap nhat HIS_ECDS_MALARIA_MEDICINE that bai. Ket thuc nghiep vu");
                }
                if (IsNotNullOrEmpty(deletes))
                {
                    if (!this.truncate.TruncateList(deletes))
                    {
                        throw new Exception("Xoa HIS_ECDS_MALARIA_MEDICINE that bai. Ket thuc nghiep vu");
                    }
                    this.deletedItems.AddRange(deletes);
                }

                result = true;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        internal void RollbackData()
        {
            try
            {
                this.update.RollbackData();
                this.create.RollbackData();

                // TODO: khoi phuc ban ghi da xoa (best-effort, ID moi tu sequence)
                if (IsNotNullOrEmpty(this.deletedItems))
                {
                    var restore = new HisEcdsMalariaMedicineCreate(param);
                    if (!restore.CreateList(this.deletedItems))
                    {
                        LogSystem.Warn("Rollback (khoi phuc) HIS_ECDS_MALARIA_MEDICINE da xoa that bai, can kiem tra lai.");
                    }
                    this.deletedItems = null;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
