using Inventec.Common.Logging;
using Inventec.Core;
using MOS.DAO.StagingObject;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisTransaction;
using MOS.MANAGER.HisTreatment.ApproveFinish;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisTreatment.PayBeforeFinish
{
    /// <summary>
    /// Dung chung cho tinh nang thanh toan vien phi truoc khi ket thuc dieu tri.
    /// Xem PTTK_TBD_Thanh_Toan_Vien_Phi_Truoc_Ket_Thuc_Dieu_Tri.
    ///
    /// Khoa cau hinh MOS.HIS_TREATMENT.PAY_BEFORE_FINISH_OPTION mac dinh tat.
    /// Moi ham o day deu thoat som khi cau hinh tat de khong phat sinh truy van voi vien khac.
    /// </summary>
    class PayBeforeFinishUtil : BusinessBase
    {
        internal PayBeforeFinishUtil()
            : base()
        {

        }

        internal PayBeforeFinishUtil(CommonParam paramUtil)
            : base(paramUtil)
        {

        }

        /// <summary>
        /// Ho so co thuoc dien bi rang buoc hoan tat vien phi truoc khi ket thuc dieu tri hay khong.
        /// Theo QT06 va QT06b: chi ap voi ho so NOI TRU thoa mot trong hai:
        ///  - da tung duoc duyet du dieu kien ra vien (dang duyet hoac tung co nhat ky duyet);
        ///  - da tung phat sinh hoa don THANH TOAN VIEN PHI, KE CA hoa don sau do da bi huy.
        /// </summary>
        internal bool IsInScope(HIS_TREATMENT treatment)
        {
            try
            {
                if (!HisTreatmentCFG.IS_PAY_BEFORE_FINISH)
                {
                    return false;
                }

                if (treatment == null)
                {
                    return false;
                }

                if (treatment.TDL_TREATMENT_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU)
                {
                    return false;
                }

                if (treatment.IS_APPROVE_FINISH == Constant.IS_TRUE)
                {
                    return true;
                }

                if (this.HasApproveFinishHistory(treatment.ID))
                {
                    return true;
                }

                return this.HasAnyBill(treatment.ID);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        /// <summary>
        /// Ho so da tung co nhat ky duyet du dieu kien ra vien hay chua.
        /// Bat duoc ca truong hop da duyet roi bo duyet.
        /// </summary>
        internal bool HasApproveFinishHistory(long treatmentId)
        {
            try
            {
                HisTreatmentLogTypeSO logTypeSearch = new HisTreatmentLogTypeSO();
                HIS_TREATMENT_LOG_TYPE logType = DAOWorker.HisTreatmentLogTypeDAO.GetByCode(
                    HisTreatmentApproveFinishLogger.LOG_TYPE_CODE__APPROVE_FINISH, logTypeSearch);
                if (logType == null)
                {
                    return false;
                }

                MOS.MANAGER.HisTreatmentLogging.HisTreatmentLoggingFilterQuery filter =
                    new MOS.MANAGER.HisTreatmentLogging.HisTreatmentLoggingFilterQuery();
                filter.TREATMENT_ID = treatmentId;
                filter.TREATMENT_LOG_TYPE_ID = logType.ID;

                List<HIS_TREATMENT_LOGGING> loggings = new MOS.MANAGER.HisTreatmentLogging.HisTreatmentLoggingGet(param).Get(filter);
                return IsNotNullOrEmpty(loggings);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        /// <summary>
        /// Ho so da tung phat sinh hoa don thanh toan VIEN PHI hay chua, KHONG xet trang thai huy (huong B - QT06b).
        /// </summary>
        internal bool HasAnyBill(long treatmentId)
        {
            return this.ExistsBill(treatmentId, null);
        }

        /// <summary>
        /// Ho so co hoa don thanh toan VIEN PHI con hieu luc hay khong (bo qua hoa don da huy).
        /// </summary>
        internal bool HasActiveBill(long treatmentId)
        {
            return this.ExistsBill(treatmentId, false);
        }

        private bool ExistsBill(long treatmentId, bool? isCancel)
        {
            try
            {
                HisTransactionFilterQuery filter = new HisTransactionFilterQuery();
                filter.TREATMENT_ID = treatmentId;
                filter.TRANSACTION_TYPE_ID = IMSys.DbConfig.HIS_RS.HIS_TRANSACTION_TYPE.ID__TT;
                filter.IS_DELETE = Constant.IS_FALSE;
                //Chi tinh giao dich thu VIEN PHI cua chinh ho so.
                //"Thanh toan khac", thu ban thuoc, thu vac-xin cung la loai TT nhung co SALE_TYPE_ID,
                //khong phai tien vien phi nen khong duoc keo ho so vao dien ap dung.
                filter.HAS_SALE_TYPE_ID = false;
                if (isCancel.HasValue)
                {
                    filter.IS_CANCEL = isCancel.Value;
                }

                List<HIS_TRANSACTION> transactions = new HisTransactionGet(param).Get(filter);
                return IsNotNullOrEmpty(transactions);
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        /// <summary>
        /// Kiem tra dieu kien ke them cho ho so da co hoa don (QT16).
        /// Tra ve true la duoc phep ghi du lieu. Tra ve false khi ho so da co hoa don con hieu luc
        /// ma nguoi dung chua xac nhan - khi do thao tac bi giu lai va param mang cau canh bao,
        /// man hinh hoi lai roi gui lai cung thao tac kem co xac nhan.
        /// </summary>
        internal bool IsConfirmedAddAfterBill(long treatmentId, bool? isConfirmAddAfterBill)
        {
            try
            {
                HisTreatmentCFG.PayBeforeFinishOption option = HisTreatmentCFG.PAY_BEFORE_FINISH_OPTION;
                if (option == HisTreatmentCFG.PayBeforeFinishOption.DISABLED)
                {
                    return true;
                }

                //Nguoi dung da dong y ke them, khong can truy van lai.
                //Muc chan han thi co xac nhan khong co tac dung.
                if (isConfirmAddAfterBill.HasValue && isConfirmAddAfterBill.Value
                    && option == HisTreatmentCFG.PayBeforeFinishOption.WARNING)
                {
                    return true;
                }

                if (treatmentId <= 0)
                {
                    return true;
                }

                HIS_TREATMENT treatment = new HisTreatmentGet(param).GetById(treatmentId, new HisTreatmentFilterQuery());
                if (!this.MustWarnAddAfterBill(treatment))
                {
                    return true;
                }

                if (option == HisTreatmentCFG.PayBeforeFinishOption.WARNING)
                {
                    MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_DaCoHoaDon___XacNhanKeThem);
                    return false;
                }

                MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisTreatment_DaCoHoaDon___KhongChoKeThem);
                return false;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                return false;
            }
        }

        /// <summary>
        /// Can canh bao khi ke them cho ho so hay khong: cau hinh bat,
        /// ho so da co hoa don con hieu luc va chua ket thuc dieu tri.
        ///
        /// Da ket thuc hay chua phai xet IS_PAUSE, KHONG duoc xet OUT_TIME:
        /// luu tam o man Ket thuc dieu tri cung ghi OUT_TIME nhung chua ket thuc that,
        /// chi khi ket thuc that HisTreatmentFinish moi dat IS_PAUSE = 1.
        /// Khoa hay tich "Du DK ra vien" roi luu tam truoc khi thu tien la ca pho bien,
        /// xet nham OUT_TIME thi dung truong hop can chan lai bi lot.
        /// </summary>
        internal bool MustWarnAddAfterBill(HIS_TREATMENT treatment)
        {
            try
            {
                if (!HisTreatmentCFG.IS_PAY_BEFORE_FINISH)
                {
                    return false;
                }

                if (treatment == null || treatment.IS_PAUSE == Constant.IS_TRUE)
                {
                    return false;
                }

                //Tinh nang chi ap cho ho so NOI TRU. Khong loc o day thi moi ca kham da thu tien
                //ma ke them deu bi hoi lai - lam phien phong kham va nam ngoai pham vi yeu cau.
                if (treatment.TDL_TREATMENT_TYPE_ID != IMSys.DbConfig.HIS_RS.HIS_TREATMENT_TYPE.ID__DTNOITRU)
                {
                    return false;
                }

                return this.HasActiveBill(treatment.ID);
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
