using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.LibraryEventLog;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.EventLogUtil;
using MOS.SDO;
using MOS.UTILITY;
using System;
using System.Collections.Generic;

namespace MOS.MANAGER.HisAnticipate
{
    /// <summary>
    /// Duoc xac nhan phieu du tru hoa chat (api/HisAnticipate/SupplyPharmacyConfirm): Cho Duoc -> Cho ke toan.
    /// Duoc tra phieu ve xet nghiem o buoc nay: chua lam (Q07)
    /// </summary>
    class HisAnticipateSupplyPharmacyConfirm : BusinessBase
    {
        internal HisAnticipateSupplyPharmacyConfirm()
            : base()
        {
        }

        internal HisAnticipateSupplyPharmacyConfirm(CommonParam param)
            : base(param)
        {
        }

        internal bool Run(HisAnticipateSupplyActionSDO data, ref HisAnticipateSupplyResultSDO resultData)
        {
            bool result = false;
            try
            {
                string loginname = Inventec.Token.ResourceSystem.ResourceTokenManager.GetLoginName();
                string username = Inventec.Token.ResourceSystem.ResourceTokenManager.GetUserName();
                HIS_ANTICIPATE raw = null;

                bool valid = true;
                valid = valid && IsNotNull(data);
                valid = valid && HisAnticipateSupplyUtil.VerifySupplyAnticipate(param, data.Id, ref raw);
                valid = valid && HisAnticipateSupplyUtil.CheckVersion(param, raw, data.ModifyTime);
                valid = valid && this.CheckStt(raw);
                valid = valid && HisAnticipateSupplyUtil.CheckMediStockInScope(param, raw.RECEIVE_MEDI_STOCK_ID ?? 0);
                valid = valid && HisAnticipateSupplyUtil.CheckControl(param, HisAnticipateSupplyCFG.CONTROL_CODE__PHARMACY_CONFIRM, LibraryMessage.Message.Enum.HisAnticipateSupply_KhongCoQuyenDuocXacNhan);
                if (valid)
                {
                    long now = Inventec.Common.DateTime.Get.Now().Value;
                    Dictionary<string, object> ps = new Dictionary<string, object>();
                    List<string> sqls = new List<string>();
                    sqls.Add("UPDATE HIS_ANTICIPATE SET SUPPLY_STT = " + HisAnticipateSupplyUtil.SUPPLY_STT__CHO_KE_TOAN
                        + ", PHARMACY_CONFIRM_TIME = :" + SqlBind.AddP(ps, now)
                        + ", PHARMACY_CONFIRM_LOGINNAME = :" + SqlBind.AddP(ps, loginname)
                        + ", PHARMACY_CONFIRM_USERNAME = :" + SqlBind.AddP(ps, username)
                        + ", MODIFY_TIME = :" + SqlBind.AddP(ps, now)
                        + ", MODIFIER = :" + SqlBind.AddP(ps, loginname)
                        + ", APP_MODIFIER = :" + SqlBind.AddP(ps, Constant.APPLICATION_CODE)
                        + " WHERE ID = :" + SqlBind.AddP(ps, raw.ID)
                        + " AND NVL(MODIFY_TIME, 0) = :" + SqlBind.AddP(ps, raw.MODIFY_TIME ?? 0)
                        + " AND SUPPLY_STT = " + HisAnticipateSupplyUtil.SUPPLY_STT__CHO_DUOC);
                    sqls.Add(HisAnticipateSupplyUtil.SQL__RAISE_IF_NO_ROW_UPDATED);

                    if (!DAOWorker.SqlDAO.Execute(sqls, ps))
                    {
                        HisAnticipateSupplyUtil.SetMessageWhenFail(param, raw, "Duoc xac nhan");
                        return false;
                    }

                    new EventLogGenerator(EventLog.Enum.HisAnticipate_DuocXacNhanDuTruCungUng, raw.ANTICIPATE_CODE).Run();
                    resultData = HisAnticipateSupplyUtil.GetResult(raw.ID);
                    result = true;
                }
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                param.HasException = true;
                result = false;
            }
            return result;
        }

        private bool CheckStt(HIS_ANTICIPATE raw)
        {
            if (raw.SUPPLY_STT != HisAnticipateSupplyUtil.SUPPLY_STT__CHO_DUOC)
            {
                MessageUtil.SetMessage(param, LibraryMessage.Message.Enum.HisAnticipateSupply_KhongOTrangThaiChoDuocXacNhan);
                return false;
            }
            return true;
        }
    }
}
