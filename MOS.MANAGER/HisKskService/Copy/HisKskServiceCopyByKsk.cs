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
    partial class HisKskServiceCopyByKsk : BusinessBase
    {
        private List<HIS_KSK_SERVICE> recentHisKskServices = new List<HIS_KSK_SERVICE>();

        internal HisKskServiceCopyByKsk()
            : base()
        {

        }

        internal HisKskServiceCopyByKsk(CommonParam paramCreate)
            : base(paramCreate)
        {

        }

        internal bool Run(HisKskServiceCopyByKskSDO data, ref List<HIS_KSK_SERVICE> resultData)
        {
            bool result = false;
            try
            {
                bool valid = true;
                List<HIS_KSK_SERVICE> lstKskServiceCopys = null;
                List<HIS_KSK_SERVICE> lstKskServicePastes = null;
                List<HIS_KSK_SERVICE> lstKskServicePasteCreates = null;

                valid = valid && IsNotNull(data);
                valid = valid && IsGreaterThanZero(data.CopyKskId);
                valid = valid && IsGreaterThanZero(data.PasteKskId); 

                if (valid)
                {
                    lstKskServiceCopys = DAOWorker.SqlDAO.GetSql<HIS_KSK_SERVICE>("SELECT * FROM HIS_KSK_SERVICE WHERE KSK_ID = :param1", data.CopyKskId);
                    lstKskServicePastes = DAOWorker.SqlDAO.GetSql<HIS_KSK_SERVICE>("SELECT * FROM HIS_KSK_SERVICE WHERE KSK_ID = :param1", data.PasteKskId);
                    if (!IsNotNullOrEmpty(lstKskServiceCopys))
                    {
                        List<HIS_KSK> lstKsk = DAOWorker.SqlDAO.GetSql<HIS_KSK>("SELECT * FROM HIS_KSK WHERE ID = :param1", data.CopyKskId);
                        string kskName = IsNotNullOrEmpty(lstKsk) ? lstKsk.FirstOrDefault().KSK_NAME : "";
                        MOS.MANAGER.Base.MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisKskService_DichVuChuaCoDuLieuThietLap, kskName);
                        return false;
                    }
                    lstKskServicePasteCreates = new List<HIS_KSK_SERVICE>();
                    foreach (HIS_KSK_SERVICE copyData in lstKskServiceCopys)
                    {
                        HIS_KSK_SERVICE kskService = IsNotNullOrEmpty(lstKskServicePastes) ? lstKskServicePastes.FirstOrDefault(o => o.SERVICE_ID
                            == copyData.SERVICE_ID) : null;
                        if (kskService != null)
                        {
                            continue;
                        }
                        else
                        {
                            kskService = new HIS_KSK_SERVICE();
                            HIS_KSK_SERVICE kskServicePaste = IsNotNullOrEmpty(lstKskServicePastes) ? lstKskServicePastes.FirstOrDefault() : null;
                            kskService.KSK_ID = data.PasteKskId;
                            kskService.SERVICE_ID = copyData.SERVICE_ID;
                            kskService.ROOM_ID = copyData.ROOM_ID;
                            kskService.AMOUNT = copyData.AMOUNT;
                            kskService.PRICE = copyData.PRICE;
                            kskService.VAT_RATIO = copyData.VAT_RATIO;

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
