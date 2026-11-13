using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisEcdsTravelHistory;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisEcdsDiseaseCase.SDO.Update
{
    /// <summary>
    /// Xu ly danh sach lich su di chuyen (con) khi CAP NHAT: diff Insert/Update/Delete theo ID
    /// (mau AllergenicProcessor cua HisAllergyCard).
    /// </summary>
    class TravelHistoryProcessor : BusinessBase
    {
        private HisEcdsTravelHistoryCreate create;
        private HisEcdsTravelHistoryUpdate update;
        private HisEcdsTravelHistoryTruncate truncate;

        // Giu danh sach da xoa de rollback (tao lai - best effort, ID se thay doi)
        private List<HIS_ECDS_TRAVEL_HISTORY> deletedItems = new List<HIS_ECDS_TRAVEL_HISTORY>();

        internal TravelHistoryProcessor()
            : base()
        {
            this.Init();
        }

        internal TravelHistoryProcessor(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.create = new HisEcdsTravelHistoryCreate(param);
            this.update = new HisEcdsTravelHistoryUpdate(param);
            this.truncate = new HisEcdsTravelHistoryTruncate(param);
        }

        internal bool Run(long ecdsDiseaseCaseId, List<HIS_ECDS_TRAVEL_HISTORY> items)
        {
            bool result = false;
            try
            {
                items = items ?? new List<HIS_ECDS_TRAVEL_HISTORY>();
                items.ForEach(o => o.ECDS_DISEASE_CASE_ID = ecdsDiseaseCaseId);

                // Con dang co trong DB theo cha
                List<HIS_ECDS_TRAVEL_HISTORY> olds = new HisEcdsTravelHistoryGet(param).Get(
                    new HisEcdsTravelHistoryFilterQuery() { ECDS_DISEASE_CASE_ID = ecdsDiseaseCaseId })
                    ?? new List<HIS_ECDS_TRAVEL_HISTORY>();

                List<HIS_ECDS_TRAVEL_HISTORY> inserts = items.Where(o => o.ID <= 0).ToList();
                List<HIS_ECDS_TRAVEL_HISTORY> updates = items.Where(o => o.ID > 0).ToList();

                // ID sua phai thuoc cha nay
                foreach (var u in updates)
                {
                    if (!olds.Exists(o => o.ID == u.ID))
                    {
                        BugUtil.SetBugCode(param, LibraryBug.Bug.Enum.DuLieuDauVaoKhongHopLe);
                        throw new Exception("HIS_ECDS_TRAVEL_HISTORY ID khong thuoc ca benh: " + u.ID);
                    }
                }

                // XOA = co trong DB nhung khong con trong danh sach sua
                List<HIS_ECDS_TRAVEL_HISTORY> deletes = olds.Where(o => !updates.Exists(u => u.ID == o.ID)).ToList();

                if (IsNotNullOrEmpty(inserts) && !this.create.CreateList(inserts))
                {
                    throw new Exception("Them HIS_ECDS_TRAVEL_HISTORY that bai. Ket thuc nghiep vu");
                }
                if (IsNotNullOrEmpty(updates) && !this.update.UpdateList(updates))
                {
                    throw new Exception("Cap nhat HIS_ECDS_TRAVEL_HISTORY that bai. Ket thuc nghiep vu");
                }
                if (IsNotNullOrEmpty(deletes))
                {
                    if (!this.truncate.TruncateList(deletes))
                    {
                        throw new Exception("Xoa HIS_ECDS_TRAVEL_HISTORY that bai. Ket thuc nghiep vu");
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
                    var restore = new HisEcdsTravelHistoryCreate(param);
                    if (!restore.CreateList(this.deletedItems))
                    {
                        LogSystem.Warn("Rollback (khoi phuc) HIS_ECDS_TRAVEL_HISTORY da xoa that bai, can kiem tra lai.");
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
