using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMest.Common.Delete;
using MOS.MANAGER.HisExpMest.Common.Export;
using MOS.MANAGER.HisExpMest.Common.Unapprove;
using MOS.MANAGER.HisExpMest.Common.Unexport;
using MOS.MANAGER.HisExpMestMaterial;
using MOS.MANAGER.HisExpMestMedicine;
using MOS.MANAGER.HisMediStock.PastMonthSlip;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisExpMest.PharmacyCashier.ExpCancel
{
    class PharmacyCashierExpCancel: BusinessBase
    {
        HisExpMestUnexport hisExpMestUnexport;
        HisExpMestUnapprove hisExpMestUnapprove;
        HisExpMestTruncate hisExpMestTruncate;

        internal PharmacyCashierExpCancel()
            : base()
        {
            this.Init();
        }

        internal PharmacyCashierExpCancel(CommonParam param)
            : base(param)
        {
            this.Init();
        }

        private void Init()
        {
            this.hisExpMestUnexport = new HisExpMestUnexport(param);
            this.hisExpMestUnapprove = new HisExpMestUnapprove(param);
            this.hisExpMestTruncate = new HisExpMestTruncate(param);
        }

        internal bool Run(PharmacyCashierExpCancelSDO sdo)
        {
            bool result = false;
            try
            {
                HIS_EXP_MEST expMest = null;
                bool valid = true;
                PharmacyCashierExpCancelCheck checker = new PharmacyCashierExpCancelCheck(param);
                valid = valid && checker.IsValidExpMest(sdo, ref expMest);
                valid = valid && this.CheckPastMonth(expMest, sdo.CancelReason);//60759

                if (valid)
                {
                    HisExpMestSDO expSdo = new HisExpMestSDO();
                    expSdo.ExpMestId = expMest.ID;
                    expSdo.ReqRoomId = sdo.WorkingRoomId;
                    expSdo.CancelReason = sdo.CancelReason;//60759

                    if (expMest.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE)
                    {
                        this.hisExpMestUnexport.Run(expSdo, ref expMest);
                    }
                    if (expMest.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE)
                    {
                        this.hisExpMestUnapprove.Run(expSdo, ref  expMest);
                    }
                    if (expMest.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__REQUEST)
                    {
                        result = this.hisExpMestTruncate.Truncate(expSdo, false);
                    }
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
            }
            return result;
        }

        /// <summary>
        /// 60759: huy phieu ban gom huy thuc xuat roi huy duyet, moi buoc tu kiem tra rieng. Kiem tra TRUOC ca 2 buoc
        /// de khong dung giua chung (da huy thuc xuat nhung bi chan o buoc huy duyet), theo dung thu tu va thong bao
        /// cua tung buoc: phieu da hoan thanh thi xet huy thuc xuat truoc (theo ngay thuc xuat), sau do moi xet huy duyet
        /// (theo ngay duyet som nhat cua moi dong, vi sau khi huy thuc xuat moi dong deu bi huy duyet).
        /// </summary>
        private bool CheckPastMonth(HIS_EXP_MEST expMest, string cancelReason)
        {
            try
            {
                if (!Config.HisMediStockCFG.IS_RESTRICT_CANCEL_PAST_MONTH_SLIP || expMest == null
                    || (expMest.EXP_MEST_STT_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE
                        && expMest.EXP_MEST_STT_ID != IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__EXECUTE))
                {
                    return true;
                }
                List<HIS_EXP_MEST_MEDICINE> medicines = new HisExpMestMedicineGet().GetByExpMestId(expMest.ID);
                List<HIS_EXP_MEST_MATERIAL> materials = new HisExpMestMaterialGet().GetByExpMestId(expMest.ID);
                if (HisMediStockPastMonthSlipCheck.HasExportedRowInPeriod(medicines, materials, null))
                {
                    return true;//60759: da chot ky -> de buoc huy thuc xuat bao khoa ky (uu tien khoa ky)
                }
                List<PastMonthSlipData> pastSlips = null;
                string pastReason = null;
                HisMediStockPastMonthSlipCheck pastChecker = new HisMediStockPastMonthSlipCheck(param);
                if (expMest.EXP_MEST_STT_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_STT.ID__DONE
                    && !pastChecker.IsAllowCancel(PastMonthSlipAction.HUY_THUC_XUAT,
                        new List<PastMonthSlipData>() { HisMediStockPastMonthSlipCheck.ByExportTime(expMest, medicines, materials, null) },
                        cancelReason, ref pastSlips, ref pastReason))
                {
                    return false;//phieu da thuc xuat: bao nhu buoc huy thuc xuat
                }
                return pastChecker.IsAllowCancel(PastMonthSlipAction.HUY_DUYET,
                    new List<PastMonthSlipData>() { HisMediStockPastMonthSlipCheck.ByFirstApprovalTime(expMest, medicines, materials, null) },
                    cancelReason, ref pastSlips, ref pastReason);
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
