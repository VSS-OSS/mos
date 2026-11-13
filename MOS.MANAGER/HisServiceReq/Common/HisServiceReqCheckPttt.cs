using Inventec.Common.Logging;
using MOS.EFMODEL.DataModels;
using MOS.MANAGER.Base;
using MOS.MANAGER.Config;
using MOS.MANAGER.HisSereServ;
using MOS.MANAGER.HisSereServExt;
using MOS.UTILITY;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MOS.MANAGER.HisServiceReq
{
    partial class HisServiceReqCheck : BusinessBase
    {
        /// <summary>
        /// Bat buoc co noi dung Mo ta (HIS_SERE_SERV_EXT.DESCRIPTION) o tat ca dich vu co thuc hien
        /// truoc khi y lenh Phau thuat/Thu thuat chuyen sang trang thai Hoan thanh.
        /// Ap dung theo cau hinh MOS.HIS_SERVICE_REQ.IS_REQUIRED_PTTT_DESCRIPTION_WHEN_FINISH:
        /// 0/trong = khong bat buoc; 1 = bat buoc ca Phau thuat va Thu thuat; 2 = chi bat buoc Phau thuat.
        /// Dung chung cho ca 4 duong ket thuc y lenh PTTT (SurgUpdate, SurgUpdateList, Finish, FinishWithTime).
        /// PTTK_XXXXX_Bat_Buoc_Nhap_Mo_Ta_Truoc_Khi_Ket_Thuc_PTTT
        /// </summary>
        internal bool IsValidDescriptionBeforeFinishPttt(HIS_SERVICE_REQ serviceReq)
        {
            try
            {
                int option = HisServiceReqCFG.IS_REQUIRED_PTTT_DESCRIPTION_WHEN_FINISH;
                if ((option != 1 && option != 2) || serviceReq == null)
                {
                    return true;
                }

                bool isPT = serviceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__PT;
                bool isTT = serviceReq.SERVICE_REQ_TYPE_ID == IMSys.DbConfig.HIS_RS.HIS_SERVICE_REQ_TYPE.ID__TT;
                if (!isPT && !isTT)
                {
                    return true;
                }
                if (option == 2 && !isPT)
                {
                    return true;
                }

                List<HIS_SERE_SERV> sereServs = new HisSereServGet().GetByServiceReqId(serviceReq.ID);
                sereServs = IsNotNullOrEmpty(sereServs)
                    ? sereServs.Where(o => !o.IS_NO_EXECUTE.HasValue || o.IS_NO_EXECUTE.Value != Constant.IS_TRUE).ToList()
                    : sereServs;
                if (!IsNotNullOrEmpty(sereServs))
                {
                    return true;
                }

                List<HIS_SERE_SERV_EXT> sereServExts = new HisSereServExtGet().GetByServiceReqId(serviceReq.ID);

                foreach (HIS_SERE_SERV ss in sereServs)
                {
                    HIS_SERE_SERV_EXT ext = IsNotNullOrEmpty(sereServExts)
                        ? sereServExts.Where(o => o.SERE_SERV_ID == ss.ID).OrderByDescending(o => o.ID).FirstOrDefault()
                        : null;
                    if (ext == null || string.IsNullOrWhiteSpace(ext.DESCRIPTION))
                    {
                        MessageUtil.SetMessage(param, MOS.LibraryMessage.Message.Enum.HisServiceReq_DichVuChuaCoMoTaKhongDuocKetThucPttt, ss.TDL_SERVICE_CODE);
                        return false;
                    }
                }
                return true;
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
