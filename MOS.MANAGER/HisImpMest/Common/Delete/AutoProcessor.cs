using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.HisExpMest.Common;
using MOS.MANAGER.HisExpMest.Common.Unexport;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MOS.MANAGER.HisImpMest.Common.Delete
{
    class AutoProcessor : BusinessBase
    {
        internal AutoProcessor()
            : base()
        {

        }

        internal AutoProcessor(CommonParam param)
            : base(param)
        {

        }

        internal bool Run(HIS_EXP_MEST expMest)
        {
            return this.Run(expMest, null);
        }

        /// <summary>
        /// 60759: ly do huy thuc xuat tu dong khi xoa phieu nhap chuyen kho
        /// </summary>
        internal static string BuildCancelReason(string impMestCode)
        {
            return "Xóa phiếu nhập chuyển kho" + (string.IsNullOrWhiteSpace(impMestCode) ? "" : " " + impMestCode);
        }

        /// <summary>
        /// 60759: phieu xuat chuyen kho nay co bi tu dong huy thuc xuat khi xoa phieu nhap chuyen kho cua no hay khong
        /// (cung dieu kien voi Run, chua xet con phieu nhap khac).
        /// </summary>
        internal static bool IsAutoUnexport(HIS_EXP_MEST expMest)
        {
            if (expMest == null || !HisExpMestConstant.CHMS_EXP_MEST_TYPE_IDs.Contains(expMest.EXP_MEST_TYPE_ID)
                || expMest.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BL)
            {
                return false;
            }
            V_HIS_MEDI_STOCK mediStock = Config.HisMediStockCFG.DATA != null ? Config.HisMediStockCFG.DATA.FirstOrDefault(o => o.ID == expMest.IMP_MEDI_STOCK_ID) : null;
            return mediStock != null && mediStock.IS_AUTO_CREATE_CHMS_IMP == MOS.UTILITY.Constant.IS_TRUE;
        }

        /// <summary>
        /// impMestCode: ma phieu nhap chuyen kho vua xoa, dung lam ly do huy thuc xuat tu dong (60759)
        /// </summary>
        internal bool Run(HIS_EXP_MEST expMest, string impMestCode)
        {
            bool result = true;
            try
            {
                if (expMest != null && HisExpMestConstant.CHMS_EXP_MEST_TYPE_IDs.Contains(expMest.EXP_MEST_TYPE_ID))
                {
                    if (expMest.EXP_MEST_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_EXP_MEST_TYPE.ID__BL)
                    {
                        return result;
                    }
                    V_HIS_MEDI_STOCK mediStock = Config.HisMediStockCFG.DATA.FirstOrDefault(o => o.ID == expMest.IMP_MEDI_STOCK_ID);
                    if (mediStock == null)
                    {
                        throw new Exception("Khong lay duoc V_HIS_MEDI_STOCK theo id: " + expMest.IMP_MEDI_STOCK_ID);
                    }
                    if (mediStock.IS_AUTO_CREATE_CHMS_IMP == MOS.UTILITY.Constant.IS_TRUE && this.CheckHasNotImpMest(expMest))
                    {
                        HIS_EXP_MEST resultData = null;
                        HisExpMestSDO sdo = new HisExpMestSDO();
                        sdo.ExpMestId = expMest.ID;
                        sdo.ReqRoomId = expMest.REQ_ROOM_ID;
                        sdo.CancelReason = BuildCancelReason(impMestCode);//60759
                        if (!new HisExpMestUnexport().Run(sdo, true, ref resultData))
                        {
                            throw new Exception("Tu dong huy thuc xuat phieu xuat chuyen kho that bai ExpMestCode: " + expMest.EXP_MEST_CODE);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }

        private bool CheckHasNotImpMest(HIS_EXP_MEST expMest)
        {
            bool result = true;
            try
            {
                List<HIS_IMP_MEST> chmsImpMests = new HisImpMestGet().GetByChmsExpMestId(expMest.ID);
                if (IsNotNullOrEmpty(chmsImpMests))
                {
                    result = false;
                }
            }
            catch (Exception ex)
            {
                Inventec.Common.Logging.LogSystem.Error(ex);
                result = false;
            }
            return result;
        }
    }
}
