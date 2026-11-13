using Inventec.Common.Logging;
using Inventec.Core;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisMaterial;
using MOS.SDO;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisKskService.Copy
{
    partial class HisKskServiceCopyByService : BusinessBase
    {
        private List<HIS_KSK_SERVICE> recentHisKskServices = new List<HIS_KSK_SERVICE>();

        internal HisKskServiceCopyByService()
            : base()
        {

        }

        internal HisKskServiceCopyByService(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Run(HisKskServiceCopyByServiceSDO data, ref List<HIS_KSK_SERVICE> resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                List<HIS_KSK_SERVICE> lstKskServiceCopys = null;
                List<HIS_KSK_SERVICE> lstKskServicePastes = null;
                List<HIS_KSK_SERVICE> lstKskServicePasteCreates = null;

                valid = valid && IsNotNull(data);
                valid = valid && IsGreaterThanZero(data.CopyServiceId);
                valid = valid && IsGreaterThanZero(data.PasteServiceId);
                valid = valid && IsGreaterThanZero(data.RoomIdPaste); 
                if (valid)
                {
                    lstKskServiceCopys = DAOWorker.SqlDAO.GetSql<HIS_KSK_SERVICE>("SELECT * FROM HIS_KSK_SERVICE WHERE SERVICE_ID = :param1", data.CopyServiceId);
                    lstKskServicePastes = DAOWorker.SqlDAO.GetSql<HIS_KSK_SERVICE>("SELECT * FROM HIS_KSK_SERVICE WHERE SERVICE_ID = :param1", data.PasteServiceId);
                    if (!IsNotNullOrEmpty(lstKskServiceCopys))
                    {
                        V_HIS_SERVICE service = HisServiceCFG.DATA_VIEW.Where(o => o.ID == data.CopyServiceId).FirstOrDefault();
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisKskService_DichVuChuaCoDuLieuThietLap, service.SERVICE_NAME);
                        return false;
                    }
                    lstKskServicePasteCreates = new List<HIS_KSK_SERVICE>();
                    foreach (HIS_KSK_SERVICE copyData in lstKskServiceCopys)
                    {
                        HIS_KSK_SERVICE kskService = IsNotNullOrEmpty(lstKskServicePastes) ? lstKskServicePastes.FirstOrDefault(o => o.KSK_ID
                            == copyData.KSK_ID) : null;
                        if (kskService != null)
                        {
                            continue;
                        }
                        else
                        {
                            kskService = new HIS_KSK_SERVICE();
                            HIS_KSK_SERVICE kskServicePaste = IsNotNullOrEmpty(lstKskServicePastes) ? lstKskServicePastes.FirstOrDefault() : null;
                            kskService.KSK_ID = copyData.KSK_ID;
                            kskService.SERVICE_ID = data.PasteServiceId;
                            kskService.ROOM_ID = kskServicePaste != null ? kskServicePaste.ROOM_ID : data.RoomIdPaste;
                            kskService.AMOUNT = kskServicePaste != null ? kskServicePaste.AMOUNT : 1;
                            kskService.PRICE = kskServicePaste != null ? kskServicePaste.PRICE : null;
                            kskService.VAT_RATIO = kskServicePaste != null ? kskServicePaste.VAT_RATIO : null;
                            lstKskServicePasteCreates.Add(kskService);
                        }
                    }
                    if (IsNotNullOrEmpty(lstKskServicePasteCreates))
                    {
                        if (!DAOWorker.HisKskServiceDAO.CreateList(lstKskServicePasteCreates))
                        {
                            throw new Exception("Khong tao duoc HIS_KSK_SERVICE");
                        }
                        recentHisKskServices.AddRange(lstKskServicePasteCreates);
                    }

                    result = true;
                    resultData = new List<HIS_KSK_SERVICE>();
                    if (IsNotNullOrEmpty(lstKskServicePasteCreates))
                    {
                        resultData.AddRange(lstKskServicePasteCreates);
                    }
                    if (IsNotNullOrEmpty(lstKskServicePastes))
                    {
                        resultData.AddRange(lstKskServicePastes);
                    }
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

        internal void RollbackData()
        {
            if (IsNotNullOrEmpty(this.recentHisKskServices))
            {
                if (!DAOWorker.HisKskServiceDAO.TruncateList(this.recentHisKskServices))
                {
                    LogSystem.Warn("Rollback du lieu HisKskService that bai, can kiem tra lai." + LogUtil.TraceData("recentHisKskServices", this.recentHisKskServices));
                }
                this.recentHisKskServices = null;
            }
        }
    }
}
