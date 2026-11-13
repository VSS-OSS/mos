using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisSereServ.BedTemp
{
    /// <summary>
    /// Buoc goi bo phan bo o che do tam tinh sau khi cac nghiep vu
    /// tao / sua / xoa lich su giuong, ra buong, chi dinh dich vu giuong hoan tat (muc B.3.1.4).
    ///
    /// Toan ven du lieu: bo phan bo tinh trong bo nho roi ghi mot lan, nen loi xay ra
    /// truoc buoc ghi thi khong co du lieu nao bi sua do. Khi do CHI ghi canh bao,
    /// KHONG lam hong nghiep vu chinh - tao / sua / xoa lich su giuong van thanh cong
    /// </summary>
    class BedTempRecalcHook : BusinessBase
    {
        /// <summary>
        /// Canh bao tra ve khi khong cap nhat duoc so luong tam tinh
        /// </summary>
        internal const string WARNING_RECALC_FAILED
            = "Chua cap nhat duoc so luong giuong tam tinh, vui long bam Tinh lai tien giuong";

        private BedTempAllocator allocator;

        internal BedTempRecalcHook()
            : base()
        {
        }

        internal BedTempRecalcHook(CommonParam param)
            : base(param)
        {
        }

        /// <summary>
        /// Chay bo phan bo tam tinh cho toan dot.
        /// KHONG bao gio nem loi va KHONG lam that bai nghiep vu goi -
        /// that bai chi sinh canh bao (muc B.3.1.4)
        /// </summary>
        /// <param name="treatment">Ho so dieu tri</param>
        /// <param name="bedRoomOutTime">Gio ra buong (neu co) - lay gio lon hon giua no va gio hien tai</param>
        internal void Run(HIS_TREATMENT treatment, long? bedRoomOutTime = null)
        {
            try
            {
                if (!BedTempAllocator.CanRun(treatment))
                {
                    return;
                }

                //Gio ra = gio hien tai, hoac gio ra buong neu lon hon
                long now = Inventec.Common.DateTime.Get.Now() ?? 0;
                long outTime = (bedRoomOutTime.HasValue && bedRoomOutTime.Value > now) ? bedRoomOutTime.Value : now;

                BedTempAllocateParam allocateParam = new BedTempAllocateParam();
                allocateParam.Treatment = treatment;
                allocateParam.Mode = BedTempAllocateMode.Temporary;
                allocateParam.OutTime = outTime;
                allocateParam.IsPreview = false;
                //Khong ke cong kham o cac diem goi nay - viec ke cong kham
                //chi thuc hien tai chuyen khoa / ket thuc dieu tri
                allocateParam.AllowCreateExamService = false;

                this.allocator = new BedTempAllocator(param);
                BedTempAllocateResult result = this.allocator.Run(allocateParam);

                if (result == null || !result.Success)
                {
                    //Loi trong buoc ghi -> hoan tac phan ghi cua bo phan bo,
                    //giu nguyen ket qua nghiep vu chinh
                    this.allocator.RollbackData();
                    LogSystem.Warn(WARNING_RECALC_FAILED
                        + LogUtil.TraceData("treatmentId", treatment.ID));
                    return;
                }

                if (result.Warnings != null)
                {
                    result.Warnings.ForEach(o => LogSystem.Warn("Tinh lai tien giuong tam tinh: " + o));
                }
            }
            catch (Exception ex)
            {
                //Khong lam hong nghiep vu chinh
                LogSystem.Error(ex);
            }
        }

        /// <summary>
        /// Chay bo phan bo tam tinh theo ma ho so dieu tri
        /// </summary>
        internal void RunByTreatmentId(long treatmentId, long? bedRoomOutTime = null)
        {
            try
            {
                if (treatmentId <= 0)
                {
                    return;
                }

                HIS_TREATMENT treatment = new MOS.MANAGER.HisTreatment.HisTreatmentGet(param).GetById(treatmentId);
                if (treatment == null)
                {
                    return;
                }

                this.Run(treatment, bedRoomOutTime);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
        }
    }
}
