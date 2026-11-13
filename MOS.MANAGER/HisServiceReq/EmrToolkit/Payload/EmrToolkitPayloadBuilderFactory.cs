using Inventec.Common.Logging;
using System;

namespace MOS.MANAGER.HisServiceReq.EmrToolkit.Payload
{
    /// <summary>
    /// Chon builder theo loai yeu cau dich vu cua phieu.
    /// Loai chua duoc cong mo API (chan doan hinh anh, tham do chuc nang, phau thuat thu thuat)
    /// tra ve null -> processor bo qua phieu do kem ly do, khong lam sap tien trinh.
    ///
    /// Them mot loai moi = viet builder cua loai do + khai them mot nhanh o day.
    /// </summary>
    internal class EmrToolkitPayloadBuilderFactory
    {
        internal static IEmrToolkitPayloadBuilder Create(long serviceReqTypeId)
        {
            try
            {
                if (serviceReqTypeId == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__XN)
                {
                    return new EmrToolkitTestPayloadBuilder();
                }

                //CDHA / TDCN / PTTT: cong chua mo API -> chua co builder
                return null;
            }
            catch (Exception ex)
            {
                LogSystem.Error(ex);
                return null;
            }
        }
    }
}
